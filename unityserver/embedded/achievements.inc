// Embedded game only. This module is unloaded on slot close. No Steam calls
// are made on the gameplay thread. Append new fact indices, never renumber.
// The wire layout is shared with SteamAchievementRules.cs.
#include "global_event_journal.h"
#include "user_guanqia.h"
#include "pet.h"
#include "library_unity.h"
#include "spirit_unity.h"
#include <array>

namespace SlotAchievements {
enum Index {
    Realm=70, BookCount, Deployed, Xiqi, Sage, Family, Sisters, Rival,
    HarvestMask, Crafted, Awakened, FishMask, Journeys, Perfect, BiographyMask,
    Finish, Tree, Wheel, Pills, Roots, Library, River, Desktop, Chapter15,
    Milestones=94, AllChapters=101, HighestChapter=102, Wins, Landed, Brews, Harvests, PeakPower, Count=108
};
using Facts=std::array<int,Count>;
struct Tracker {
    Facts progress{}, persisted{};
    unsigned long long cursor=0;
    bool opened=false;
    int questions=0, correct=0, trips=0;
    // Reconstruct from committed journal rows, starting at zero on every load.
    // Taking each peak against the save avoids adding the same history on reload.
    Facts replay{};
    void record(int index) {
        if(replay[index]<2147483647)++replay[index];
        if(progress[index]<replay[index])progress[index]=replay[index];
    }
    std::set<int> formation;

    void victory(bool boss, int chapter) {
        const auto has=[this](int id){return formation.count(id)!=0;};
        if(has(16)&&has(17)&&has(18)) progress[Xiqi]=1;
        if(!boss)return;
        if(has(10)||has(11)||has(12)||has(68)||has(69)) progress[Sage]=1;
        if(has(22)&&has(37)&&has(38)&&has(16)) progress[Family]=1;
        if(has(28)&&has(29)&&has(30)) progress[Sisters]=1;
        if(chapter==1018&&has(57)) progress[Rival]=1;
    }

    void consume(int kind,int p,const std::string& source) {
        switch(kind) {
        case GardenHarvest: record(Harvests); if(p>=1&&p<=4)progress[HarvestMask]|=1<<(p-1); break;
        case EMQCT_34: progress[Crafted]=1; break;
        case EquipAwaken: progress[Awakened]=1; break;
        case FishCatch:
            // Earlier catches did not distinguish a full basket. Never infer a landing.
            if(source=="fish_landed"){
                record(Landed);
                if(p>=580&&p<=582)progress[FishMask]|=1<<(p-580);
                if(p>=10580&&p<=10586)progress[FishMask]|=1<<(p-10580+3);
                if(progress[Chapter15])progress[River]=1;
            }
            break;
        case TravelClaim: if(trips<10)++trips; break;
        case AnswerSubmit:
            if(source=="quiz_first"){questions=0;correct=0;}
            ++questions;break;
        case AnswerCorrect: ++correct;break;
        case AnswerRoundComplete:
            if(questions==10&&correct==10)progress[Perfect]=1;
            questions=correct=0;break;
        case BiographyWin:
            record(Wins);
            if(p>=40011&&p<=40014)progress[BiographyMask]|=1<<(p-40011);
            if(opened)victory(false,0);
            break;
        case MonopolyFinish: progress[Finish]=1; break;
        case MoneyTreeShake: progress[Tree]=1; break;
        case HappyWheelDraw: progress[Wheel]=1; break;
        case AlchemyClaim: record(Brews); progress[Pills]=1; break;
        case EMQCT_40:
            if(source=="chapter_node_win"){record(Wins); if(opened)victory(false,0);}
            break;
        case ChapterBossWin:
            if(p==1015)progress[Chapter15]=1;
            if(opened&&p>=1001&&p<=1127)victory(true,p);
            break;
        }
    }

    bool sync(CUser* u,unsigned desktopStage) {
        CGetDbConnect connection;
        auto db=connection.GetDbConnect();
        if(!db||!db->IsSqlite())return false;
        const auto role=std::to_string(u->GetRoleId());
        if(!opened){
            if(!GlobalEventJournal::Ensure(db)||!db->Query(
                "CREATE TABLE IF NOT EXISTS unity_steam_history("
                "role_id INTEGER NOT NULL REFERENCES role_info(id) ON DELETE CASCADE,"
                "metric INTEGER NOT NULL,peak INTEGER NOT NULL,PRIMARY KEY(role_id,metric))"))return false;
            if(!db->Query(("SELECT metric,peak FROM unity_steam_history WHERE role_id="+role).c_str()))return false;
            while(auto row=db->GetRow()){
                const int key=std::atoi(row[0]);
                if(key>=0&&key<Count)persisted[key]=progress[key]=std::atoi(row[1]);
            }
        }
        // Read committed events only. Reopening a slot replays the journal from zero,
        // with current-lineup checks disabled until the historical tail is consumed.
        const std::string sql="SELECT id,type,parameter,source FROM unity_global_event_journal WHERE role_id="+role+
            " AND id>"+std::to_string(cursor)+" ORDER BY id";
        if(!db->Query(sql.c_str()))return false;
        bool chaptersDirty=!opened;
        while(auto row=db->GetRow()){
            int type=std::atoi(row[1]);
            consume(type,std::atoi(row[2]),row[3]);
            if(type==ChapterBossWin)chaptersDirty=true;
            cursor=std::strtoull(row[0],nullptr,10);
        }
        if(chaptersDirty){
            auto& world=u->GetGuanQia();
            const int milestones[]={1,7,9,10,20,25,100};
            bool all=true;
            for(int c=1;c<=127;++c){
                const int boss=c==1?10006:10000+c*10;
                if(world.GetNodeStar(1,1000+c,boss)<=0){all=false;continue;}
                if(c>progress[HighestChapter])progress[HighestChapter]=c;
                if(c==15)progress[Chapter15]=1;
                for(int i=0;i<7;++i)if(c==milestones[i])progress[Milestones+i]=1;
            }
            if(all)progress[AllChapters]=1;
            if(world.FirstBiographyCleared())progress[BiographyMask]=15;
        }
        if(desktopStage){
            auto cfg=sCGuanQiaCfgMgr.GetMapNodeCfg(desktopStage);
            if(cfg&&cfg->type==3&&cfg->mapId>=1001&&cfg->mapId<=1127
                &&u->GetGuanQia().GetNodeStar(1,cfg->mapId,desktopStage)>0)progress[Desktop]=1;
        }
        auto peak=[this](int key,int value){if(value>progress[key])progress[key]=value;};
        peak(Realm,u->GetJingJie());
        // Match the formation power tracked by CUser::ResetPower, including old records.
        uint64 power=u->GetExtData64(EData64_MaxZhanDouLi);
        if(u->GetZhanDouLi()>power)power=u->GetZhanDouLi();
        peak(PeakPower,power>2147483647ULL ? 2147483647 : static_cast<int>(power));
        if(auto book=u->GetUserBook())peak(BookCount,book->ActivatedCount());
        peak(Journeys,trips);
        if(!progress[Roots]&&CUnitySpiritService::HasAllRoots(u))progress[Roots]=1;
        if(!progress[Library]&&CUnityLibraryService::HasCompleteSet(u))progress[Library]=1;
        std::vector<SZhenFaMemData> members;
        u->GetZhenFaMember(members);
        formation.clear();
        for(const auto& member:members)
            if(member.mem_type==EZFMT_PET&&member.mem_id)formation.insert(member.mem_id);
        peak(Deployed,static_cast<int>(formation.size()));
        // Hero ids occupy 10..69. Codex upgrades do not increase a hero's star count.
        for(int id=10;id<=69;++id){
            auto pet=u->GetPet(static_cast<uint16>(id));
            if(pet.get())peak(id,static_cast<int>(pet->star));
        }
        opened=true;
        std::string values;
        for(int i=0;i<Count;++i)if(progress[i]>persisted[i]){
            if(!values.empty())values+=",";
            values+="("+role+","+std::to_string(i)+","+std::to_string(progress[i])+")";
        }
        if(values.empty())return true;
        if(!db->Query(("INSERT INTO unity_steam_history(role_id,metric,peak) VALUES "+values+
            " ON CONFLICT(role_id,metric) DO UPDATE SET peak=MAX(peak,excluded.peak)").c_str()))return false;
        persisted=progress;
        return true;
    }
};
}

// Called by the same serialized worker directly after opening and dispatching,
// before the next command can replace the lineup. No data crosses slot boundaries.
static int ReadSteamFacts(int* output,int length,unsigned desktopStage) noexcept {
    try {
        if(!slotActive||!output)return 0;
        auto role=SingletonOnlineUser::instance().GetUserBySock(1);
        if(!role.get())return 0;
        // PX_Role is the id at open time. A new slot has none until the create/select
        // exchange. Bind once to the selected player without changing the login protocol.
        if(!role->GetRoleId()){
            std::fill(output,output+length,0);
            return 1;
        }
        static const uint32 selectedRole=loadedRole?loadedRole:role->GetRoleId();
        if(role->GetRoleId()!=selectedRole)return 0;
        static SlotAchievements::Tracker tracker;
        if(!tracker.sync(role.get(),desktopStage))return 0;
        std::copy_n(tracker.progress.begin(),length,output);
        return 1;
    } catch(...) { return 0; }
}

PX_API int PX_AchievementFactsV1(int* output,int length,unsigned desktopStage) noexcept {
    return length==102 ? ReadSteamFacts(output,length,desktopStage) : 0;
}
PX_API int PX_AchievementFactsV2(int* output,int length,unsigned desktopStage) noexcept {
    return length==SlotAchievements::Count ? ReadSteamFacts(output,length,desktopStage) : 0;
}
