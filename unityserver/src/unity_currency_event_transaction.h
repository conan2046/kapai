#pragma once
#include "user.h"
#include "global_event_journal.h"

// Transaction for legacy Unity commands that change currencies and extended
// data, optionally also inventory and draw history. The command validates its
// inputs; SQLite commits the changed fields and event together.
class CUnityCurrencyEventTransaction
{
public:
    explicit CUnityCurrencyEventTransaction(CUser* user);
    ~CUnityCurrencyEventTransaction();
    bool Ready() const { return ready; }
    bool IncludeInventory();
    bool IncludeTravel();
    bool IncludeMissionEquip();
    bool IncludeBattle();
    bool IncludeRecruit();
    bool ApplyAwards(const MultiAward& awards,const char* overflowMessage);
    bool Queue(const char* source,uint16 type,int value,int parameter);
    bool Commit(const char* source,uint16 type,int value,int parameter);
private:
    CUnityCurrencyEventTransaction(const CUnityCurrencyEventTransaction&)=delete;
    CUnityCurrencyEventTransaction& operator=(const CUnityCurrencyEventTransaction&)=delete;
    CUser* user;
    boost::recursive_mutex::scoped_lock lock;
    CGetDbConnect connection;
    gyu::db::CDatabaseSql* db;
    gyu::db::CDatabaseSql* previous;
    std::map<uint16,uint8> saved8;
    std::map<uint16,uint16> saved16;
    std::map<uint16,uint32> saved32;
    std::map<uint16,uint64> saved64;
    std::bitset<CUser::MAX_BITSET> savedBits;
    std::string savedPackage, savedRecruit;
    SUnityLibraryState savedLibrary;
    std::list<std::string> savedDrawHistory;
    bool savedHistoryInit,includeInventory;
    CUserSpirit savedSpirit;
    CXunBaoManage savedTravel;
    bool includeTravel;
    CUserMission::EventSnapshot savedMission;
    CEquipManeger savedEquip;
    bool includeMissionEquip;
    CUserGuanQia savedChapter;
    std::map<uint16,SPet> savedPets;
    bool includeBattle;
    int money,tongbao,bound;
    bool sqlite,ready,active;
};
