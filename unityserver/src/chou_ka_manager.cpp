#include "chou_ka_manager.h"
#include "rapidjson/document.h"
#include "init.h"
#include "utility.h"
#include "user.h"
#include "pet.h"
#include "mission_manager.h"
#include "script_call.h"
#include "unity_currency_event_transaction.h"
#include "user_guanqia.h"
namespace {bool LoadRecruitPhases();}

CChouKaCfgManager::CChouKaCfgManager()
{
}


CChouKaCfgManager::~CChouKaCfgManager()
{
}

bool CChouKaCfgManager::InitChouKaCfg()
{
	m_chouKaBase.clear(); m_chouKaDrop.clear();
	if(!InitChouKaBaseCfg()||!InitChouKaDropCfg()||!GetChouKaBase(2)||!LoadRecruitPhases())return false;
	std::set<uint16> unique;
	for(int q=4;q<=7;++q){
		auto* pool=GetChouKaDrop(q);
		if(!pool||pool->multiDrop.empty())return false;
		for(const auto& d:pool->multiDrop)
			if(d.award.type!=HDAT_PET||!unique.insert(d.award.typeId).second)return false;
	}
	return unique.size()==48;
}

bool CChouKaCfgManager::InitChouKaBaseCfg()
{
	const string file = "draw_basic.json";
	//                            0     1        2            3        4          5              6
	const char* titleArrs[] = { "id", "name", "open_level", "type", "must_be", "must_get", "need_item_id",
	//       7                  8                   9             10
		"need_item_num", "must_be_out_times", "free_times", "free_interval" };
	const int typeArrs[] = { 0, 1, 0, 0, 0, 2, 0, 0, 0, 0, 0 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CHeroCfgManager::InitChouKaBaseCfg >> LoadJosnValue error " << endl;
		return false;
	}

	for (uint32 i = 0; i < _para.Size(); i++)
	{
		const rapidjson::Value &data = _para[i];
		uint16 type = data[titleArrs[0]].GetInt();
		ChouKaBase base;
		base.openLevel = data[titleArrs[2]].GetInt();
		base.normalDrop = data[titleArrs[3]].GetInt();
		base.mustDrop = data[titleArrs[4]].GetInt();
		base.costId = data[titleArrs[6]].GetInt();
		base.costNum = data[titleArrs[7]].GetInt();
		base.bemustCnt = data[titleArrs[8]].GetInt();
		base.freeCnt = data[titleArrs[9]].GetInt();
		base.freeCd = data[titleArrs[10]].GetInt();
		ReadMultiAward(data[titleArrs[5]], base.awards);

		m_chouKaBase[type] = base;
	}
	return true;
}

bool CChouKaCfgManager::InitChouKaDropCfg()
{
	const string file = "draw_config.json";
	//                            0     1        2          3
	const char* titleArrs[] = { "id", "type", "award", "quanzhong" };
	const int typeArrs[] = { 0, 0, 2, 0 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CHeroCfgManager::InitChouKaBaseCfg >> LoadJosnValue error " << endl;
		return false;
	}

	for (uint32 i = 0; i < _para.Size(); i++)
	{
		const rapidjson::Value &data = _para[i];
		uint16 type = data[titleArrs[1]].GetInt();
		SingleChouKaDrop base;
		ReadSingleAward(data[titleArrs[2]], base.award);
		base.weight = data[titleArrs[3]].GetInt();

		ChouKaDrop* drop = GetChouKaDrop(type);
		if (drop != NULL)
		{
			drop->allWeight += base.weight;
			base.weight = drop->allWeight;
			drop->multiDrop.push_back(base);
		}
		else
		{
			ChouKaDrop nDrop;
			nDrop.allWeight = base.weight;
			nDrop.multiDrop.push_back(base);
			m_chouKaDrop[type] = nDrop;
		}
	}
	return true;
}

ChouKaBase* CChouKaCfgManager::GetChouKaBase(uint8 type)
{
	ChouKaBaseMapIt it = m_chouKaBase.find(type);
	if (it == m_chouKaBase.end())
		return NULL;

	return &it->second;
}

ChouKaDrop* CChouKaCfgManager::GetChouKaDrop(uint8 type)
{
	ChouKaDropMapIt it = m_chouKaDrop.find(type);
	if (it == m_chouKaDrop.end())
		return NULL;

	return &it->second;
}

void CChouKaCfgManager::SingleChouKa(uint8 type, SAwardData& heroAward)
{
	ChouKaDrop* drop = GetChouKaDrop(type);
	if (drop == NULL)
		return;

	int rd = Random(0, drop->allWeight);
	for (size_t si = 0; si < drop->multiDrop.size(); ++si)
	{
		if (rd <= (int)drop->multiDrop[si].weight)
		{
			heroAward = drop->multiDrop[si].award;
			return;
		}
	}
}

void CChouKaCfgManager::MultiChouKa(uint8 type, uint8 cnt, MultiAward& heroAward)
{
	ChouKaDrop* drop = GetChouKaDrop(type);
	if (drop == NULL)
		return;

	for (uint8 i = 0; i < cnt; ++i)
	{
		int rd = Random(0, drop->allWeight);
		for (size_t si = 0; si < drop->multiDrop.size(); ++si)
		{
			if (rd < (int)drop->multiDrop[si].weight)
			{
				heroAward.push_back(drop->multiDrop[si].award);
				break;
			}
		}
	}
}

namespace {
struct RecruitPhase {
    int chapter, weight[4], body, wish, period[3];
};
std::vector<RecruitPhase> phases;
bool LoadRecruitPhases()
{
    const char* keys[]={"chapter","quality_weight","hero_rate","wish_rate","pity"};
    const int types[]={0,2,0,0,2};
    rapidjson::Document document; rapidjson::Value rows;
    if(!LoadJosnValue("draw_progress.json",keys,types,5,document,rows))return false;
    phases.clear();
    for(unsigned i=0;i<rows.Size();++i){
        auto& r=rows[i];RecruitPhase p={};
        p.chapter=r["chapter"].GetInt();p.body=r["hero_rate"].GetInt();p.wish=r["wish_rate"].GetInt();
        if((i==0?p.chapter!=0:p.chapter<=phases.back().chapter)||p.chapter>127||
            r["quality_weight"].Size()!=4||r["pity"].Size()!=3||p.body<0||p.body>100||p.wish<0||p.wish>100)return false;
        int sum=0;
        for(unsigned j=0;j<4;++j){
            p.weight[j]=r["quality_weight"][j].GetInt();
            if(p.weight[j]<0)return false;
            sum+=p.weight[j];
            if(j<3){p.period[j]=r["pity"][j].GetInt();if(p.period[j]<=0||p.period[j]>255)return false;}
        }
        if(sum!=100)return false;
        phases.push_back(p);
    }
    return !phases.empty();
}
const RecruitPhase& Phase(int chapter)
{
    for(auto it=phases.rbegin();it!=phases.rend();++it)if(chapter>=it->chapter)return *it;
    return phases.front();
}
}

CChouKaManager::CChouKaManager(){}
CChouKaManager::~CChouKaManager(){}

void CChouKaManager::InitChouKa()
{
    m_chouKa.clear();
    m_chouKa[2].freeTimes=1;
    starter=legacyRemainder=0;
    memset(pity,0,sizeof(pity));memset(misses,0,sizeof(misses));memset(wishes,0,sizeof(wishes));
}
void CChouKaManager::ResetChouKa()
{
    auto* b=sCChouKaCfgManager.GetChouKaBase(2);
    m_chouKa[2].freeTimes=b?b->freeCnt:1;
}
void CChouKaManager::SaveData(string& str)
{
    uint8 buf[64]={1,2}; int pos=2;
    const auto& k=m_chouKa[2];
    memcpy(buf+pos,&k.allCnt,4);pos+=8;
    buf[pos++]=k.freeTimes;
    buf[pos++]=0xA1; buf[pos++]=starter;buf[pos++]=legacyRemainder;
    memcpy(buf+pos,pity,sizeof pity);pos+=sizeof pity;
    memcpy(buf+pos,wishes,sizeof wishes);pos+=sizeof wishes;
    memcpy(buf+pos,misses,sizeof misses);pos+=sizeof misses;
    Compress(buf,pos,str);
}
void CChouKaManager::LoadData(const char* str)
{
    InitChouKa();
    if(!str||!*str)return;
    uint8 data[10240]={};uint32 len=sizeof data;
    if(!UnCompress(str,data,len)||!len||len<1+10u*data[0])return;
    uint32 pos=1;unsigned old=0,friendCount=0;
    auto& k=m_chouKa[2];
    for(unsigned i=0;i<data[0];++i){
        int kind=data[pos++];uint32 n=0;memcpy(&n,data+pos,4);pos+=8;uint8 left=data[pos++];
        if(kind==2){k.allCnt=n;k.freeTimes=left?1:0;}
        if(kind==1)old=n;
        if(kind==3)friendCount=n;
    }
    if(len>=pos+3+sizeof pity+sizeof wishes+sizeof misses&&data[pos++]==0xA1){
        starter=data[pos++];legacyRemainder=data[pos++];
        memcpy(pity,data+pos,sizeof pity);pos+=sizeof pity;
        memcpy(wishes,data+pos,sizeof wishes);pos+=sizeof wishes;
        memcpy(misses,data+pos,sizeof misses);
    }else{
        starter=k.allCnt?2:1;
        unsigned progress=k.allCnt%10+old%10+(friendCount%6)*10/6;
        pity[0]=(uint8)std::min(9u,progress);
        k.allCnt+=old+friendCount;
    }
}
ChouKaJiLu* CChouKaManager::GetChouKaJiLu(uint8 type)
{
    return type==2?&m_chouKa[2]:nullptr;
}
uint8 CChouKaManager::Cleared(CUser* u) const
{
    for(int c=127;c>0;--c)
        if(u->GetGuanQia().GetNodeStar(1,1000+c,c==1?10006:10000+c*10)>0)return (uint8)c;
    return 0;
}
bool CChouKaManager::StoryRecruit(CUser* u,uint16 id)
{
    if(id!=57 || (!u->HavePet(id)&&!AddPet(u,id,1,1,false)))return false;
    if(!starter)starter=1;
    return true;
}
bool CChouKaManager::GetChouKaMsg(CUser* u,CNetMessage& msg)
{
    // Old balances and legacy rewards use item IDs, not equipment template IDs.
    int basic=u->GetItemNum(1000),friendTickets=u->GetItemNum(1002);
    if(basic>0||friendTickets>0){
        CUnityCurrencyEventTransaction tx(u);
        if(tx.Ready()&&tx.IncludeInventory()&&tx.IncludeRecruit()){
            int count=basic+(friendTickets+legacyRemainder)/10;
            legacyRemainder=(friendTickets+legacyRemainder)%10;
            if((!basic||u->DelPackageById(1000,basic))&&(!friendTickets||u->DelPackageById(1002,friendTickets))){
                while(count>0){int chunk=std::min(60000,count);if(!u->AddPackage(1001,chunk))break;count-=chunk;}
                if(!count)tx.Commit("recruit_migrate",0,0,0);
            }
        }
    }
    const auto& k=m_chouKa[2];uint8 chapter=Cleared(u);const auto& p=Phase(chapter);
    msg<<(uint8)1<<(uint8)2<<k.allCnt<<(uint32)0<<k.freeTimes<<chapter;
    for(int i=0;i<4;++i){
        msg<<(uint8)p.weight[i]<<(uint8)(i&&p.weight[i]?p.period[i-1]-pity[i-1]:0)
           <<(uint16)wishes[i]<<(uint8)misses[i];
    }
    return true;
}
bool CChouKaManager::SetWish(CUser* u,CNetMessage& msg)
{
    uint8 id;msg>>id;uint8 chapter=Cleared(u);
    if(chapter>=5){
        for(int i=0;i<4;++i){
            auto* pool=sCChouKaCfgManager.GetChouKaDrop(i+4);
            if(!pool||!Phase(chapter).weight[i])continue;
            for(auto& d:pool->multiDrop)if(d.award.typeId==id){
                CUnityCurrencyEventTransaction tx(u);
                if(tx.Ready()&&tx.IncludeRecruit()){
                    wishes[i]=id;
                    tx.Commit("recruit_wish",0,0,0);
                }
            }
        }
    }
    return GetChouKaMsg(u,msg);
}
bool CChouKaManager::Roll(CUser* u,uint8 chapter,SAwardData& a)
{
    const auto& p=Phase(chapter);
    int floor=0;
    for(int i=0;i<3;++i)if(p.weight[i+1]&&++pity[i]>=p.period[i])floor=i+1;
    int pick=Random(1,100),q=0;
    while(q<3&&(pick-=p.weight[q])>0)++q;
    q=std::max(floor,q);
    bool whole=floor>0||Random(1,100)<=p.body;
    bool tutorial=starter<2;
    if(tutorial){q=0;whole=true;starter=2;}
    auto* pool=sCChouKaCfgManager.GetChouKaDrop(4+q);
    if(!pool||pool->multiDrop.empty())return false;
    int id=0;
    if(tutorial)id=64;
    else if(whole&&wishes[q]&&(misses[q]>=3||Random(1,100)<=p.wish))id=wishes[q];
    else{
        vector<int> eligible;
        for(const auto& d:pool->multiDrop)
            if(!whole||d.award.typeId!=wishes[q])eligible.push_back(d.award.typeId);
        if(eligible.empty())return false;
        id=eligible[Random(0,(int)eligible.size()-1)];
    }
    auto* h=SingletonCPetCfgMgr::instance().GetPetCfg(id);
    if(!h||h->quality!=4+q)return false;
    if(whole){
        for(int i=0;i<q;++i)pity[i]=0;
        if(wishes[q]&&!tutorial)misses[q]=id==wishes[q]?0:misses[q]+1;
        a.type=HDAT_PET;a.typeId=id;a.num=1;
    }else{
        a.type=h->shengxingItemId;a.typeId=0;a.num=Random(1,3);
    }
    return true;
}
bool CChouKaManager::ChouKa(CUser* user,CNetMessage& msg)
{
    uint8 kind,mode;msg>>kind>>mode;
    auto fail=[&](const char* reason){
        msg.ReWrite();msg.SetType(MSG_PET_RANDOM_DRAW);
        msg<<(uint8)2<<kind<<mode<<(uint8)0<<string(reason);return true;
    };
    auto* base=sCChouKaCfgManager.GetChouKaBase(2);
    if(!base||kind!=2||(mode!=1&&mode!=2)||!sSystemOpenCfgMananger.CheckSystemOpen(user,SOT_1010))
        return fail("招募入口已更新，请重新进入封神台");
    CUnityCurrencyEventTransaction tx(user);
    if(!tx.Ready()||!tx.IncludeInventory()||!tx.IncludeBattle()||!tx.IncludeRecruit())return fail("招募存档暂不可用");
    auto& k=m_chouKa[2];int count=mode==1?1:10;
    if(count==1&&k.freeTimes)--k.freeTimes;
    else if(user->GetItemNum(base->costId)<base->costNum*count||!user->DelPackageById(base->costId,base->costNum*count))
        return fail("招募券不足");
    msg<<PRO_SUCCESS<<(uint32)(k.allCnt+count);
    if(mode==1)msg<<k.freeTimes<<(uint32)0;
    MultiAward bonus=base->awards;
    for(auto& v:bonus){v.num*=count;user->AddMaterial(v);}
    MakeMultiAwardMsg(bonus,msg);
    if(mode==2)msg<<(uint8)10;
    uint8 chapter=Cleared(user);
    for(int i=0;i<count;++i){
        SAwardData a;
        if(!Roll(user,chapter,a))return fail("招募配置不完整");
        MakeSingleAwardMsg(user,a,msg);
        if(a.type==HDAT_PET){
            if(!AddPet(user,a.typeId,1,1,false))return fail("神将入队失败");
        }else if(!user->AddPackage(a.type,a.num))return fail("背包空间不足");
        ++k.allCnt;
    }
    if(!tx.Commit("unified_recruit",EMQCT_2,count,0))return fail("招募保存失败，请重试");
    return true;
}
