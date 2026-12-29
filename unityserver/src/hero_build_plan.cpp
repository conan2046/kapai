#include "hero_build_selection.h"
#include "user.h"
#include "init.h"
#include "pet.h"
#include "pet_equip_manage.h"
#include "protocol.h"
#include "gyu/g_database.h"
#include "utility.h"
#include <array>
#include <stdexcept>
#include <set>
#include <algorithm>

namespace {
constexpr int Members=5, Slots=6;
// Formation id, then five rows (display hero, combat hero, strategy, six UID/template/line triples).
constexpr int Width=3+Slots*3;
constexpr uint16 PlanKey=63000; // ExtData32 63000..63211. Each slot travels in the existing save.
using Plan=std::array<uint32,1+Members*Width>;
using Problems=std::array<uint32,1+Members*Slots>;
int Row(int n){return 1+n*Width;}
int Gear(int n,int j){return Row(n)+3+3*j;}

uint32 Lines(const CEquip& piece){
    uint32 bits=0;
    for(int i=0;i<3;++i)
        bits|=(uint32(piece.affixIds[i])|(uint32(piece.tiers[i])<<7))<<(9*i);
    return bits;
}
template<class T> std::string Encode(const T& words){
    std::string out;
    for(auto word:words){if(!out.empty())out+=',';out+=std::to_string(word);}
    return out;
}
bool ValidHex(const std::string& text){
    return !text.empty() && text.find_first_not_of("0123456789abcdefABCDEF")==std::string::npos;
}
bool Clear(const Problems& p){return std::all_of(p.begin(),p.end(),[](uint32 x){return x==0;});}
}

// Client sends an action, slot and the version it previewed. Neither gear nor
// strategies ever come from a client-supplied team. All writes are under one role lock.
void CUnityHeroBuildService::TeamPlan(CUser* u,CNetMessage& msg){
    uint8 action=0,slot=0;
    uint32 expected=0,revision=0;
    Plan live{},saved[2]{};
    Problems issues[2]{};
    auto reply=[&](bool ok,const std::string& reason){
        msg.ReWrite();msg.SetType(PET_EQUIP_OPERATE);
        msg<<TeamOperation<<uint8(ok?1:0)<<action<<slot<<revision<<reason
           <<Encode(live)<<Encode(saved[0])<<Encode(saved[1])<<Encode(issues[0])<<Encode(issues[1]);
    };
    if(!u || !u->GetRoleId() || msg.GetDataLenExceptHead()!=7)return reply(false,"无法读取阵容");
    msg>>action>>slot>>expected;
    if(action>2 || slot>1)return reply(false,"无效的阵容方案");
    boost::recursive_mutex::scoped_lock lock(u->m_mutex);
    auto& bag=u->m_petEquipMgr;
    if(u->m_chuzhan.size()!=Members || u->m_zhenfaMember.size()!=Members || u->m_useZhenFaIdx>=u->m_zhenfa.size())
        return reply(false,"请先完成布阵");
    auto capture=[&](){
        Plan p{};
        p[0]=u->GetUseZhenFaId();
        for(int n=0;n<Members;++n){
            const auto hero=u->m_chuzhan[n];
            uint8 ignored=0,strategy=0;
            if(hero)ReadBattleSelection(u,hero,ignored,strategy);
            p[Row(n)]=hero;
            p[Row(n)+1]=u->m_zhenfaMember[n].mem_id;
            p[Row(n)+2]=strategy;
            FormationEquipMap wear;
            bag.GetWornEquipment(n+1,wear);
            for(int j=0;j<Slots;++j){
                int k=Gear(n,j);
                auto uid=wear[j+1];
                if(!uid)continue;
                p[k]=uid;
                if(j<4){
                    auto eq=bag.GetEqiup(uid);
                    if(eq){p[k+1]=eq->id;p[k+2]=Lines(*eq);}
                }else{
                    auto fb=bag.GetFaBao(uid);
                    if(fb)p[k+1]=fb->id;
                }
            }
        }
        return p;
    };
    auto inspect=[&](const Plan& p){
        Problems out{};
        if(!p[0])return out;
        std::set<uint32> display,combat,equipment,treasures;
        auto* cfg=SingletonCZhenFaCfgMgr::instance().GetBasicCfg(p[0]);
        if(p[0]>65535 || !cfg || !u->HaveZhenFa(p[0]))out[0]=1;
        for(int n=0;n<Members;++n){
            auto id=p[Row(n)],member=p[Row(n)+1];
            if((id && (id>65535 || !u->GetPet(uint16(id)) || !display.insert(id).second)) ||
                (member && (!combat.insert(member).second || !cfg || !cfg->fightPos[n] ||
                    u->GetLevel()<cfg->open_level[n])) || p[Row(n)+2]>5)out[0]=1;
            std::set<uint16> types;
            for(int j=0;j<Slots;++j){
                int k=Gear(n,j);
                auto uid=p[k];
                auto& code=out[1+n*Slots+j];
                if(!uid)continue;
                if(j<4){
                    auto eq=bag.GetEqiup(uid);
                    if(!eq || eq->id!=p[k+1])code=1;
                    else if(!equipment.insert(uid).second || eq->wpos!=j+1)code=2;
                    else if(eq->pendingSlot)code=3;
                    else if(Lines(*eq)!=p[k+2])code=4;
                }else{
                    auto fb=bag.GetFaBao(uid);
                    if(!fb || fb->id!=p[k+1])code=1;
                    else if(!treasures.insert(uid).second || !types.insert(fb->id).second ||
                            sCItemCfgManager.IsFaBaoMaterial(fb->id))code=2;
                }
            }
        }
        if(display.empty() || display!=combat)out[0]=1;
        return out;
    };
    auto refresh=[&](){
        live=capture();
        for(int i=0;i<2;++i){
            for(int n=0;n<int(live.size());++n){
                auto entry=u->m_saveData32.find(uint16(PlanKey+i*live.size()+n));
                saved[i][n]=entry==u->m_saveData32.end()?0:entry->second;
            }
            issues[i]=inspect(saved[i]);
        }
        revision=u->GetRoleId();
        auto mix=[&](const auto& words){for(uint32 x:words)revision=revision*16777619u+x;};
        mix(live);mix(saved[0]);mix(saved[1]);mix(issues[0]);mix(issues[1]);
    };
    refresh();
    if(!action)return reply(true,"");
    if(revision!=expected)return reply(false,"阵容或装备已变化，请重新预览");
    const bool use=action==2;
    const Plan& target=saved[slot];
    if(!live[0] || !Clear(inspect(live)))return reply(false,"请检查当前布阵和待选的重铸结果");
    if(use && (!target[0] || !Clear(issues[slot])))return reply(false,"方案已失效，请重新保存");

    const auto oldParty=u->m_chuzhan;
    const auto oldGrid=u->m_zhenfaMember;
    const uint8 oldFormation=u->m_useZhenFaIdx;
    const auto oldStrategies=u->m_saveData8;
    const auto oldPlans=u->m_saveData32;
    const auto oldWear=bag.m_formationEquips;
    std::set<uint16> affected;
    for(int n=0;n<Members;++n){
        if(live[Row(n)])affected.insert(uint16(live[Row(n)]));
        if(target[Row(n)])affected.insert(uint16(target[Row(n)]));
    }
    auto position=[&](const Plan& p){
        for(auto& it:bag.m_petEquips)it.second.fpos=0;
        for(auto& it:bag.m_allFaBao)it.second.fpos=it.second.wpos=0;
        for(int n=0;n<Members;++n){
            auto& wear=bag.m_formationEquips[n+1].wearEquips;
            for(int j=0;j<Slots;++j){
                const uint32 uid=p[Gear(n,j)];
                wear[j+1]=uid;
                if(!uid)continue;
                if(j<4)bag.GetEqiup(uid)->fpos=uint8(n+1);
                else{
                    auto fb=bag.GetFaBao(uid);
                    fb->wpos=uint8(j+1);fb->fpos=uint8(n+1);
                }
            }
        }
        bag.InitSuitAndQHDS();
    };
    auto reinit=[&](){
        for(uint16 hero:affected){
            auto pet=u->GetPet(hero);
            pet->chuzhanFlag=u->GetChuZhanIdx(hero)>0;
            pet->Init(u);
        }
    };
    auto restore=[&](){
        u->m_saveData32=oldPlans;
        if(!use)return;
        u->m_useZhenFaIdx=oldFormation;
        u->m_chuzhan=oldParty;
        u->m_zhenfaMember=oldGrid;
        u->m_saveData8=oldStrategies;
        position(live);
        bag.m_formationEquips=oldWear;
        reinit();
    };
    bool written=false;
    try{
        std::string extra;
        if(!use){
            for(int i=0;i<int(live.size());++i){
                auto key=uint16(PlanKey+slot*live.size()+i);
                if(live[i])u->m_saveData32[key]=live[i];else u->m_saveData32.erase(key);
            }
        }else{
            const auto* cfg=SingletonCZhenFaCfgMgr::instance().GetBasicCfg(target[0]);
            for(size_t i=0;i<u->m_zhenfa.size();++i)
                if(u->m_zhenfa[i].zhenfaId==target[0])u->m_useZhenFaIdx=uint8(i);
            for(int n=0;n<Members;++n){
                auto id=uint16(target[Row(n)]);
                u->m_chuzhan[n]=id;
                auto& member=u->m_zhenfaMember[n];
                member.mem_id=target[Row(n)+1];
                member.mem_type=member.mem_id?EZFMT_PET:EZFMT_NONE;
                member.fightPos=cfg->fightPos[n];
                std::string error;
                if(id && ValidateOwner(u,id,error)){
                    auto& value=u->m_saveData8[61000+id];
                    value=uint8((value&~0x1f)|(target[Row(n)+2]<<2));
                }
            }
            position(target);
            reinit();
            std::string formation,pet,equip;
            u->GetZhenFa(formation);
            u->GetPet(pet);
            bag.SaveData(equip);
            if(capture()!=target || !ValidHex(formation) || !ValidHex(pet) || !ValidHex(equip))
                throw std::runtime_error("invalid loadout");
            extra=",zhenfa='"+formation+"',pet='"+pet+"',pet_equip='"+equip+"'";
        }
        std::string bank;
        u->GetBankItem(bank);
        if(!ValidHex(bank))throw std::runtime_error("invalid team snapshot");
        gyu::db::CGetDbConnect conn;
        auto db=conn.GetDbConnect();
        auto sql="UPDATE role_info SET bank_item='"+bank+"'"+extra+" WHERE id="+std::to_string(u->GetRoleId());
        written=db && db->Query(sql.c_str());
    }catch(const std::exception&){written=false;}
    if(!written){restore();return reply(false,"保存失败，已保留原阵容");}
    if(use){
        u->ResetPower();
        u->SendUpdateInfo(EUUT_TotalZhanDouLi);
    }
    refresh();
    reply(true,"");
}
