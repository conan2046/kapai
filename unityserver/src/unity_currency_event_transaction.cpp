#include "unity_currency_event_transaction.h"
#include "global_event.h"
#include "init.h"
#include "utility.h"
#include "library_unity.h"
#include "chou_ka_manager.h"
#include "singleton.h"
#include <iostream>

CUnityCurrencyEventTransaction::CUnityCurrencyEventTransaction(CUser* u)
    :user(u),lock(u->m_mutex),db(connection.GetDbConnect()),previous(u->m_unityEventTransactionDb),
     savedHistoryInit(false),includeInventory(false),savedTravel(u),includeTravel(false),includeMissionEquip(false),includeBattle(false),money(0),tongbao(0),bound(0),sqlite(false),ready(false),active(false)
{
    if(!db){std::cout<<"[GlobalEventJournal] cannot acquire database role="<<u->GetRoleId()<<std::endl;return;}
    if(!db->IsSqlite()){ready=true;return;}
    sqlite=true;
    if(previous){std::cout<<"[GlobalEventJournal] transaction already active role="<<u->GetRoleId()<<std::endl;return;}
    if(!GlobalEvents().DrainJournal(u)){std::cout<<"[GlobalEventJournal] pending delivery blocks transaction role="<<u->GetRoleId()<<std::endl;return;}
    if(!GlobalEventJournal::Ensure(db)){std::cout<<"[GlobalEventJournal] cannot prepare journal role="<<u->GetRoleId()<<std::endl;return;}
    if(!db->Query("BEGIN IMMEDIATE")){std::cout<<"[GlobalEventJournal] cannot begin transaction role="<<u->GetRoleId()<<std::endl;return;}
    money=u->m_money;tongbao=u->m_tongBao;bound=u->m_bdTongBao;
    saved8=u->m_saveData8;saved16=u->m_saveData16;saved32=u->m_saveData32;saved64=u->m_saveData64;savedBits=u->m_bitset;
    u->m_unityEventTransactionDb=db;ready=active=true;
}

CUnityCurrencyEventTransaction::~CUnityCurrencyEventTransaction()
{
    if(!active)return;
    db->Query("ROLLBACK");user->m_unityEventTransactionDb=previous;
    user->m_saveData8=saved8;user->m_saveData16=saved16;user->m_saveData32=saved32;user->m_saveData64=saved64;
    user->m_bitset=savedBits;user->m_money=money;user->m_tongBao=tongbao;user->m_bdTongBao=bound;
    if(!savedRecruit.empty()){
        user->GetChouKa()->LoadData(savedRecruit.c_str());
        if(includeBattle) for(auto it=user->m_pet.begin();it!=user->m_pet.end();)
            if(!savedPets.count(it->first))it=user->m_pet.erase(it);else ++it;
    }
    if(includeInventory){
        user->m_unityLibrary.ready=false;user->SetPackage(&savedPackage[0]);user->m_unityLibrary=savedLibrary;
        user->m_zhaDanHistory=savedDrawHistory;user->isInit=savedHistoryInit;
        CNetMessage pack;pack.SetType(PRO_ROLE_PACKAGE);user->MakePack(pack);SingletonSocket::instance().SendMsg(user->GetSock(),pack);
    }
    if(includeTravel){
        user->m_xunBaoManage=savedTravel;
        user->m_userSpirit=savedSpirit;
        CNetMessage spirit;spirit.SetType(MSG_SPIRIT);spirit<<(uint8)1;user->m_userSpirit.MakeSpiritMsg(spirit);
        SingletonSocket::instance().SendMsg(user->GetSock(),spirit);
    }
    if(includeMissionEquip){
        user->m_missList.RestoreEventSnapshot(savedMission);user->m_petEquipMgr=savedEquip;
        if (includeBattle) {
            CNetMessage gear; gear.SetType(PET_EQUIP_OPERATE); gear << (uint8)1;
            user->m_petEquipMgr.SendPetEquipList(user, gear);
        }
        CNetMessage fabao;fabao.SetType(PET_EQUIP_OPERATE);fabao<<(uint8)17;user->m_petEquipMgr.SendFaBaoList(user,fabao);
    }
    if(includeBattle){
        user->m_userGuanQia=savedChapter;user->m_userSpirit=savedSpirit;
        for(const auto& pet:savedPets){auto current=user->m_pet.find(pet.first);if(current!=user->m_pet.end() && current->second){*current->second=pet.second;user->UpdatePet(pet.first);}}
        CNetMessage spirit;spirit.SetType(MSG_SPIRIT);spirit<<(uint8)1;user->m_userSpirit.MakeSpiritMsg(spirit);
        SingletonSocket::instance().SendMsg(user->GetSock(),spirit);
    }
    user->SendUpdateInfo(EUUT_Money);user->SendUpdateInfo(EUUT_BangDingYB);user->SendUpdateMoney(HDAT_YB);
}

bool CUnityCurrencyEventTransaction::IncludeRecruit()
{
    if (!ready || !user->GetChouKa()) return false;
    user->GetChouKa()->SaveData(savedRecruit);
    return !savedRecruit.empty();
}

bool CUnityCurrencyEventTransaction::IncludeInventory()
{
    if(!ready)return false;
    if(!sqlite)return true;
    user->GetPackage(savedPackage);
    if(savedPackage.empty())return false;
    savedLibrary=user->m_unityLibrary;savedDrawHistory=user->m_zhaDanHistory;savedHistoryInit=user->isInit;
    includeInventory=true;return true;
}

bool CUnityCurrencyEventTransaction::IncludeTravel()
{
    if(!ready)return false;
    if(!sqlite)return true;
    savedSpirit=user->m_userSpirit;savedTravel=user->m_xunBaoManage;includeTravel=true;return true;
}

bool CUnityCurrencyEventTransaction::ApplyAwards(const MultiAward& awards,const char* overflowMessage)
{
    if(!ready)return false;
    for(const auto& award:awards){
        if(award.num<=0)return false;
        if(award.type<HDAT_MONEY){if(!user->AddBangDingPackage(award.type,award.num,NULL,overflowMessage))return false;}
        else if(award.type==HDAT_MONEY)user->AddMoney(award.num);
        else if(award.type==HDAT_BANG_YB||award.type==HDAT_YB){if(!user->AddTongBao(award.num))return false;}
        else if(award.type==HDAT_EXP){if(!includeBattle||user->AddPetExp(award.num)!=0)return false;}
        else return false;
    }
    return true;
}

bool CUnityCurrencyEventTransaction::IncludeMissionEquip()
{
    if(!ready)return false;
    if(!sqlite)return true;
    savedMission=user->m_missList.CaptureEventSnapshot();savedEquip=user->m_petEquipMgr;includeMissionEquip=true;return true;
}

bool CUnityCurrencyEventTransaction::IncludeBattle()
{
    if(!ready)return false;
    if(!sqlite)return true;
    savedChapter=user->m_userGuanQia;savedSpirit=user->m_userSpirit;
    for(const auto& pet:user->m_pet)if(pet.second)savedPets.emplace(pet.first,*pet.second);
    includeBattle=true;return true;
}

bool CUnityCurrencyEventTransaction::Queue(const char* source,uint16 type,int value,int parameter)
{
    if(!ready)return false;
    return !sqlite||GlobalEventJournal::EnqueueGenerated(db,user->GetRoleId(),source,type,value,parameter);
}

bool CUnityCurrencyEventTransaction::Commit(const char* source,uint16 type,int value,int parameter)
{
    if(!ready)return false;
    if(!sqlite)return true;
    std::string bank,bits;user->GetBankItem(bank);user->GetBitSet(bits);
    std::string package;if(includeInventory)user->GetPackage(package);
    std::string travel,spirit;
    if(includeTravel){user->m_xunBaoManage.SaveMap(travel);user->m_userSpirit.SaveData(spirit);}
    std::string mission,equipment;
    if(includeMissionEquip){user->m_missList.SaveData(mission);user->m_petEquipMgr.SaveData(equipment);}
    std::string chapter,pet;
    std::string recruit;
    if(!savedRecruit.empty()) user->GetChouKa()->SaveData(recruit);
    if(includeBattle){user->m_userGuanQia.SaveData(chapter);user->m_userSpirit.SaveData(spirit);user->GetPet(pet);}
    const std::string sql="UPDATE role_info SET money="+std::to_string(user->m_money)+
        ",bank_item="+GlobalEventJournal::Quote(bank)+",bitset="+GlobalEventJournal::Quote(bits)+
        (savedRecruit.empty()?"":",chou_ka="+GlobalEventJournal::Quote(recruit))+
        (includeInventory?",package="+GlobalEventJournal::Quote(package):"")+
        (includeTravel?",xunbao="+GlobalEventJournal::Quote(travel)+",user_spirit="+GlobalEventJournal::Quote(spirit):"")+
        (includeMissionEquip?",mission="+GlobalEventJournal::Quote(mission)+",pet_equip="+GlobalEventJournal::Quote(equipment):"")+
        (includeBattle?",guan_qia="+GlobalEventJournal::Quote(chapter)+",user_spirit="+GlobalEventJournal::Quote(spirit)+",pet="+GlobalEventJournal::Quote(pet):"")+
        " WHERE id="+std::to_string(user->GetRoleId());
    if(bank.empty()||bits.empty()||(includeInventory&&package.empty())||(includeTravel&&(travel.empty()||spirit.empty()))||(includeMissionEquip&&(mission.empty()||equipment.empty()))||(includeBattle&&(chapter.empty()||spirit.empty()||pet.empty()))||!db->Query(sql.c_str())||
       (type && !GlobalEventJournal::EnqueueGenerated(db,user->GetRoleId(),source,type,value,parameter))||!db->Query("COMMIT"))return false;
    active=false;user->m_unityEventTransactionDb=previous;
    // Battle rewards update each hero inside the transaction. Publish the
    // formation total once, after all heroes have levelled and the save committed.
    // Manual level-up commands already refresh power in their own handlers.
    if(includeBattle && type!=HeroLevelGain){
        for(const auto& slot:user->m_zhenfaMember){
            const auto before=savedPets.find(slot.mem_id);
            if(before==savedPets.end())continue;
            const auto current=user->m_pet.find(slot.mem_id);
            if(current==user->m_pet.end() || !current->second || current->second->level==before->second.level)continue;
            user->ResetPower();
            user->SendUpdateInfo(EUUT_TotalZhanDouLi);
            break;
        }
    }
    // A duplicate book can be sold after the normal gold award was sent.
    // Publish the committed balance even when the library revision is unchanged.
    if(includeInventory && money!=user->m_money)user->SendUpdateInfo(EUUT_Money);
    if(includeInventory&&savedLibrary.revision!=user->m_unityLibrary.revision)CUnityLibraryService::Sync(user);
    if(!GlobalEvents().DrainJournal(user))std::cout<<"[GlobalEventJournal] currency command delivery pending role="<<user->GetRoleId()<<std::endl;
    return true;
}
