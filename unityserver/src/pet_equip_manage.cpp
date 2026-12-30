#include "pet_equip_manage.h"
#include "gameplay_path.h"
#include "loot_filter.h"
#include "global_event.h"
#include "unity_currency_event_transaction.h"
#include "init.h"
#include "award_manager.h"
#include "pet.h"
#include "utility.h"
#include "user.h"
#include "script_call.h"
#include "item.h"
#include "singleton.h"
#include "mission_manager.h"
#include <fstream>
#include <set>
#include "gyu/g_database.h"

extern const char *gConfigFile;

namespace {
    std::map<uint16,std::vector<string>> gEquipAffixTierDescriptions;
    bool PayEquipCosts(CUser* user,const MultiCost& costs){
        for(const auto& c:costs){
            if(c.costValue<0 || (c.costType>=HDAT_MONEY && c.costType!=HDAT_MONEY && c.costType!=HDAT_BANG_YB && c.costType!=HDAT_YB)
                || user->GetMaterial(c.costType)<(uint32)c.costValue)return false;
        }
        for(const auto& c:costs){
            const bool ok=(c.costType==HDAT_BANG_YB||c.costType==HDAT_YB)?user->AddTongBao(-c.costValue):user->SubMaterial(c.costType,c.costValue);
            if(!ok)return false;
        }
        return true;
    }
}

uint16 CItemCfgManager::CfgFBMaxCnt = 0;
uint16 CItemCfgManager::CfgFBStartCnt = 0;
uint16 CItemCfgManager::CfgFBAddSec = 0;
uint16 CItemCfgManager::CfgMaxJlLv = 0;

uint8 QiangHuaCfg::GetRatioLevel()
{
	uint32 curNum = Random(0, ratioSum);
	for (U8tU16MapIt it = ratio.begin(); it != ratio.end(); ++it)
	{
		if (curNum <= it->second)
			return it->first;
	}
	return 0;
}

void WearEquipSuit::MakeQHDSMsg(CNetMessage& msg, uint8 type/* = 0*/)
{
	uint16 pos = msg.GetDataLen();
	uint8 size = 0;
	msg << size;
	for (QHDSAttrMapIt it = qhdsAttr.begin(); it != qhdsAttr.end(); ++it)
	{
		if (type == 1 && it->first > EST_SHENZHU)
			continue;
		else if (type == 2 && it->first <= EST_SHENZHU)
			continue;
		size++;
		QHDSAttr& qhds = it->second;
		msg << it->first << qhds.curLv;
	}
	msg.WriteData(pos, &size, sizeof(size));
}

uint32 WearEquipSuit::GetOtherFaBaoId(uint8 curPos)
{
	if (curPos == 5)
		return wearEquips[6];
	else if (curPos == 6)
		return wearEquips[5];

	return 0;
}

uint32 WearEquipSuit::GetFaBaoId(uint8 curPos)
{
	if (curPos == 5 || curPos == 6)
		return wearEquips[curPos];

	return 0;
}

QHDSAttr* WearEquipSuit::GetQHDSAttr(uint8 type)
{
	QHDSAttrMapIt it = qhdsAttr.find(type);
	if (it == qhdsAttr.end())
		return NULL;
	return &it->second;
}

void WearEquipSuit::CalcAttr(CEquipManeger& mgr)
{
	sumAttr.clear();
	// 装备与法宝
	for (size_t i = 1; i <= 6; i++)
	{
		switch (i)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		{
			uint32 eid = wearEquips[i];
			CEquip* equip = mgr.GetEqiup(eid);
			if (equip == NULL)
				break;

			AddToAttrList(sumAttr, equip->baseAttr);
            MergeAttrList(sumAttr, equip->qhAttr);
			MergeAttrList(sumAttr, equip->jlAttr);
			MergeAttrList(sumAttr, equip->jxAttr);
			MergeAttrList(sumAttr, equip->szAttr);
		}
		break;

		case 5:
		case 6:
		{
			uint32 fid = wearEquips[i];
			FaBao* fabao = mgr.GetFaBao(fid);
			if (fabao == NULL)
				break;

			AddToAttrList(sumAttr, fabao->attr);
			AddToAttrList(sumAttr, fabao->qhAttr);
			MergeAttrList(sumAttr, fabao->jlAttr);
		}
		break;
		}
	}

	// 套装
	QHDSAttrMap qhdsAttr;
	for (SuitMapIt it = suitAttrs.begin(); it != suitAttrs.end(); ++it)
	{
		SuitAttr& sattr = it->second;
		U8MultiAttrMap& armap = sattr.cntAttrs;
		for (U8MultiAttrMapIt ait = armap.begin(); ait != armap.end(); ++ait)
		{
			MergeAttrList(sumAttr, ait->second);
		}
		for (map<uint8, SSkillData>::iterator sit = sattr.cntSkill.begin(); sit != sattr.cntSkill.end(); ++sit)
		{
			skill.push_back(sit->second);
		}
	}

	// 强化大师
	for (QHDSAttrMapIt it = qhdsAttr.begin(); it != qhdsAttr.end(); ++it)
	{
		QHDSAttr& qattr = it->second;
		MergeAttrList(sumAttr, qattr.attrs);
	}
}

CItemCfgManager::CItemCfgManager()
	: m_fbqhMax(0)
	, m_fbjlMax(0)
{
}

CItemCfgManager::~CItemCfgManager()
{
}

bool CItemCfgManager::InitAllCfg()
{
	return InitEquipCfg()
		&& InitComposeCfg()
		&& InitSuitAttrCfg()
		&& InitJingLianCfg()
		&& InitJueXingCfg()
		&& InitQiangHuaCfg()
		&& InitShenZhuCfg()
		&& InitFaBaoCfg()
		&& InitQiangHuaDaShiCfg()
		&& InitEquipAffixCfg();
}

bool CItemCfgManager::InitEquipAffixCfg()
{
	const string fileName = GameplayPath("./json/equipment_affix.json");
	std::ifstream f(fileName.c_str());
	if (!f.is_open())
	{
		cout << "CItemCfgManager::InitEquipAffixCfg >> open file error: " << fileName << endl;
		return false;
	}
	std::string jsonStr((std::istreambuf_iterator<char>(f)), std::istreambuf_iterator<char>());
	f.close();
	rapidjson::Document d;
	if (d.Parse(jsonStr.c_str()).HasParseError() || !d.IsArray())
	{
		cout << "CItemCfgManager::InitEquipAffixCfg >> invalid JSON array" << endl;
		return false;
	}

	m_equipAffixCfgs.clear();
	gEquipAffixTierDescriptions.clear();
	for (rapidjson::SizeType i = 0; i < d.Size(); ++i)
	{
		const rapidjson::Value& row = d[i];
		const char* required[] = { "id", "key", "name", "parts", "quality_min", "passive_skill_id",
			"event", "value1", "value2", "duration", "per_turn_limit", "per_battle_limit",
			"desc", "combat_descriptions" };
		for (size_t k = 0; k < sizeof(required) / sizeof(required[0]); ++k)
		{
			if (!row.HasMember(required[k]))
			{
				cout << "CItemCfgManager::InitEquipAffixCfg >> missing " << required[k] << " at row " << i << endl;
				return false;
			}
		}

		EquipAffixCfg cfg;
		cfg.id = row["id"].GetInt();
		cfg.key = row["key"].GetString();
		cfg.name = row["name"].GetString();
		cfg.qualityMin = row["quality_min"].GetInt();
		cfg.passiveSkillId = row["passive_skill_id"].GetInt();
		cfg.event = row["event"].GetString();
		cfg.duration = row["duration"].GetInt();
		cfg.perTurnLimit = row["per_turn_limit"].GetInt();
		cfg.perBattleLimit = row["per_battle_limit"].GetInt();
		cfg.desc = row["desc"].GetString();

		const rapidjson::Value& parts = row["parts"];
		const rapidjson::Value& value1 = row["value1"];
		const rapidjson::Value& value2 = row["value2"];
		const rapidjson::Value& descriptions = row["combat_descriptions"];
		if (!parts.IsArray() || parts.Empty() || !value1.IsArray() || value1.Size() != 3
			|| !value2.IsArray() || value2.Size() != 3 || cfg.id == 0 || cfg.key.empty()
			|| !descriptions.IsArray() || descriptions.Size() != 3)
		{
			cout << "CItemCfgManager::InitEquipAffixCfg >> invalid array/value at row " << i << endl;
			return false;
		}
		for (rapidjson::SizeType p = 0; p < parts.Size(); ++p)
		{
			uint8 part = parts[p].GetInt();
			if (part < 1 || part > 4)
			{
				cout << "CItemCfgManager::InitEquipAffixCfg >> invalid part at row " << i << endl;
				return false;
			}
			cfg.parts.push_back(part);
		}
		for (uint8 tier = 0; tier < 3; ++tier)
		{
			cfg.value1[tier] = value1[tier].GetInt();
			cfg.value2[tier] = value2[tier].GetInt();
		}
		if (m_equipAffixCfgs.find(cfg.id) != m_equipAffixCfgs.end())
		{
			cout << "CItemCfgManager::InitEquipAffixCfg >> duplicate id " << cfg.id << endl;
			return false;
		}
		vector<string> tierDescriptions;
		for(rapidjson::SizeType tier=0;tier<descriptions.Size();++tier) {
			if(!descriptions[tier].IsString() || descriptions[tier].GetStringLength()==0) {
				cout << "CItemCfgManager::InitEquipAffixCfg >> missing tier description at row " << i << endl;
				return false;
			}
			tierDescriptions.push_back(descriptions[tier].GetString());
		}
		gEquipAffixTierDescriptions[cfg.id]=tierDescriptions;
		m_equipAffixCfgs[cfg.id] = cfg;
	}
	if (m_equipAffixCfgs.empty())
	{
		cout << "CItemCfgManager::InitEquipAffixCfg >> empty affix catalog" << endl;
		return false;
	}
	cout << "equipment_affix.json >> loaded " << m_equipAffixCfgs.size() << " special affixes" << endl;
	return true;
}

EquipAffixCfg* CItemCfgManager::GetEquipAffixCfg(uint16 id)
{
	EquipAffixCfgMapIt it = m_equipAffixCfgs.find(id);
	return it == m_equipAffixCfgs.end() ? NULL : &it->second;
}

// 基础信息
bool CItemCfgManager::InitEquipCfg()
{
	const string file = "equip.json";
	//                            0    1        2       3        4         5      6         7          8         9
	const char* titleArrs[] = { "id", "name", "part", "suit", "quality", "pic", "des", "item_from", "attr", "atrr_qianghua",
		//         10               11             12               13
			"attr_jinglian", "attr_juexing", "attr_shenzhu", "shenzhu_cost" };
	const int typeArrs[] = { 0, 1, 0, 0, 0, 1, 1, 1, 2, 2, 2, 2, 2 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CEquipCfgMgr::InitEquipCfg >> LoadJosnValue error " << endl;
		return false;
	}

	for (uint32 i = 0; i < _para.Size(); i++)
	{
		const rapidjson::Value &data = _para[i];
		CEquipCfg cfg;
		cfg.id = data[titleArrs[0]].GetInt();
		cfg.name = data[titleArrs[1]].GetString();
		cfg.part = data[titleArrs[2]].GetInt();
		cfg.suit = data[titleArrs[3]].GetInt();
		cfg.quality = data[titleArrs[4]].GetInt();
		cfg.szCost = data[titleArrs[13]].GetInt();
		ReadSingleAttr(data[titleArrs[8]], cfg.baseAttr);
		ReadMultiAttr(data[titleArrs[9]], cfg.qhAttr);
		ReadMultiAttr(data[titleArrs[10]], cfg.jlAttr);
		ReadMultiAttr(data[titleArrs[11]], cfg.jxAttr);
		ReadMultiAttr(data[titleArrs[12]], cfg.szAttr);
		m_equipCfgs[cfg.id] = cfg;
	}
	return true;
}

// 合成配置
bool CItemCfgManager::InitComposeCfg()
{
	{
		const string file = "hecheng.json";
		//                            0        1        2
		const char* titleArrs[] = { "type", "item", "target" };
		const int typeArrs[] = { 0, 2, 2 };  // 0-int 1-string 2-array
		rapidjson::Document d;
		rapidjson::Value _para;
		if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
		{
			cout << "CItemCfgManager::InitComposeCfg >> LoadJosnValue error " << endl;
			return false;
		}

		for (uint32 i = 0; i < _para.Size(); i++)
		{
			ComposeCfg cfg;
			const rapidjson::Value &data = _para[i];
			uint8 type = data[titleArrs[0]].GetInt();
			ReadMultiCost(data[titleArrs[1]], cfg.costs);
			if (cfg.costs.empty())
				continue;
			ReadSingleAward(data[titleArrs[2]], cfg.tar);
			// Legacy type 5 encodes star essence as 600025. Normalize before
			// converting the reward to a 16-bit SCostData material key.
			if (type == CPT_EQUIP_FJ && cfg.tar.type == 600025)
				cfg.tar.type = HDAT_XingXiuJingHua;
			SCostData& fc = cfg.costs[0];
			uint16 id = fc.costType < HDAT_MONEY ? fc.costType : fc.costValue;
			if (type == CPT_FABAO_HC)
				id = cfg.tar.typeId;
			else if (type == CPT_EQUIP_FJ || type == CPT_EQUIP_CS || type == CPT_FABAO_FJ)
				id = fc.typeId;
			ComposeCfgMap* ccMap = GetComposeCfgMap(type);
			if (ccMap != NULL)
				(*ccMap)[id] = cfg;
			else
			{
				ComposeCfgMap tmp;
				tmp[id] = cfg;
				m_typeComposeCfgs[type] = tmp;
			}
			if (type == CPT_FABAO_HC)
			{
				ComposeIds cids;
				for (uint8 j = 0; j < cfg.costs.size(); ++j)
				{
					cids.push_back(cfg.costs[j].costType);
				}
				m_composeIdCfgs[id] = cids;
			}
		}
	}

	{
        // The legacy dismantling table ends at red. Supply the equivalent
        // gold recipes for both sets until an explicit override is present.
        auto* recipes = GetComposeCfgMap(CPT_EQUIP_FJ);
        if (recipes) for (uint16 id : {1501,1502,1503,1504,1511,1512,1513,1514}) {
            if (!GetEquipCfg(id) || recipes->count(id) || !recipes->count(id-100)) continue;
            ComposeCfg gold = recipes->at(id-100);
            gold.costs[0].typeId = id;
            gold.tar.num = 100000;
            (*recipes)[id] = gold;
        }
        const string file = "fabao_looting.json";
		std::ifstream lootingFile(GameplayPath("./json/" + file));
		if (!lootingFile.good()
		&& gyu::util::CIniFile::GetValue("local_test", "server", gConfigFile) == "1")
		{
			cout << "[local] CItemCfgManager::InitComposeCfg: " << file
				<< " is unavailable; fabao looting is disabled until its source table is supplied" << endl;
			return true;
		}
		lootingFile.close();
		//                            0     1       2
		const char* titleArrs[] = { "id", "item", "ratio" };
		const int typeArrs[] = { 0, 0, 0 };  // 0-int 1-string 2-array
		rapidjson::Document d;
		rapidjson::Value _para;
		if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
		{
			cout << "CItemCfgManager::InitComposeCfg >> LoadJosnValue fabao_looting.json error " << endl;
			return false;
		}

		for (uint32 i = 0; i < _para.Size(); i++)
		{
			const rapidjson::Value &data = _para[i];
			uint16 id = data[titleArrs[1]].GetInt();
			uint16 raito = data[titleArrs[2]].GetInt();
			m_faBaoSS[id] = raito;
		}
	}
	return true;
}


// 套装属性值
bool CItemCfgManager::InitSuitAttrCfg()
{
	const string file = "suit.json";
	//                            0      1
	const char* titleArrs[] = { "id", "suit" };
	const int typeArrs[] = { 0, 2 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CItemCfgManager::InitSuitAttrCfg >> LoadJosnValue error " << endl;
		return false;
	}

	for (uint32 i = 0; i < _para.Size(); i++)
	{
		const rapidjson::Value &data = _para[i];
		uint8 id = data[titleArrs[0]].GetInt();
		const rapidjson::Value &attrs = data[titleArrs[1]];
		// [[1,1,1000]],[[1,1,1000],[1,2,500]],[[2,4062,1]]
		if (!attrs.IsArray())
		{
			cout << "CItemCfgManager::InitComposeCfg >> attrs.IsArray error row " << i << endl;
			return false;
		}
		SuitAttr sa;
		for (uint32 si = 0; si < attrs.Size(); si++)
		{
			// [[1,1,1000],[1,2,500]]
			const rapidjson::Value &attr = attrs[si];
			if (!attr.IsArray())
			{
				cout << "CItemCfgManager::InitComposeCfg >> attr.IsArray error idx " << si << endl;
				return false;
			}
			MultiAttr mAttr;
			SSkillData skill;
			for (uint32 ai = 0; ai < attr.Size(); ++ai)
			{
				// [1,1,1000]
				const rapidjson::Value &sattr = attr[ai];
				if (!sattr.IsArray() || sattr.Size() != 3)
				{
					cout << "CItemCfgManager::InitComposeCfg >> sattr.IsArray error row " << i << " idx " << si << endl;
					return false;
				}
				uint8 atype = sattr[0].GetInt();
				switch (atype)
				{
				case 1:
				{
					SAttrData sad;
					sad.attrType = sattr[1].GetInt();
					sad.attrValue = sattr[2].GetInt();
					mAttr.push_back(sad);
				}
				break;

				case 2:
				{
					skill.id = sattr[1].GetInt();
					skill.level = sattr[2].GetInt();
				}
				break;
				}
			}

			if (mAttr.size() > 0)
				sa.cntAttrs[si + 2] = mAttr;
			if (skill.id != 0)
				sa.cntSkill[si + 2] = skill;
		}
		m_Suits[id] = sa;
	}
	return true;
}

// 精炼配置
bool CItemCfgManager::InitJingLianCfg()
{
	const string file = "equip_jinglian.json";
	//                            0      1
	const char* titleArrs[] = { "level", "exp" };
	const int typeArrs[] = { 0, 0 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CItemCfgManager::InitJingLianCfg >> LoadJosnValue error " << endl;
		return false;
	}

	for (uint32 i = 0; i < _para.Size(); i++)
	{
		const rapidjson::Value &data = _para[i];
		uint8 level = data[titleArrs[0]].GetInt();
		uint32 exp = data[titleArrs[1]].GetInt();
		m_jlNeedExp[level] = exp;
		if (level > CfgMaxJlLv)
			CfgMaxJlLv = level;
	}
	return true;
}

// 觉醒配置
bool CItemCfgManager::InitJueXingCfg()
{
	const string file = "equip_juexing.json";
	//                            0         1      2          3
	const char* titleArrs[] = { "level", "name", "cost", "attr_add" };
	const int typeArrs[] = { 0, 1, 2, 2 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CItemCfgManager::InitJueXingCfg >> LoadJosnValue error " << endl;
		return false;
	}
	U8MultiAttrMap sumAttr;
	for (uint32 i = 0; i < _para.Size(); i++)
	{
		JueXingCfg cfg;
		const rapidjson::Value &data = _para[i];
		uint8 level = data[titleArrs[0]].GetInt();
		cfg.name = data[titleArrs[1]].GetString();
		ReadMultiCost(data[titleArrs[2]], cfg.cost);
		const rapidjson::Value &attrAdd = data[titleArrs[3]];
		// [1,10,5],[2,11,5],[3,12,5],[4,13,5]
		for (uint32 ai = 0; ai < attrAdd.Size(); ++ai)
		{
			// [1,10,5]
			const rapidjson::Value &singleAttr = attrAdd[ai];
			if (!singleAttr.IsArray() || singleAttr.Size() != 3)
			{
				continue;
			}
			uint8 pos = singleAttr[0].GetInt();
			SAttrData attr;
			MultiAttr sum;
			attr.attrType = singleAttr[1].GetInt();
			attr.attrValue = singleAttr[2].GetInt();
			cfg.curAddAttr[pos] = attr;
			sum.push_back(attr);
			U8MultiAttrMapIt it = sumAttr.find(pos);
			if (it != sumAttr.end())
			{
				MergeAttrList(it->second, sum);
			}
			else
			{
				sumAttr[pos] = sum;
			}
		}
		cfg.subAddAttr = sumAttr;
		m_jxCfgs[level] = cfg;
	}
	return true;
}

// 强化配置
bool CItemCfgManager::InitQiangHuaCfg()
{
	const string file = "equip_qianghua.json";
	//                            0      1      2
	const char* titleArrs[] = { "level", "cost", "crit" };
	const int typeArrs[] = { 0, 2, 2 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CItemCfgManager::InitQiangHuaCfg >> LoadJosnValue error " << endl;
		return false;
	}

	for (uint32 i = 0; i < _para.Size(); i++)
	{
		const rapidjson::Value &data = _para[i];
		QiangHuaCfg cfg;
		uint16 level = data[titleArrs[0]].GetInt();
		const rapidjson::Value &cost = data[titleArrs[1]];
		if (cost.Size() != 3)
		{
			cout << ">> CItemCfgManager::InitQiangHuaCfg cost cfg size error , i=" << i << endl;
			continue;
		}
		cfg.cost.costType = cost[0].GetInt();
		cfg.cost.costValue = cost[2].GetInt();
		const rapidjson::Value &ratioArr = data[titleArrs[2]];
		// [2,20],[3,10],[5,10]
		for (uint32 ai = 0; ai < ratioArr.Size(); ++ai)
		{
			// [2,20]
			const rapidjson::Value &singleRatio = ratioArr[ai];
			if (!singleRatio.IsArray() || singleRatio.Size() != 2)
			{
				continue;
			}
			uint8 levelNum = singleRatio[0].GetInt();
			cfg.ratioSum += singleRatio[1].GetInt();
			cfg.ratio[levelNum] = cfg.ratioSum;
		}
		m_qhCfgs[level] = cfg;
	}
	return true;
}

// 神铸配置
bool CItemCfgManager::InitShenZhuCfg()
{
	const string file = "equip_shenzhu.json";
	//                             0       1         2           3           4
	const char* titleArrs[] = { "level", "name", "cost_count", "money", "skill_add" };
	const int typeArrs[] = { 0, 1, 0, 2, 2 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CItemCfgManager::InitShenZhuCfg >> LoadJosnValue error " << endl;
		return false;
	}

	for (uint32 i = 0; i < _para.Size(); i++)
	{
		ShenZhuCfg cfg;
		const rapidjson::Value &data = _para[i];
		uint8 level = data[titleArrs[0]].GetInt();
		cfg.name = data[titleArrs[1]].GetString();
		cfg.itemNum = data[titleArrs[2]].GetInt();
		ReadMultiCost(data[titleArrs[3]], cfg.cost);
		const rapidjson::Value &skillAdd = data[titleArrs[4]];
		// [1,4032,1],[2,4022,1],[3,4012,1],[4,4052,1]
		for (uint32 ai = 0; ai < skillAdd.Size(); ++ai)
		{
			// [1,4032,1]
			const rapidjson::Value &singeSkill = skillAdd[ai];
			if (!singeSkill.IsArray() || singeSkill.Size() != 3)
			{
				continue;
			}
			uint8 pos = singeSkill[0].GetInt();
			SSkillData skill;
			skill.id = singeSkill[1].GetInt();
			skill.level = singeSkill[2].GetInt();
			cfg.posSkill[pos] = skill;
		}
		m_szCfgs[level] = cfg;
	}
	return true;
}

// 法宝
bool CItemCfgManager::InitFaBaoCfg()
{
	{
		const string file = "fabao.json";
		//                             0     1         2       3           4                5            6       7
		const char* titleArrs[] = { "id", "name", "quality", "attr", "atrr_qianghua", "attr_jinglian", "exp", "equip" };
		const int typeArrs[] = { 0, 1, 0, 2, 2, 2, 0, 0 };  // 0-int 1-string 2-array
		rapidjson::Document d;
		rapidjson::Value _para;
		if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
		{
			cout << "CItemCfgManager::InitFaBaoCfg >> LoadJosnValue fabao.json error " << endl;
			return false;
		}

		for (uint32 i = 0; i < _para.Size(); i++)
		{
			FaBaoCfg cfg;
			const rapidjson::Value &data = _para[i];
			cfg.id = data[titleArrs[0]].GetInt();
			cfg.name = data[titleArrs[1]].GetString();
			cfg.quality = data[titleArrs[2]].GetInt();
			cfg.exp = data[titleArrs[6]].GetInt();
			int equip = data[titleArrs[7]].GetInt();
			ReadSingleAttr(data[titleArrs[3]], cfg.attr);
			ReadSingleAttr(data[titleArrs[4]], cfg.qhAttr);
			ReadMultiAttr(data[titleArrs[5]], cfg.jlAttr);
			m_fbCfg[cfg.id] = cfg;
			if (equip == 0)
				m_faBaoJY[cfg.id] = cfg.exp;
		}
	}

	{
		const string file = "fabao_qianghua.json";
		//                             0      1
		const char* titleArrs[] = { "level", "exp" };
		const int typeArrs[] = { 0, 0 };  // 0-int 1-string 2-array
		rapidjson::Document d;
		rapidjson::Value _para;
		if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
		{
			cout << "CItemCfgManager::InitFaBaoCfg >> LoadJosnValue fabao_qianghua.json error " << endl;
			return false;
		}

		for (uint32 i = 0; i < _para.Size(); i++)
		{
			const rapidjson::Value &data = _para[i];
			uint8 lv = data[titleArrs[0]].GetInt();
			uint32 exp = data[titleArrs[1]].GetInt();
			m_fbQhCfg[lv] = exp;
			m_fbqhMax = m_fbqhMax < lv ? lv : m_fbqhMax;
		}
	}

	{
		const string file = "fabao_jinglian.json";
		//                             0       1
		const char* titleArrs[] = { "level", "cost" };
		const int typeArrs[] = { 0, 2 };  // 0-int 1-string 2-array
		rapidjson::Document d;
		rapidjson::Value _para;
		if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
		{
			cout << "CItemCfgManager::InitFaBaoCfg >> LoadJosnValue fabao_jinglian.json error " << endl;
			return false;
		}

		for (uint32 i = 0; i < _para.Size(); i++)
		{
			const rapidjson::Value &data = _para[i];
			uint8 lv = data[titleArrs[0]].GetInt();
			MultiCost costs;
			ReadMultiCost(data[titleArrs[1]], costs);
			m_fbJlCfg[lv] = costs;
			m_fbjlMax = m_fbjlMax < lv ? lv : m_fbjlMax;
		}
	}
	return true;
}

// 强化大师
bool CItemCfgManager::InitQiangHuaDaShiCfg()
{
	const string file = "master.json";
	//                             0       1         2          3
	const char* titleArrs[] = { "type", "level", "condition", "attr" };
	const int typeArrs[] = { 0, 0, 0, 2 };  // 0-int 1-string 2-array
	rapidjson::Document d;
	rapidjson::Value _para;
	if (!LoadJosnValue(file, titleArrs, typeArrs, sizeof(typeArrs) / sizeof(int), d, _para))
	{
		cout << "CItemCfgManager::InitQiangHuaDaShiCfg >> LoadJosnValue master.json error " << endl;
		return false;
	}

	//uint16 cndEnd = 1;
	for (uint32 i = 0; i < _para.Size(); i++)
	{
		const rapidjson::Value &data = _para[i];
		QiangHuaDaShiCfg cfg;
		uint8 type = data[titleArrs[0]].GetInt();
		cfg.lv = data[titleArrs[1]].GetInt();
		cfg.cndBegin = data[titleArrs[2]].GetInt();
		ReadMultiAttr(data[titleArrs[3]], cfg.attrs);
		QHDSCfgMap* qmap = GetQHDSMap(type);
		if (qmap != NULL)
			(*qmap)[cfg.lv] = cfg;
		else
		{
			QHDSCfgMap tmp;
			tmp[cfg.lv] = cfg;
			m_qhdsCfg[type] = tmp;
		}
	}
	return true;
}

ComposeCfgMap* CItemCfgManager::GetComposeCfgMap(uint8 type)
{
	TypeComposeCfgMapIt it = m_typeComposeCfgs.find(type);
	if (it == m_typeComposeCfgs.end())
		return NULL;
	return &it->second;
}

// 获取配置
ComposeCfg* CItemCfgManager::GetComposeCfg(uint8 type, uint16 id)
{
	ComposeCfgMap* cmap = GetComposeCfgMap(type);
	if (cmap == NULL)
		return NULL;

	ComposeCfgMapIt cit = cmap->find(id);
	if (cit == cmap->end())
		return NULL;
	return &cit->second;
}

// 获取套装属性
SuitAttr* CItemCfgManager::GetSuitAttr(uint8 type)
{
	SuitMapIt it = m_Suits.find(type);
	if (it == m_Suits.end())
		return NULL;

	return &it->second;
}

// 获取装备配置
CEquipCfg* CItemCfgManager::GetEquipCfg(uint16 id)
{
	EquipCfgMapIt it = m_equipCfgs.find(id);
	if (it != m_equipCfgs.end())
		return &it->second;

	return NULL;
}

CEquip::CEquip()
	: uid(0)
	, id(0)
	, wpos(0)
	, fpos(0)
	, curExp(0)
	, strongCost(0)
	, affixSeed(0)
	, affixLockMask(0)
{
	strongLevel.clear();
	qhAttr.clear();
	jlAttr.clear();
	jxAttr.clear();
	szAttr.clear();
}

static bool IsEquipAffixRuntimeEnabledV1(uint16 id)
{
	const auto* config = sCItemCfgManager.GetEquipAffixCfg(id);
	return config != NULL && config->passiveSkillId > 0;
}

bool CItemCfgManager::RollEquipAffix(uint8 part, uint8 quality, uint32 seed, uint16& affixId, uint8& tier) const
{
	affixId = 0;
	tier = 0;
	if (quality < 1 || quality > 7 || part < 1 || part > 4)
		return false;
	vector<uint16> pool;
	for (EquipAffixCfgMapCIt it = m_equipAffixCfgs.begin(); it != m_equipAffixCfgs.end(); ++it)
	{
		if (quality >= it->second.qualityMin && it->second.IsPartAllowed(part)
			&& IsEquipAffixRuntimeEnabledV1(it->first))
			pool.push_back(it->first);
	}
	if (pool.empty())
		return false;
	// 装备UID和模板生成的seed保证旧装备迁移与重登结果可复现。
	uint32 mixed = seed ^ (seed >> 16) ^ 0x9e3779b9u;
	affixId = pool[mixed % pool.size()];
	uint32 tierRoll = (mixed / pool.size()) % 100;
	if (quality >= 7)
		tier = tierRoll < 30 ? 3 : 2;
    else if (quality == 6)
        tier = tierRoll < 5 ? 3 : tierRoll < 55 ? 2 : 1;
    else
        tier = quality == 5 && tierRoll < 30 ? 2 : 1;
	return true;
}

SSkillData CEquip::GetAffixSkill(int slot) const
{
    auto* line = slot >= 0 && slot < 3 ? sCItemCfgManager.GetEquipAffixCfg(affixIds[slot]) : nullptr;
    return line && line->passiveSkillId && tiers[slot] ? SSkillData(line->passiveSkillId,tiers[slot]) : SSkillData();
}

namespace
{
    uint8 AffixCount(uint8 quality)
    {
        return quality >= 7 ? 3 : quality == 6 ? 2 : quality >= 4 ? 1 : 0;
    }

    uint8 TierCap(uint8 quality, int slot)
    {
        return slot == 0 ? (quality >= 6 ? 3 : quality == 5 ? 2 : 1) : slot == 1 ? 2 : 1;
    }

    bool AllowedAffix(const CEquipCfg& equip, uint16 id)
    {
        const auto* line = sCItemCfgManager.GetEquipAffixCfg(id);
        return line && line->passiveSkillId && line->qualityMin <= equip.quality && line->IsPartAllowed(equip.part);
    }

    vector<uint16> AffixPool(const CEquipCfg& cfg, const CEquip& equip)
    {
        vector<uint16> ids;
        for (const auto& entry : sCItemCfgManager.GetEquipAffixCfgs()) {
            uint16 id = entry.first;
            if (id != equip.affixIds[0] && id != equip.affixIds[1] && id != equip.affixIds[2] && AllowedAffix(cfg, id))
                ids.push_back(id);
        }
        return ids;
    }

    uint32 AdvanceAffixSeed(uint32& seed)
    {
        seed = seed * 1664525u + 1013904223u;
        if (!seed) seed = 0x50415831u;
        return seed ^ (seed >> 16) ^ 0x9e3779b9u;
    }
}

void CEquip::InitSpecialAffix(const MainLoot::Focus* focus)
{
    const auto* cfg = sCItemCfgManager.GetEquipCfg(id);
    if (!cfg) return;
    if (!affixSeed) affixSeed = uid * 2654435761u ^ ((uint32)id * 2246822519u) ^ 0x50415831u;
    const int count = AffixCount(cfg->quality);
    std::set<uint16> kept;
    for (int i = 0; i < 3; ++i) {
        if (i >= count || !AllowedAffix(*cfg,affixIds[i]) || !tiers[i] ||
            tiers[i] > TierCap(cfg->quality,i) || !kept.insert(affixIds[i]).second) {
            affixIds[i] = 0;
            tiers[i] = 0;
        }
    }
    // Preserve legal old lines. Backfill from UID/template seed without advancing the paid roll stream.
    uint32 state = affixSeed;
    for (int i = 0; i < count; ++i) {
        if (affixIds[i]) continue;
        if (i == 0 && kept.empty() && !focus) {
            sCItemCfgManager.RollEquipAffix(cfg->part,cfg->quality,state,affixIds[0],tiers[0]);
            continue;
        }
        auto pool = AffixPool(*cfg,*this);
        if (pool.empty()) break;
        uint32 mixed = i ? AdvanceAffixSeed(state) : state ^ (state >> 16) ^ 0x9e3779b9u;
        // The remainder chooses a weighted line, the quotient chooses its rank.
        unsigned total = 0;
        for (auto id : pool) total += focus ? focus->Weight(id) : 1;
        unsigned pick = mixed % total;
        for (auto id : pool) {
            unsigned weight = focus ? focus->Weight(id) : 1;
            if (pick < weight) { affixIds[i] = id; break; }
            pick -= weight;
        }
        uint32 roll = (mixed / total) % 100;
        uint8 tier = cfg->quality >= 7 ? (roll < 30 ? 3 : 2) :
            cfg->quality == 6 ? (roll < 5 ? 3 : roll < 55 ? 2 : 1) :
            (cfg->quality == 5 && roll < 30 ? 2 : 1);
        tiers[i] = std::min(tier,TierCap(cfg->quality,i));
    }
}

void CEquip::MakeAffixMsg(CNetMessage& msg) const
{
    msg << uid << affixSeed << affixLockMask;
    for (int i = 0; i < 3; ++i) msg << affixIds[i] << tiers[i];
    msg << pendingSlot << (uint8)offers.size();
    for (uint16 candidate : offers) msg << candidate;
}

CEquip::~CEquip()
{

}

static int MaxBasePercent(uint8 quality)
{
    return quality == 3 ? 105 : quality == 7 ? 120 : quality == 6 ? 115 : 110;
}

// 属性初始化
bool CEquip::InitAttr()
{
	CItemCfgManager& emgr = sCItemCfgManager;
	CEquipCfg* cfg = emgr.GetEquipCfg(id);
	if (cfg == NULL)
		return false;

	wpos = cfg->part;
	baseAttr = cfg->baseAttr;
    if (cfg->quality >= 3 && uid) {
        // Base roll stays attached to the equipment UID.
        auto mix = [](uint32 v) {
            v ^= v >> 16; v *= 0x7feb352du;
            v ^= v >> 15; v *= 0x846ca68bu;
            return v ^ (v >> 16);
        };
        const uint32 roll = mix(uid ^ (uint32(id) << 16));
        const int lo = cfg->quality == 3 ? 95 : 90;
        const int hi = MaxBasePercent(cfg->quality);
        baseAttr.attrValue = (cfg->baseAttr.attrValue * (lo + int(roll % (hi-lo+1))) + 50) / 100;
    }
	// 计算属性
	qhAttr.clear();
	jlAttr.clear();
	jxAttr.clear();
	szAttr.clear();
	for (U8tU16MapIt lIt = strongLevel.begin(); lIt != strongLevel.end(); ++lIt)
	{
		MultiAttr* cfgAttr = NULL;
		MultiAttr* attr = NULL;
		MultiAttr* addAttr = NULL;
		switch (lIt->first)
		{
		case EST_QIANGHUA:
			cfgAttr = &cfg->qhAttr;
			attr = &qhAttr;
			break;

		case EST_JINGLIAN:
			cfgAttr = &cfg->jlAttr;
			attr = &jlAttr;
			if (lIt->second > CItemCfgManager::CfgMaxJlLv)
				lIt->second = CItemCfgManager::CfgMaxJlLv;
			break;

		case EST_JUEXING:
		{
			cfgAttr = &cfg->jxAttr;
			attr = &jxAttr;

			JueXingCfg* jcfg = emgr.GetJueXinCfg(lIt->second);
			if (jcfg != NULL)
			{
				U8MultiAttrMapIt jsIt = jcfg->subAddAttr.find(wpos);
				if (jsIt != jcfg->subAddAttr.end())
				{
					addAttr = &jsIt->second;
				}
			}
			break;
		}

		case EST_SHENZHU:
			cfgAttr = &cfg->szAttr;
			attr = &szAttr;
			break;

		default:
			break;
		}

		if (attr == NULL || cfgAttr == NULL)
			continue;

		attr->clear();
		for (uint8 ai = 0; ai < cfgAttr->size(); ++ai)
		{
			SAttrData adata = (*cfgAttr)[ai];
			adata.attrValue *= lIt->second;
			attr->push_back(adata);
		}

		if (addAttr != NULL)
			MergeAttrList(*attr, *addAttr);
	}
	return true;
}

void CEquip::AddAttr(int type, const SAttrData& tv)
{

}

int CEquip::SaveData(uint8 *outBuf, uint32& pos, uint32 maxLen)
{
	 CopyDataToBuf((char *)outBuf, &uid, sizeof(uid), pos, maxLen);
	 CopyDataToBuf((char *)outBuf, &id, sizeof(id), pos, maxLen);
	 CopyDataToBuf((char *)outBuf, &curExp, sizeof(curExp), pos, maxLen);
	 CopyDataToBuf((char *)outBuf, &strongCost, sizeof(strongCost), pos, maxLen);
	 outBuf[pos++] = fpos;
	 outBuf[pos++] = strongLevel.size();
	 for (U8tU16MapIt it = strongLevel.begin(); it != strongLevel.end(); ++it)
	 {
		 outBuf[pos++] = it->first;
		 CopyDataToBuf((char *)outBuf, &it->second, sizeof(it->second), pos, maxLen);
	 }
	return pos;
}

int CEquip::LoadData(uint8 *intBuf, uint32& pos, uint32 maxLen)
{
	 ReadDataFromBuf((char *)intBuf, &uid, sizeof(uid), pos, maxLen);
	 ReadDataFromBuf((char *)intBuf, &id, sizeof(id), pos, maxLen);
	 ReadDataFromBuf((char *)intBuf, &curExp, sizeof(curExp), pos, maxLen);
	 ReadDataFromBuf((char *)intBuf, &strongCost, sizeof(strongCost), pos, maxLen);
	 fpos = intBuf[pos++];
	 uint8 size = intBuf[pos++];
	 for (size_t bi = 0; bi < size; ++bi)
	 {
		 uint8 type = intBuf[pos++];
		 uint16 level;
		 ReadDataFromBuf((char *)intBuf, &level, sizeof(level), pos, maxLen);
		 strongLevel[type] = level;
	 }
	 InitAttr();
	 return pos;
}

void CEquip::PeekAttrs(AttrSumMap& sums)
{
}

void CEquip::MakeMsg(CNetMessage &msg)
{
	 msg << uid << id << fpos << curExp;

	 msg << (uint8)strongLevel.size();
	 for (U8tU16MapIt it = strongLevel.begin(); it != strongLevel.end(); ++it)
	 {
		 msg << it->first << it->second;
	 }

	 baseAttr.MakeMsg(msg);
	 msg << (uint8)EST_QIANGHUA;
	 MakeMultiAttrMsg(qhAttr, msg);
	 msg << (uint8)EST_JINGLIAN;
	 MakeMultiAttrMsg(jlAttr, msg);
	 msg << (uint8)EST_JUEXING;
	 MakeMultiAttrMsg(jxAttr, msg);
	 msg << (uint8)EST_SHENZHU;
	 MakeMultiAttrMsg(szAttr, msg);
}

uint16 CEquip::GetYangChengLevel(uint8 type)
{
	U8tU16MapIt it = strongLevel.find(type);
	if (it != strongLevel.end())
		return it->second;

	return 0;
}


void CEquip::GetChongSheng(MultiCost& costs, uint8 sp)
{
	static uint16 qhat = 0;
	static U16tU32Map itemExp;
	static uint16 minExp = 10000;
	CItemCfgManager& cMgr = sCItemCfgManager;
	CHeroCfgManager& hMgr = sCHeroCfgManager;
	CItemTemplateManager& iMgr = SingletonItemManager::instance();
	if (itemExp.size() == 0)
	{
		vector<uint16>* vec = iMgr.GetTypeItem(4);
		if (vec == NULL)
			return;
		for (uint8 i = 0; i < vec->size(); ++i)
		{
			uint16 itemId = (*vec)[i];
			SItemTemplate *pItem = iMgr.GetItem(itemId);
			if (pItem == NULL)
				return;
			itemExp[itemId] = pItem->subValue;
			if (minExp > pItem->subValue)
			{
				minExp = pItem->subValue;
			}
		}
	}

	if (qhat == 0)
	{
		QiangHuaCfg* cfg = cMgr.GetQiangHuaCfg(1);
		if (cfg == NULL)
			return;
		qhat = cfg->cost.costType;
	}
	QiangHuaCfg* cfg = cMgr.GetQiangHuaCfg(1);
	CEquipCfg* ecfg = cMgr.GetEquipCfg(id);
	if (ecfg == NULL)
		return;
	double jxRatio = hMgr.GetJingLianRatio(ecfg->quality);
	if (cfg == NULL)
	{
		return;
	}
	for (U8tU16MapIt it = strongLevel.begin(); it != strongLevel.end(); ++it)
	{
		switch (it->first)
		{
		case EST_QIANGHUA:
		{
			SCostData cost;
			cost.costType = qhat;
			cost.costValue = strongCost;
			MergeSigleCost(costs, cost);
		}
		break;
		case EST_JINGLIAN:
		{
			uint32 sumExp = curExp;
			for (size_t i = 0; i < it->second; i++)
			{
				sumExp += cMgr.GetJingLianExp(i) * jxRatio;
			}
			for (U16tU32MapRit iit = itemExp.rbegin(); iit != itemExp.rend(); ++iit)
			{
				SCostData cost;
				cost.costType = iit->first;
				cost.costValue = sumExp / iit->second;
				if (cost.costValue > 0)
				{
					sumExp -= cost.costValue * iit->second;
					if (cost.costValue == minExp && sumExp > 0)
					{
						sumExp = 0;
						cost.costValue++;
					}
					MergeSigleCost(costs, cost);
				}
				if (sumExp == 0)
					break;
			}
		}
		break;
		case EST_JUEXING:
		{
			for (size_t i = 1; i <= it->second; i++)
			{
				JueXingCfg* cfg = cMgr.GetJueXinCfg(i);
				if (cfg == NULL)
					break;
				MergeMultiCost(costs, cfg->cost);
			}
		}
		break;
		case EST_SHENZHU:
		{
			SCostData cost;
			cost.costType = ecfg->szCost;
			cost.costValue = 0;
			for (size_t i = 1; i <= it->second; i++)
			{
				ShenZhuCfg* cfg = cMgr.GetShenZhuCfg(i);
				if (cfg == NULL)
					break;
				cost.costValue += cfg->itemNum;
				MergeMultiCost(costs, cfg->cost);
			}
			MergeSigleCost(costs, cost);
		}
		break;
		}
	}

	if (sp == 1)
	{
		ComposeCfg* cfg = cMgr.GetComposeCfg(CPT_EQUIP_CS, id);
		if (cfg != NULL)
		{
			SCostData cost;
			cost.costType = cfg->tar.type;
			cost.typeId = cfg->tar.typeId;
			cost.costValue = cfg->tar.num;
			MergeSigleCost(costs, cost);
		}
	}
	else if (sp == 2)
	{
		ComposeCfg* cfg = cMgr.GetComposeCfg(CPT_EQUIP_FJ, id);
		if (cfg != NULL)
		{
			SCostData cost;
			cost.costType = cfg->tar.type;
			cost.typeId = cfg->tar.typeId;
			cost.costValue = cfg->tar.num;
			MergeSigleCost(costs, cost);
		}
	}
}

const char* CItemCfgManager::GetPosName(uint8 pos)
{
	switch (pos)
	{
	case 1:
		return LANGUAGE_ZQX_0054;
	case 2:
		return LANGUAGE_ZQX_0055;
	case 3:
		return LANGUAGE_ZQX_0056;
	case 4:
		return LANGUAGE_ZQX_0057;
	case 5:
		return LANGUAGE_ZQX_0058;
	case 6:
		return LANGUAGE_ZQX_0059;
	default:
		break;
	}
	return "";
}

const char* CItemCfgManager::GetEquipName(uint16 id)
{
	CEquipCfg* cfg = GetEquipCfg(id);
	if (cfg == NULL)
		return "";

	return cfg->name.c_str();
}

int CItemCfgManager::GetEquipColor(uint16 id)
{
	CEquipCfg* cfg = GetEquipCfg(id);
	if (cfg == NULL)
		return 4;

	return GetQualityColor(cfg->quality);
}

void CItemCfgManager::GetSuitAttr(uint16 type, uint16 cnt, skillVec& skills)
{
	// for (uint16 i = 1; i <= cnt; ++i)
	// {
		// suitSkill sskill;
		// sskill.first = MAKEUINT32(type, i);
		// PESAttrsIt it = m_suitAttrCfg.find(sskill.first);
		// if (it == m_suitAttrCfg.end())
			// continue;
		// sskill.second = it->second;
		// skills.push_back(sskill);
	// }
}

// 强化配置
QiangHuaCfg* CItemCfgManager::GetQiangHuaCfg(uint16 level)
{
	QiangHuaCfgMapIt it = m_qhCfgs.find(level);
	if (it == m_qhCfgs.end())
		return NULL;

	return &it->second;
}

// 精炼需要经验
uint32 CItemCfgManager::GetJingLianExp(uint16 level)
{
	U16tU32MapIt it = m_jlNeedExp.find(level);
	if (it == m_jlNeedExp.end())
		return 0;

	return it->second;
}

// 觉醒配置
JueXingCfg* CItemCfgManager::GetJueXinCfg(uint16 level)
{

	JueXingCfgMapIt it = m_jxCfgs.find(level);
	if (it == m_jxCfgs.end())
		return NULL;

	return &it->second;
}

// 神铸配置
ShenZhuCfg* CItemCfgManager::GetShenZhuCfg(uint16 level)
{
	ShenZhuCfgMapIt it = m_szCfgs.find(level);
	if (it == m_szCfgs.end())
		return NULL;

	return &it->second;
}

FaBaoCfg * CItemCfgManager::GetFaBaoCfg(uint16 tid)
{
	FaBaoCfgMapIt it = m_fbCfg.find(tid);
	if (it == m_fbCfg.end())
		return NULL;

	return &it->second;
}

string CItemCfgManager::GetEquipColorName(uint16 tid)
{
	CEquipCfg* cfg = GetEquipCfg(tid);
	if (cfg == NULL)
		return NULL;

	return MakeColorString(cfg->quality, cfg->name);
}

string CItemCfgManager::GetFaBaoColorName(uint16 tid)
{
	FaBaoCfg* fcfg = GetFaBaoCfg(tid);
	if (fcfg == NULL)
		return NULL;

	return MakeColorString(fcfg->quality, fcfg->name);
}

uint32 CItemCfgManager::GetFaBaoExp(uint16 level)
{
	U8tU32MapIt it = m_fbQhCfg.find(level);
	if (it == m_fbQhCfg.end())
		return 0;

	return it->second;
}

ComposeIds* CItemCfgManager::GetFaBaoComposeIds(uint16 id)
{
	ComposeIdMapIt it = m_composeIdCfgs.find(id);
	if (it == m_composeIdCfgs.end())
		return 0;

	return &it->second;
}

uint16 CItemCfgManager::GetFaBaoSouSuo(uint16 id)
{
	U16tU16MapIt it = m_faBaoSS.find(id);
	if (it == m_faBaoSS.end())
		return 0;

	return it->second;
}


MultiCost * CItemCfgManager::GetFaBaoJlCost(uint16 level)
{
	MultiCostMapIt it = m_fbJlCfg.find(level);
	if (it == m_fbJlCfg.end())
		return NULL;

	return &it->second;
}

QHDSCfgMap* CItemCfgManager::GetQHDSMap(uint8 type)
{
	TypeQHDSCfgMapIt it = m_qhdsCfg.find(type);
	if (it == m_qhdsCfg.end())
		return NULL;

	return &it->second;
}

QiangHuaDaShiCfg* CItemCfgManager::GetQHDSCfg(uint8 type, uint8 lv)
{
	QHDSCfgMap* cfgMap = GetQHDSMap(type);
	if (cfgMap == NULL)
		return NULL;

	QHDSCfgMapIt it = cfgMap->find(lv);
	if (it == cfgMap->end())
		return NULL;

	return &it->second;
}

QiangHuaDaShiCfg* CItemCfgManager::GetQhdsCfg(QHDSCfgMap* qmap, uint8 lv)
{
	QiangHuaDaShiCfg* realCfg = NULL;
	for (QHDSCfgMapIt it = qmap->begin(); it != qmap->end(); ++it)
	{
		QiangHuaDaShiCfg& cfg = it->second;
		if (lv < cfg.cndBegin)
			break;
		realCfg = &cfg;
	}
	return realCfg;
}


void FaBao::MakeMsg(CNetMessage &msg)
{
	msg << uid << id << fpos << wpos << exp;
	msg << (uint8)ycLv.size();
	for (U8tU8MapIt it = ycLv.begin(); it != ycLv.end(); it++)
	{
		msg << it->first << it->second;
	}
}

bool FaBao::InitAttr()
{
	FaBaoCfg* cfg = sCItemCfgManager.GetFaBaoCfg(id);
	if (cfg == NULL)
		return false;

	attr = cfg->attr;
	// 计算属性
	for (U8tU8MapIt lIt = ycLv.begin(); lIt != ycLv.end(); ++lIt)
	{
		switch (lIt->first)
		{
		case EST_FBQIANGHUA:
			qhAttr = cfg->qhAttr;
			qhAttr.attrValue *= lIt->second;
			break;

		case EST_FBJINGLIAN:
			jlAttr.clear();
			for (uint8 ai = 0; ai < cfg->jlAttr.size(); ++ai)
			{
				SAttrData adata = cfg->jlAttr[ai];
				adata.attrValue *= lIt->second;
				jlAttr.push_back(adata);
			}
			break;
		}

	}
	return true;
}

uint8 FaBao::GetYangChengLevel(uint8 type)
{
	U8tU8MapIt it = ycLv.find(type);
	if (it != ycLv.end())
		return it->second;

	return 0;
}

void FaBao::GetChongSheng(MultiCost& costs, uint8 sp)
{
	CItemCfgManager& mgr = sCItemCfgManager;
	CHeroCfgManager& hcfg = sCHeroCfgManager;
	FaBaoCfg* fcfg = mgr.GetFaBaoCfg(id);
	if (fcfg == NULL)
		return;
	double ratio = hcfg.GetFaBaoQiangHuaRatio(fcfg->quality);
	for (U8tU8MapIt it = ycLv.begin(); it != ycLv.end(); ++it)
	{
		uint16 curLevel = it->second;
		switch (it->first)
		{
		case EST_FBQIANGHUA:
		{
			uint32 sumExp = exp;
			for (size_t i = 1; i <= curLevel; i++)
				sumExp += mgr.GetFaBaoExp(i) * ratio;
			SCostData moneycost;
			moneycost.costType = HDAT_MONEY;
			moneycost.costValue = sumExp;
			MergeSigleCost(costs, moneycost);
			U16tU32Map& itemExp = mgr.GetFaBaoJY();
			static uint16 minExp = 10000;
			for (U16tU32MapRit it = itemExp.rbegin(); it != itemExp.rend(); ++it)
			{
				SCostData cost;
				cost.costType = HDAT_FaBao;
				cost.typeId = it->first;
				cost.costValue = sumExp / it->second;
				if (cost.costValue > 0)
				{
					sumExp -= cost.costValue * it->second;
					if (cost.costValue == minExp && sumExp > 0)
					{
						sumExp = 0;
						cost.costValue++;
					}
					MergeSigleCost(costs, cost);
				}
				if (sumExp == 0)
					break;
			}
			break;
		}
		case EST_FBJINGLIAN:
		{
			for (size_t i = 1; i <= curLevel; i++)
			{
				MultiCost* cost = mgr.GetFaBaoJlCost(i);
				if (cost != NULL)
					MergeMultiCost(costs, *cost);
			}
			break;
		}
		}
	}
	if (sp == 2)
	{
		ComposeCfg* cfg = mgr.GetComposeCfg(CPT_FABAO_FJ, id);
		if (cfg != NULL)
		{
			SCostData cost;
			cost.costType = cfg->tar.type;
			cost.typeId = cfg->tar.typeId;
			cost.costValue = cfg->tar.num;
			MergeSigleCost(costs, cost);
		}
	}
}

CEquipManeger::CEquipManeger()
	: m_faBaoCnt(CItemCfgManager::CfgFBStartCnt)
{
	WearEquipSuit wearEquips;
	m_formationEquips[1] = wearEquips;
	m_formationEquips[2] = wearEquips;
	m_formationEquips[3] = wearEquips;
	m_formationEquips[4] = wearEquips;
	m_formationEquips[5] = wearEquips;
	m_petEquips.clear();
	m_lastCntTime = GetSysTime();
}

CEquipManeger::~CEquipManeger()
{
	m_petEquips.clear();
	m_formationEquips.clear();
	m_allFaBao.clear();
}

void CEquipManeger::SaveData(string& outStr)
{
	uint8 hexData[1024 * 100];
	uint32 pos = 0;
	uint32 maxLen = 1024 * 100;
	uint16 size = m_petEquips.size();
	CopyDataToBuf((char *)hexData, &size, sizeof(size), pos, maxLen);
	for (EquipMapIt pit = m_petEquips.begin(); pit != m_petEquips.end(); ++pit)
	{
		CEquip& pet = pit->second;
		pet.SaveData(hexData, pos, maxLen);
	}

	size = m_allFaBao.size();
	CopyDataToBuf((char *)hexData, &size, sizeof(size), pos, maxLen);
	for (FaBaoMapIt pit = m_allFaBao.begin(); pit != m_allFaBao.end(); ++pit)
	{
		FaBao& fb = pit->second;
		CopyDataToBuf((char *)hexData, &fb.uid, sizeof(fb.uid), pos, maxLen);
		CopyDataToBuf((char *)hexData, &fb.id, sizeof(fb.id), pos, maxLen);
		CopyDataToBuf((char *)hexData, &fb.exp, sizeof(fb.exp), pos, maxLen);
		hexData[pos++] = fb.fpos;
		hexData[pos++] = fb.wpos;
		hexData[pos++] = fb.ycLv.size();
		for (U8tU8MapIt it = fb.ycLv.begin(); it != fb.ycLv.end(); ++it)
		{
			hexData[pos++] = it->first;
			hexData[pos++] = it->second;
		}
	}
	CopyDataToBuf((char *)hexData, &m_lastCntTime, sizeof(m_lastCntTime), pos, maxLen);
	CopyDataToBuf((char *)hexData, &m_faBaoCnt, sizeof(m_faBaoCnt), pos, maxLen);
	// PXA1尾部扩展块：旧读取器完成旧主体后会忽略尾部，新读取器按magic/version读取。
	const char affixMagic[4] = { 'P', 'X', 'A', '1' };
	CopyDataToBuf((char *)hexData, (void*)affixMagic, sizeof(affixMagic), pos, maxLen);
	hexData[pos++] = 3;
	uint16 affixCount = m_petEquips.size();
	CopyDataToBuf((char *)hexData, &affixCount, sizeof(affixCount), pos, maxLen);
	for (EquipMapIt pit = m_petEquips.begin(); pit != m_petEquips.end(); ++pit)
	{
		CEquip& equip = pit->second;
		CopyDataToBuf((char *)hexData, &equip.uid, sizeof(equip.uid), pos, maxLen);
		CopyDataToBuf((char *)hexData, &equip.affixSeed, sizeof(equip.affixSeed), pos, maxLen);
        if (equip.offers.size() > 10 || pos + 12 + 2 * equip.offers.size() > maxLen) {
            outStr.clear();
            return;
        }
        for (int i = 0; i < 3; ++i) {
            CopyDataToBuf((char*)hexData, &equip.affixIds[i], sizeof(uint16), pos, maxLen);
            hexData[pos++] = equip.tiers[i];
        }
        hexData[pos++] = equip.affixLockMask;
        hexData[pos++] = equip.pendingSlot;
        hexData[pos++] = (uint8)equip.offers.size();
        for (uint16 candidate : equip.offers)
            CopyDataToBuf((char*)hexData, &candidate, sizeof(uint16), pos, maxLen);
	}
	if (!Compress(hexData, pos, outStr))
		outStr.clear();
}

void CEquipManeger::LoadData(char* inStr)
{
	if (inStr == NULL || strlen(inStr) == 0)
		return;
	uint32 maxLen = 1024 * 100;
	uint8 hexData[1024 * 100];
	int dataLen = UnCompressEx(inStr, hexData, maxLen);
	if (dataLen <= 0)
	{
		return;
	}
	maxLen = (uint32)dataLen;
	uint16 size = 0;
	uint32 pos = 0;
	ReadDataFromBuf((char *)hexData, &size, sizeof(size), pos, maxLen);
	for (uint16 pi = 0; pi < size; ++pi)
	{
		CEquip petEquip;
		petEquip.LoadData(hexData, pos, maxLen);
		m_petEquips.insert(make_pair(petEquip.uid, petEquip));
		AllWearEquipSuitMapIt it = m_formationEquips.find(petEquip.fpos);
		if (it != m_formationEquips.end())
		{
			WearEquipSuit& wearEquips = it->second;
			wearEquips.wearEquips[petEquip.wpos] = petEquip.uid;
		}
		else
		{
			WearEquipSuit wearEquips;
			wearEquips.wearEquips[petEquip.wpos] = petEquip.uid;
			m_formationEquips[petEquip.fpos] = wearEquips;
		}
	}
	ReadDataFromBuf((char *)hexData, &size, sizeof(size), pos, maxLen);
	for (uint16 pi = 0; pi < size; ++pi)
	{
		FaBao fb;
		ReadDataFromBuf((char *)hexData, &fb.uid, sizeof(fb.uid), pos, maxLen);
		ReadDataFromBuf((char *)hexData, &fb.id, sizeof(fb.id), pos, maxLen);
		ReadDataFromBuf((char *)hexData, &fb.exp, sizeof(fb.exp), pos, maxLen);
		fb.fpos = hexData[pos++];
		fb.wpos = hexData[pos++];
		uint8 lsize = hexData[pos++];
		for (size_t li = 0; li < lsize; li++)
		{
			uint8 type = hexData[pos++];
			uint8 lv = hexData[pos++];
			fb.ycLv[type] = lv;
		}
		// Older saves could put an experience book in a combat slot. Keep the
		// instance and its progression, dropping only the invalid assignment.
		if (sCItemCfgManager.IsFaBaoMaterial(fb.id))
			fb.fpos = fb.wpos = 0;
		fb.InitAttr();
		m_allFaBao[fb.uid] = fb;
		if (fb.fpos == 0 || fb.wpos == 0) continue;

		AllWearEquipSuitMapIt it = m_formationEquips.find(fb.fpos);
		if (it != m_formationEquips.end())
		{
			WearEquipSuit& wearEquips = it->second;
			wearEquips.wearEquips[fb.wpos] = fb.uid;
		}
		else
		{
			WearEquipSuit wearEquips;
			wearEquips.wearEquips[fb.wpos] = fb.uid;
			m_formationEquips[fb.fpos] = wearEquips;
		}
	}
	ReadDataFromBuf((char *)hexData, &m_lastCntTime, sizeof(m_lastCntTime), pos, maxLen);
	ReadDataFromBuf((char *)hexData, &m_faBaoCnt, sizeof(m_faBaoCnt), pos, maxLen);

	const char affixMagic[4] = { 'P', 'X', 'A', '1' };
	if (pos + sizeof(affixMagic) + 3 <= maxLen && memcmp(hexData + pos, affixMagic, sizeof(affixMagic)) == 0)
	{
		pos += sizeof(affixMagic);
		uint8 version = hexData[pos++];
		uint16 affixCount = 0;
		ReadDataFromBuf((char *)hexData, &affixCount, sizeof(affixCount), pos, maxLen);
        // PXA1 v1: one line; v2: one line followed by six retired polish bytes.
        // v3: three (id,tier) pairs, lock, paid slot and its immutable candidates.
        const uint32 recordSize = version == 1 ? 12 : version == 2 ? 18 : 20;
        if (version >= 1 && version <= 3 && pos + recordSize * affixCount <= maxLen) {
            for (uint16 i = 0; i < affixCount; ++i) {
                if (pos + recordSize > maxLen) break;
                uint32 uid = 0, seed = 0;
                uint16 ids[3] = {};
                uint8 ranks[3] = {};
                ReadDataFromBuf((char*)hexData, &uid, sizeof(uid), pos, maxLen);
                ReadDataFromBuf((char*)hexData, &seed, sizeof(seed), pos, maxLen);
                for (int j = 0; j < (version == 3 ? 3 : 1); ++j) {
                    ReadDataFromBuf((char*)hexData, &ids[j], sizeof(uint16), pos, maxLen);
                    ranks[j] = hexData[pos++];
                }
                uint8 lock = hexData[pos++];
                if (version == 2) pos += 6;
                uint8 slot = version == 3 ? hexData[pos++] : 0;
                uint8 count = version == 3 ? hexData[pos++] : 0;
                if (pos + 2u * count > maxLen) break;
                CEquip* equip = GetEqiup(uid);
                if (equip) {
                    equip->affixSeed = seed;
                    memcpy(equip->affixIds,ids,sizeof(ids));
                    memcpy(equip->tiers,ranks,sizeof(ranks));
                    equip->affixLockMask = lock;
                    if (slot >= 1 && slot <= 3 && (count == 1 || count == 10)) {
                        equip->pendingSlot = slot;
                        equip->offers.resize(count);
                        memcpy(equip->offers.data(),hexData+pos,2*count);
                    }
                    equip->InitAttr();
                }
                pos += 2*count;
            }
        }
	}
	// 旧存档、缺失记录和失效词条均按UID+模板确定性补齐，不消耗道具且重登结果稳定。
	for (EquipMapIt it = m_petEquips.begin(); it != m_petEquips.end(); ++it)
		it->second.InitSpecialAffix();

	InitSuitAndQHDS();
}

void CEquipManeger::GetSuitSkills(uint8 fpos, vector<SSkillData> &skillList)
{
	WearEquipSuit* suit = GetWearEquipSuit(fpos);
	if (suit != NULL)
	{
		skillList = suit->skill;
		map<uint16, uint16> affixSkills;
		FormationEquipMap& emap = suit->wearEquips;
		CItemCfgManager& imgr = sCItemCfgManager;
		for (FormationEquipMapIt eit = emap.begin(); eit != emap.end(); ++eit)
		{
			if (eit->first > 4) continue;
			CEquip* equip = GetEqiup(eit->second);
			if (equip == NULL)
				continue;
            for (int slot = 0; slot < 3; ++slot) {
                const auto skill = equip->GetAffixSkill(slot);
                if (skill.id) {
                    auto& best = affixSkills[skill.id];
                    if (best < skill.level) best = skill.level;
                }
            }

			uint16 szLv = equip->GetYangChengLevel(EST_SHENZHU);
			ShenZhuCfg* cfg = imgr.GetShenZhuCfg(szLv);
			if (cfg == NULL)
				continue;

			map<uint8, SSkillData>::iterator sit = cfg->posSkill.find(eit->first);
			if (sit != cfg->posSkill.end())
				skillList.push_back(sit->second);
		}
		for (map<uint16, uint16>::iterator it = affixSkills.begin(); it != affixSkills.end(); ++it)
			skillList.push_back(SSkillData(it->first, it->second));
	}
}

void CEquipManeger::CalcEquipSuitAttr(uint8 fpos)
{
	CItemCfgManager& imgr = sCItemCfgManager;
	AllWearEquipSuitMapIt it = m_formationEquips.find(fpos);
	if (it != m_formationEquips.end())
	{
		WearEquipSuit& wearEquips = it->second;
		wearEquips.suitAttrs.clear();
		FormationEquipMap& emap = wearEquips.wearEquips;
		U8tU8Map suitCnt;
		for (FormationEquipMapIt eit = emap.begin(); eit != emap.end(); ++eit)
		{
			if (eit->first > 4) continue;
			CEquip* equip = GetEqiup(eit->second);
			if (equip == NULL)
				continue;
			CEquipCfg* cfg = imgr.GetEquipCfg(equip->id);
			if (cfg == NULL)
				continue;
			suitCnt[cfg->suit] += 1;
		}

		for (U8tU8MapIt it = suitCnt.begin(); it != suitCnt.end(); ++it)
		{
			SuitAttr* sattr = imgr.GetSuitAttr(it->first);
			if (sattr == NULL)
				continue;
			SuitAttr curAttr;
			for (uint8 ci = 1; ci <= it->second; ++ci)
			{
				U8MultiAttrMapIt ait = sattr->cntAttrs.find(ci);
				if (ait != sattr->cntAttrs.end())
					curAttr.cntAttrs[ci] = ait->second;

				map<uint8, SSkillData>::iterator sit = sattr->cntSkill.find(ci);
				if (sit != sattr->cntSkill.end())
					curAttr.cntSkill[ci] = sit->second;
			}
			wearEquips.suitAttrs[it->first] = curAttr;
		}
		wearEquips.CalcAttr(*this);
	}
}

void CEquipManeger::GetEquipAttr(uint8 pos, MultiAttr& attrs)
{
	AllWearEquipSuitMapIt it = m_formationEquips.find(pos);
	if (it != m_formationEquips.end())
	{
		MergeAttrList(attrs, it->second.sumAttr);
		for (QHDSAttrMapIt qit = it->second.qhdsAttr.begin(); qit != it->second.qhdsAttr.end(); ++qit)
			MergeAttrList(attrs, qit->second.attrs);
	}
}


namespace {
    bool LootBit(CUser* u, uint16 base, unsigned id) {
        return id && id <= MainLoot::AffixCount &&
            (u->GetExtData32(base + (id-1)/32) & (1u << ((id-1)%32)));
    }
    void RememberLoot(CUser* u, const CEquip& equip) {
        for (auto id : equip.affixIds) if (id && id <= MainLoot::AffixCount) {
            const uint16 key = MainLoot::Discovered + (id-1)/32;
            const uint32 bits = u->GetExtData32(key), bit = 1u << ((id-1)%32);
            if (!(bits & bit)) u->SetExtData32(key,bits | bit);
        }
    }
    void WriteProtection(CUser* u, CNetMessage& msg) {
        msg << MainLoot::Flags(u->GetExtData8(MainLoot::Protection));
        for (int i=0;i<3;++i) msg << u->GetExtData32(MainLoot::Wishlist+i);
    }
}

void CEquipManeger::InitDiscovery(CUser* user)
{
    if (user->GetExtData8(MainLoot::Initialized)) return;
    for (const auto& pair : m_petEquips) RememberLoot(user,pair.second);
    user->SetExtData8(MainLoot::Initialized,1);
}

bool CEquipManeger::ProtectDrop(CUser* user, const CEquip& equip)
{
    InitDiscovery(user);
    const auto flags = MainLoot::Flags(user->GetExtData8(MainLoot::Protection));
    const auto* cfg = sCItemCfgManager.GetEquipCfg(equip.id);
    if (!cfg) return true;
    if ((flags & MainLoot::Perfect) && cfg->quality >= 3 &&
        equip.baseAttr.attrValue >= (cfg->baseAttr.attrValue * MaxBasePercent(cfg->quality) + 50) / 100) return true;
    for (int i=0;i<3;++i) {
        unsigned id = equip.affixIds[i];
        if (!id) continue;
        if ((flags & MainLoot::ThirdTier) && equip.tiers[i] >= 3) return true;
        if ((flags & MainLoot::Wanted) && LootBit(user,MainLoot::Wishlist,id)) return true;
        if ((flags & MainLoot::First) && !LootBit(user,MainLoot::Discovered,id)) return true;
    }
    return false;
}

bool CEquipManeger::PrepareDrop(CUser* user, uint16 id, CEquip& equip, const MainLoot::Focus* focus)
{
    if (!sCItemCfgManager.GetEquipCfg(id)) return false;
    equip.id = id;
    // Rejected rolls also consume an id, so the next drop cannot repeat the same seed.
    for (size_t tries=0;tries<=m_petEquips.size();++tries) {
        equip.uid = MakeUniqueId(user,EIT_PET);
        if (equip.uid && !m_petEquips.count(equip.uid)) {
            if (!equip.InitAttr()) return false;
            equip.InitSpecialAffix(focus);
            return true;
        }
    }
    return false;
}

bool CEquipManeger::AddEquip(CUser* user, uint16 equipId)
{
	if (m_petEquips.size() >= 1000)
	{
		SendSysInfo(user, MakeStringColor(LANGUAGE_TRANSFORM_508, TIPS_FAILURE_COLOR).c_str());
		return false;
	}
	CEquip equip;
    return PrepareDrop(user,equipId,equip,nullptr) && StoreDrop(user,equip);
}

bool CEquipManeger::StoreDrop(CUser* user, const CEquip& candidate)
{
    if (m_petEquips.size() >= 1000 || !candidate.uid) return false;
    InitDiscovery(user);
    auto stored = m_petEquips.insert(make_pair(candidate.uid,candidate));
    if (!stored.second) return false;
    auto& equip = stored.first->second;
    RememberLoot(user,equip);

	CSocketServer &sock = SingletonSocket::instance();
	CNetMessage trap;
	trap << (uint8)6;
	trap.SetType(PET_EQUIP_OPERATE);
	equip.MakeMsg(trap);
	sock.SendMsg(user->GetSock(), trap);
	SendPetEquipAffixList(user);
	GlobalEvents().Publish(user,1007,1,equip.id);
	return true;
}

void CEquipManeger::DelEquip(CUser* user, uint32 equipId)
{
	m_petEquips.erase(equipId);
	CSocketServer &sock = SingletonSocket::instance();
	CNetMessage trap;
	trap << (uint8)7 << equipId;
	trap.SetType(PET_EQUIP_OPERATE);
	sock.SendMsg(user->GetSock(), trap);
}

CEquip* CEquipManeger::GetEqiup(uint32 id)
{
	EquipMapIt it = m_petEquips.find(id);
	if (it == m_petEquips.end())
		return NULL;

	return &it->second;
}

void CEquipManeger::TakeOffAllEquip(CUser* user, SPet& pet)
{
	/*for (EquipMapIt it = pet.equips.begin(); it != pet.equips.end(); ++it)
	{
		AddEquip(user, it->second);
	}*/
}

void CEquipManeger::InitSuitAndQHDS()
{
	for (size_t i = 1; i <= 5; i++)
	{
		CalcEquipSuitAttr(i);
		for (size_t j = 1; j <= 6; j++)
		{
			CheckQHDS(i, j);
		}
	}
}

void CEquipManeger::MakeEquipMsg(CNetMessage& msg)
{
	msg << (uint8)m_formationEquips.size();
	for (AllWearEquipSuitMapIt it = m_formationEquips.begin(); it != m_formationEquips.end(); ++it)
	{
		WearEquipSuit& wearEquips = it->second;
		FormationEquipMap& emap = wearEquips.wearEquips;
		msg << (uint8)emap.size();
		for (FormationEquipMapIt eit = emap.begin(); eit != emap.end(); ++eit)
		{
			msg << eit->first;
			if (eit->first < EST_FBQIANGHUA)
			{
				CEquip* equip = GetEqiup(eit->second);
				if (equip == NULL)
				{
					msg << (uint32)0;
					continue;
				}
				equip->MakeMsg(msg);
			}
			else
			{
				FaBao* fabao = GetFaBao(eit->second);
				if (fabao == NULL)
				{
					msg << (uint32)0;
					continue;
				}
				fabao->MakeMsg(msg);
			}
		}
	}
}

bool CEquipManeger::AddFaBao(CUser * user, uint16 tid)
{
	if (m_allFaBao.size() >= 1000)
	{
		SendSysInfo(user, MakeStringColor(LANGUAGE_TRANSFORM_508, TIPS_FAILURE_COLOR).c_str());
		return false;
	}
	FaBao fabao;
	fabao.id = tid;
	if (!fabao.InitAttr())
	{
		return false;
	}
	fabao.uid = MakeUniqueId(user, EIT_FABAO);
	m_allFaBao.insert(make_pair(fabao.uid, fabao));

	CSocketServer &sock = SingletonSocket::instance();
	CNetMessage trap;
	trap << (uint8)22;
	trap.SetType(PET_EQUIP_OPERATE);
	fabao.MakeMsg(trap);
	sock.SendMsg(user->GetSock(), trap);
	return true;
}

void CEquipManeger::DelFaBao(CUser * user, uint32 fid)
{
	m_allFaBao.erase(fid);
	CSocketServer &sock = SingletonSocket::instance();
	CNetMessage trap;
	trap << (uint8)23 << fid;
	trap.SetType(PET_EQUIP_OPERATE);
	sock.SendMsg(user->GetSock(), trap);
}

FaBao * CEquipManeger::GetFaBao(uint32 id)
{
	FaBaoMapIt it = m_allFaBao.find(id);
	if (it == m_allFaBao.end())
		return NULL;

	return &it->second;
}


// 装备合成
void CEquipManeger::EquipHeCheng(CUser* pUser, CNetMessage& msg)
{
	uint16 itemId;
	msg >> itemId;

	ComposeCfg* cfg = sCItemCfgManager.GetComposeCfg(CPT_EQUIP_HC, itemId);
	const bool localTest = gyu::util::CIniFile::GetValue("local_test", "server", gConfigFile) == "1";
	if (cfg == NULL)
	{
		if (localTest)
		{
			ComposeCfgMap* localComposeMap = sCItemCfgManager.GetComposeCfgMap(CPT_EQUIP_HC);
			cout << "[local][HeroEquip] EquipHeCheng missing config itemId=" << itemId
				<< " mapSize=" << (localComposeMap == NULL ? 0 : localComposeMap->size()) << endl;
		}
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	if (localTest)
	{
		const uint16 targetId = cfg->tar.type < HDAT_MONEY ? cfg->tar.type : cfg->tar.typeId;
		cout << "[local][HeroEquip] EquipHeCheng request itemId=" << itemId
			<< " costCount=" << cfg->costs.size() << " target=" << targetId;
		for (size_t i = 0; i < cfg->costs.size(); ++i)
			cout << " cost[" << i << "]=" << cfg->costs[i].costType << ":"
				<< cfg->costs[i].typeId << ":" << cfg->costs[i].costValue;
		cout << endl;
	}
	const uint16 targetId = cfg->tar.type < HDAT_MONEY ? cfg->tar.type : cfg->tar.typeId;
	if (targetId == 0 || sCItemCfgManager.GetEquipCfg(targetId) == NULL || m_petEquips.size() >= 1000)
	{
		if (localTest) cout << "[local][HeroEquip] EquipHeCheng invalid target/capacity target=" << targetId << endl;
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0001, TIPS_FAILURE_COLOR);
		return;
	}

	if (!pUser->UseMultiCost(cfg->costs))
	{
		if (localTest) cout << "[local][HeroEquip] EquipHeCheng UseMultiCost failed itemId=" << itemId << endl;
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0174, TIPS_FAILURE_COLOR);
		return;
	}

	if (!AddEquip(pUser, targetId))
	{
		if (localTest) cout << "[local][HeroEquip] EquipHeCheng AddEquip failed target=" << targetId << endl;
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0001, TIPS_FAILURE_COLOR);
		return;
	}
	if (localTest) cout << "[local][HeroEquip] EquipHeCheng success itemId=" << itemId << " target=" << targetId << endl;
	msg << PRO_SUCCESS;
	return;
}

void CEquipManeger::StrongEquip(CUser* user, CNetMessage& msg)
{
	uint32 id;
	uint8 type;
	msg >> id >> type;

	CEquip* equip = GetEqiup(id);
	if (equip == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	CItemCfgManager& mgr = sCItemCfgManager;
	CEquipCfg* ecfg = mgr.GetEquipCfg(equip->id);
	if (ecfg == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	uint16 curLevel = equip->GetYangChengLevel(EST_QIANGHUA);
	uint16 maxLevel = user->GetLevel() * 2;
	if (curLevel >= maxLevel)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0176, TIPS_FAILURE_COLOR);
		return;
	}
	uint16 cnt = 0;
	if (type == 1)
		cnt = 5;
	else if (type == 0)
		cnt = 1;
	if (!cnt) { msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR); return; }
	CGetDbConnect probe; CDatabaseSql* probeDb = probe.GetDbConnect();
	if (!probeDb) { msg << PRO_ERROR << "装备数据读取失败，请重试"; return; }
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if (probeDb->IsSqlite()) {
		tx.reset(new CUnityCurrencyEventTransaction(user));
		if (!tx->Ready() || !tx->IncludeInventory() || !tx->IncludeMissionEquip()) {
			msg << PRO_ERROR << "装备数据同步失败，请重试"; return;
		}
	}
	uint16 realLevel = 0;
	uint8 critCnt = 0;
	uint16 si = curLevel + 1;
	double ratio = sCHeroCfgManager.GetQiangHuaRatio(ecfg->quality);
	for (size_t i = 0; i < cnt && si <= maxLevel; i++)
	{
		QiangHuaCfg* cfg = mgr.GetQiangHuaCfg(si);
		if (cfg == NULL)
			break;
		uint32 cv = ratio * cfg->cost.costValue;
		MultiCost cost; SCostData entry = cfg->cost; entry.costValue = cv; cost.push_back(entry);
		if (tx ? !PayEquipCosts(user, cost) : !user->SubMaterial(cfg->cost.costType, cv, false))
			break;
		equip->strongCost += cv;
		// 强化按钮按操作次数逐级提升：单次固定 +1，“强化5次”固定最多 +5。
		// 旧逻辑直接从 crit 配置抽取 2/3/5，遗漏普通 +1，导致单次也会跳级。
		uint8 addLevel = 1;
		realLevel += addLevel;
		si += addLevel;
		if (addLevel > 1)
			critCnt++;
	}
	if (realLevel == 0)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_267, TIPS_FAILURE_COLOR);
		return;
	}
	uint16 lastLevel = curLevel + realLevel;
	equip->strongLevel[EST_QIANGHUA] = lastLevel;
	if (tx && !tx->Commit("equip_strengthen", EMQCT_7, realLevel, 0)) {
		msg << PRO_ERROR << "装备强化保存失败，请重试"; return;
	}
	msg << PRO_SUCCESS << critCnt << realLevel;
	msg << (uint8)ecfg->qhAttr.size();
	for (uint8 i = 0; i < ecfg->qhAttr.size(); ++i)
	{
		msg << ecfg->qhAttr[i].attrType << ecfg->qhAttr[i].attrValue * realLevel;
	}
	equip->InitAttr();
	CalcEquipSuitAttr(equip->fpos);
	UpdateEquip(user, equip);
	CheckQHDS(equip->fpos, EST_QIANGHUA, user);
	if (!tx) sCMissionManager.UpdateQuestState(user, EMQCT_7);
	sCMissionManager.UpdateQuestState(user, EMQCT_42);
	user->UpdateZhenFaPetInfo(equip->fpos);

	if (lastLevel >= 60 && lastLevel / 60 > curLevel / 60)
	{
		char buf[128];
		snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0234, user->GetName(), mgr.GetEquipColorName(ecfg->id).c_str(), lastLevel / 20 * 20);
		SysInfoToAllUser(buf);
	}
	return;
}

void CEquipManeger::StrongAllEquip(CUser* user, CNetMessage& msg)
{
	uint8 fPos;
	msg >> fPos;
	AllWearEquipSuitMapIt it = m_formationEquips.find(fPos);
	if (it == m_formationEquips.end())
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	FormationEquipMap& emap = it->second.wearEquips;
	for (FormationEquipMapIt eit = emap.begin(); eit != emap.end(); ++eit)
	{
		CEquip* equip = GetEqiup(eit->second);
		if (equip != NULL && sCItemCfgManager.GetEquipCfg(equip->id) == NULL)
		{
			msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
			return;
		}
	}
	CGetDbConnect probe; CDatabaseSql* probeDb = probe.GetDbConnect();
	if (!probeDb) { msg << PRO_ERROR << "装备数据读取失败，请重试"; return; }
	if (probeDb->IsSqlite())
	{
		CUnityCurrencyEventTransaction tx(user);
		if (!tx.Ready() || !tx.IncludeInventory() || !tx.IncludeMissionEquip()) {
			msg << PRO_ERROR << "装备数据同步失败，请重试"; return;
		}
		struct Result { uint8 slot; uint32 uid; uint8 added; uint16 oldLevel; };
		std::vector<Result> results;
		uint16 attempts = 0;
		const uint16 maxLevel = user->GetLevel() * 2;
		for (const auto& slot : emap)
		{
			CEquip* equip = GetEqiup(slot.second);
			uint16 oldLevel = equip ? equip->GetYangChengLevel(EST_QIANGHUA) : 0;
			uint16 added = 0;
			CEquipCfg* ecfg = equip ? sCItemCfgManager.GetEquipCfg(equip->id) : NULL;
			while (ecfg && oldLevel + added < maxLevel && oldLevel + added < oldLevel + 5)
			{
				QiangHuaCfg* cfg = sCItemCfgManager.GetQiangHuaCfg(oldLevel + added + 1);
				if (!cfg) break;
				uint8 step = cfg->GetRatioLevel();
				if (!step) break;
				step = std::min<uint16>(step, maxLevel - oldLevel - added);
				SCostData cost = cfg->cost;
				cost.costValue = sCHeroCfgManager.GetQiangHuaRatio(ecfg->quality) * cfg->cost.costValue;
				MultiCost costs; costs.push_back(cost);
				if (!PayEquipCosts(user, costs)) break;
				equip->strongCost += cost.costValue;
				added += step; ++attempts;
			}
			if (equip && added) equip->strongLevel[EST_QIANGHUA] = oldLevel + added;
			results.push_back(Result{slot.first, slot.second, static_cast<uint8>(added), oldLevel});
		}
		if (!tx.Commit("equip_strengthen_all", attempts ? EMQCT_7 : 0, attempts, 0)) {
			msg << PRO_ERROR << "装备强化保存失败，请重试"; return;
		}
		msg << PRO_SUCCESS << static_cast<uint8>(results.size());
		for (const auto& result : results)
		{
			msg << result.slot << result.uid << result.added;
			CEquip* equip = GetEqiup(result.uid);
			if (!equip || !result.added) continue;
			equip->InitAttr(); UpdateEquip(user, equip);
			const uint16 level = result.oldLevel + result.added;
			if (level >= 60 && level / 60 > result.oldLevel / 60) {
				char buf[128];
				snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0234, user->GetName(), sCItemCfgManager.GetEquipColorName(equip->id).c_str(), level / 20 * 20);
				SysInfoToAllUser(buf);
			}
		}
		CheckQHDS(fPos, EST_QIANGHUA, user); CalcEquipSuitAttr(fPos);
		user->UpdateZhenFaPetInfo(fPos);
		sCMissionManager.UpdateQuestState(user, EMQCT_42);
		return;
	}
	uint16 maxLevel = user->GetLevel() * 2;
	uint8 critCnt = 0;
	msg << PRO_SUCCESS << (uint8)emap.size();
	MultiAttr addAttr;
	CItemCfgManager& imgr = sCItemCfgManager;
	CHeroCfgManager& hmgr = sCHeroCfgManager;
	CMissionManager& mmgr = sCMissionManager;
	uint16 qhCnt = 0;
	for (FormationEquipMapIt eit = emap.begin(); eit != emap.end(); ++eit)
	{
		CEquip* equip = GetEqiup(eit->second);
		if (equip == NULL)
		{
			msg << eit->first << eit->second << (uint8)0;
			continue;
		}

		CEquipCfg* ecfg = imgr.GetEquipCfg(equip->id);
		if (ecfg == NULL)
			continue;

		uint16 curLevel = equip->GetYangChengLevel(EST_QIANGHUA);
		if (curLevel >= maxLevel)
		{
			msg << eit->first << eit->second << (uint8)0;
			continue;
		}
		uint16 dstLevel = curLevel + 5;
		uint16 realLevel = 0;
		for (uint16 si = curLevel + 1; si <= dstLevel && si <= maxLevel;)
		{
			QiangHuaCfg* cfg = imgr.GetQiangHuaCfg(si);
			if (cfg == NULL)
				break;
			double ratio = hmgr.GetQiangHuaRatio(ecfg->quality);
			uint32 cv = ratio * cfg->cost.costValue;
			if (!user->SubMaterial(cfg->cost.costType, cv))
				break;
			equip->strongCost += cv;
			uint8 addLevel = cfg->GetRatioLevel();
			realLevel += addLevel;
			si += addLevel;
			if (addLevel > 0)
				critCnt++;
			qhCnt++;
		}
		msg << eit->first << eit->second << (uint8)realLevel;
		if (realLevel == 0)
			continue;
		equip->strongLevel[EST_QIANGHUA] = curLevel + realLevel;
		MultiAttr curAttr;
		for (uint8 i = 0; i < ecfg->qhAttr.size(); ++i)
		{
			SAttrData data;
			data.attrType = ecfg->qhAttr[i].attrValue * realLevel;
			curAttr.push_back(data);
		}
		MergeAttrList(addAttr, curAttr);
		equip->InitAttr();
		UpdateEquip(user, equip);

		if (curLevel + realLevel >= 60 && (curLevel + realLevel) / 60 > curLevel / 60)
		{
			char buf[128];
			snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0234, user->GetName(), imgr.GetEquipColorName(ecfg->id).c_str(), (curLevel + realLevel) / 20 * 20);
			SysInfoToAllUser(buf);
		}
	}
	CheckQHDS(fPos, EST_QIANGHUA, user);
	CalcEquipSuitAttr(fPos);
	user->UpdateZhenFaPetInfo(fPos);
	mmgr.UpdateQuestState(user, EMQCT_7, qhCnt);
	mmgr.UpdateQuestState(user, EMQCT_42);
	return;
}

// 精炼
void CEquipManeger::JingLianEquip(CUser* user, CNetMessage& msg)
{
	uint32 id;
	uint8 itemSize = 0;
	msg >> id >> itemSize;
	const bool localTest = gyu::util::CIniFile::GetValue("local_test", "server", gConfigFile) == "1";
	if (localTest)
		cout << "[local][HeroEquip] JingLian request uid=" << id << " itemSize=" << (uint32)itemSize
			<< " equipmentCount=" << m_petEquips.size() << endl;
	static U16tU32Map itemExp;
	if (itemExp.size() == 0)
	{
		vector<uint16>* vec = SingletonItemManager::instance().GetTypeItem(4);
		if (vec == NULL)
		{
			if (localTest) cout << "[local][HeroEquip] JingLian type=4 material config list missing" << endl;
			msg.ReWrite();
			msg.SetType(PET_EQUIP_OPERATE);
			msg << (uint8)13 << id << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
			return;
		}
		for (uint8 i = 0; i < vec->size(); ++i)
		{
			uint16 itemId = (*vec)[i];
			SItemTemplate *pItem = SingletonItemManager::instance().GetItem(itemId);
			if (pItem == NULL)
			{
				if (localTest) cout << "[local][HeroEquip] JingLian material config missing itemId=" << itemId << endl;
				msg.ReWrite();
				msg.SetType(PET_EQUIP_OPERATE);
				msg << (uint8)13 << id << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
				return;
			}
			itemExp[itemId] = pItem->subValue;
		}
	}

	uint16 itemId = 0;
	uint16 itemNum = 0;
	int sumExp = 0;
	MultiCost userCost;
	for (uint8 si = 0; si < itemSize; ++si)
	{
		msg >> itemId >> itemNum;
		if (localTest)
			cout << "[local][HeroEquip] JingLian material itemId=" << itemId << " count=" << itemNum
				<< " owned=" << user->GetMaterial(itemId) << endl;
		U16tU32MapIt uit = itemExp.find(itemId);
		if (uit != itemExp.end())
		{
			SCostData cost;
			sumExp += itemNum * uit->second;
			cost.costType = itemId;
			cost.costValue = itemNum;
			userCost.push_back(cost);
			if (user->GetMaterial(itemId) < itemNum)
			{
				msg.ReWrite();
				msg.SetType(PET_EQUIP_OPERATE);
				msg << (uint8)13 << id;
				msg << PRO_ERROR << MakeStringColor("精炼石不足", TIPS_FAILURE_COLOR);
				return;
			}
		}
	}

	msg.ReWrite();
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)13 << id;
	CEquip* equip = GetEqiup(id);
	if (equip == NULL)
	{
		if (localTest) cout << "[local][HeroEquip] JingLian equipment uid not found=" << id << endl;
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	CItemCfgManager& imgr = sCItemCfgManager;
	CMissionManager& mmgr = sCMissionManager;
	sumExp += equip->curExp;
	CEquipCfg* ecfg = imgr.GetEquipCfg(equip->id);
	if (ecfg == NULL)
	{
		if (localTest) cout << "[local][HeroEquip] JingLian template config missing id=" << equip->id << endl;
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	uint16 curLevel = equip->GetYangChengLevel(EST_JINGLIAN);
	double jxRatio = sCHeroCfgManager.GetJingLianRatio(ecfg->quality);
	uint16 addlevel = 0;
	while (sumExp > 0)
	{
		int needExp = imgr.GetJingLianExp(curLevel + addlevel) * jxRatio;
		if (needExp == 0 || sumExp < needExp)
			break;
		sumExp -= needExp;
		addlevel++;
		if (addlevel >= CItemCfgManager::CfgMaxJlLv)
			break;
	}
	if (addlevel == 0)
	{
		if (localTest)
			cout << "[local][HeroEquip] JingLian insufficient exp uid=" << id << " sumExp=" << sumExp
				<< " currentLevel=" << curLevel << " quality=" << (uint32)ecfg->quality
				<< " ratio=" << jxRatio << endl;
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0169, TIPS_FAILURE_COLOR);
		return;
	}
	CGetDbConnect probe; CDatabaseSql* probeDb = probe.GetDbConnect();
	if (!probeDb) { msg << PRO_ERROR << "装备数据读取失败，请重试"; return; }
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if (probeDb->IsSqlite()) {
		tx.reset(new CUnityCurrencyEventTransaction(user));
		if (!tx->Ready() || !tx->IncludeInventory() || !tx->IncludeMissionEquip()) {
			msg << PRO_ERROR << "装备数据同步失败，请重试"; return;
		}
		// Repeated material IDs must be checked as a single combined cost.
		std::map<uint16, uint32> combined;
		for (const auto& cost : userCost) combined[cost.costType] += cost.costValue;
		MultiCost costs;
		for (const auto& cost : combined) { SCostData c; c.costType = cost.first; c.costValue = cost.second; costs.push_back(c); }
		if (!PayEquipCosts(user, costs)) { msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0179, TIPS_FAILURE_COLOR); return; }
	}
	equip->curExp = sumExp;
	if (!tx) user->DelCostMaterial(userCost);
	equip->strongLevel[EST_JINGLIAN] = curLevel + addlevel;
	if (tx && !tx->Commit("equip_refine", EMQCT_8, 1, 0)) {
		msg << PRO_ERROR << "装备精炼保存失败，请重试"; return;
	}
	equip->InitAttr();
	UpdateEquip(user, equip);
	msg << PRO_SUCCESS << addlevel << (uint8)ecfg->jlAttr.size();
	for (uint8 i = 0; i < ecfg->jlAttr.size(); ++i)
	{
		msg << ecfg->jlAttr[i].attrType << ecfg->jlAttr[i].attrValue;
	}
	for (uint16 i = curLevel + 1; i <= curLevel + addlevel; i++)
	{
		if (i >= 20 && i % 10 == 0)
		{
			char buf[128];
			snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0235, user->GetName(), imgr.GetEquipColorName(ecfg->id).c_str(), i);
			SysInfoToAllUser(buf);
		}
	}
	CheckQHDS(equip->fpos, EST_JINGLIAN, user);
	if (!tx) mmgr.UpdateQuestState(user, EMQCT_8);
	mmgr.UpdateQuestState(user, EMQCT_45);
	CalcEquipSuitAttr(equip->fpos);
	user->UpdateZhenFaPetInfo(equip->fpos);
	return;
}

// 觉醒
void CEquipManeger::JueXingEquip(CUser* user, CNetMessage& msg)
{
	uint32 id;
	uint16 level;
	msg >> id >> level ;
	CGetDbConnect probe;CDatabaseSql* probeDb=probe.GetDbConnect();
	if(!probeDb){msg<<PRO_ERROR<<"装备数据读取失败，请重试";return;}
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if(probeDb->IsSqlite()){
		tx.reset(new CUnityCurrencyEventTransaction(user));
		if(!tx->Ready()||!tx->IncludeInventory()||!tx->IncludeMissionEquip()){msg<<PRO_ERROR<<"装备数据同步失败，请重试";return;}
	}

	CEquip* equip = GetEqiup(id);
	if (equip == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}

	CEquipCfg* ecfg = sCItemCfgManager.GetEquipCfg(equip->id);
	if (ecfg == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	uint16 curLevel = equip->GetYangChengLevel(EST_JUEXING);
	JueXingCfg* cfg = sCItemCfgManager.GetJueXinCfg(++curLevel);
	if (cfg == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0178, TIPS_FAILURE_COLOR);
		return;
	}
	if (tx ? !PayEquipCosts(user,cfg->cost) : !user->UseMultiCost(cfg->cost))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0179, TIPS_FAILURE_COLOR);
		return;
	}

	equip->strongLevel[EST_JUEXING] = curLevel;
	if(tx && !tx->Commit("equip_awaken",EquipAwaken,1,equip->id)){msg<<PRO_ERROR<<"装备觉醒保存失败，请重试";return;}
	msg << PRO_SUCCESS << curLevel << (uint8)ecfg->jxAttr.size();
	for (uint8 i = 0; i < ecfg->jxAttr.size(); ++i)
	{
		msg << ecfg->jxAttr[i].attrType << ecfg->jxAttr[i].attrValue;
	}
	equip->InitAttr();
	UpdateEquip(user, equip);
	CheckQHDS(equip->fpos, EST_JUEXING, user);
	CalcEquipSuitAttr(equip->fpos);
	user->UpdateZhenFaPetInfo(equip->fpos);

	if (curLevel % 10 == 0)
	{
		char buf[128];
		snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0236, user->GetName(), MakeColorString(ecfg->quality, ecfg->name).c_str(), cfg->name.c_str());
		SysInfoToAllUser(buf);
	}
}

// 神铸
void CEquipManeger::ShenZhuEquip(CUser* user, CNetMessage& msg)
{
	uint32 id;
	uint16 level;
	msg >> id >> level;
	CGetDbConnect probe;CDatabaseSql* probeDb=probe.GetDbConnect();
	if(!probeDb){msg<<PRO_ERROR<<"装备数据读取失败，请重试";return;}
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if(probeDb->IsSqlite()){
		tx.reset(new CUnityCurrencyEventTransaction(user));
		if(!tx->Ready()||!tx->IncludeInventory()||!tx->IncludeMissionEquip()){msg<<PRO_ERROR<<"装备数据同步失败，请重试";return;}
	}

	CEquip* equip = GetEqiup(id);
	if (equip == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}

	CEquipCfg* ecfg = sCItemCfgManager.GetEquipCfg(equip->id);
	if (ecfg == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	uint16 curLevel = equip->GetYangChengLevel(EST_SHENZHU);
	ShenZhuCfg* cfg = sCItemCfgManager.GetShenZhuCfg(++curLevel);
	if (cfg == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0180, TIPS_FAILURE_COLOR);
		return;
	}
	if (user->GetItemNum(ecfg->szCost) < cfg->itemNum)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0179, TIPS_FAILURE_COLOR);
		return;
	}
	if (tx ? !PayEquipCosts(user,cfg->cost) : !user->UseMultiCost(cfg->cost))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0179, TIPS_FAILURE_COLOR);
		return;
	}
	if(tx){if(!user->SubMaterial(ecfg->szCost,cfg->itemNum)){msg<<PRO_ERROR<<"装备神铸扣材失败";return;}}
	else user->SubMaterial(ecfg->szCost, cfg->itemNum);
	equip->strongLevel[EST_SHENZHU] = curLevel;
	if(tx && !tx->Commit("equip_divine_forge",EquipDivineForge,1,equip->id)){msg<<PRO_ERROR<<"装备神铸保存失败，请重试";return;}
	msg << PRO_SUCCESS << curLevel << (uint8)ecfg->szAttr.size();
	for (uint8 i = 0; i < ecfg->szAttr.size(); ++i)
	{
		msg << ecfg->szAttr[i].attrType << ecfg->szAttr[i].attrValue;
	}
	map<uint8, SSkillData>::iterator it = cfg->posSkill.find(ecfg->part);
	if (it != cfg->posSkill.end())
	{
		msg << it->second.id << it->second.level;
	}
	else
	{
		msg << (uint16)0 << (uint16)0;
	}
	equip->InitAttr();
	UpdateEquip(user, equip);
	CheckQHDS(equip->fpos, EST_SHENZHU, user);
	CalcEquipSuitAttr(equip->fpos);
	user->UpdateZhenFaPetInfo(equip->fpos);

	if (curLevel % 50 == 0)
	{
		char buf[128];
		snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0237, user->GetName(), MakeColorString(ecfg->quality, ecfg->name).c_str(), cfg->name.c_str());
		SysInfoToAllUser(buf);
	}
}

void CEquipManeger::SendPetEquipList(CUser* user, CNetMessage& msg)
{
	CSocketServer &sock = SingletonSocket::instance();
	if (m_petEquips.empty())
	{
		msg << (uint16)0;
		sock.SendMsg(user->GetSock(), msg);
		SendPetEquipAffixList(user);
		return;
	}
	static uint8 sendMax = 50;
	uint16 sumNum = m_petEquips.size();
	uint8 maxIdx = sumNum / sendMax;
	uint8 lessNum = sumNum % sendMax;
	if (lessNum != 0)
		maxIdx++;
	EquipMapIt it = m_petEquips.begin();
	for (uint8 idx = 0; idx < maxIdx; ++idx)
	{
		CNetMessage listMsg;
		listMsg.SetType(PET_EQUIP_OPERATE);
		listMsg << (uint8)1 << uint16(sumNum) << (uint8)maxIdx << (uint8)idx;
		if (idx == maxIdx - 1 && lessNum != 0)
			listMsg << (uint8)lessNum;
		else
			listMsg << (uint8)sendMax;

		for (uint8 si = 0; si < sendMax && it != m_petEquips.end(); ++si, ++it)
		{
			it->second.MakeMsg(listMsg);
		}
		sock.SendMsg(user->GetSock(), listMsg);
	}
	SendPetEquipAffixList(user);
}

void CEquipManeger::SendPetEquipAffixList(CUser* user)
{
	if (user == NULL)
		return;
	const uint8 salvage = MainLoot::ValidFilter(user->GetExtData8(MainLoot::SalvageQuality));
    InitDiscovery(user);
	vector<CEquip*> affixed;
	for (EquipMapIt it = m_petEquips.begin(); it != m_petEquips.end(); ++it)
	{
		if (it->second.affixLockMask || it->second.affixIds[0])
			affixed.push_back(&it->second);
	}
	CSocketServer& sock = SingletonSocket::instance();
	if (affixed.empty())
	{
		CNetMessage empty;
		empty.SetType(PET_EQUIP_OPERATE);
        empty << (uint8)40 << salvage;
        WriteProtection(user,empty);
        empty << (uint16)0;
		sock.SendMsg(user->GetSock(), empty);
		return;
	}
	const uint8 sendMax = 20;
	uint8 packetCount = (uint8)((affixed.size() + sendMax - 1) / sendMax);
	for (uint8 packet = 0; packet < packetCount; ++packet)
	{
		size_t begin = packet * sendMax;
		size_t remain = affixed.size() - begin;
		uint8 itemCount = (uint8)(remain > sendMax ? sendMax : remain);
		CNetMessage out;
		out.SetType(PET_EQUIP_OPERATE);
        out << (uint8)40 << salvage;
        WriteProtection(user,out);
        out << (uint16)affixed.size() << packetCount << packet << itemCount;
		for (uint8 i = 0; i < itemCount; ++i)
			affixed[begin + i]->MakeAffixMsg(out);
		sock.SendMsg(user->GetSock(), out);
	}
}

namespace
{
	const uint32 EQUIP_AFFIX_REROLL_RED_COST = 30000;
	const uint32 EQUIP_AFFIX_REROLL_GOLD_COST = 50000;

	uint32 GetEquipAffixRerollCost(const CEquip* equip)
	{
		if (equip == NULL)
			return 0;
		CEquipCfg* cfg = sCItemCfgManager.GetEquipCfg(equip->id);
		const auto* affix = sCItemCfgManager.GetEquipAffixCfg(equip->affixIds[0]);
		if (cfg == NULL || affix == NULL || cfg->quality < affix->qualityMin || !affix->IsPartAllowed(cfg->part))
			return 0;
		uint32 cost = cfg->quality >= 7 ? EQUIP_AFFIX_REROLL_GOLD_COST : EQUIP_AFFIX_REROLL_RED_COST;
		return cost;
	}

	void MakeEquipAffixOperateResult(CNetMessage& msg, uint8 op, uint8 result,
		const string& text, uint32 nextCost, const CEquip* equip)
	{
		msg.ReWrite();
		msg.SetType(PET_EQUIP_OPERATE);
		msg << op << result << text << nextCost;
		if (result == PRO_SUCCESS && equip != NULL)
			equip->MakeAffixMsg(msg);
	}

	bool SaveEquipAffixChange(CUser* user,CEquipManeger& equipment,bool includeMoney)
	{
		string serialized;
		equipment.SaveData(serialized);
		if(serialized.empty() || serialized.find_first_not_of("0123456789abcdefABCDEF")!=string::npos)
			return false;
		gyu::db::CGetDbConnect connection;
		auto* database=connection.GetDbConnect();
		if(database==NULL || user->GetRoleId()==0)return false;
		// One UPDATE commits equipment and its cost atomically on both backends.
		string sql="UPDATE role_info SET pet_equip='"+serialized+"'";
		if(includeMoney)sql+=",money="+std::to_string(user->GetMoney());
		sql+=" WHERE id="+std::to_string(user->GetRoleId());
		return database->Query(sql.c_str());
	}
}

bool CEquipManeger::EditEquipLine(CUser* user, CNetMessage& msg, uint8 op)
{
    auto fail = [&](const char* reason) {
        MakeEquipAffixOperateResult(msg,op,PRO_ERROR,reason,0,NULL);
        return false;
    };
    if (op == 60) return fail("普通词条洗练已取消");
    if (!user || msg.GetDataLenExceptHead() != (op == 62 ? 9u : 13u))
        return fail("装备操作参数无效");
    uint32 uid = 0, param = 0, choice = 0;
    msg >> uid >> param;
    if (op != 62) msg >> choice;
    CUnityCurrencyEventTransaction tx(user);
    if (!tx.Ready()) return fail("装备数据同步失败");
    if (op == 64) {
        // Same 3-word envelope as a roll. Bits 0..67 select lines, 72..75 select rules.
        if (choice & ~0xf0fu) return fail("分解保护设置无效");
        uint32 words[] = {uid,param,choice & 15u};
        uint8 flags = (uint8)(choice >> 8);
        for (unsigned i=0;i<MainLoot::AffixCount;++i)
            if ((words[i/32] & (1u<<(i%32))) && !sCItemCfgManager.GetEquipAffixCfg(i+1))
                return fail("指定词条不存在");
        if ((flags & MainLoot::Wanted) && !(words[0] | words[1] | words[2])) return fail("请先选择保护词条");
        InitDiscovery(user);
        for (int i=0;i<3;++i) user->SetExtData32(MainLoot::Wishlist+i,words[i]);
        user->SetExtData8(MainLoot::Protection,(uint8)(128 | flags));
        if (!tx.Commit("equip.loot_protection",0,0,0)) return fail("保护设置未保存");
        MakeEquipAffixOperateResult(msg,op,PRO_SUCCESS,"",0,nullptr);
        WriteProtection(user,msg);
        return true;
    }
    if (op == 62) {
        // Role setting: toggle just this quality under the transaction lock. No gear is consumed.
        const uint8 bit = MainLoot::QualityBit(param);
        if (uid || !bit) return fail("无效的分解设置");
        const uint8 mask = MainLoot::ValidFilter(user->GetExtData8(MainLoot::SalvageQuality)) ^ bit;
        user->SetExtData8(MainLoot::SalvageQuality,mask);
        if (!tx.Commit("equip.loot_filter",0,0,0)) return fail("分解设置未保存");
        // Reply's value field carries the saved selection instead of a roll price.
        MakeEquipAffixOperateResult(msg,op,PRO_SUCCESS,"",mask,nullptr);
        return true;
    }
    if (!tx.IncludeInventory() || !tx.IncludeMissionEquip()) return fail("装备数据同步失败");
    auto* item = GetEqiup(uid);
    if (!item) return fail("装备已不存在");
    auto* cfg = sCItemCfgManager.GetEquipCfg(item->id);
    if (op == 65) {
        // The low bit remains the explicit reforge lock. A favorite is only
        // protected against consumption, also on equipment without affixes.
        if (!cfg || choice != item->id || param > 1) return fail("装备已变化，请重新查看");
        item->affixLockMask = uint8((item->affixLockMask & ~2u) | (param << 1));
        if (!tx.Commit("equip.favorite",0,0,0)) return fail("装备收藏未保存");
        MakeEquipAffixOperateResult(msg,op,PRO_SUCCESS,param ? "已收藏装备" : "已取消收藏",GetEquipAffixRerollCost(item),item);
        return true;
    }
    if (!cfg || !item->affixIds[0]) return fail("当前装备没有特殊词条");
    if (item->affixLockMask & 1) return fail("请先解锁目标装备");
    if (item->pendingSlot && op != 63) return fail("请先选择重铸结果");
    uint32 gold = 0, essence = 0;
    const char* result = "";
    if (op == 42) {
        if (param < 1 || param > AffixCount(cfg->quality) || !item->affixIds[param-1] ||
            (choice != 1 && choice != 10)) return fail("重铸位置或次数无效");
        gold = GetEquipAffixRerollCost(item)*choice;
        if (!gold || user->GetMoney() < (int)gold) return fail("金币不足");
        auto pool = AffixPool(*cfg,*item);
        if (pool.size() < choice) return fail("可选词条不足，本次不扣费");
        item->pendingSlot = (uint8)param;
        for (uint32 i=0; i<choice; ++i) {
            size_t pick = AdvanceAffixSeed(item->affixSeed) % pool.size();
            item->offers.push_back(pool[pick]);
            pool[pick] = pool.back();
            pool.pop_back();
        }
    } else if (op == 63) {
        if (!item->pendingSlot || item->pendingSlot > 3 || param != item->affixSeed)
            return fail("重铸结果已更新，请重新查看");
        if (choice) {
            if (choice > item->offers.size()) return fail("请选择本次重铸结果");
            uint16 id = item->offers[choice-1];
            if (!AllowedAffix(*cfg,id)) return fail("词条已失效，可以保留原词条");
            for (auto current : item->affixIds)
                if (current == id) return fail("同一装备不能出现重复词条");
            item->affixIds[item->pendingSlot-1] = id;
        }
        item->pendingSlot = 0;
        item->offers.clear();
        result = choice ? "已替换选中的特殊词条" : "已保留原词条";
    } else if (op == 61) {
        auto* donor = GetEqiup(param);
        if (!donor || donor == item || donor->affixLockMask || donor->pendingSlot ||
            donor->fpos || donor->curExp || donor->wpos != item->wpos)
            return fail("请选择未穿戴、未锁定且没有待选结果的同部位装备");
        for (const auto& level : donor->strongLevel)
            if (level.second) return fail("请先重生材料装备");
        // Two bits per source slot: 0 skips, 1..3 specify the destination.
        if (!choice || choice > 63) return fail("请选择传承词条");
        std::set<int> used;
        CEquip after = *item;
        for (int i = 0; i < 3; ++i) {
            int target = int((choice >> (2*i)) & 3u) - 1;
            if (target < 0) continue;
            if (target >= AffixCount(cfg->quality) || !after.affixIds[target] || !used.insert(target).second)
                return fail("替换位置无效或重复");
            uint16 id = donor->affixIds[i];
            uint8 tier = donor->tiers[i];
            if (!AllowedAffix(*cfg,id) || !tier || tier > TierCap(cfg->quality,target))
                return fail("所选词条不符合目标品质或位置阶数上限");
            if (item->affixIds[target] == id && tier <= item->tiers[target])
                return fail("相同词条没有提升，未消耗装备");
            after.affixIds[target] = id;
            after.tiers[target] = tier;
        }
        std::set<uint16> unique;
        for (uint16 id : after.affixIds)
            if (id && !unique.insert(id).second) return fail("同一装备不能出现重复词条");
        gold = 50000 * (uint32)used.size();
        essence = 10000 * (uint32)used.size();
        if (user->GetMoney() < (int)gold || user->GetMaterial(HDAT_XingXiuJingHua) < essence)
            return fail("金币或星宿精华不足");
        if (!user->SubMaterial(HDAT_XingXiuJingHua,essence,false)) return fail("星宿精华不足");
        *item = after;
        m_petEquips.erase(param);
        result = "已消耗材料装备并传承所选词条";
    } else return fail("无效的装备操作");
    if (op == 63 || op == 61) RememberLoot(user,*item);
    user->m_money -= gold;
    if (!tx.Commit("equip.edit_line",0,0,0)) return fail("操作失败，消耗已退回");
    if (gold) user->SendUpdateInfo(EUUT_Money);
    if (op == 61) {
        DelEquip(user,param);
        user->SendUpdateMoney(HDAT_XingXiuJingHua);
    }
    if (item->fpos && op != 42) user->UpdateZhenFaPetInfo(item->fpos);
    MakeEquipAffixOperateResult(msg,op,PRO_SUCCESS,result,GetEquipAffixRerollCost(item),item);
    return true;
}

bool CEquipManeger::ToggleEquipAffixLock(CUser* user, CNetMessage& msg)
{
	uint32 uid = 0;
	msg >> uid;
	if(user==NULL){MakeEquipAffixOperateResult(msg,41,PRO_ERROR,"装备没有可锁定的特殊词条",0,NULL);return false;}
	boost::recursive_mutex::scoped_lock saveLock(user->m_mutex);
	CEquip* equip = GetEqiup(uid);
	if (!equip)
	{
		MakeEquipAffixOperateResult(msg, 41, PRO_ERROR, "装备没有可锁定的特殊词条", 0, NULL);
		return false;
	}
	CEquipCfg* cfg = sCItemCfgManager.GetEquipCfg(equip->id);
	if (cfg == NULL)
	{
		MakeEquipAffixOperateResult(msg, 41, PRO_ERROR, "当前装备不满足词条品质或部位条件", 0, NULL);
		return false;
	}
    if (equip->pendingSlot) {
        MakeEquipAffixOperateResult(msg,41,PRO_ERROR,"请先选择重铸结果",0,NULL);
        return false;
    }
	const uint8 previousLock=equip->affixLockMask;
	equip->affixLockMask ^= 0x01;
	if(!SaveEquipAffixChange(user,*this,false)) {
		equip->affixLockMask=previousLock;
		MakeEquipAffixOperateResult(msg,41,PRO_ERROR,"特殊词条保存失败，锁定状态未改变",GetEquipAffixRerollCost(equip),NULL);
		return false;
	}
	const bool locked = (equip->affixLockMask & 0x01) != 0;
	MakeEquipAffixOperateResult(msg, 41, PRO_SUCCESS,
		locked ? "装备已锁定，禁止重铸、传承和分解" : "装备已解锁",
		GetEquipAffixRerollCost(equip), equip);
	return true;
}

void CEquipManeger::WearPetEquip(CUser* user, CNetMessage& msg)
{
	uint32 id;
	uint8 fpos;
	msg >> fpos >> id;
	CEquip* equip = GetEqiup(id);
	if (equip == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	if (!sSystemOpenCfgMananger.CheckSystemOpen(user, SOT_1045 + equip->wpos - 1)
		&& gyu::util::CIniFile::GetValue("local_test","server",gConfigFile) != "1")
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_LLD_0072, TIPS_FAILURE_COLOR);
		return;
	}
	if (fpos == 0 || fpos > 5)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	CGetDbConnect probe; CDatabaseSql* probeDb=probe.GetDbConnect();
	if(!probeDb){msg<<PRO_ERROR<<"装备数据读取失败，请重试";return;}
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if(probeDb->IsSqlite()){
		tx.reset(new CUnityCurrencyEventTransaction(user));
		if(!tx->Ready()||!tx->IncludeMissionEquip()){msg<<PRO_ERROR<<"装备数据同步失败，请重试";return;}
	}
	uint8 prePos = equip->fpos;
	uint32 preId = 0;
	AllWearEquipSuitMapIt fit = m_formationEquips.find(fpos);
	if (fit != m_formationEquips.end())
	{
		FormationEquipMap& emap = fit->second.wearEquips;
		FormationEquipMapIt feit = emap.find(equip->wpos);
		if (feit != emap.end())
			preId = feit->second;
		emap[equip->wpos] = equip->uid;
		CalcEquipSuitAttr(fpos);
	}
	else
	{
		WearEquipSuit suit;
		suit.wearEquips[equip->wpos] = equip->uid;
		m_formationEquips[fpos] = suit;
	}
	equip->fpos = fpos;

	if (prePos != 0)
	{
		AllWearEquipSuitMapIt fit = m_formationEquips.find(prePos);
		if (fit != m_formationEquips.end())
		{
			FormationEquipMap& emap = fit->second.wearEquips;
			emap[equip->wpos] = preId;
			CalcEquipSuitAttr(prePos);
		}
	}
	CEquip* preEquip = GetEqiup(preId);
	if (preEquip != NULL)
	{
		preEquip->fpos = prePos;
	}
	if(tx&&!tx->Commit("equip_wear",1008,1,fpos)){msg<<PRO_ERROR<<"装备穿戴保存失败，请重试";return;}

	msg << PRO_SUCCESS << MakeStringColor(LANGUAGE_TRANSFORM_1991, TIPS_WARNING_COLOR);
	CheckEquipQHDS(fpos, user);
	WearEquipSuit* suit = GetWearEquipSuit(equip->fpos);
	if (suit != NULL)
		suit->CalcAttr(*this);
	user->UpdateZhenFaPetInfo(equip->fpos);
	if (prePos && prePos!=fpos) {
		CheckEquipQHDS(prePos,user);
		if (auto* previous=GetWearEquipSuit(prePos)) previous->CalcAttr(*this);
		user->UpdateZhenFaPetInfo(prePos);
	}
	if(!tx)GlobalEvents().Publish(user,1008,1,fpos);
	return;
}

void CEquipManeger::UpdateEquip(CUser* user, CEquip* equip)
{
	if (equip == NULL)
		return;
	CSocketServer &sock = SingletonSocket::instance();
	CNetMessage trap;
	trap.SetType(PET_EQUIP_OPERATE);
	trap << (uint8)16;
	equip->MakeMsg(trap);
	sock.SendMsg(user->GetSock(), trap);
}

void CEquipManeger::UpdateFabao(CUser* pUser, FaBao* fabao)
{
	if (fabao == NULL)
		return;
	CSocketServer &sock = SingletonSocket::instance();
	CNetMessage trap;
	trap.SetType(PET_EQUIP_OPERATE);
	trap << (uint8)22;
	fabao->MakeMsg(trap);
	sock.SendMsg(pUser->GetSock(), trap);
}

void CEquipManeger::TakeOffPetEquip(CUser* user, CNetMessage& msg)
{
	uint32 id;
	uint8 fpos;
	msg >> fpos >> id;
	CEquip* equip = GetEqiup(id);
	if (equip == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	if (fpos == 0 || fpos > 5 || equip->fpos != fpos)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	CGetDbConnect probe; CDatabaseSql* probeDb=probe.GetDbConnect();
	if(!probeDb){msg<<PRO_ERROR<<"装备数据读取失败，请重试";return;}
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if(probeDb->IsSqlite()){
		tx.reset(new CUnityCurrencyEventTransaction(user));
		if(!tx->Ready()||!tx->IncludeMissionEquip()){msg<<PRO_ERROR<<"装备数据同步失败，请重试";return;}
	}
	AllWearEquipSuitMapIt fit = m_formationEquips.find(fpos);
	if (fit != m_formationEquips.end())
	{
		fit->second.wearEquips[equip->wpos] = 0;
		CalcEquipSuitAttr(fpos);
	}
	equip->fpos = 0;
	if(tx&&!tx->Commit("equip_take_off",1008,1,fpos)){msg<<PRO_ERROR<<"装备卸下保存失败，请重试";return;}
	CheckEquipQHDS(fpos, user);
	msg << PRO_SUCCESS << MakeStringColor(LANGUAGE_TRANSFORM_1990, TIPS_SUCCESS_COLOR);
	user->UpdateZhenFaPetInfo(fpos);
	if(!tx)GlobalEvents().Publish(user,1008,1,fpos);
}

void CEquipManeger::GetWornEquipment(uint8 fpos, FormationEquipMap& snapshot) const
{
	snapshot.clear();
	auto it=m_formationEquips.find(fpos);
	if(it!=m_formationEquips.end()) snapshot=it->second.wearEquips;
}

WearEquipSuit* CEquipManeger::GetWearEquipSuit(uint8 pos)
{
	AllWearEquipSuitMapIt it = m_formationEquips.find(pos);
	if (it == m_formationEquips.end())
		return NULL;

	return &it->second;
}


void CEquipManeger::GetFenjieCost(CEquip* equip, map<uint16, uint32>& costBack)
{
}

void CEquipManeger::CFenJiePetEquip(CUser* user, CNetMessage& msg)
{
	uint8 num;
	uint32 eid;
	msg >> num;
	map<uint16, uint32> costBack;
	MultiCost sumCost;
	for (uint8 idx = 0; idx < num; ++idx)
	{
		msg >> eid;
		CEquip* equip = GetEqiup(eid);
		if (equip == NULL)
			continue;

		MultiCost costs;
		equip->GetChongSheng(costs, 2);
		MergeMultiCost(sumCost, costs);
	}
	msg.ReWrite();
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)5 << PRO_SUCCESS;
	MakeMultiCostMsg(sumCost, msg);
	return;
}

void CEquipManeger::MutilFenJiePetEquip(CUser* user, CNetMessage& msg)
{
	uint8 num;
	uint32 eid;
	msg >> num;
	if (user->GetTongBao() < num * 50)
		return;
	map<uint16, uint32> costBack;
	int fenjieCnt = 0;
	MultiCost sumCost;
	for (uint8 idx = 0; idx < num; ++idx)
	{
		msg >> eid;
		CEquip* equip = GetEqiup(eid);
		if (equip == NULL)
			continue;

		MultiCost costs;
		equip->GetChongSheng(costs, 2);
		MergeMultiCost(sumCost, costs);
		fenjieCnt++;
		DelEquip(user, eid);
	}
	msg.ReWrite();
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)8 << PRO_SUCCESS;
	MakeMultiCostMsg(sumCost, msg);
	user->AddMultiCost(sumCost, &msg);
	user->AddMaterial(HDAT_YB, fenjieCnt * 50);
	return;
}

// 发送法宝列表
void CEquipManeger::SendFaBaoList(CUser* user, CNetMessage& msg)
{
	CSocketServer &sock = SingletonSocket::instance();
	if (m_allFaBao.empty())
	{
		msg << (uint16)0;
		sock.SendMsg(user->GetSock(), msg);
		return;
	}
	static uint8 sendMax = 50;
	uint16 sumNum = m_allFaBao.size();
	uint8 maxIdx = sumNum / sendMax;
	uint8 lessNum = sumNum % sendMax;
	if (lessNum != 0)
		maxIdx++;
	FaBaoMapIt it = m_allFaBao.begin();
	for (uint8 idx = 0; idx < maxIdx; ++idx)
	{
		CNetMessage listMsg;
		listMsg.SetType(PET_EQUIP_OPERATE);
		listMsg << (uint8)17 << uint16(sumNum) << (uint8)maxIdx << (uint8)idx;
		if (idx == maxIdx - 1 && lessNum != 0)
			listMsg << (uint8)lessNum;
		else
			listMsg << (uint8)sendMax;

		for (uint8 si = 0; si < sendMax && it != m_allFaBao.end(); ++si, ++it)
		{
			it->second.MakeMsg(listMsg);
		}
		sock.SendMsg(user->GetSock(), listMsg);
	}
}

void CEquipManeger::WearFaBao(CUser * user, CNetMessage & msg)
{
	uint32 id;
	uint8 fpos;
	uint8 wpos;
	msg >> id >> fpos >> wpos;
	FaBao* fabao = GetFaBao(id);
	if (fabao == NULL || sCItemCfgManager.IsFaBaoMaterial(fabao->id))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	if (fpos > 5 || (wpos != 5 && wpos != 6))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	if (fabao->fpos != 0 && fabao->wpos != 0)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0209, TIPS_FAILURE_COLOR);
		return;
	}
	uint32 preId = 0;
	AllWearEquipSuitMapIt fit = m_formationEquips.find(fpos);
	if (fit != m_formationEquips.end())
	{
		WearEquipSuit& wes = fit->second;
		FormationEquipMapIt feit = wes.wearEquips.find(wpos);
		if (feit != wes.wearEquips.end())
			preId = feit->second;
		if (preId == id)
		{
			msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0209, TIPS_FAILURE_COLOR);
			return;
		}
		uint32 nfId = wes.GetOtherFaBaoId(wpos);
		FaBao* nfabao = GetFaBao(nfId);
		if (nfabao != NULL && nfabao->id == fabao->id)
		{
			msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0210, TIPS_FAILURE_COLOR);
			return;
		}
		FaBao* sfabao = GetFaBao(preId);
		if (sfabao != NULL)
		{
			sfabao->wpos = 0;
			sfabao->fpos = 0;
		}
		fabao->wpos = wpos;
		wes.wearEquips[fabao->wpos] = fabao->uid;
	}
	fabao->fpos = fpos;
	fabao->wpos = wpos;
	
	msg << PRO_SUCCESS << preId << MakeStringColor(LANGUAGE_TRANSFORM_1991, TIPS_WARNING_COLOR);
	CheckFBQHDS(fpos, user);
	WearEquipSuit* suit = GetWearEquipSuit(fpos);
	if (suit != NULL)
		suit->CalcAttr(*this);
	user->UpdateZhenFaPetInfo(fpos);
	return;
}

void CEquipManeger::TakeOffFaBao(CUser * user, CNetMessage & msg)
{
	uint32 id;
	msg >> id;
	FaBao* fabao = GetFaBao(id);
	if (fabao == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	if (fabao->fpos == 0)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0209, TIPS_FAILURE_COLOR);
		return;
	}
	uint8 preFpos = fabao->fpos;
	uint8 preWpos = fabao->wpos;
	AllWearEquipSuitMapIt fit = m_formationEquips.find(preFpos);
	if (fit != m_formationEquips.end())
	{
		WearEquipSuit& wes = fit->second;
		wes.wearEquips[preWpos] = 0;
	}
	fabao->fpos = 0;
	fabao->wpos = 0;
	CheckFBQHDS(preFpos, user);
	WearEquipSuit* suit = GetWearEquipSuit(preFpos);
	if (suit != NULL)
		suit->CalcAttr(*this);
	user->UpdateZhenFaPetInfo(preFpos);
	msg << PRO_SUCCESS;
	return;
}

void CEquipManeger::StrongFaBao(CUser * user, CNetMessage & msg)
{
	uint32 id;
	uint8 itemSize = 0;
	msg >> id >> itemSize;

	FaBao* fabao = GetFaBao(id);
	if (fabao == NULL || sCItemCfgManager.IsFaBaoMaterial(fabao->id))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	CItemCfgManager& mgr = sCItemCfgManager;
	CHeroCfgManager& hcfg = sCHeroCfgManager;
	if (fabao->GetYangChengLevel(EST_FBQIANGHUA) >= mgr.MaxFaBaoQhLevel())
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	uint32 fcid = 0;
	int sumExp = 0;
	vector<uint32> fcids;
	std::set<uint32> seen;
	MultiCost sumCost;

	for (uint8 si = 0; si < itemSize; ++si)
	{
		msg >> fcid;
		FaBao* tmp = GetFaBao(fcid);
		if (tmp == NULL || fcid == id || tmp->fpos != 0 || !seen.insert(fcid).second)
		{
			msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
			return;
		}
		FaBaoCfg* tcfg = mgr.GetFaBaoCfg(tmp->id);
		if (tcfg == NULL || tcfg->exp <= 0)
		{
			msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
			return;
		}
		MultiCost tmpCosts;
		tmp->GetChongSheng(tmpCosts, 0);
		MergeMultiCost(sumCost, tmpCosts);
		sumExp += tcfg->exp;
		fcids.push_back(fcid);
	}
	if (fcids.empty()) { msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR); return; }

	FaBaoCfg* fcfg = mgr.GetFaBaoCfg(fabao->id);
	if (fcfg == NULL)
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR);
		return;
	}
	if (!user->SubMaterial(HDAT_MONEY, sumExp))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_939, TIPS_FAILURE_COLOR);
		return;
	}
	sumExp += fabao->exp;
	double ratio = hcfg.GetFaBaoQiangHuaRatio(fcfg->quality);
	uint16 curLevel = fabao->GetYangChengLevel(EST_FBQIANGHUA);
	static uint8 maxLv = mgr.MaxFaBaoQhLevel();
	uint8 realLevel = curLevel;
	for (uint8 si = curLevel + 1; si <= maxLv; ++si)
	{
		int needExp = mgr.GetFaBaoExp(si) * ratio;
		if (sumExp < needExp)
			break;
		sumExp -= needExp;
		realLevel = si;
	}
	fabao->exp = sumExp;
	fabao->ycLv[EST_FBQIANGHUA] = realLevel;
	msg.ReWrite();
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)20 << PRO_SUCCESS << id << realLevel << fabao->exp << (uint8)fcids.size();
	for (size_t i = 0; i < fcids.size(); i++)
	{
		msg << fcids[i];
		DelFaBao(user, fcids[i]);
	}
	user->AddMultiCost(sumCost);
	fabao->InitAttr();
	CheckQHDS(fabao->fpos, EST_FBQIANGHUA, user);
	WearEquipSuit* suit = GetWearEquipSuit(fabao->fpos);
	if (suit != NULL)
		suit->CalcAttr(*this);
	sCMissionManager.UpdateQuestState(user, EMQCT_11);
	sCMissionManager.UpdateQuestState(user, EMQCT_47, realLevel);
	sCMissionManager.UpdateQuestState(user, EMQCT_48);
	user->UpdateZhenFaPetInfo(fabao->fpos);

	for (uint16 i = curLevel + 1; i <= realLevel; i++)
	{
		if (i == 50
			|| i == 80
			|| i == 100
			|| i == 120)
		{
			char buf[128];
			snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0234, user->GetName(), MakeColorString(fcfg->quality, fcfg->name).c_str(), i);
			SysInfoToAllUser(buf);
		}
	}
	return;
}

void CEquipManeger::JingLianFaBao(CUser * user, CNetMessage & msg)
{
	uint32 id;
	uint8 level;
	msg >> id >> level;
	FaBao* fabao = GetFaBao(id);
	if (fabao == NULL || sCItemCfgManager.IsFaBaoMaterial(fabao->id))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	CItemCfgManager& mgr = sCItemCfgManager;
	const uint8 maxLv = mgr.MaxFaBaoJlLevel();
	uint8 curLevel = fabao->GetYangChengLevel(EST_FBJINGLIAN);
	uint8 reallv = curLevel++;
	for (; curLevel != 0 && curLevel <= maxLv && curLevel <= level; curLevel++)
	{
		MultiCost* cost = mgr.GetFaBaoJlCost(curLevel);
		if (cost == NULL || cost->empty())
			break;
		if (!user->UseMultiCost(*cost))
			break;
		reallv = curLevel;
	}
	if (reallv == fabao->GetYangChengLevel(EST_FBJINGLIAN))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_TRANSFORM_1318, TIPS_FAILURE_COLOR);
		return;
	}
	fabao->ycLv[EST_FBJINGLIAN] = reallv;
	fabao->InitAttr();
	CheckQHDS(fabao->fpos, EST_FBJINGLIAN, user);
	msg << PRO_SUCCESS << reallv;
	WearEquipSuit* suit = GetWearEquipSuit(fabao->fpos);
	if (suit != NULL)
		suit->CalcAttr(*this);
	sCMissionManager.UpdateQuestState(user, EMQCT_49);
	user->UpdateZhenFaPetInfo(fabao->fpos);
	if (reallv % 5 == 0)
	{
		char buf[128];
		snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0235, user->GetName(), mgr.GetFaBaoColorName(fabao->id).c_str(), reallv);
		SysInfoToAllUser(buf);
	}
}

void CEquipManeger::GetQHDSMsg(CNetMessage& msg)
{
	uint8 pos;
	msg >> pos;
	WearEquipSuit* suit = GetWearEquipSuit(pos);
	if (suit == NULL)
		return;

	suit->MakeQHDSMsg(msg);
}

void CEquipManeger::CheckQHDS(uint8 pos, uint8 type, CUser* pUser/* = NULL*/)
{
	WearEquipSuit* suit = GetWearEquipSuit(pos);
	if (suit == NULL)
		return;
	CItemCfgManager& mgr = sCItemCfgManager;
	QHDSCfgMap* qmap = mgr.GetQHDSMap(type);
	if (qmap == NULL)
		return;
	uint16 minLv = 999;
	switch (type)
	{
	case 1:
	case 2:
	case 3:
	case 4:
	{
		for (size_t i = 1; i <= 4; i++)
		{
			uint32 eid = suit->wearEquips[i];
			CEquip* equip = GetEqiup(eid);
			if (equip == NULL)
				return;
			uint16 level = equip->GetYangChengLevel(type);
			if (level < minLv)
				minLv = level;
		}
	}
	break;

	case 5:
	case 6:
	{
		for (size_t i = 5; i <= 6; i++)
		{
			uint32 id = suit->wearEquips[i];
			FaBao* fb = GetFaBao(id);
			if (fb == NULL)
				return;
			uint16 level = fb->GetYangChengLevel(type);
			if (level < minLv)
				minLv = level;
		}
	}
	break;

	default:
		break;
	}
	QiangHuaDaShiCfg* cfg = mgr.GetQhdsCfg(qmap, minLv);
	if (cfg == NULL)
	{
		QHDSAttr tmp;
		tmp.curLv = 0;
		tmp.attrs.clear();
		suit->qhdsAttr[type] = tmp;
		return;
	}

	QHDSAttr* attr = suit->GetQHDSAttr(type);
	if (attr == NULL || attr->curLv != cfg->lv)
	{
		QHDSAttr tmp;
		tmp.curLv = cfg->lv;
		tmp.attrs = cfg->attrs;
		suit->qhdsAttr[type] = tmp;
		if (pUser != NULL)
		{
			CNetMessage msg;
			msg.SetType(PET_EQUIP_OPERATE);
			msg << (uint8)24 << pos << type << tmp.curLv;
			SingletonSocket::instance().SendMsg(pUser->GetSock(), msg);
		}
	}
}

void CEquipManeger::CheckEquipQHDS(uint8 pos, CUser* pUser/* = NULL*/)
{
	WearEquipSuit* suit = GetWearEquipSuit(pos);
	if (suit == NULL)
		return;
	CItemCfgManager& mgr = sCItemCfgManager;
	for (size_t i = 1; i <= 5; i++)
	{
		switch (i)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		{
			QHDSCfgMap* qmap = mgr.GetQHDSMap(i);
			if (qmap == NULL)
				continue;

			uint16 minLv = 999;
			for (size_t pi = 1; pi <= 4; pi++)
			{
				uint32 eid = suit->wearEquips[pi];
				uint16 level = 0;
				CEquip* equip = GetEqiup(eid);
				if (equip != NULL)
					level = equip->GetYangChengLevel(i);
				if (level < minLv)
					minLv = level;
			}

			QiangHuaDaShiCfg* cfg = mgr.GetQhdsCfg(qmap, minLv);
			if (cfg == NULL)
			{
				QHDSAttr tmp;
				tmp.curLv = 0;
				tmp.attrs.clear();
				suit->qhdsAttr[i] = tmp;
			}
			else
			{
				QHDSAttr* attr = suit->GetQHDSAttr(i);
				if (attr == NULL || attr->curLv != cfg->lv)
				{
					QHDSAttr tmp;
					tmp.curLv = cfg->lv;
					tmp.attrs = cfg->attrs;
					suit->qhdsAttr[i] = tmp;
				}
			}
		}
		break;
		}
	}
	if (pUser == NULL)
		return;
	CNetMessage msg;
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)26 << pos;
	suit->MakeQHDSMsg(msg);
	SingletonSocket::instance().SendMsg(pUser->GetSock(), msg);
}

void CEquipManeger::CheckFBQHDS(uint8 pos, CUser* pUser/* = NULL*/)
{
	WearEquipSuit* suit = GetWearEquipSuit(pos);
	if (suit == NULL)
		return;
	CItemCfgManager& mgr = sCItemCfgManager;
	for (size_t i = 5; i <= 6; i++)
	{
		QHDSCfgMap* qmap = mgr.GetQHDSMap(i);
		if (qmap == NULL)
			continue;

		uint16 minLv = 999;
		switch (i)
		{
		case 5:
		case 6:
		{
			for (size_t pi = 5; pi <= 6; pi++)
			{
				uint32 id = suit->wearEquips[pi];
				uint16 level = 0;
				FaBao* fb = GetFaBao(id);
				if (fb != NULL)
					level = fb->GetYangChengLevel(i);
				if (level < minLv)
					minLv = level;
			}
			QiangHuaDaShiCfg* cfg = mgr.GetQhdsCfg(qmap, minLv);
			if (cfg == NULL)
			{
				QHDSAttr tmp;
				tmp.curLv = 0;
				tmp.attrs.clear();
				suit->qhdsAttr[i] = tmp;
			}
			else
			{
				QHDSAttr* attr = suit->GetQHDSAttr(i);
				if (attr == NULL || attr->curLv != cfg->lv)
				{
					QHDSAttr tmp;
					tmp.curLv = cfg->lv;
					tmp.attrs = cfg->attrs;
					suit->qhdsAttr[i] = tmp;
				}
			}
			break;
		}
		break;
		}
	}
	if (pUser == NULL)
		return;
	CNetMessage msg;
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)27 << pos;
	suit->MakeQHDSMsg(msg, 2);
	SingletonSocket::instance().SendMsg(pUser->GetSock(), msg);
}

void CEquipManeger::FaBaoSouSuo(CUser* pUser, CNetMessage& msg)
{
	uint16 fid;
	uint16 sid;
	msg >> fid >> sid;
	if (pUser->GetItemNum(sid))
	{
		msg << PRO_ERROR;
		return;
	}
	if (!pUser->HaveBitSet(629))
	{
		fid = 1001;
		sid = 4701;
	}
	CItemCfgManager& mgr = sCItemCfgManager;
	FaBaoCfg* fcfg = mgr.GetFaBaoCfg(fid);
	ComposeIds* ids = mgr.GetFaBaoComposeIds(fid);
	uint16 ratio = mgr.GetFaBaoSouSuo(sid);
	if (fcfg == NULL || ids == NULL || ratio == 0)
	{
		msg << PRO_ERROR;
		return;
	}
	if (fcfg->quality > 3)
	{
		bool has = false;
		for (size_t i = 0; i < (*ids).size(); i++)
		{
			has = pUser->GetItemNum((*ids)[i]);
			if (has)
				break;
		}
		if (!has)
		{
			msg << PRO_ERROR;
			return;
		}
	}
	uint16 cnt = 0;
	msg << PRO_SUCCESS;
	uint16 pos = msg.GetDataLen();
	msg << m_faBaoCnt << cnt << m_lastCntTime;
	MultiAward awards;
	AwardManager& amgr = sAwardManager;
	if (!pUser->HaveBitSet(629))
	{
		// 引导搜索
		for (size_t i = 0; i < (*ids).size(); i++)
		{
			uint16 tmpId = (*ids)[i];
			SAwardData ad;
			ad.type = tmpId;
			ad.num = 1;
			MergeAwardData(awards, ad);
		}
		MakeMultiAwardMsg(awards, msg);
		if (m_faBaoCnt > 0)
			m_faBaoCnt -= 1;
		cnt = 1;
		pUser->SetBitSet(629);
	}
	else
	{
		while (m_faBaoCnt > 0)
		{
			--m_faBaoCnt;
			MultiAward tmp;
			amgr.GetActivityDrop(pUser, 9, 1, tmp);
			cnt++;
			uint16 res = Random(1, 100);
			if (res < ratio)
			{
				SAwardData ad;
				ad.type = sid;
				ad.num = 1;
				MergeAwardData(tmp, ad);
				MakeMultiAwardMsg(tmp, msg);
				MergeAwardList(awards, tmp);
				break;
			}
			MakeMultiAwardMsg(tmp, msg);
			MergeAwardList(awards, tmp);
		}
	}
	uint32 now = GetSysTime();
	if (m_lastCntTime == 0 && m_faBaoCnt < CItemCfgManager::CfgFBMaxCnt)
		m_lastCntTime = now;

	uint32 sec = m_lastCntTime > 0 && m_lastCntTime + CItemCfgManager::CfgFBAddSec > now
		? m_lastCntTime + CItemCfgManager::CfgFBAddSec - now : 0;
	msg.WriteData(pos, &m_faBaoCnt, sizeof(m_faBaoCnt));
	msg.WriteData(pos + 2, &cnt, sizeof(cnt));
	msg.WriteData(pos + 4, &sec, sizeof(sec));
	SendAndMakeAwardMsg(pUser, awards, msg);
	pUser->AddExtData16(ED16_71, cnt);
	sCMissionManager.UpdateQuestState(pUser, EMQCT_14, cnt);
}

void CEquipManeger::FaBaoAutoSouSuo(CUser* pUser, CNetMessage& msg)
{
	uint8 use;
	uint16 fid;
	msg >> use >> fid ;
	CItemCfgManager& mgr = sCItemCfgManager;
	FaBaoCfg* fcfg = mgr.GetFaBaoCfg(fid);
	ComposeIds* ids = mgr.GetFaBaoComposeIds(fid);
	if (fcfg == NULL || ids == NULL)
	{
		msg << PRO_ERROR;
		return;
	}

	if (fcfg->quality > 3)
	{
		bool has = false;
		for (size_t i = 0; i < (*ids).size(); i++)
		{
			has = pUser->GetItemNum((*ids)[i]);
			if (has)
				break;
		}
		if (!has)
		{
			msg << PRO_ERROR;
			return;
		}
	}
	uint16 cnt = 0;
	msg << PRO_SUCCESS;
	MultiAward awards;
	AwardManager& amgr = sAwardManager;
	static uint16 stoneId = 402;
	static uint8 addCnt = 0;
	if (addCnt == 0)
	{
		SItemTemplate* item = SingletonItemManager::instance().GetItem(stoneId);
		if (item != NULL && !item->subVec.empty())
			addCnt = item->subVec[0].second;
	}
	uint16 itemCnt = pUser->GetItemNum(stoneId);
	uint16 useCnt = 0;
	uint16 pos = msg.GetDataLen();
	msg << cnt;
	for (size_t i = 0; i < ids->size(); i++)
	{
		uint16 sid = (*ids)[i];
		if (pUser->GetItemNum(sid))
			continue;

		while (true)
		{
			// Refill only for a missing fragment immediately before its next roll.
			if (m_faBaoCnt == 0)
			{
				if (use != 1 || itemCnt == 0 || addCnt == 0)
					break;
				++useCnt;
				--itemCnt;
				m_faBaoCnt = addCnt;
			}
			MultiAward tmp;
			uint16 ratio = mgr.GetFaBaoSouSuo(sid);
			--m_faBaoCnt;
			amgr.GetActivityDrop(pUser, 9, 1, tmp);
			cnt++;
			uint16 res = Random(1, 100);
			if (res < ratio)
			{
				SAwardData ad;
				ad.type = sid;
				ad.num = 1;
				MergeAwardData(tmp, ad);
				MakeMultiAwardMsg(tmp, msg);
				MergeAwardList(awards, tmp);
				break;
			}
			MakeMultiAwardMsg(tmp, msg);
			MergeAwardList(awards, tmp);
		}
	}
	uint32 now = GetSysTime();
	if (m_lastCntTime == 0 && m_faBaoCnt < CItemCfgManager::CfgFBMaxCnt)
		m_lastCntTime = now;

	uint32 sec = m_lastCntTime > 0 && m_lastCntTime + CItemCfgManager::CfgFBAddSec > now
		? m_lastCntTime + CItemCfgManager::CfgFBAddSec - now : 0;
	msg.WriteData(pos, &cnt, sizeof(cnt));
	msg << m_faBaoCnt << sec << useCnt;
	if (useCnt > 0) pUser->DelPackageById(stoneId, useCnt);
	pUser->AddMultiAward(awards);
	pUser->AddExtData16(ED16_71, cnt);
	sCMissionManager.UpdateQuestState(pUser, EMQCT_14, cnt);
}

void CEquipManeger::FaBaoHeCheng(CUser* pUser, CNetMessage& msg)
{
	uint16 fid;
	msg >> fid;
	CItemCfgManager& mgr = sCItemCfgManager;
	ComposeCfg* hcCfg = mgr.GetComposeCfg(CPT_FABAO_HC, fid);
	if (hcCfg == NULL)
		return;
	FaBaoCfg* cfg = mgr.GetFaBaoCfg(hcCfg->tar.typeId);
	if (!cfg || m_allFaBao.size() >= 1000) { msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0175, TIPS_FAILURE_COLOR); return; }
	CGetDbConnect probe; CDatabaseSql* db = probe.GetDbConnect();
	if (!db) { msg << PRO_ERROR << "法宝数据读取失败，请重试"; return; }
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if (db->IsSqlite()) {
		tx.reset(new CUnityCurrencyEventTransaction(pUser));
		if (!tx->Ready() || !tx->IncludeInventory() || !tx->IncludeMissionEquip()) { msg << PRO_ERROR << "法宝数据同步失败，请重试"; return; }
	}

	if (tx ? !PayEquipCosts(pUser, hcCfg->costs) : !pUser->UseMultiCost(hcCfg->costs))
	{
		msg << PRO_ERROR << MakeStringColor(LANGUAGE_ZQX_0174, TIPS_FAILURE_COLOR);
		return;
	}

	if (!AddFaBao(pUser, hcCfg->tar.typeId)) { msg << PRO_ERROR << "法宝合成失败"; return; }
	if (tx && !tx->Commit("fabao_compose", EMQCT_34, 1, cfg->quality)) { msg << PRO_ERROR << "法宝合成保存失败，请重试"; return; }
	if (!tx)
		sCMissionManager.UpdateQuestState(pUser, EMQCT_34, 1, cfg->quality);
	char buf[256];
	const string faBaoName = GetFaBaoName(hcCfg->tar.typeId);
	snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0213, faBaoName.c_str());
	msg << PRO_SUCCESS << MakeStringColor(buf, TIPS_WARNING_COLOR);

	if (cfg != NULL && cfg->quality >= 5 && cfg->id != 617)
	{
		char buf[128];
		snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0233, pUser->GetName(), mgr.GetFaBaoColorName(fid).c_str());
		SysInfoToAllUser(buf);
	}
}

void CEquipManeger::AutoHeChengFaBao(CUser* pUser, CNetMessage& msg)
{
	CItemCfgManager& mgr = sCItemCfgManager;
	ComposeCfgMap* cmap = mgr.GetComposeCfgMap(CPT_FABAO_HC);
	if (cmap == NULL)
		return;
	CGetDbConnect probe; CDatabaseSql* db = probe.GetDbConnect();
	if (!db) { msg << PRO_ERROR << "法宝数据读取失败，请重试"; return; }
	std::unique_ptr<CUnityCurrencyEventTransaction> tx;
	if (db->IsSqlite()) {
		tx.reset(new CUnityCurrencyEventTransaction(pUser));
		if (!tx->Ready() || !tx->IncludeInventory() || !tx->IncludeMissionEquip()) { msg << PRO_ERROR << "法宝数据同步失败，请重试"; return; }
	}
	MultiAward awards;
	for (ComposeCfgMapIt it = cmap->begin(); it != cmap->end(); ++it)
	{
		ComposeCfg& cfg = it->second;
		SAwardData ad;
		ad.type = HDAT_FaBao;
		ad.typeId = cfg.tar.typeId;
		ad.num = 0;
		FaBaoCfg* fcfg = mgr.GetFaBaoCfg(ad.typeId);
		if (fcfg == NULL) continue;
		while (m_allFaBao.size() < 1000 && (tx ? PayEquipCosts(pUser, cfg.costs) : pUser->UseMultiCost(cfg.costs)))
		{
			if (!AddFaBao(pUser, ad.typeId)) { msg << PRO_ERROR << "法宝合成失败"; return; }
			ad.num++;
		}
		if (ad.num > 0)
		{
			awards.push_back(ad);
			if (tx) { if (!tx->Queue("fabao_compose", EMQCT_34, ad.num, fcfg->quality)) { msg << PRO_ERROR << "法宝事件保存失败，请重试"; return; } }
			else sCMissionManager.UpdateQuestState(pUser, EMQCT_34, ad.num, fcfg->quality);
		}
	}
	if (tx && !tx->Commit("fabao_compose_batch", 0, 0, 0)) { msg << PRO_ERROR << "法宝合成保存失败，请重试"; return; }
	for (const auto& award : awards) {
		FaBaoCfg* fcfg = mgr.GetFaBaoCfg(award.typeId);
		if (fcfg && fcfg->quality >= 5 && award.typeId != 617) {
			for (uint32 i = 0; i < award.num; ++i) {
				char buf[128];
				snprintf(buf, sizeof(buf), LANGUAGE_ZQX_0233, pUser->GetName(), mgr.GetFaBaoColorName(award.typeId).c_str());
				SysInfoToAllUser(buf);
			}
		}
	}
	msg << PRO_SUCCESS;
	MakeMultiAwardMsg(awards, msg);
}

namespace {
	// Both operations validate the entire batch against the current local save.
	// Only publish the new equipment list after the SQLite transaction commits.
	void DismantleEquipment(CUser* user, CNetMessage& msg, uint8 op, uint8 count)
	{
		auto reply = [&](uint8 error, MultiCost* rewards = nullptr) {
			msg.ReWrite();
			msg.SetType(PET_EQUIP_OPERATE);
			msg << op << (uint8)2 << error;
			if (rewards) MakeMultiCostMsg(*rewards, msg);
		};
		if (!count || count > 5) return reply(1);
		auto& mgr = user->GetPetEquipMgr();
		std::set<uint32> ids;
		MultiCost rewards;
		for (uint8 i = 0; i < count; ++i) {
			uint32 uid = 0;
			msg >> uid;
			CEquip* equip = mgr.GetEqiup(uid);
			if (!equip || !ids.insert(uid).second) return reply(1);
			if (equip->fpos || equip->affixLockMask || equip->pendingSlot) return reply(2);
			auto* cfg = sCItemCfgManager.GetComposeCfg(CPT_EQUIP_FJ, equip->id);
			if (!cfg || cfg->tar.type != HDAT_XingXiuJingHua || cfg->tar.num <= 0) return reply(3);
			MultiCost single;
			equip->GetChongSheng(single, 2);
			bool hasBase = false;
			for (auto& cost : single) {
				if (cost.costValue < 0) return reply(3);
				if (!cost.costValue) continue;
				if (cost.costType == cfg->tar.type && cost.costValue >= cfg->tar.num) hasBase = true;
				if (cost.costType >= HDAT_MONEY && cost.costType != HDAT_MONEY &&
					cost.costType != HDAT_XingXiuJingHua) return reply(3);
				for (const auto& total : rewards)
					if (total.costType == cost.costType && total.costValue > INT_MAX - cost.costValue) return reply(4);
				MergeSigleCost(rewards, cost);
			}
			if (!hasBase) return reply(3);
		}
		if (rewards.empty() || rewards.size() > 255) return reply(3);
		MultiAward items;
		int essence = 0;
		for (const auto& cost : rewards) {
			if (cost.costType == HDAT_XingXiuJingHua) {
				essence = cost.costValue;
				if (user->GetMaterial(cost.costType) > UINT_MAX - essence) return reply(4);
				continue;
			}
			if (cost.costType == HDAT_MONEY && user->GetMoney() > INT_MAX - cost.costValue) return reply(4);
			SAwardData award;
			award.type = cost.costType;
			award.num = cost.costValue;
			items.push_back(award);
		}
		if (op == 33) {
			CUnityCurrencyEventTransaction tx(user);
			if (!tx.Ready() || !tx.IncludeInventory() || !tx.IncludeMissionEquip() ||
				!tx.ApplyAwards(items, "装备分解")) return reply(4);
			for (auto uid : ids) mgr.GetPetEquips().erase(uid);
			user->AddEquipMoney(essence);
			if (!tx.Commit("equip.dismantle", 0, 0, 0)) return reply(4);
			user->SendUpdateMoney(HDAT_XingXiuJingHua);
		}
		reply(0, &rewards);
	}
}

void CEquipManeger::EChongShengChaXun(CUser* pUser, CNetMessage& msg)
{
	uint8 type;
	uint8 num;
	msg >> type >> num;
	if (type == 2) return DismantleEquipment(pUser, msg, 32, num);
	MultiCost costs;
	for (size_t i = 0; i < num; i++)
	{
		uint32 id;
		msg >> id;
		MultiCost tmp;
		CEquip* equip = GetEqiup(id);
		if (equip == NULL)
			return;

		equip->GetChongSheng(tmp, type);
		MergeMultiCost(costs, tmp);
	}
	
	msg.ReWrite();
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)32 << type;
	MakeMultiCostMsg(costs, msg);
}

void CEquipManeger::EChongSheng(CUser* pUser, CNetMessage& msg)
{
	uint8 type;
	uint8 num;
	msg >> type >> num;
	if (type == 2) return DismantleEquipment(pUser, msg, 33, num);
	MultiCost costs;

	if (type == 1 && pUser->GetTongBao() < 50 * num)
		return;
	for (size_t i = 0; i < num; i++)
	{
		uint32 id;
		msg >> id;
		MultiCost tmp;
		CEquip* equip = GetEqiup(id);
		if (equip == NULL)
			return;

		equip->GetChongSheng(tmp, type);
		MergeMultiCost(costs, tmp);
		DelEquip(pUser, id);
	}
	pUser->AddMultiCost(costs);
	if (type == 1)
	{
		pUser->SubMaterial(HDAT_YB, 50 * num);
		ItemCurrencyLog(pUser->GetRoleId(), MUT_EChongSheng, num, HDAT_YB, 50 * num, pUser->GetMaterial(HDAT_YB), MUT_EChongSheng);
	}
	msg.ReWrite();
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)33 << type;
	MakeMultiCostMsg(costs, msg);
}

void CEquipManeger::FChongShengChaXun(CUser* pUser, CNetMessage& msg)
{
	uint8 type;
	uint8 num;
	msg >> type >> num;
	if (type == 1 && pUser->GetTongBao() < 50 * num)
		return;
	MultiCost mergeCost;
	uint32 id;
	CItemCfgManager& mgr = sCItemCfgManager;
	for (size_t i = 0; i < num; i++)
	{
		msg >> id;
		FaBao* fabao = GetFaBao(id);
		if (fabao == NULL)
			return;
		ComposeCfg* cfg = mgr.GetComposeCfg(CPT_FABAO_FJ, fabao->id);
		if (cfg == NULL) continue;
		MultiCost costs;
		fabao->GetChongSheng(costs, type);
		MergeMultiCost(mergeCost, costs);
	}
	msg.ReWrite();
	msg.SetType(PET_EQUIP_OPERATE);
	msg << (uint8)34 << type;
	MakeMultiCostMsg(mergeCost, msg);
}

void CEquipManeger::FChongSheng(CUser* pUser, CNetMessage& msg)
{
	uint8 type;
	uint8 num;
	msg >> type >> num;
	if (type == 1 && pUser->GetTongBao() < 50 * num)
		return;
	MultiCost mergeCost;
	uint32 id;
	CItemCfgManager& mgr = sCItemCfgManager;
	for (size_t i = 0; i < num; i++)
	{
		msg >> id;
		FaBao* fabao = GetFaBao(id);
		if (fabao == NULL)
			return;
		MultiCost costs;
		fabao->GetChongSheng(costs, type);
		fabao->exp = 0;
		if (type == 2)
		{
			ComposeCfg* cfg = mgr.GetComposeCfg(CPT_FABAO_FJ, fabao->id);
			if (cfg == NULL) continue;
			DelFaBao(pUser, id);
		}
		else
		{
			fabao->ycLv.clear();
			UpdateFabao(pUser, fabao);
		}
		MergeMultiCost(mergeCost, costs);
	}
	pUser->SubMaterial(HDAT_BANG_YB, 50 * num);
	ItemCurrencyLog(pUser->GetRoleId(), MUT_FChongSheng, num, HDAT_YB, 50 * num, pUser->GetMaterial(HDAT_YB), MUT_FChongSheng);
	pUser->AddMultiCost(mergeCost);
}

void CEquipManeger::CheckCnt(CUser* pUser)
{
	uint32 now = GetSysTime();
	if (m_faBaoCnt >= CItemCfgManager::CfgFBMaxCnt)
		return;

	uint32 sec = now - m_lastCntTime;
	uint8 addCnt = sec / CItemCfgManager::CfgFBAddSec;
	m_faBaoCnt += addCnt;
	if (addCnt > 0)
		m_lastCntTime += addCnt * CItemCfgManager::CfgFBAddSec;
	if (m_faBaoCnt >= CItemCfgManager::CfgFBMaxCnt)
	{
		m_faBaoCnt = CItemCfgManager::CfgFBMaxCnt;
		m_lastCntTime = 0;
	}

	if (addCnt > 0)
		TrapSouSuoCnt(pUser);
}

void CEquipManeger::AddSouSuoCnt(CUser* pUser, uint16 cnt)
{
	m_faBaoCnt += cnt;
	if (m_faBaoCnt >= CItemCfgManager::CfgFBMaxCnt)
		m_lastCntTime = 0;
	TrapSouSuoCnt(pUser);
}

void CEquipManeger::TrapSouSuoCnt(CUser* pUser)
{
	CNetMessage trap;
	trap.SetType(PET_EQUIP_OPERATE);
	trap << (uint8)31;
	uint32 now = GetSystemTime();
	uint32 sec = 0;
	if (m_lastCntTime > 0)
		sec = m_lastCntTime + CItemCfgManager::CfgFBAddSec - now;
	trap << m_faBaoCnt << sec;
	SingletonSocket::instance().SendMsg(pUser->GetSock(), trap);
}

void CEquipManeger::ClearJingLian(CUser* pUser)
{
	for (EquipMapIt it = m_petEquips.begin(); it != m_petEquips.end(); ++it)
	{
		it->second.strongLevel[EST_JINGLIAN] = 0;
	}
	pUser->SubMaterial(610, pUser->GetMaterial(610));
	pUser->SubMaterial(611, pUser->GetMaterial(611));
	pUser->SubMaterial(612, pUser->GetMaterial(612));
	pUser->SubMaterial(613, pUser->GetMaterial(613));
}

#if _DEBUG
void CEquipManeger::QiangHuaAllEquip(CUser* pUser, uint8 type, uint8 lv)
{
	for (AllWearEquipSuitMapIt it = m_formationEquips.begin(); it != m_formationEquips.end(); ++it)
	{
		WearEquipSuit& wearEquips = it->second;
		FormationEquipMap& emap = wearEquips.wearEquips;
		for (FormationEquipMapIt eit = emap.begin(); eit != emap.end(); ++eit)
		{
			if (type < EST_FBQIANGHUA)
			{
				CEquip* equip = GetEqiup(eit->second);
				if (equip == NULL)
					continue;
				equip->strongLevel[type] = lv;
				equip->InitAttr();
				UpdateEquip(pUser, equip);
			}
			else
			{
				FaBao* fabao = GetFaBao(eit->second);
				if (fabao == NULL)
					continue;
				fabao->ycLv[type] = lv;
				fabao->InitAttr();
				UpdateFabao(pUser, fabao);
			}
		}
	}
}
#endif

uint8 CEquipManeger::GetYCLevelCnt(uint8 type, uint16 lv)
{
	uint8 cnt = 0;
	for (AllWearEquipSuitMapIt it = m_formationEquips.begin(); it != m_formationEquips.end(); ++it)
	{
		WearEquipSuit& wearEquips = it->second;
		FormationEquipMap& emap = wearEquips.wearEquips;
		for (FormationEquipMapIt eit = emap.begin(); eit != emap.end(); ++eit)
		{
			if (type < EST_FBQIANGHUA)
			{
				CEquip* equip = GetEqiup(eit->second);
				if (equip == NULL)
					continue;
				if (lv <= equip->GetYangChengLevel(type))
					cnt++;
			}
			else
			{
				FaBao* fabao = GetFaBao(eit->second);
				if (fabao == NULL)
					continue;
				if (lv <= fabao->GetYangChengLevel(type))
					cnt++;
			}
		}
	}
	return cnt;
}
