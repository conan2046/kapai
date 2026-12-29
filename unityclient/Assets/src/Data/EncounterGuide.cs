using System.Linq;

namespace ProjectX.Data
{
    // Curated advice for verified encounters only. Historical rows use their own
    // combatants, never the player's current formation or newly equipped items.
    public sealed class EncounterGuide
    {
        public readonly string Name, Skill, Effect, First, Second, TipA, TipB;
        public readonly uint Stage;
        public readonly int Portrait, Quality;

        EncounterGuide(uint stage,string name,int portrait,int quality,string skill,string effect,
            string first,string tipA,string second,string tipB)
        {
            Stage=stage; Name=name; Portrait=portrait; Quality=quality;
            Skill=skill; Effect=effect; First=first; TipA=tipA; Second=second; TipB=tipB;
        }

        public static EncounterGuide Find(uint stage)
        {
            switch (stage)
            {
                case 10170:
                    return new EncounterGuide(stage,"崇侯虎",901,5,"妙手回春",
                        "为己方全体回复生命。随从存活越多，群疗可能救下的目标越多。",
                        "限制回复","队中有禁疗能力时，关注群疗前能否给受伤的敌人施加禁疗。",
                        "优先减员","没有禁疗也能尝试爆发策略，争取在群疗前先击败敌方随从。");
                case 10200:
                case 40162:
                    bool story=stage==40162;
                    return new EncounterGuide(stage,story?"彭祖寿":"魔礼寿",story?301:411,story?4:5,"敷龙劫",
                        "随机攻击前排目标。目标生命较高时，伤害提高，生命较低时伤害降低。",
                        "调整前排","查看首个阵亡的神将。若战法还没放出，尝试与耐久更高的队友换位。",
                        "保护队友","有施盾能力时再考虑护盾词条，战后可核对护盾实际吸收了多少伤害。");
                case 10720:
                    return new EncounterGuide(stage,"帝辛",101,5,"金玉震 · 鬼神震",
                        "起手可为自身施盾。鬼神震攻击前两排，并有概率嘲讽。",
                        "保护输出","尽量避免关键输出和治疗同时处于前两排，以免一起受到嘲讽。",
                        "减少压力","可先清随从，待护盾消失再输出。碎盾回响需要实际击破护盾。");
                default: return null;
            }
        }

        public static EncounterGuide ForReport(BattleReport report)
        {
            var info=Find(report.Stage);
            return info!=null && report.Story==(info.Stage==40162) &&
                report.Units.Any(u=>u.Enemy && u.Name==info.Name) ? info : null;
        }
    }
}
