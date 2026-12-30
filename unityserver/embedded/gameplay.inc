// One loaded gameplay module per open slot. The managed owner serializes calls
// on one worker and unloads it after PX_Close, including all static game data.
#include "gameplay_path.h"
bool AttachSlotPlayer(uint32 userId, uint32 expectedRole, int zone, bool create, uint32& roleId);
namespace {
uint32 loadedRole = 0;
bool slotOpened = false;
bool slotActive = false;
int64 nextCultivation = 0, nextFishing = 0, nextMaintenance = 0;
int slotDay = -1;
int CurrentSlotDay() { return GetSysYear() * 366 + GetSysYDay(); }

// The first post-midnight request can precede the periodic 11-second maintenance.
// Advance the role on the same worker before dispatching any new-day command.
bool AdvanceSlotClock() {
    if (!InitSysTime()) return false;
    const int day = CurrentSlotDay();
    if (slotDay == day) return true;
    auto role = SingletonOnlineUser::instance().GetUserBySock(1);
    if (role.get() && role->GetRoleId()) {
        role->TimeOutUpdateUserData();
        // Staying in the game counts as today's login, just like reopening the slot.
        SingletonCMissionManager::instance().UpdateQuestState(role.get(), EMQCT_4, 1);
        role->SendUpdateMoney(HDAT_HuoYue);
    }
    slotDay = day;
    return true;
}
string gameplayError;
int FailGameplay(const string& value) {
    gameplayError = value;
    return 0;
}

template<class Fn> int RunGameplay(Fn fn) noexcept {
    try {
        gameplayError.clear();
        return fn();
    } catch (const std::exception& e) { return FailGameplay(e.what()); }
    catch (...) { return FailGameplay("Gameplay operation failed"); }
}
}
#define PX_API extern "C" __declspec(dllexport)
PX_API const char* PX_Error() { return gameplayError.c_str(); }

PX_API unsigned PX_Role() { return loadedRole; }
PX_API int PX_Open(const char *root, const char *database, const char *schema,
                   unsigned userId, unsigned expectedRole, int create) {
    return RunGameplay([&]() -> int {
        if (slotOpened || !database || !schema || !*database || !*schema)
            return FailGameplay("Invalid slot or module already used");
        if (!root || !std::filesystem::u8path(root).is_absolute()
            || !std::filesystem::u8path(database).is_absolute()
            || !std::filesystem::u8path(schema).is_absolute() || !userId)
            return FailGameplay("Missing player or absolute data path");
        if (std::filesystem::exists(std::filesystem::u8path(database)) == (create != 0))
            return FailGameplay("Save slot does not match the requested operation");
        slotOpened = true;
        GameplayRoot() = root;
        SServerBasicCfg cfg;
        cfg.dbId = 1;
        cfg.version = gyu::util::CIniFile::GetValue("client_version","server",gConfigFile);
        cfg.server_type = gyu::util::CIniFile::GetValue("server_type","server",gConfigFile);
        if (gyu::util::CIniFile::GetValue("local_test","server",gConfigFile) != "1")
            return FailGameplay("Offline configuration missing");
        int zone = std::max(1,atoi(gyu::util::CIniFile::GetValue("server_id","server",gConfigFile).c_str()));
        vector<int> ids(1,zone);
        SetServerIdList(ids);
        SetSelfZoneId(zone);
        SetServerType(cfg.server_type);
        SetServerOpenTime((uint32)time(NULL));
        if (!ConfigInit()) return FailGameplay("Gameplay data could not be loaded");
        srand((unsigned)time(NULL));
        auto pool = CDbPool::CreateInstance(true);
        SSqliteStartupOptions options;
        options.enabled = true;
        options.databasePath = gSqliteDatabasePath = database;
        options.schemaPath = schema;
        if (!PrepareSqliteDatabase(options)) return FailGameplay("Slot initialization failed");
        pool->SetSqliteConfigure(database);
        if (!InitSysTime() || !InitConfig()) return FailGameplay("Slot data could not be loaded");
        {
            CGetDbConnect lease;
            auto db = lease.GetDbConnect();
            if (!db || !CUnityHeroBuildService::MigrateLegacySelections(*db,database))
                return FailGameplay("Role migration failed");
        }
        gpMain = new CMainClass;
        if (!gpMain->Init(cfg)) return FailGameplay("Game systems could not be initialized");
        if (!AttachSlotPlayer(userId,expectedRole,zone,create!=0,loadedRole))
            return FailGameplay("Save slot identity check failed");
        slotDay = CurrentSlotDay();
        slotActive = true;
        return 1;
    });
}

PX_API int PX_Execute(const unsigned char *data, int size) {
    return RunGameplay([&]() -> int {
        if (!slotActive || !data || size < 2 || size > 16777216)
            return FailGameplay("Invalid game command");
        if (!AdvanceSlotClock()) return FailGameplay("Game clock unavailable");
        CNetMessage command;
        command.SetType(data[0] | (data[1] << 8));
        if (size > 2) command.WriteData(const_cast<unsigned char*>(data+2),size-2);
        command.ReRead();
        if (!SingletonDespatch::instance().Despatch(&command,1))
            return FailGameplay("Unknown game command");
        return 1;
    });
}

PX_API int PX_Tick() {
    return RunGameplay([]() -> int {
        if (!slotActive || !AdvanceSlotClock()) return FailGameplay("Game clock unavailable");
        auto role = SingletonOnlineUser::instance().GetUserBySock(1);
        if (!role.get() || !role->GetRoleId()) return 1;
        const auto now = CUnityJingJieService::NowMs();
        if (now >= nextCultivation) {
            nextCultivation = now + 50;
            CUnityJingJieService::Instance().Tick(role.get());
        }
        if (now >= nextFishing) {
            nextFishing = now + 1000;
            role->TryFishTimeout();
        }
        if (now >= nextMaintenance) {
            nextMaintenance = now + 11000;
            int saves = 0;
            role->TimeOut(saves,1);
            SingletonShopManager::instance().Timeout();
            SingletonCFunctionSwitchManager::instance().Timer();
        }
        return 1;
    });
}

PX_API int PX_SaveAs(const char *path) {
    return RunGameplay([&]() -> int {
        if (!slotActive || !path || !*path || std::filesystem::exists(std::filesystem::u8path(path)))
            return FailGameplay("Invalid snapshot destination");
        if (!AdvanceSlotClock()) return FailGameplay("Game clock unavailable");
        return CreateSqliteSnapshot(path,gameplayError) ? 1 : 0;
    });
}

PX_API int PX_Close() {
    return RunGameplay([]() -> int {
        if (slotActive) {
            auto role = SingletonOnlineUser::instance().GetUserBySock(1);
            if (role.get()) {
                if (role->GetRoleId()) {
                    CGetDbConnect lease;
                    if (!role->FlushSlot(lease.GetDbConnect())) return FailGameplay("Could not save slot");
                }
                gpMain->UserLogOut(role.get());
            }
        }
        slotActive = false;
        delete gpMain;
        gpMain = nullptr;
        SingletonSocket::instance().DestroyPackage();
        CDbPool::CreateInstance(true)->CloseSlot();
        gSqliteDatabasePath.clear();
        return 1;
    });
}
#ifdef _DEBUG
// Editor diagnostics use a fresh in-process module, never a live slot or a listener.
PX_API int PX_CheckCombatRules(const char* root) {
    return RunGameplay([&]() -> int {
        if (slotOpened || !root || !std::filesystem::u8path(root).is_absolute())
            return FailGameplay("Combat checks require an unused module and an absolute data path");
        slotOpened = true;
        GameplayRoot() = root;
        std::ostringstream report;
        struct RestoreStream {
            std::streambuf* original;
            ~RestoreStream() { std::cout.rdbuf(original); }
        } restore{std::cout.rdbuf(report.rdbuf())};
        bool passed = CFight::RunCombatDataRegression(false);
        gameplayError = report.str();
        return passed ? 1 : 0;
    });
}
#endif
#include "achievements.inc"
#undef PX_API
