// Dedicated report assertions, after frozen combat baselines. No account or DB.
{
    auto expectReport=[](bool ok,const char* check) {
        if(!ok)throw std::runtime_error(std::string("battle report: ")+check);
    };
    fight.Clear();
    unit(1,15,0,10000);unit(2,23,0,10000);unit(enemy,23,0,1000);
    fight.m_fightTurn=1;
    fight.m_members[0].combatStrategy=4;
    fight.m_members[0].skill_list.emplace_back(role->regularSkillId,1);
    fight.m_members[0].skill_list.emplace_back(role->tacticSkillId,1);
    fight.m_members[0].unitAttr.mingzhongLv=10000;
    fight.m_members[0].unitAttr.attack=2000;
    fight.m_members[1].unitAttr.attack=1;
    fight.m_members[enemy-1].unitAttr.attack=1;
    fight.m_teamRage[0]=static_cast<int>(catalog.Rule("rage_max"));
    const int full=fight.GetTacticCost(1,*role);
    affix(2,47,2);affix(1,47,1);
    const int reduced=fight.GetTacticCost(1,*role);
    const int saved=full-reduced;
    expectReport(saved>0 && fight.GetUnitAISkillId(1)==role->tacticSkillId,"tactic selection");
    expectReport(fight.m_report.cues.empty(),"AI queries cannot spend or trigger");
    std::srand(1729);
    CNetMessage cast;
    fight.CalculateFight(cast);
    const auto& discount=fight.m_report.lines[0];
    expectReport(fight.m_report.units[1].tactics==1 && fight.m_report.units[1].firstTactic==2,"tactic committed");
    expectReport(discount.count==1 && discount.amount==static_cast<uint64>(saved) && fight.m_report.lines[1].count==0,"highest team discount only");
    const auto& cues=fight.m_report.cues;
    expectReport(cues.size()==1 && cues[0].round==2 && cues[0].actor==1 && discount.owner==2 &&
        cues[0].roundAction>0 && cues[0].roundAction<=static_cast<uint8>(cast.GetMsgData()->at(CNetMessage::GetHeadLen()+1)),
        "team discount linked to caster action in round two");
    CNetMessage extension;
    uint16 extensions=0;
    fight.AppendFightReport(extension,extensions);
    const auto& bytes=*extension.GetMsgData();
    expectReport(extensions==1 && bytes.at(CNetMessage::GetHeadLen()*2)==2 &&
        static_cast<uint8>(bytes.back())==cues[0].roundAction,"v2 action ordinal on wire");

    fight.Clear();unit(1,23,0,9000);unit(2,23,0,10000);unit(enemy,23,0,10000);
    affix(1,2,3);
    std::vector<int> shieldValues{2000,2000};
    fight.AddBuff(1,1,ESBUFF_Shield,2,&shieldValues);
    const auto& share=fight.m_report.lines[0];
    expectReport(share.count==1 && share.amount>0,"shield shared");
    expectReport(fight.m_report.cues.size()==1 && fight.m_report.cues.front().roundAction==0,
        "standalone shield does not borrow an earlier action");
    int loss=100,absorbed=0;
    fight.DecreaseHp(2,enemy,loss,absorbed);
    expectReport(absorbed==100 && share.secondary==100 && fight.m_report.units[2].absorbed==100,"shield absorption");
    int heal=-5000;fight.DecreaseHp(1,2,heal,absorbed);
    expectReport(fight.m_report.units[2].healed==1000,"exclude overheal");
    int lethal=15000;fight.DecreaseHp(1,enemy,lethal,absorbed);
    expectReport(fight.m_report.units[1].firstDown==1 && fight.m_report.units[enemy].kills==1,"death and kill");
    ++fight.m_fightTurn;
    int restore=-3000;fight.DecreaseHp(1,2,restore,absorbed);
    expectReport(fight.m_report.units[1].revivals==1 && fight.m_report.units[2].healed==1000,"revival separated");
    lethal=5000;fight.DecreaseHp(1,enemy,lethal,absorbed);
    expectReport(fight.m_report.units[1].firstDown==1 && fight.m_report.units[enemy].kills==2 &&
        fight.m_report.lives.size()==3 && fight.m_report.lives[1].kind==FightReport::Revived,"revive then second kill");
    fight.Clear();unit(1,23,0,10000);unit(enemy,23,0,10000);
    affix(1,17,3);affix(1,17,3);
    CombatData::Modifiers hit;
    fight.CombatEvent("before_attack",1,enemy,0,0,1,{},&hit);
    expectReport(fight.m_report.lines[0].count==0 && !fight.m_report.lines[1].active,"full HP and duplicate");
    fight.m_members[enemy-1].hp=2000;
    fight.CombatEvent("before_attack",1,enemy,0,0,1,{},&hit);
    const auto& hunt=fight.m_report.lines[0];
    expectReport(hunt.count==1 && hunt.amount==0 && fight.m_report.lines[1].count==0,"double bonus, one coverage, zero fabricated damage");
    std::cout<<"PASS report attribution: tactic, shields, healing, death, revive, duplicate and coverage"<<std::endl;
}
