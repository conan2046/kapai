using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    // Suggestions group existing effects. They never grant skill tags, bonuses or drops.
    public sealed class BattleBuildGuide
    {
        public readonly string Name, Note;
        public readonly int[] Lines;
        private BattleBuildGuide(string name, string note, params int[] lines)
        {
            Name=name; Note=note; Lines=lines;
        }

        public static readonly IReadOnlyList<BattleBuildGuide> All = new[] {
            new BattleBuildGuide("护盾反击","护盾提供生存保障，反击需另有来源。仅穿戴这些词条不会获得反击能力。",3,13,1),
            new BattleBuildGuide("击杀追击","优先收割残血目标。有追加攻击时再选追击专注，反击和重复施法不算追加攻击。",17,22,56),
            new BattleBuildGuide("战意循环","先声与节用各取全队最高效果。战法未解锁时，先看常规技是否可用。",45,47,46),
            new BattleBuildGuide("破盾易伤","先手破盾，队友跟进输出。护盾到期或被驱散时，碎盾回响不会触发。",25,26,28),
            new BattleBuildGuide("灼烧","焚焰催发保留灼烧，燃尽爆发消耗灼烧。按持续输出或爆发需求选其一。",34,64,65),
            new BattleBuildGuide("流血","队友可先施加流血。以毒养毒需要自身的持续伤害实际扣血，护盾吸收量不计。",55,35,36),
            new BattleBuildGuide("净化增伤","净化作用于友方减益。驱散敌方增益不能代替净化。先声可作为开局战意备选。",50,7,45)
        };

        public string Condition(int index) => Lines[0]==50 && index==2 ? "替代选择，开场提供战意" : Lines[index] switch
        {
            3 => "需自身或队友施盾", 13 => "需反击能力", 1 => "替代选择，需自己施盾",
            17 => "需目标生命低于 30%", 22 => "需命中追加攻击", 56 => "替代选择，需主攻击击杀",
            45 => "开场生效，全队取最高", 47 => "需战法有可节省的战意", 46 => "替代选择，需释放常规技",
            25 => "需目标持盾", 26 => "需亲自破盾", 28 => "替代选择，需破盾或驱散",
            34 => "需自身灼烧被移除", 64 => "技能命中，保留自身灼烧", 65 => "替代选择，消耗自身灼烧",
            55 => "需主攻命中流血目标", 35 => "需中毒、灼烧或流血", 36 => "替代选择，需持续伤害扣血",
            50 => "需自身净化友方减益", 7 => "净化后保护原目标",
            _ => "条件待确认"
        };

        public string Guidance(int hero, IReadOnlyDictionary<int, AffixSource> team)
        {
            if (team==null || !team.TryGetValue(hero,out var own)) return "未取得当前神将的技能资料。";
            switch (Lines[0])
            {
                case 3:
                    bool shield = (own & AffixSource.SelfShield)!=0 ||
                        team.Any(x=>x.Key!=hero && (x.Value & AffixSource.AllyShield)!=0);
                    if (!shield) return "当前阵容尚未确认护盾来源，先看队友能否为这位神将施盾。";
                    return (own & AffixSource.Counter)==0 ? "有护盾来源。反击能力待确认，可先从护盾词条入手。" :
                        "有护盾和反击来源，还需实际承伤并触发反击。";
                case 17:
                    return (own & AffixSource.Extra)==0 ? "追加攻击来源待确认。优先看猎命，能主攻击杀时再考虑斩敌回意。" :
                        "有追加攻击来源。先看是否能命中残血目标。";
                case 25:
                    return "先看敌方是否会施盾，再看谁能赶在护盾消失前出手。";
                case 34:
                    return (own&AffixSource.Burn)!=0 ? "有灼烧来源。先施加灼烧，再用技能命中同一目标。" :
                        "尚未确认自身灼烧来源。仅有队友施加的灼烧无法满足催发和燃尽条件。";
                case 55:
                    return (own&AffixSource.Bleed)!=0 ? "自身有流血来源，主攻击命中流血目标可回意。" :
                        team.Any(x=>(x.Value&AffixSource.Bleed)!=0) ? "队友有流血来源，留意双方的出手顺序。" :
                        "尚未确认流血来源。有毒或灼烧时仍可考虑病入膏肓。";
                case 50:
                    return (own&AffixSource.Cleanse)!=0 ? "有净化来源。需成功移除友方减益，空放净化无法增伤。" :
                        "尚未确认自身净化能力。队友净化不能触发这位神将的净秽锋芒。";
                default:
                    return "查看战报中的战法次数。战意已满或消耗已到下限时，回意与节省效果可能有限。";
            }
        }
    }

    public sealed class BuildCandidate
    {
        public readonly HeroEquipmentRecord Gear, Worn;
        public readonly HeroEquipmentAffix Line;
        public readonly AffixFit Fit;
        public readonly string[] Lost;
        public readonly long? Delta;
        private BuildCandidate(EquipmentCatalog catalog, int hero, IReadOnlyDictionary<int, AffixSource> sources,
            HeroEquipmentRecord gear, HeroEquipmentRecord worn, HeroEquipmentAffix line)
        {
            Gear=gear; Worn=worn; Line=line;
            Fit=AffixCompatibility.Assess(catalog,gear.Definition,line.Id,line.Tier,hero,sources);
            if (worn.Uid==0 || worn.BaseAttributeType==gear.BaseAttributeType)
                Delta=(long)gear.BaseAttributeValue-worn.BaseAttributeValue;
            Lost=(worn.Lines ?? Array.Empty<HeroEquipmentAffix>()).Where(x=>x.IsValid &&
                !gear.Lines.Any(y=>y.Id==x.Id && y.Tier>=x.Tier)).Select(x=>
                x.Name+(gear.Lines.Any(y=>y.Id==x.Id)?"降阶":"")).ToArray();
        }

        public static BuildCandidate[] Find(EquipmentCatalog catalog, FormationStore formation, HeroStore heroes,
            HeroEquipmentStore inventory, int hero, IEnumerable<int> wanted)
        {
            int pos=formation.GetDisplayPosition(hero);
            if (pos<=0 || inventory==null || !inventory.HasAuthoritativeState) return Array.Empty<BuildCandidate>();
            var team=AffixSkillSources.Team(formation,heroes);
            var items=inventory.Items;
            var current=items.Where(x=>x.FormationPosition==pos).ToArray();
            var targets=new HashSet<int>(wanted);
            var list=new List<BuildCandidate>();
            foreach (var gear in items)
            {
                if (gear.FormationPosition!=0 || gear.PendingSlot!=0 || gear.Lines==null) continue;
                var line=gear.Lines.FirstOrDefault(x=>x.IsValid && targets.Contains(x.Id) && catalog.CanReceive(gear.Definition,x.Id));
                if (!line.IsValid) continue;
                list.Add(new BuildCandidate(catalog,hero,team,gear,current.FirstOrDefault(x=>x.Slot==gear.Slot),line));
            }
            return list.OrderByDescending(x=>x.Fit.Evidence is AffixEvidence.Skill or AffixEvidence.Ally)
                .ThenBy(x=>x.Fit.Evidence==AffixEvidence.Unknown).ThenBy(x=>x.Lost.Length)
                .ThenByDescending(x=>x.Line.Tier).ThenBy(x=>x.Gear.Uid).ToArray();
        }
    }
}
