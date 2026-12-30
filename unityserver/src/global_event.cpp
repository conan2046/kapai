#include "global_event.h"
#include "global_event_journal.h"
#include "unity_currency_event_transaction.h"
#include "story_unity.h"
#include "utility.h"
#include "init.h"
#include "user_guanqia.h"
#include "user.h"
#include "mission_manager.h"
#include "pet_equip_manage.h"
#include <cstdlib>
#include <iostream>

void CGlobalEventManager::Publish(CUser* user,std::uint16_t type,int value,int parameter)const
{sCMissionManager.OnGlobalEvent(user,type,value,parameter);CUnityStoryService::OnEvent(user,type,value,parameter);}

bool CGlobalEventManager::DrainJournal(CUser* user)const
{
    if(!user)return false;
    boost::recursive_mutex::scoped_lock lock(user->m_mutex);
    if(!user->EnsureDailyResetSaved())return false;
    CGetDbConnect connection;auto* db=connection.GetDbConnect();
    if(!db||!db->IsSqlite()||!GlobalEventJournal::Ensure(db))return false;
    for(;;){
        GlobalEventJournal::Entry event;
        const auto result=GlobalEventJournal::Next(db,user->GetRoleId(),event);
        if(result==GlobalEventJournal::ReadResult::Empty)return true;
        if(result==GlobalEventJournal::ReadResult::Error)return false;
        if(!event.taskDone&&!sCMissionManager.ConsumeJournalEvent(user,db,event.id,event.type,event.value,event.parameter))return false;
        if(!event.storyDone&&!CUnityStoryService::OnJournalEvent(user,db,event.id,event.type,event.value,event.parameter))return false;
    }
}

bool CGlobalEventManager::AcceptQuizAnswer(CUser* user,int answer,int roundSize,const std::vector<SAwardData>& awards,bool& correct,bool& roundComplete)const
{
    if(!user)return false;
    boost::recursive_mutex::scoped_lock lock(user->m_mutex);
    if(!user->m_isInDaTi || roundSize<1)return false;
    correct=user->GetVal(1)==answer;
    roundComplete=user->GetExtData8(ED8_35)>=roundSize;
    CUnityCurrencyEventTransaction tx(user);
    if(!tx.Ready()||!tx.IncludeInventory())return false;
    auto* db=user->m_unityEventTransactionDb;
    if(!db||!db->IsSqlite())return false;
    const std::string daily="INSERT INTO answer_daily_progress(role_id,day_key,used_count) VALUES("+
        std::to_string(user->GetRoleId())+",date('now','localtime'),1) ON CONFLICT(role_id,day_key) DO UPDATE SET used_count=used_count+1";
    if(correct)user->AddExtData8(ED8_683,1);
    if(roundComplete){
        if(awards.empty()||!db->Query(daily.c_str()))return false;
        if(!tx.ApplyAwards(awards,"答题奖励：背包已满"))return false;
    }
    if(!tx.Queue(user->GetExtData8(ED8_35)==1?"quiz_first":"quiz_answer",AnswerSubmit,1,0)
        ||(correct&&!tx.Queue("quiz_correct",AnswerCorrect,1,0))
        ||(roundComplete&&!tx.Queue("quiz_complete",AnswerRoundComplete,1,0))
        ||!tx.Commit("quiz_reward",roundComplete?AnswerRewardClaim:0,roundComplete?1:0,0))return false;
    user->m_isInDaTi=false;
    return true;
}

CGlobalEventManager& GlobalEvents(){static CGlobalEventManager manager;return manager;}
bool CGlobalEventManager::ValidateTaskDependencies()const
{
    auto& tasks=sCMissionManager.GetAllQuest();
    for(const auto& entry:events){
        const auto& event=entry.second;
        if(event.type==1009 && !sCMissionManager.GetQuestCfg(static_cast<uint16>(event.param1))){
            std::cerr<<"Unknown completed-task target "<<event.param1<<std::endl;return false;
        }
    }
    for(const auto& entry:tasks){
        std::set<uint16> seen;uint16 id=entry.first;
        for(;;){
            if(!seen.insert(id).second){std::cerr<<"Cyclic task completion condition "<<id<<std::endl;return false;}
            const QuestCfg* task=sCMissionManager.GetQuestCfg(id);
            if(!task)return false;
            const auto* event=Get(task->eventId);
            if(!event)return false;
            if(event->type!=1009)break;
            id=static_cast<uint16>(event->param1);
        }
    }
    return true;
}
bool CGlobalEventManager::Init()
{
    const char* functionKeys[]={"function_id"}; const int functionTypes[]={0};
    rapidjson::Document functionDoc; rapidjson::Value functionRows;
    if(!LoadJosnValue("function.json",functionKeys,functionTypes,1,functionDoc,functionRows))return false;
    std::set<std::uint32_t> functionIds;
    for(rapidjson::SizeType i=0;i<functionRows.Size();++i){const int id=functionRows[i]["function_id"].GetInt();if(id<=0||!functionIds.insert(id).second)return false;}
    const char* uiKeys[]={"ui_id","enabled","track_first"}; const int uiTypes[]={0,0,0};
    rapidjson::Document uiDoc; rapidjson::Value uiRows;
    if(!LoadJosnValue("ui_registry.json",uiKeys,uiTypes,3,uiDoc,uiRows))return false;
    std::set<std::uint32_t> registeredUiIds,trackedUiIds;
    for(rapidjson::SizeType i=0;i<uiRows.Size();++i){
        const auto& r=uiRows[i]; const auto id=r["ui_id"].GetUint();
        int tracked=r["track_first"].GetInt();
        if(r["enabled"].GetInt()!=1||!id||tracked<0||tracked>1||!registeredUiIds.insert(id).second)return false;
        if(tracked)trackedUiIds.insert(id);
    }
    if(registeredUiIds.empty())return false;
    const char* keys[]={"id","type","num","param1","param2","count_start","cycle","enabled"};
    const int types[]={0,0,0,EJPT_INT64,0,0,0,0};
    rapidjson::Document doc;rapidjson::Value rows;
    if(!LoadJosnValue("event.json",keys,types,8,doc,rows))return false;
    std::map<std::uint32_t,GlobalEventDefinition> loaded;
    for(rapidjson::SizeType i=0;i<rows.Size();++i){
        const auto& r=rows[i];GlobalEventDefinition e;
        for(const char* key:keys)if(!r[key].IsUint()){std::cerr<<"Invalid global event integer "<<key<<std::endl;return false;}
        e.id=r["id"].GetUint();e.type=static_cast<std::uint16_t>(r["type"].GetUint());
        e.num=r["num"].GetUint();e.param1=r["param1"].GetUint();e.param2=r["param2"].GetUint();
        e.countStart=static_cast<std::uint8_t>(r["count_start"].GetUint());
        e.cycle=static_cast<std::uint8_t>(r["cycle"].GetUint());
        if(r["enabled"].GetInt()!=1||!e.id||!e.num||!GlobalEventRules::Supported(e.type)
            ||(e.param2!=0&&e.type!=1006&&e.type!=1008&&e.type!=1013&&e.type!=1014)||(e.type==1006&&e.param2>5)||((e.type==1008||e.type==1013||e.type==1014)&&e.param2>4)||e.cycle>1||e.countStart<1||e.countStart>3
            ||(e.countStart==1 && !(e.type==30 || e.type==20 || e.type==21 || e.type==25 || e.type==41 || e.type==42 || e.type==45 || e.type==48 || e.type==49 || e.type==1006 || e.type==1008 || e.type==1009 || e.type==1011 || e.type==1012 || e.type==1013 || e.type==1014 || e.type==OpeningStoryComplete || (e.type==40&&e.num==1)))
            ||(e.type==1009 && (e.num!=1 || !e.param1 || e.param1>65535 || e.countStart!=1))
            ||(e.type==1011 && (e.num!=1 || !trackedUiIds.count(e.param1)))
            ||(e.type==1012 && (e.num!=1 || e.countStart!=1 || !functionIds.count(e.param1)))
            ||((e.type==1013||e.type==1014) && (e.num!=1 || e.countStart!=1 || !e.param1))
            ||((e.type==20||e.type==21||e.type==41)&&e.param1>255)
            ||((e.type==42||e.type==45||e.type==48||e.type==49)&&e.param1>65535)
            ||(e.type==OpeningStoryComplete && (e.num!=1 || e.param1!=0 || e.countStart!=1))
            ||(e.cycle==1)!=(e.countStart==3)||!loaded.emplace(e.id,e).second){
            std::cerr<<"Invalid/unsupported global event "<<e.id<<std::endl;return false;
        }
    }
    if(loaded.empty())return false;events.swap(loaded);uiIds.swap(trackedUiIds);snapshotTypes.clear();
    for(const auto& entry:events)if(entry.second.countStart==1)snapshotTypes.insert(entry.second.type);
    return true;
}
bool CGlobalEventManager::ReadCurrent(CUser* user,const GlobalEventDefinition& e,std::uint32_t& progress)const
{
    if(!user)return false;
    if(e.type==1012){if(sSystemOpenCfgMananger.GetFuncOpenLevel(e.param1)==0xffff)return false;progress=sSystemOpenCfgMananger.CheckSystemOpen(user,e.param1)?1:0;return true;}
    if(e.type==1013||e.type==1014){
        progress=0;for(const auto& item:user->GetPetEquipMgr().GetPetEquips()){
            const auto& equip=item.second;
            if(equip.fpos&&(!e.param2||equip.wpos==e.param2)&&((e.type==1013&&equip.id==e.param1)||(e.type==1014&&item.first==e.param1))){progress=1;break;}
        }return true;
    }
    if(e.type==OpeningStoryComplete){bool completed=false;if(!CUnityStoryService::Completed(user,completed))return false;progress=completed?1:0;return true;}
    if(e.type==1009){
        if(!e.param1||e.param1>65535)return false;
        QuestCfg* cfg=sCMissionManager.GetQuestCfg(static_cast<uint16>(e.param1));
        if(!cfg||cfg->qtype>255)return false;
        UserQuest* quest=user->m_missList.GetUserQuest(static_cast<uint8>(cfg->qtype),static_cast<uint16>(e.param1));
        if(!quest)return false;
        progress=quest->state>=1?1:0;return true;
    }
    if(e.type==1011){
        CGetDbConnect c;auto* db=c.GetDbConnect();if(!db||!db->IsSqlite())return false;
        if(!db->Query("CREATE TABLE IF NOT EXISTS unity_ui_visits(role_id INTEGER NOT NULL REFERENCES role_info(id) ON DELETE CASCADE,ui_id INTEGER NOT NULL,PRIMARY KEY(role_id,ui_id))"))return false;
        std::string sql="SELECT 1 FROM unity_ui_visits WHERE role_id="+std::to_string(user->GetRoleId())+" AND ui_id="+std::to_string(e.param1);
        if(!db->Query(sql.c_str()))return false;progress=db->GetRow()?1:0;return true;
    }
    if(e.type==1006){progress=0;if(e.param1){progress=user->HavePet(e.param1)&&(!e.param2||user->GetPetZhenFaIdx(e.param1)==e.param2)?1:0;}else{std::vector<SZhenFaMemData> members;user->GetZhenFaMember(members);for(const auto& m:members){auto pos=user->GetPetZhenFaIdx(m.mem_id);if(pos&&(!e.param2||pos==e.param2))++progress;}}return true;}
    if(e.type==1008){progress=0;for(const auto& x:user->GetPetEquipMgr().GetPetEquips()){const auto& v=x.second;if(v.fpos&&(!e.param1||v.fpos==e.param1)&&(!e.param2||v.wpos==e.param2))++progress;}return true;}
    switch(e.type){
        case 20:progress=user->GetHeroBreakNum(e.param1);return true;
        case 21:progress=user->GetHeroStarNum(e.param1);return true;
        case 25:progress=user->GetPowerPetCnt(e.param1);return true;
        case 41:progress=user->GetQualityPetCnt(e.param1);return true;
        case 42:progress=user->GetPetEquipMgr().GetYCLevelCnt(EST_QIANGHUA,e.param1);return true;
        case 45:progress=user->GetPetEquipMgr().GetYCLevelCnt(EST_JINGLIAN,e.param1);return true;
        case 48:progress=user->GetPetEquipMgr().GetYCLevelCnt(EST_FBQIANGHUA,e.param1);return true;
        case 49:progress=user->GetPetEquipMgr().GetYCLevelCnt(EST_FBJINGLIAN,e.param1);return true;
    }
    if(e.type==30){progress=user->GetLevel();return true;}
    if(e.type==40 && e.num==1){
        auto map=sCGuanQiaCfgMgr.GetNodeMapId(e.param1);
        auto chapter=sCGuanQiaCfgMgr.GetZhangJieCfg(map);
        progress=chapter && user->GetGuanQia().GetNodeStar(chapter->type,map,e.param1)>0 ? 1 : 0;
        return true;
    }
    return false;
}
bool CGlobalEventManager::RecordUiVisit(CUser* user,std::uint32_t uiId)const
{
    if(!user||!uiIds.count(uiId))return false;
    boost::recursive_mutex::scoped_lock lock(user->m_mutex);
    if(!DrainJournal(user))return false;
    bool added=false;
    {
        CGetDbConnect c;auto* db=c.GetDbConnect();if(!db||!db->IsSqlite())return false;
        if(!db->Query("CREATE TABLE IF NOT EXISTS unity_ui_visits(role_id INTEGER NOT NULL REFERENCES role_info(id) ON DELETE CASCADE,ui_id INTEGER NOT NULL,PRIMARY KEY(role_id,ui_id))"))return false;
        if(!GlobalEventJournal::Ensure(db)||!db->Query("BEGIN IMMEDIATE"))return false;
        std::string sql="INSERT OR IGNORE INTO unity_ui_visits(role_id,ui_id) VALUES("+std::to_string(user->GetRoleId())+","+std::to_string(uiId)+")";
        if(!db->Query(sql.c_str())||!db->Query("SELECT changes()")){db->Query("ROLLBACK");return false;}
        char** row=db->GetRow();if(!row){db->Query("ROLLBACK");return false;}added=std::atoi(row[0])==1;
        if((added&&!GlobalEventJournal::EnqueueGenerated(db,user->GetRoleId(),"ui_first_visit",1011,1,static_cast<int>(uiId)))||!db->Query("COMMIT")){db->Query("ROLLBACK");return false;}
    }
    if(added&&!DrainJournal(user))std::cout<<"[GlobalEventJournal] UI visit delivery pending role="<<user->GetRoleId()<<std::endl;
    return true;
}
const GlobalEventDefinition* CGlobalEventManager::Get(std::uint32_t id)const
{auto it=events.find(id);return it==events.end()?nullptr:&it->second;}
bool CGlobalEventManager::Advance(CUser* user,std::uint32_t id,std::uint32_t& progress,int value,int parameter)const
{auto e=Get(id);return e&&Advance(user,*e,progress,value,parameter);}
bool CGlobalEventManager::Advance(CUser* user,const GlobalEventDefinition& e,std::uint32_t& progress,int value,int parameter)const
{
    if(e.type==1006||e.type==1008||e.type==1009||e.type==1011||e.type==1012||e.type==1013||e.type==1014||e.type==OpeningStoryComplete)return ReadCurrent(user,e,progress);
    std::uint32_t state=0;bool hasState=GlobalEventRules::IsStateQuery(e.type);
    if(hasState){
        if(!user)return false;
        switch(e.type){
        case 20:state=user->GetHeroBreakNum(e.param1);break;
        case 21:state=user->GetHeroStarNum(e.param1);break;
        case 25:state=user->GetPowerPetCnt(e.param1);break;
        case 41:state=user->GetQualityPetCnt(e.param1);break;
        case 42:state=user->GetPetEquipMgr().GetYCLevelCnt(EST_QIANGHUA,e.param1);break;
        case 45:state=user->GetPetEquipMgr().GetYCLevelCnt(EST_JINGLIAN,e.param1);break;
        case 48:state=user->GetPetEquipMgr().GetYCLevelCnt(EST_FBQIANGHUA,e.param1);break;
        case 49:state=user->GetPetEquipMgr().GetYCLevelCnt(EST_FBJINGLIAN,e.param1);break;
        }
    }
    return GlobalEventRules::Advance(e,progress,value,parameter,hasState,state);
}
int ValidateGlobalEventConfiguration()
{
    // Run before main's InitDB: config loading and pure counters only.
    if(!sCMissionManager.Init())return 1;
    auto& tasks=sCMissionManager.GetAllQuest();
    for(const auto& entry:tasks){
        const auto& task=entry.second;auto e=GlobalEvents().Get(task.eventId);
        if(!e||e->type!=task.type||e->num!=task.num||e->param1!=task.cond||e->param2!=task.condex)return 2;
    }
    auto sample=GlobalEvents().Get(1001);
    std::cout<<"{\"events\":"<<GlobalEvents().Size()<<",\"tasks\":"<<tasks.size()
        <<",\"sample_1001_target\":"<<(sample?sample->num:0)<<",\"inline_conditions\":0}"<<std::endl;
    return 0;
}
