using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    // Sources denote possible mechanisms only. Neither a skill nor a logged
    // zero tells us whether the target, timing or probability gate was met.
    [Flags]
    public enum AffixSource
    {
        None = 0, Shield = 1, ActiveHeal = 2, Healing = 4, Cleanse = 8, Revive = 16,
        Guard = 32, Taunt = 64, Counter = 128, Reflect = 256, Extra = 512, Multi = 1024,
        Purge = 2048, Control = 4096, Poison = 8192, Burn = 16384, Bleed = 32768,
        AntiHeal = 65536, Vulnerable = 131072, Debuff = 262144, Summon = 524288,
        NoRevive = 1048576, Weaken = 2097152, MagicDown = 4194304, Spell = 8388608,
        Regular = 16777216, Tactic = 33554432, SelfShield = 67108864, Mark = 134217728,
        AllyShield = 268435456
    }

    public enum AffixEvidence { Unknown, Ineligible, Conditional, Skill, Ally, Triggered, Suppressed }

    public readonly struct AffixFit
    {
        public readonly AffixEvidence Evidence;
        public readonly AffixSource Skill;
        public readonly bool AllyPossible, NeedsAlly, EnemyCondition;
        public readonly string Requirement;
        public readonly int Provider;

        internal AffixFit(AffixEvidence evidence, AffixSource skill, bool allyPossible, bool needsAlly,
            bool enemy, string requirement, int provider)
        {
            Evidence = evidence; Skill = skill; AllyPossible = allyPossible; NeedsAlly = needsAlly;
            EnemyCondition = enemy; Requirement = requirement; Provider = provider;
        }

        public string Reason => Evidence switch
        {
            AffixEvidence.Suppressed => "同名词条只取最高阶",
            AffixEvidence.Ineligible => "部位或品质不符",
            AffixEvidence.Triggered => "本场已触发",
            AffixEvidence.Ally => "队友可配合",
            AffixEvidence.Skill when EnemyCondition => "技能匹配，需看敌方状态",
            AffixEvidence.Skill => "有对应技能",
            AffixEvidence.Conditional when EnemyCondition => "取决于敌方状态",
            AffixEvidence.Conditional when NeedsAlly => "需队友配合",
            AffixEvidence.Conditional => "视战况触发",
            _ => "条件待确认"
        };
    }

    public static class AffixCompatibility
    {
        // Prefer direct evidence from the original fight to a possible skill
        // interaction. A previous trigger is not a promise for the next fight.
        public static string Recommend(EquipmentCatalog catalog, HeroEquipmentRecord item, FormationStore formation,
            HeroStore heroes, HeroEquipmentStore bag, BattleReport battle)
        {
            if (item.Lines==null || item.Lines.Length==0) return "这件装备没有特殊词条，可按属性差值选择神将。";
            var team=AffixSkillSources.Team(formation,heroes);
            int best=0;
            string answer="暂未找到明确的搭配依据，请结合敌方状态与出手顺序选择。";
            foreach (int hero in team.Keys)
            {
                int position=formation.GetDisplayPosition(hero);
                if (position<=0 || !HeroCatalog.TryGet(hero,out var unit)) continue;
                var other=bag.Items.Where(x=>x.FormationPosition==position && x.Slot!=item.Slot && x.Uid!=item.Uid)
                    .SelectMany(x=>x.Lines).ToArray();
                var member=battle?.Party?.ForHero(hero);
                var flags=battle?.Party?.MechanismVersion==2 && member!=null ? member.Facts : 0;
                int primary=0, score=0;
                string reason="";
                foreach (var line in item.Lines)
                {
                    if (!line.IsValid || other.Any(x=>x.Id==line.Id && x.Tier>=line.Tier)) continue;
                    var fit=Assess(catalog,item.Definition,line.Id,line.Tier,hero,team);
                    if (fit.Evidence==AffixEvidence.Ineligible) continue;
                    bool Has(AttackFacts f)=>(flags&f)!=0;
                    string observed=line.Id switch {
                        25 or 26 or 28 or 62 when Has(AttackFacts.BrokeShield) && Has(AttackFacts.HitShield) => "曾命中持盾目标并击破护盾",
                        26 or 28 or 62 when Has(AttackFacts.BrokeShield) => "曾击破敌方护盾",
                        25 when Has(AttackFacts.HitShield) => "曾命中持盾目标",
                        61 or 67 when Has(AttackFacts.PrimaryShield) => "主攻击曾命中持盾目标",
                        40 or 51 or 28 when Has(AttackFacts.Purged) => "曾驱散敌方增益",
                        7 or 50 when Has(AttackFacts.Cleansed) => "曾净化友方减益",
                        34 or 64 or 65 when Has(AttackFacts.AppliedBurn) => "曾施加灼烧",
                        13 or 15 when Has(AttackFacts.CounterHit) => "曾反击命中",
                        21 or 22 when Has(AttackFacts.ExtraHit) => "曾追加攻击命中",
                        56 when Has(AttackFacts.PrimaryKill) => "曾用主攻击击杀",
                        17 when Has(AttackFacts.HitLow) => "曾命中残血敌人",
                        _ => null
                    };
                    bool triggered=member!=null && battle.Lines.Any(x=>x.Owner==member.Position && x.Affix==line.Id &&
                        x.Active && x.Count>0);
                    int rank=triggered ? 5 : observed!=null ? (Has(AttackFacts.BrokeShield) && line.Id is 25 or 26 or 28 or 62 ? 4 : 3)
                        : fit.Evidence==AffixEvidence.Skill ? 2 : fit.Evidence==AffixEvidence.Ally ? 1 : 0;
                    if (rank==0) continue;
                    // Count independent lines, then use the strongest one to
                    // explain the recommendation. Never score the same line twice.
                    score+=rank;
                    if (rank<=primary) continue;
                    primary=rank;
                    string stage=battle==null?"":(battle.Story?"列传第"+battle.Chapter:"主线第"+battle.Chapter%1000)
                        +"章第"+battle.StageIndex+"关";
                    reason=triggered ? stage+"触发过「"+line.Name+"」" :
                        observed!=null ? stage+observed+"，可考虑「"+line.Name+"」" :
                        fit.Evidence==AffixEvidence.Ally && HeroCatalog.TryGet(fit.Provider,out var ally) ?
                        ally.Name+"可配合「"+line.Name+"」，"+fit.Requirement :
                        "有匹配「"+line.Name+"」的技能，"+fit.Requirement;
                }
                if (score<=best) continue;
                best=score;
                answer="推荐"+unit.Name+"    ·    "+reason+"。";
            }
            return answer;
        }

        // Explicit allowlist. Unknown future affixes are never recommendations.
        private static AffixSource Required(int id) => id switch
        {
            1 => AffixSource.Shield,
            3 or 4 => AffixSource.SelfShield,
            2 => AffixSource.SelfShield,
            5 or 6 => AffixSource.ActiveHeal,
            7 or 50 => AffixSource.Cleanse,
            8 => AffixSource.Revive,
            9 or 11 or 52 => AffixSource.Guard,
            10 => AffixSource.Taunt,
            13 or 15 => AffixSource.Counter,
            14 or 53 or 54 => AffixSource.Reflect,
            21 or 22 or 23 => AffixSource.Extra,
            24 => AffixSource.Multi,
            27 => AffixSource.MagicDown,
            28 or 40 or 51 => AffixSource.Purge,
            30 or 31 or 32 => AffixSource.Control,
            33 => AffixSource.Poison,
            34 or 64 or 65 => AffixSource.Burn,
            35 or 36 => AffixSource.Poison | AffixSource.Burn | AffixSource.Bleed,
            37 => AffixSource.AntiHeal,
            38 or 58 => AffixSource.Vulnerable,
            39 => AffixSource.Debuff,
            68 => AffixSource.Mark,
            43 => AffixSource.Summon,
            44 => AffixSource.NoRevive,
            46 => AffixSource.Regular,
            47 => AffixSource.Tactic,
            49 or 60 or 63 => AffixSource.Healing,
            55 => AffixSource.Bleed,
            59 => AffixSource.Weaken,
            _ => AffixSource.None
        };

        public static AffixFit Assess(EquipmentCatalog catalog, EquipmentDefinition item, int id, int tier,
            int hero = 0, IReadOnlyDictionary<int,AffixSource> team = null, BattleAffixLine observed = null)
        {
            if (catalog == null || id < 1 || id > 68 || tier < 1 || tier > 3 || item == null || item.Part < 1 ||
                item.Quality < 1 || string.IsNullOrEmpty(catalog.ResolveLine(id, tier, 0, 0).Key)) return default;
            if (observed != null && (observed.Equipment != item.Id || observed.Slot != item.Part ||
                observed.Affix != id || observed.Tier != tier)) return default;
            var skill = Required(id);
            bool viaAlly = id is 3 or 4 or 27 or 32 or 35 or 39 or 43 or 44 or 47 or 55;
            bool ally = id is 2 or 8 or 9 or 11 or 41 or 52 or 54;
            bool enemy = id is 7 or 9 or 10 or 12 or 13 or 14 or 15 or 16 or 17 or 19 or 20 or 23
                or 25 or 26 or 27 or 28 or 30 or 31 or 32 or 33 or 34 or 35 or 36 or 37 or 38 or 39 or 40
                or 44 or 48 or 50 or 51 or 53 or 54 or 55 or 56 or 57 or 58 or 59 or 61 or 62 or 64 or 65 or 66 or 67 or 68;
            string need = BattleContribution.Requirement(observed ?? new BattleAffixLine
                { Active = true, Affix = (ushort)id, Tier = (byte)tier }, catalog);
            AffixFit Fit(AffixEvidence state, int source = 0) => new AffixFit(state, skill, viaAlly, ally, enemy, need, source);
            if (observed != null && !observed.Active) return Fit(AffixEvidence.Suppressed);
            if (observed?.Count > 0) return Fit(AffixEvidence.Triggered, hero);
            if (!catalog.CanReceive(item, id)) return Fit(AffixEvidence.Ineligible);
            if (skill == AffixSource.None || ((id is 46 or 47) && team == null)) return Fit(AffixEvidence.Conditional);
            if (team == null || hero <= 0 || !team.TryGetValue(hero, out var own)) return Fit(AffixEvidence.Unknown);
            if (ally && team.Count < 2) return Fit(AffixEvidence.Conditional);
            if (id == 27 && (own & AffixSource.Spell) == 0) return Fit(AffixEvidence.Unknown);
            if ((own & skill) != 0) return Fit(AffixEvidence.Skill, hero);
            var shared = id is 3 or 4 ? AffixSource.AllyShield : skill;
            if (viaAlly)
                foreach (var member in team)
                    if (member.Key != hero && (member.Value & shared) != 0) return Fit(AffixEvidence.Ally, member.Key);
            // Breaking a shield is an alternative to dispelling a buff for #28.
            return Fit(id is 21 or 22 or 23 or 24 or 28 or 46 or 47 ? AffixEvidence.Conditional : AffixEvidence.Unknown);
        }
    }
}
