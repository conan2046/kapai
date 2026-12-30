#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <filesystem>
#include <iostream>
#include <stdexcept>
#include <string>
#include <vector>
#include <cstring>
#include <sqlite3.h>
namespace fs = std::filesystem;

static void Require(bool ok, const char *detail) {
    if (!ok) throw std::runtime_error(detail);
}

struct Session {
    HMODULE module;
    template<class T> T Bind(const char *name) {
        FARPROC address = GetProcAddress(module,name);
        Require(address != nullptr,name);
        return reinterpret_cast<T>(address);
    }
    void Check(int ok) { if (!ok) throw std::runtime_error(Bind<const char*(*)()>("PX_Error")()); }
    std::vector<unsigned char> Respond(const std::vector<unsigned char>& command) {
        Check(Bind<int(*)(const void*,int)>("PX_Execute")(command.data(),int(command.size())));
        auto read = Bind<int(*)(void*,int)>("PX_ReadEvent");
        std::vector<unsigned char> result;
        for (int pending=0; pending<4096; ++pending) {
            Require(pending<4095,"too many pending events");
            int len = -read(nullptr,0);
            if (!len) break;
            Require(len >= 2 && len <= 16777216,"event length");
            std::vector<unsigned char> data(len);
            Require(read(data.data(),len)==len,"read length");
            if (data[0]==command[0] && data[1]==command[1]) result.swap(data);
        }
        Require(result.size()>=3 && result[2]==1,"role operation did not succeed");
        return result;
    }
    unsigned Open(const fs::path& lib, const fs::path& config, const fs::path& db,
                  const fs::path& schema, unsigned user, unsigned expected, bool create) {
        Require(!GetModuleHandleW(lib.filename().c_str()),"module leaked across slots");
        module=LoadLibraryExW(lib.c_str(),nullptr,LOAD_LIBRARY_SEARCH_DLL_LOAD_DIR|LOAD_LIBRARY_SEARCH_SYSTEM32);
        Require(module != nullptr,"gameplay library unavailable");
        using OpenSlot = int(*)(const char*,const char*,const char*,unsigned,unsigned,int);
        Check(Bind<OpenSlot>("PX_Open")(config.u8string().c_str(),db.u8string().c_str(),
            schema.u8string().c_str(),user,expected,create));
        auto id=Bind<unsigned(*)()>("PX_Role")();
        Require(id==expected,"wrong role after reload");
        if(create) {
            auto data=Respond({0xeb,3,6,0,'P',0,'X',0,static_cast<unsigned char>('0'+user%10),0,0,5,5,1,0});
            Require(data.size()>=7,"created role missing");
            memcpy(&id,data.data()+3,4);
            Require(id>0,"invalid role id");
        }
        std::vector<unsigned char> select={0xec,3,0,0,0,0};
        memcpy(select.data()+2,&id,4);
        Respond(select);
        Check(Bind<int(*)()>("PX_Tick")());
        // This is the production slot API, not a Steam client or a player save.
        auto readFacts=Bind<int(*)(int*,int,unsigned)>("PX_AchievementFactsV1");
        int facts[102]={};
        Require(!readFacts(facts,101,0),"accepted incompatible achievement layout");
        Require(readFacts(facts,102,0)==1,"failed to read achievement facts");
        Require(facts[70]>=1 && facts[70]<=550,"missing realm after slot selection");
        Require(!facts[81]&&!facts[84]&&!facts[92]&&!facts[101],"unexpected prior game progress");
        int again[102]={};
        Require(readFacts(again,102,0)==1&&!memcmp(facts,again,sizeof facts),"unstable achievement facts");
        auto readSteam=Bind<int(*)(int*,int,unsigned)>("PX_AchievementFactsV2");
        int ext[108]={},repeat[108]={};
        Require(!readSteam(ext,102,0)&&!readSteam(ext,109,0),"accepted wrong stats layout");
        Require(readSteam(ext,108,0)==1&&!memcmp(facts,ext,sizeof facts),"incompatible Steam facts");
        for(int i=102;i<=106;++i)Require(ext[i]==0,"stale stats in new slot");
        Require(ext[107]>=0&&readSteam(repeat,108,0)==1&&!memcmp(ext,repeat,sizeof ext),"unstable Steam facts");
        return id;
    }
    void Save(const fs::path& path) {
        Check(Bind<int(*)(const char*)>("PX_SaveAs")(path.u8string().c_str()));
    }
    void Close() {
        Check(Bind<int(*)()>("PX_Close")());
        Require(FreeLibrary(module)!=0,"module unload failed");
    }
};

void CheckSlot(const fs::path& db, unsigned user, unsigned role) {
    sqlite3 *handle=nullptr;
    // An entirely read-only WAL session creates sidecars it cannot retire on close.
    // These are our isolated fixtures only. Forbid writes through the SQL interface.
    Require(sqlite3_open_v2(db.u8string().c_str(),&handle,SQLITE_OPEN_READWRITE,nullptr)==SQLITE_OK,"slot unavailable");
    Require(sqlite3_exec(handle,"PRAGMA query_only=ON",nullptr,nullptr,nullptr)==SQLITE_OK,"query-only checks");
    sqlite3_stmt *stmt=nullptr;
    const char *sql="SELECT COUNT(*) FROM user_info1 u JOIN role_info r ON u.role0=r.id "
        "WHERE u.id=? AND r.id=? AND r.name=? AND (SELECT COUNT(*) FROM user_info1)=1";
    Require(sqlite3_prepare_v2(handle,sql,-1,&stmt,nullptr)==SQLITE_OK,"slot query");
    sqlite3_bind_int(stmt,1,user);
    sqlite3_bind_int(stmt,2,role);
    std::string name="PX"+std::to_string(user%10);
    sqlite3_bind_text(stmt,3,name.c_str(),-1,SQLITE_TRANSIENT);
    Require(sqlite3_step(stmt)==SQLITE_ROW && sqlite3_column_int(stmt,0)==1,"slot contamination");
    sqlite3_finalize(stmt);
    Require(sqlite3_prepare_v2(handle,"PRAGMA integrity_check",-1,&stmt,nullptr)==SQLITE_OK,"integrity query");
    Require(sqlite3_step(stmt)==SQLITE_ROW && !strcmp((const char*)sqlite3_column_text(stmt,0),"ok"),"database integrity");
    sqlite3_finalize(stmt);
    Require(sqlite3_close(handle)==SQLITE_OK,"SQLite close");
}

int main(int argc,char** argv) {
    try {
        Require(argc==4,"expected library, config, schema");
        auto lib=fs::absolute(argv[1]), config=fs::absolute(argv[2]), schema=fs::absolute(argv[3]);
        auto folder=fs::current_path()/("isolated-slot-test-"+std::to_string(GetCurrentProcessId())+"-"+std::to_string(GetTickCount64()));
        Require(fs::create_directory(folder),"isolation failed");
        auto a=folder/"a.db", b=folder/"b.db", snapshot=folder/"snapshot.db";
        Session game{};
        auto first=game.Open(lib,config,a,schema,9100001,0,true);
        game.Save(snapshot);
        game.Close();
        CheckSlot(snapshot,9100001,first);
        auto second=game.Open(lib,config,b,schema,9100002,0,true);
        game.Close();
        game.Open(lib,config,snapshot,schema,9100001,first,false);
        game.Close();
        CheckSlot(a,9100001,first);
        CheckSlot(b,9100002,second);
        CheckSlot(snapshot,9100001,first);
        Require(!GetModuleHandleW(lib.filename().c_str()),"last module leaked");
        for(auto& path:{a,b,snapshot}) Require(fs::remove(path),"database still locked");
        Require(fs::remove(folder),"unexpected slot sidecar");
        std::cout<<"Offline slot lifecycle passed\n";
        return 0;
    } catch(const std::exception& e) {
        std::cerr<<"Offline slot lifecycle failed: "<<e.what()<<"\n";
        return 1;
    }
}
