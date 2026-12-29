// Included inside RunCombatDataRegression. Only the offline regression executable
// can opt into this sweep. All parties live in memory, without a CUser or a save.
if (const char* output = std::getenv("PROJECTX_COMBAT_MATRIX")) {
    std::ofstream log(output);
    if (!log || !sCItemCfgManager.InitEquipCfg()) return false;
    auto require = [&](bool ok, const char* why) {
        if (!ok) { log << "FAIL " << why << std::endl; throw std::runtime_error(why); }
    };
    auto table = [&](const char* name) {
        std::ifstream source(std::string("json/") + name + ".json", std::ios::binary);
        std::string body((std::istreambuf_iterator<char>(source)), {});
        auto ptr=std::make_unique<rapidjson::Document>();auto& doc=*ptr;
        doc.Parse(body.c_str());
        require(doc.IsArray() && doc.Size(), name);
        return ptr;
    };
    struct Rows {
        rapidjson::Document& source;
        rapidjson::Value* begin() { return source.Begin(); }
        rapidjson::Value* end() { return source.End(); }
    };
    auto rows=[](rapidjson::Document& d) { return Rows{d}; };
    const auto& rules = CombatData::Current();
    // Rebuild the member from the pet exactly as AddTmplNoLock does. Directly
    // pushing onto passive_skill would hide missing skill_basic bindings.
    auto bindPassives=[&](uint8 pos,const std::vector<SSkillData>& skills) {
        auto& actor=fight.m_members[pos-1];
        auto pet=boost::any_cast<SharePetPtr>(actor.memPtr);
        pet->basicAttr=actor.unitAttr;pet->hp=static_cast<int>(actor.hp);pet->level=actor.level;
        // Entry recalculates final attributes from the pre-battle base and ratio.
        auto& stats=pet->basicAttr;
        stats.attackBase=stats.attack;stats.maxHpBase=stats.maxHp;
        stats.wufangBase=stats.wufang;stats.fafangBase=stats.fafang;
        stats.attackRatio=stats.maxHpRatio=stats.wufangRatio=stats.fafangRatio=10000;
        pet->otherSkill=skills;
        const auto learned=actor.skill_list;
        fight.SetUnitBasicData(pos);
        require(actor.unitAttr.maxHp==stats.maxHp && actor.hp==pet->hp && actor.unitAttr.attack==stats.attack,"fixture stat drift");
        actor.skill_list=learned;
        require(actor.passive_skill.size()==skills.size(),"entry passive count");
    };
    auto equipPet=[&](uint8 pos,SSkillData skill) {
        bindPassives(pos,{skill});
        auto& actor=fight.m_members[pos-1];
        require(actor.passive_skill.size()==1 && actor.passive_skill[0].id==skill.id
            && actor.passive_skill[0].level==skill.level,"equipment passive lost at entry");
    };
    using Item = CombatData::WornItem;
    struct ArtifactRow { int rank, group, value; };
    std::map<int,ArtifactRow> arts{{0,{0,0,0}}};
    auto bindings = table("combat_artifact");
    for (auto& row : rows(*bindings)) {
        require(row["enabled"].GetInt()==1 && std::string(row["exclusive_group"].GetString())=="artifact_mechanism", "artifact contract");
        arts.emplace(row["id"].GetInt(), ArtifactRow{row["selection_rank"].GetInt(),row["effect_group"].GetInt(),row["value"].GetInt()});
    }
    auto fabao = table("fabao");
    int wearable=0;
    for (auto& row : rows(*fabao)) {
        bool use = row["equip"].GetInt()!=0;
        require(arts.count(row["id"].GetInt())==size_t(use), "artifact eligibility");
        wearable+=use;
    }
    require(arts.size()==wearable+1, "artifact bindings");
    auto relic = [](int slot,int id) {
        Item item; item.artifact=true; item.slot=slot; item.id=id; item.instance=id ? slot : 0;
        return item;
    };
    int pairs=0;
    for (auto& a : arts) for (auto& b : arts) {
        auto l=rules.Snapshot({relic(6,b.first),relic(5,a.first)});
        auto best=a.second.rank>=b.second.rank ? a : b;
        if (!best.first) require(l.artifacts.empty() && l.groups.empty(), "empty artifact slots");
        else require(l.artifacts.size()==1 && l.artifacts.at("artifact_mechanism")==best.first &&
            l.groups.size()==1 && l.groups.at(best.second.group)==best.second.value, "artifact collision");
        ++pairs;
    }
    log << "artifact_pairs " << pairs << std::endl;
    std::vector<Item> slots[4];
    for (auto& slot : slots) slot.emplace_back();
    auto gear=table("equip");
    auto sets=table("combat_set");
    std::map<std::pair<int,int>,std::vector<Item>> legal;
    int rolls=0,legacyBindings=0;
    for (auto& r : rows(*gear)) {
        Item it; it.id=r["id"].GetInt(); it.part=it.slot=r["part"].GetInt(); it.instance=it.slot; it.suit=r["suit"].GetInt();
        auto cfg=sCItemCfgManager.GetEquipCfg(it.id);
        require(cfg && cfg->quality==r["quality"].GetInt() && cfg->part==it.slot && cfg->suit==it.suit, "gear template");
        slots[it.slot-1].push_back(it);
        std::vector<int> pool;
        for (auto& e : sCItemCfgManager.GetEquipAffixCfgs()) {
            if (cfg->quality<e.second.qualityMin || !e.second.IsPartAllowed(it.slot)) continue;
            pool.push_back(e.first);
            // Keep every valid saved tier, including lower tiers from inheritance.
            const int cap = cfg->quality >= 6 ? 3 : cfg->quality == 5 ? 2 : 1;
            for(int tier=1;tier<=cap;++tier) {
                CEquip saved;
                saved.id=it.id;saved.uid=it.instance;
                saved.affixIds[0]=e.first;saved.tiers[0]=tier;
                saved.InitSpecialAffix();
                auto skill=saved.GetAffixSkill();
                const auto* passive=SingletonCSkillMgr::instance().GetSkillCfg(skill.id);
                require(passive && passive->type==ESKILL_Passive,"missing battle entry passive");
                require(skill.id==e.second.passiveSkillId && skill.level==tier,"legacy tier changed");
                fight.Clear();
                unit(1,10,0,10000);
                equipPet(1,skill);
                require(fight.GetAffixTier(1,e.first)==tier,"entry tier");
                ++legacyBindings;
            }
        }
        // Invert the seed mixer for one whole period of each part/quality pool.
        const unsigned period=pool.empty() ? 1 : unsigned(pool.size()*100);
        for (unsigned k=0;k<period;++k) {
            unsigned mixed=k^0x9e3779b9u;
            uint16 aff=0; uint8 tier=0;
            bool found=sCItemCfgManager.RollEquipAffix(it.slot,cfg->quality,mixed^(mixed>>16),aff,tier);
            require(found==!pool.empty(),"roll eligibility");
            ++rolls;
            if (!found) continue;
            const int v=k/pool.size();
            const int want=cfg->quality==7 ? (v<30?3:2) :
                cfg->quality==6 ? (v<5?3:v<55?2:1) : cfg->quality==5 && v<30 ? 2 : 1;
            require(aff==pool[k%pool.size()] && tier==want, "roll period");
            if (v==0 || (cfg->quality==7 && v==30) ||
                (cfg->quality==6 && (v==5 || v==55)) || (cfg->quality==5 && v==30))
                legal[{aff,tier}].push_back(it);
        }
    }
    log << "rolls " << rolls << " legal_affix_tiers " << legal.size() << std::endl;
    log << "legacy_bindings " << legacyBindings << std::endl;
    int outfits=0;
    for(auto a:slots[0]) for(auto b:slots[1]) for(auto c:slots[2]) for(auto d:slots[3]) {
        std::map<int,int> pieces,groups;
        for (auto it : {a,b,c,d}) if(it.suit) ++pieces[it.suit];
        for (auto& s : rows(*sets)) if(s["enabled"].GetInt() && pieces[s["suit_id"].GetInt()]>=s["pieces"].GetInt())
            groups.emplace(s["effect_group"].GetInt(),s["value"].GetInt());
        auto l=rules.Snapshot({d,c,b,a});
        require(l.groups==groups,"set bonus");
        for(auto& x:l.pieces) require(x.second==pieces[x.first],"set pieces");
        ++outfits;
    }
    log << "outfits " << outfits << std::endl;
    // Construct a minimal legacy blob using the production writer. The manager
    // restores slots, appends the extension on save and resolves duplicate passives.
    int pairChecks=0,duplicateChecks=0;
    using Pick=std::pair<int,int>;
    std::map<Pick,Item> candidates[4];
    for(const auto& entry:legal) for(const auto& item:entry.second)
        candidates[item.slot-1].emplace(entry.first,item);
    for(int a=0;a<4;++a) for(int b=a+1;b<4;++b) {
        uint8 raw[256]={2};uint32 offset=2;
        for(int part : {a,b}) {
            CEquip item; item.id=slots[part].back().id;item.uid=part+1;item.fpos=1;
            item.SaveData(raw,offset,sizeof raw);
        }
        std::string blob;
        require(::Compress(raw,offset+8,blob),"gear fixture encoding");
        CEquipManeger bag;
        bag.LoadData(&blob[0]);
        auto install=[&](int part,const Pick& key,const Item& worn) {
            auto* item=bag.GetEqiup(part+1);
            require(item!=nullptr,"worn instance");
            item->id=worn.id;item->affixIds[0]=key.first;item->tiers[0]=key.second;
            // Do not carry secondary rolls over from a previous combination.
            for (int i=1; i<3; ++i) { item->affixIds[i]=0; item->tiers[i]=0; }
            item->InitAttr();item->InitSpecialAffix();
        };
        for(auto& first:candidates[a]) for(auto& second:candidates[b]) {
            install(a,first.first,first.second);install(b,second.first,second.second);
            std::map<int,int> want;
            for (int part : {a,b}) {
                const auto* piece=bag.GetEqiup(part+1);
                const auto* model=sCItemCfgManager.GetEquipCfg(piece->id);
                const auto& requested=part==a ? first.first : second.first;
                require(piece->affixIds[0]==requested.first && piece->tiers[0]==requested.second,"focus rerolled");
                const int n=model->quality==7 ? 3 : model->quality==6 ? 2 : 1;
                std::set<int> seen;
                for (int i=0;i<n;++i) {
                    auto* line=sCItemCfgManager.GetEquipAffixCfg(piece->affixIds[i]);
                    require(line && line->IsPartAllowed(part+1) && model->quality>=line->qualityMin
                        && seen.insert(piece->affixIds[i]).second && piece->tiers[i]>0 && piece->tiers[i]<=3-i,"secondary slot");
                    auto& rank=want[line->passiveSkillId];
                    rank=std::max(rank,int(piece->tiers[i]));
                }
            }
            auto verify=[&](CEquipManeger& source) {
                std::vector<SSkillData> actual;
                source.GetSuitSkills(1,actual);
                for(auto& w:want) {
                    int found=0;
                    for(auto& s:actual) if(s.id==w.first) {++found;require(s.level==w.second,"passive tier");}
                    require(found==1,"duplicate or missing passive");
                }
            };
            verify(bag);++pairChecks;
            if(first.first.first==second.first.first) {
                bag.SaveData(blob);
                require(!blob.empty(),"extended equipment save");
                CEquipManeger restored;
                restored.LoadData(&blob[0]);verify(restored);
                ++duplicateChecks;
            }
        }
    }
    log<<"gear_pairs "<<pairChecks<<" duplicate_reloads "<<duplicateChecks<<std::endl;

    // Pin the critical boundaries independently of the condition parser.
    auto expect=[&](int id,CombatData::Values facts,int rage=100,bool regular=true,bool tactic=true) {
        for(auto name:{"regular_heals","regular_revives","tactic_heals","tactic_revives",
            "regular_targets","tactic_targets","allies_dead","allies_low","lowest_ally_protected",
            "enemies_untaunted","highest_enemy_controlled","highest_enemy_resistance_down",
            "highest_enemy_boss","enemy_exposed","enemy_dots"}) facts.emplace(name,0);
        for(auto name:{"lowest_ally_hp_bp","source_hp_bp","lowest_enemy_hp_bp"}) facts.emplace(name,10000);
        auto chosen=rules.ChooseStrategy(id/100,rage,50,facts,[&](const std::string& choice) {
            return choice=="normal" || (choice=="tactic" ? tactic : regular);
        });
        if(!chosen || chosen->id!=id) log<<"expected "<<id<<" saw "<<(chosen?chosen->id:0)<<std::endl;
        require(chosen && chosen->id==id,"strategy priority");
        log<<"rule "<<id<<" "<<rage<<"\n";
    };
    expect(101,{{"tactic_revives",1},{"allies_dead",1}},50);
    expect(102,{{"regular_revives",1},{"allies_dead",1}});
    expect(103,{{"tactic_heals",1},{"lowest_ally_hp_bp",3499}},50);
    expect(104,{{"regular_heals",1},{"lowest_ally_hp_bp",3499}});
    expect(105,{{"tactic_heals",1},{"lowest_ally_hp_bp",3500},{"tactic_targets",2},{"allies_low",2}},90);
    expect(106,{{"regular_heals",1},{"lowest_ally_hp_bp",3500},{"regular_targets",2},{"allies_low",2}});
    expect(201,{{"lowest_ally_hp_bp",4999},{"lowest_ally_protected",0}},80);
    expect(202,{{"lowest_ally_hp_bp",5000},{"source_hp_bp",3999}});
    expect(203,{{"lowest_ally_protected",1},{"source_hp_bp",4000},{"enemies_untaunted",2}});
    expect(301,{{"highest_enemy_controlled",0},{"highest_enemy_resistance_down",0}});
    expect(302,{{"highest_enemy_controlled",1},{"highest_enemy_boss",1}});
    expect(303,{{"highest_enemy_resistance_down",1}});
    expect(304,{{"highest_enemy_controlled",1},{"highest_enemy_resistance_down",1},{"highest_enemy_boss",1}});
    expect(401,{{"lowest_enemy_hp_bp",3499}},70);
    expect(402,{{"lowest_enemy_hp_bp",3500},{"enemy_exposed",1}});
    expect(501,{{"enemy_dots",3}},70);
    for(int i=1;i<=5;++i) {
        expect(100*i+90,{{"highest_enemy_controlled",1}},0);
        expect(100*i+99,{},0,false,false);
    }
    expect(190,{{"tactic_heals",1},{"lowest_ally_hp_bp",3499}},49);
    expect(290,{{"lowest_ally_hp_bp",4999}},79);
    expect(390,{{"highest_enemy_resistance_down",1}},79);
    expect(490,{{"lowest_enemy_hp_bp",3499}},69);
    expect(590,{{"enemy_dots",3}},69);
    std::vector<int> heroes;
    auto roster=table("hero");
    for (auto& r : rows(*roster)) if(r["id"].GetInt()) heroes.push_back(r["id"].GetInt());
    require(!heroes.empty(),"heroes");
    const uint8 opponent=GROUP2_BEGIN+1;
    const int cap=static_cast<int>(rules.Rule("rage_max"));
    auto prepare=[&](int hero,int strategy,int rage) {
        fight.Clear();
        fight.m_fightTurn=1;
        unit(1,hero,0,9500);unit(2,23,0,2700);unit(3,23,0,4500);
        unit(opponent,23,0,3100);unit(opponent+1,23,0,9000);
        for(auto& m:fight.m_members) { m.unitAttr.attack=1100; m.unitAttr.wufang=150; }
        auto& actor=fight.m_members[0];
        actor.combatStrategy=strategy;
        auto* cfg=SingletonCSkillMgr::instance().GetHeroSkillRoleCfg(hero);
        require(cfg!=nullptr,"hero role");
        actor.skill_list.emplace_back(cfg->regularSkillId,1);
        actor.skill_list.emplace_back(cfg->tacticSkillId,1);
        fight.m_teamRage[0]=rage;
        return cfg;
    };
    auto validate=[&]() {
        for(uint8 p : {uint8(1),uint8(2),uint8(3),opponent,uint8(opponent+1)}) {
            require(fight.GetHp(p)>=0 && fight.GetHp(p)<=fight.GetMaxHp(p),"hp range");
            require(fight.GetTeamRage(p)>=0 && fight.GetTeamRage(p)<=cap,"rage range");
        }
    };
    // One permutation of the roster per pass, with wraparound for the final team.
    // Every hero faces each rollable affix/tier under every strategy. Teammates,
    // gear and artifact ranks rotate independently of the combat RNG.
    if (std::getenv("PROJECTX_COMBAT_CROSS")) {
        std::vector<Pick> variants;
        for(const auto& p:legal) variants.push_back(p.first);
        std::vector<int> relics;
        for(const auto& p:arts) relics.push_back(p.first);
        const int count=static_cast<int>(heroes.size());
        require(count>=5 && !variants.empty(),"cross roster");
        unsigned seed=271828;
        auto draw=[&](unsigned n) {
            seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;
            return seed%n;
        };
        std::vector<int> order;
        for(int i=0;i<count;++i) order.push_back(i);
        int battles=0;
        for(int pass=0;pass<6*int(variants.size());++pass) {
            for(int i=count-1;i>0;--i) std::swap(order[i],order[draw(i+1)]);
            for(int start=0;start<count;start+=5) {
                fight.Clear();
                fight.m_fightTurn=1;
                std::srand(1729+battles);
                int initial[]={0,29,40,49,50,60,70,80,90,cap};
                const int rage=initial[draw(10)];
                log<<"team "<<battles<<" "<<rage<<"\n";
                int ids[5],strategies[5],cast[5]={};
                for(int i=0;i<5;++i) {
                    int index=order[(start+i)%count];
                    int hero=ids[i]=heroes[index];
                    int strategy=strategies[i]=(pass+index)%6;
                    auto key=variants[(pass/6+37*index)%variants.size()];
                    const auto& choices=legal.at(key);
                    auto focus=choices[draw(unsigned(choices.size()))];
                    const auto* role=SingletonCSkillMgr::instance().GetHeroSkillRoleCfg(hero);
                    require(role!=nullptr,"cross role");
                    unit(i+1,hero,0,i==battles%5 ? 2800 : 9500);
                    auto& actor=fight.m_members[i];
                    actor.combatStrategy=strategy;
                    actor.skill_list.emplace_back(role->regularSkillId,1);
                    actor.skill_list.emplace_back(role->tacticSkillId,1);
                    std::vector<Item> kit;
                    std::vector<SSkillData> passives;
                    std::map<int,int> tiers,pieces,groups;
                    int split=draw(3)==0 ? int(draw(11)) : focus.suit;
                    log<<"member "<<i+1<<" "<<hero<<" "<<strategy<<" "<<key.first<<" "<<key.second;
                    for(int part=1;part<=4;++part) {
                        int suit=(part-1)/2==(focus.part-1)/2 ? focus.suit : split;
                        auto& pool=slots[part-1];
                        auto fit=std::find_if(pool.begin()+1,pool.end(),[&](const Item& x){return x.suit==suit;});
                        require(fit!=pool.end(),"cross kit");
                        Item worn=part==focus.part ? focus : *fit;
                        kit.push_back(worn);
                        if(worn.suit) ++pieces[worn.suit];
                        uint16 id=0; uint8 tier=0;
                        if(part==focus.part) { id=key.first;tier=key.second; }
                        else {
                            auto info=sCItemCfgManager.GetEquipCfg(worn.id);
                            // Low-quality pools can contain just the focus type.
                            // Allow duplicates that preserve the intended highest tier.
                            for(int retry=0;retry<1024;++retry) {
                                if(!sCItemCfgManager.RollEquipAffix(part,info->quality,draw(0x7fffffffu)+1,id,tier)) break;
                                if(id!=key.first || tier<=key.second) break;
                            }
                        }
                        if(id) tiers[id]=std::max(tiers[id],int(tier));
                        log<<" "<<worn.id<<" "<<int(id)<<" "<<int(tier);
                    }
                    for(auto& t:tiers) passives.emplace_back(sCItemCfgManager.GetEquipAffixCfg(t.first)->passiveSkillId,t.second);
                    bindPassives(i+1,passives);
                    for(auto& t:tiers) require(fight.GetAffixTier(i+1,t.first)==t.second,"cross tier");
                    require(tiers.at(key.first)==key.second,"cross focus");
                    int winner=relics[(pass/6+13*index+strategy*7)%relics.size()];
                    int second=relics[draw(unsigned(relics.size()))];
                    if(!winner || second==winner || arts.at(second).rank>arts.at(winner).rank) second=0;
                    bool swap=arts.at(second).rank<arts.at(winner).rank && draw(2);
                    int left=swap ? second : winner,right=swap ? winner : second;
                    kit.push_back(relic(5,left));kit.push_back(relic(6,right));
                    log<<" "<<left<<" "<<right<<" "<<winner<<"\n";
                    actor.combatLoadout=rules.Snapshot(kit);
                    for(auto& s:rows(*sets)) if(s["enabled"].GetInt() && pieces[s["suit_id"].GetInt()]>=s["pieces"].GetInt())
                        groups.emplace(s["effect_group"].GetInt(),s["value"].GetInt());
                    if(winner) groups.emplace(arts.at(winner).group,arts.at(winner).value);
                    auto& chosen=actor.combatLoadout.artifacts;
                    require(actor.combatLoadout.groups==groups && (winner ? chosen.at("artifact_mechanism")==winner : chosen.empty()),"cross effects");
                }
                for(int j=0;j<5;++j) unit(opponent+j,23,0,j==0?2900:10000);
                for(auto& m:fight.m_members) {m.unitAttr.attack=650;m.unitAttr.wufang=120;}
                fight.m_teamRage[0]=rage;
                fight.m_combatObserver=[&](uint8 pos,const char* event,int skill,int) {
                    if(pos>=1 && pos<=5 && std::string(event)=="skill_cast") cast[pos-1]=skill;
                };
                CNetMessage replay;
                fight.CalculateFight(replay);
                fight.m_combatObserver={};
                validate();
                log<<"round "<<fight.GetTeamRage(1)<<" "<<replay.GetDataLen();
                require(replay.GetDataLen()>2,"cross replay");
                for(int i=0;i<5;++i) {
                    auto& actor=fight.m_members[i];
                    const auto* role=SingletonCSkillMgr::instance().GetHeroSkillRoleCfg(ids[i]);
                    log<<" "<<actor.para<<" "<<cast[i]<<" "<<fight.GetHp(i+1);
                    require(actor.combatActionIndex>0 && actor.combatStrategy==strategies[i],"cross action");
                    require(!actor.para || actor.para==role->regularSkillId || actor.para==role->tacticSkillId,"cross skill");
                    require(actor.para==cast[i],"cross cast");
                    require(fight.GetHp(i+1)>=0 && fight.GetHp(i+1)<=fight.GetMaxHp(i+1),"cross hp");
                }
                log<<"\n";
                if(++battles%100==0) log.flush();
            }
        }
        log<<"cross "<<battles<<std::endl;
        return log.good();
    }
    // One full shared-rage round for every five-position strategy assignment.
    // Each slot wears a real set plus two competing artifacts and a legal affix.
    if (std::getenv("PROJECTX_COMBAT_SQUADS")) {
        const int party[]={10,12,13,65,69};
        const int passives[]={5,4,28,35,19};
        const int artifacts[]={1402,1401,1408,1409,1405};
        for(int code=0;code<7776;++code) {
            std::srand(1729);
            fight.Clear();
            fight.m_fightTurn=1;
            int index=code;
            for(int i=0;i<5;++i) {
                unit(i+1,party[i],0,i==1?2800:9500);
                auto& actor=fight.m_members[i];
                actor.combatStrategy=index%6;index/=6;
                const auto* role=SingletonCSkillMgr::instance().GetHeroSkillRoleCfg(party[i]);
                require(role!=nullptr,"squad hero");
                actor.skill_list.emplace_back(role->regularSkillId,1);
                actor.skill_list.emplace_back(role->tacticSkillId,1);
                auto* aff=sCItemCfgManager.GetEquipAffixCfg(passives[i]);
                require(aff && aff->IsPartAllowed(4),"squad affix");
                equipPet(i+1,SSkillData(aff->passiveSkillId,3));
                std::vector<Item> items{relic(5,artifacts[i]),relic(6,1001+i)};
                for(auto& slot:slots) for(auto it:slot)
                    if(it.suit==(i==0?10:9)) items.push_back(it);
                actor.combatLoadout=rules.Snapshot(items);
                require(actor.combatLoadout.groups.size()==3,"squad gear");
            }
            unit(opponent,23,0,2900);
            unit(opponent+1,23,0,10000);
            unit(opponent+2,23,0,10000);
            for(auto& m:fight.m_members) {m.unitAttr.attack=650;m.unitAttr.wufang=120;}
            fight.m_teamRage[0]=cap;
            int cast[5]={},remaining[5]={};
            fight.m_combatObserver=[&](uint8 pos,const char* event,int skill,int) {
                if(pos>=1 && pos<=5 && std::string(event)=="skill_cast") {
                    cast[pos-1]=skill;
                    remaining[pos-1]=fight.GetTeamRage(pos);
                }
            };
            CNetMessage replay;
            fight.CalculateFight(replay);
            fight.m_combatObserver={};
            validate();
            log<<"squad "<<code<<" "<<fight.GetTeamRage(1)<<" "<<replay.GetDataLen();
            index=code;
            for(int i=0;i<5;++i) {
                auto& actor=fight.m_members[i];
                auto* role=SingletonCSkillMgr::instance().GetHeroSkillRoleCfg(party[i]);
                require(actor.combatActionIndex>0 && actor.combatStrategy==index%6,"missing squad action");
                require(actor.para==0 || actor.para==role->regularSkillId || actor.para==role->tacticSkillId,"squad skill");
                require(actor.para==cast[i],"squad cast did not resolve");
                require(fight.GetHp(i+1)>=0 && fight.GetHp(i+1)<=fight.GetMaxHp(i+1),"squad hp");
                index/=6;
                log<<" "<<actor.para<<" "<<remaining[i];
            }
            log<<"\n";
            if(code%100==0) log.flush();
        }
        log<<"squads 7776"<<std::endl;
        return log.good();
    }
    int boundaries=0,turns=0;
    for(int hero:heroes) for(int strategy=0;strategy<6;++strategy) {
        log<<"hero "<<hero<<" "<<strategy<<std::endl;
        auto role=prepare(hero,strategy,0);
        const int cost=fight.GetTacticCost(1,*role);
        for(int rage : {0,cost-1,cost,cost+19,cost+20,cost+29,cost+30,cost+39,cost+40,cap}) {
            if(rage<0 || rage>cap) continue;
            for(int mask=0;mask<4;++mask) {
                prepare(hero,strategy,rage);
                auto& actor=fight.m_members[0];
                actor.skill_list[0].leftCD=mask&1;
                actor.skill_list[1].leftCD=(mask>>1)&1;
                uint16 picked=fight.GetUnitAISkillId(1);
                require(!picked || picked==role->regularSkillId || picked==role->tacticSkillId,"unknown skill");
                if(picked==role->regularSkillId) require(!(mask&1),"regular cooldown");
                if(picked==role->tacticSkillId) require(!(mask&2) && rage>=cost,"tactic cooldown or cost");
                require(fight.GetTeamRage(1)==rage,"selection spent rage");
                ++boundaries;
            }
        }
        for(int r : {0,cap}) {
            prepare(hero,strategy,r);
            CNetMessage replay;
            fight.CalculateFight(replay);
            auto& actor=fight.m_members[0];
            require(actor.combatActionIndex>0 && replay.GetDataLen()>2,"missing turn");
            require(!actor.para || actor.para==role->regularSkillId || actor.para==role->tacticSkillId,"turn skill");
            validate();
            log<<"turn "<<hero<<" "<<strategy<<" "<<r<<" "<<actor.para<<" "<<fight.GetTeamRage(1)<<" "<<replay.GetDataLen()<<std::endl;
            ++turns;
        }
    }
    log<<"boundaries "<<boundaries<<" turns "<<turns<<std::endl;
    int cases=0,failed=0;
    for(const auto& option:legal) {
        int aff=option.first.first, tier=option.first.second;
        auto cfg=sCItemCfgManager.GetEquipAffixCfg(aff);
        log<<"affix "<<aff<<" "<<tier<<" "<<cases<<std::endl;
        for(const auto& fb:arts) for(int strategy=0;strategy<6;++strategy) {
            const auto& options=option.second;
            auto worn=options[(cases/6+strategy)%options.size()];
            int hero=heroes[(cases/6+strategy+aff)%heroes.size()];
            auto role=prepare(hero,strategy,cap);
            auto& actor=fight.m_members[0];
            CEquip piece;
            piece.id=worn.id;piece.uid=101;piece.affixIds[0]=aff;piece.tiers[0]=tier;
            piece.InitSpecialAffix();
            equipPet(1,piece.GetAffixSkill());
            require(fight.GetAffixTier(1,aff)==tier && fight.GetAffixValue(1,aff,1)==cfg->GetValue1(tier)
                && fight.GetAffixValue(1,aff,2)==cfg->GetValue2(tier),"affix binding");
            actor.combatLoadout=rules.Snapshot({worn,relic(5,fb.first)});
            if(fb.first) require(actor.combatLoadout.groups.at(fb.second.group)==fb.second.value,"joint loadout");
            uint8 action=EOTNone,target=0; int skill=0;
            fight.GetOption(1,action,skill,target);
            require(action==EOTSkill || action==EOTNormal,"no action");
            require(!skill || skill==role->regularSkillId || skill==role->tacticSkillId,"wrong cast");
            int success=action==EOTSkill ? fight.SkillButtle(1,skill) : fight.NormalButtle(1,target);
            validate();
            if(!success) ++failed;
            log<<"cast "<<aff<<" "<<tier<<" "<<worn.id<<" "<<fb.first<<" "<<hero<<" "<<strategy
               <<" "<<skill<<" "<<success<<" "<<fight.GetHp(opponent)<<" "<<fight.GetHp(2)<<"\n";
            ++cases;
        }
    }
    // Exercise each id in all three physical slots with real, legal companion lines.
    // Bind the entire piece through SetUnitBasicData before reading combat values.
    int multi=0;
    for (auto& entry:sCItemCfgManager.GetEquipAffixCfgs()) {
        const auto& line=entry.second;
        int templateId=0;
        for(auto& slot:slots) for(auto& worn:slot) {
            if (!worn.id || !line.IsPartAllowed(worn.slot)) continue;
            if (sCItemCfgManager.GetEquipCfg(worn.id)->quality==7) templateId=worn.id;
        }
        require(templateId!=0,"no legal gold equipment");
        for(int i=0;i<3;++i) {
            CEquip item; item.uid=101; item.id=templateId;
            item.affixIds[i]=entry.first;item.tiers[i]=3-i;
            item.InitSpecialAffix();
            require(item.affixIds[i]==entry.first && item.tiers[i]==3-i,"slot changed");
            std::vector<SSkillData> skills;
            for(int j=0;j<3;++j) skills.push_back(item.GetAffixSkill(j));
            prepare(10,0,0);
            bindPassives(1,skills);
            for(int j=0;j<3;++j) {
                const auto* cfg=sCItemCfgManager.GetEquipAffixCfg(item.affixIds[j]);
                require(cfg && fight.GetAffixTier(1,item.affixIds[j])==item.tiers[j]
                    && fight.GetAffixValue(1,item.affixIds[j],1)==cfg->GetValue1(item.tiers[j])
                    && fight.GetAffixValue(1,item.affixIds[j],2)==cfg->GetValue2(item.tiers[j]),"three-line battle binding");
            }
            CNetMessage replay;
            fight.CalculateFight(replay);
            require(fight.m_members[0].combatActionIndex>0 && replay.GetDataLen()>2,"missing three-line turn");
            validate();
            log<<"slot "<<entry.first<<" "<<i+1<<" "<<3-i<<" "<<templateId<<" "
               <<fight.GetTeamRage(1)<<" "<<fight.GetHp(opponent)<<" "<<replay.GetDataLen()<<"\n";
            ++multi;
        }
    }
    log<<"slot_bindings "<<multi<<std::endl;
    // Same combatants, same seed, different ranks in each slot of one bracer.
    auto baselineRole=prepare(10,0,0);
    const int baseCost=fight.GetTacticCost(1,*baselineRole);
    for(int count=0;count<=3;++count) {
        auto role=prepare(10,0,0);
        CEquip item;item.id=1504;item.uid=101;
        std::vector<SSkillData> skills;
        const uint16 ids[]={45,47,46};
        for(int i=0;i<count;++i) {
            item.affixIds[i]=ids[i];item.tiers[i]=3-i;
            skills.push_back(item.GetAffixSkill(i));
        }
        bindPassives(1,skills);
        std::srand(1729);
        fight.InitTeamRageFromAffixes();
        int opening=fight.GetTeamRage(1), cost=fight.GetTacticCost(1,*role);
        fight.CombatEvent("after_regular",1,1,role->regularSkillId,0,1,{});
        int gain=fight.GetTeamRage(1)-opening;
        fight.CombatEvent("after_regular",1,1,role->regularSkillId,0,1,{});
        log<<"bracer "<<count<<" "<<opening<<" "<<cost<<" "<<gain<<" "<<fight.GetTeamRage(1)<<std::endl;
        require(opening==(count>0?12:0),"bracer opening");
        require(cost==baseCost-(count>1?9:0),"bracer cost");
        require(gain==(count>2?2:0) && fight.GetTeamRage(1)==opening+gain,"bracer per-turn limit");
    }
    log<<"complete "<<cases<<" zero_results "<<failed<<std::endl;
    return log.good() && failed==0;
}
