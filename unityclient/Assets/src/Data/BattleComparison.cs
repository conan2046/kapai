using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace ProjectX.Data
{
    public sealed class BattleComparison
    {
        public readonly struct Change
        {
            public readonly BattleUnitTotals Unit;
            public readonly string Text;
            public Change(BattleUnitTotals unit, string text) { Unit=unit; Text=text; }
        }

        internal static bool Comparable(BattleReport current, BattleReport row) =>
            current?.Party != null && row?.Party != null && current.Stage != 0 &&
            row.FightType == current.FightType && row.Chapter == current.Chapter &&
            row.Stage == current.Stage && row.StageIndex == current.StageIndex && row.StageKind == current.StageKind &&
            row.Party.MapType == current.Party.MapType &&
            row.Party.MechanismVersion == current.Party.MechanismVersion;

        // History is newest first. Fight IDs may be reused after relogin.
        public static BattleReport Previous(BattleReport current, IEnumerable<BattleReport> recent)
        {
            if (Comparable(current, current?.BeforeHunt)) return current.BeforeHunt;
            if (current?.Party == null || recent == null || current.Stage == 0) return null;
            bool past = false;
            foreach (var row in recent.Take(BattleHistory.Limit))
            {
                if (row == null) continue;
                if (!past)
                {
                    past = row.FightId == current.FightId && row.UtcTicks == current.UtcTicks &&
                        row.FightType == current.FightType && row.Stage == current.Stage;
                    continue;
                }
                if (Comparable(current, row)) return row;
            }
            return null;
        }

        private static string Numeric(decimal value) => value.ToString("N0", CultureInfo.InvariantCulture);
        private static string Percent(decimal fraction) => (100m*fraction).ToString("0.#",CultureInfo.InvariantCulture);
        public readonly string[] Last, Current;
        public readonly List<Change> Changes = new List<Change>();
        public readonly string Summary;
        public readonly BattleReport Earlier;
        public string PriorLabel { get; }
        public string ActiveLabel { get; }

        private static string[] Describe(BattleReport r, BattleAnalysis info)
        {
            var own = r.Units.Where(u => !u.Enemy).ToList();
            var dead = own.FirstOrDefault(u => u.Position == info.FirstLoss?.Subject);
            var lines = r.Lines.Where(l => l.Owner <= 9).ToArray();
            return new[] {
                r.Won ? "胜利" : "战败", r.RoundCount + " 回合",
                info.EnemyHealthRemaining.HasValue ? Percent(info.EnemyHealthRemaining.Value) + "%" : "未记录",
                !r.Detailed ? "未记录" : dead == null ? "无人阵亡" : $"{dead.Name}   第 {info.FirstLoss.Round} 回合",
                r.Detailed ? own.Sum(x=>(int)x.Tactics) + " 次" : "未记录",
                Numeric(own.Sum(x=>(decimal)x.Damage)),
                !r.Detailed ? "未记录" : lines.Length == 0 ? "未装备" :
                    $"{lines.Count(x=>x.Count>0)}/{lines.Length} 条触发，共 {lines.Sum(x=>(long)x.Count)} 次"
            };
        }

        private static BattleUnitTotals Find(BattleReport r, BattlePartyMember member) =>
            r.Units.FirstOrDefault(u => u.Position == member.Position);

        public BattleComparison(BattleReport now, IEnumerable<BattleReport> recent)
        {
            var b = new BattleAnalysis(now);
            Current = Describe(now, b);
            var old = Earlier = Previous(now, recent);
            bool rematch=old!=null && old==now.BeforeHunt;
            PriorLabel=rematch?"刷取前":"上次";
            ActiveLabel=rematch?"复战":"本次";
            if (old == null)
            {
                Summary = now.Party == null ? "旧战报未记录入场阵容，无法核对难度和阵容。" : "最近 20 场没有更早的同关、同难度记录。";
                return;
            }
            var a = new BattleAnalysis(old);
            Last = Describe(old, a);
            foreach (var member in now.Party.Members)
            {
                var u = Find(now, member);
                var previous = old.Party.ForHero(member.Hero);
                if (previous == null) { Changes.Add(new Change(u, "新上阵")); continue; }
                if (previous.Position != member.Position)
                    Changes.Add(new Change(u, $"{previous.Position} 号位改为 {member.Position} 号位"));
                if (previous.Strategy != member.Strategy)
                    Changes.Add(new Change(u, previous.StrategyName+"改为"+member.StrategyName));
                for (int slot=1; slot<=6; ++slot)
                {
                    var left = previous.AtSlot(slot); var right = member.AtSlot(slot);
                    if (left == null && right == null) continue;
                    string part = new[]{"武器","护肩","衣服","护腕","法宝一","法宝二"}[slot-1];
                    if (left?.Instance != right?.Instance || left?.Equipment != right?.Equipment)
                        Changes.Add(new Change(u,(left==null?"穿上":right==null?"卸下":"更换")+part));
                    else if (!old.RollsAt(previous.Position,slot).Select(x=>(x.Affix,x.Tier))
                        .SequenceEqual(now.RollsAt(member.Position,slot).Select(x=>(x.Affix,x.Tier))))
                        Changes.Add(new Change(u,part+"词条变化"));
                }
            }
            foreach (var member in old.Party.Members.Where(x=>now.Party.ForHero(x.Hero)==null))
                Changes.Add(new Change(Find(old,member),"下阵"));
            var notes = new List<string>();
            if (old.Party.Formation != now.Party.Formation || old.Party.FormationLevel != now.Party.FormationLevel)
                notes.Add("阵法或等级有变化");
            if (a.FirstLoss != null && b.FirstLoss != null && a.FirstLoss.Round != b.FirstLoss.Round)
            {
                int diff = b.FirstLoss.Round-a.FirstLoss.Round;
                notes.Add("本次首个阵亡"+(diff<0?"提前":"推迟")+$" {Math.Abs(diff)} 回合");
            }
            if (a.EnemyHealthRemaining.HasValue && b.EnemyHealthRemaining.HasValue)
            {
                decimal diff = Math.Round(100m*b.EnemyHealthRemaining.Value,1) - Math.Round(100m*a.EnemyHealthRemaining.Value,1);
                if (diff != 0) notes.Add("敌方剩余生命"+(diff>0?"多":"少")+$" {Math.Abs(diff):0.#} 个百分点");
            }
            if(rematch && notes.Count<2)
            {
                int delta=now.Lines.Count(x=>x.Owner<=9 && x.Count>0)-old.Lines.Count(x=>x.Owner<=9 && x.Count>0);
                if(delta!=0)notes.Add("触发的特殊词条"+(delta>0?"多":"少")+$" {Math.Abs(delta)} 条");
            }
            Summary = notes.Count>0 ? (rematch?"与刷取前相比，":"")+string.Join("，",notes)+"。" :
                rematch?"已对照刷取前的同关记录。":"两次战斗的结果仅供对照。";
        }
    }
}
