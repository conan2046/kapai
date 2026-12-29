using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    // Facts are evaluated against the encounter snapshot, never today's formation.
    public sealed class BattleAnalysis
    {
        public BattleUnitTotals MainThreat { get; }
        public decimal ThreatShare { get; }
        public BattleLifeEvent FirstLoss { get; }
        public decimal? EnemyHealthRemaining { get; }
        public int? EnemySurvivors { get; }
        public int LostBeforeTactic { get; }
        public int UnusedLines { get; }
        public IReadOnlyList<string> Suggestions { get; }
        public IReadOnlyList<BattleLifeEvent> Timeline { get; }

        public BattleAnalysis(BattleReport report)
        {
            if (report == null) throw new ArgumentNullException(nameof(report));
            var allies = report.Units.Where(u => !u.Enemy).ToArray();
            var foes = report.Units.Where(u => u.Enemy).ToArray();
            MainThreat = foes.Where(u => u.Damage > 0).OrderByDescending(u => u.Damage)
                .ThenBy(u => u.Position).FirstOrDefault();
            if (MainThreat != null) ThreatShare = report.Share(MainThreat, u => u.Damage);
            Timeline = report.Events;
            FirstLoss = Timeline.FirstOrDefault(e => e.Kind == BattleLifeKind.Down && e.Subject <= 9);
            var advice = new List<string>();
            Suggestions = advice;
            if (!report.Detailed) return;
            decimal capacity = foes.Sum(u => (decimal)u.MaxHp);
            if (capacity > 0)
                EnemyHealthRemaining = Math.Min(1m, foes.Sum(u => (decimal)u.FinalHp) / capacity);
            EnemySurvivors = foes.Count(u => u.FinalHp > 0);
            // Equal rounds alone cannot establish within-round order.
            LostBeforeTactic = allies.Count(u => u.FirstDown > 0 && (u.Tactics == 0 || u.FirstTactic > u.FirstDown));
            UnusedLines = report.Lines.Count(l => l.Owner <= 9 && l.Active && l.Count == 0);
            if (report.Won) return;
            void Suggest(string suggestion)
            {
                if (advice.Count < 3) advice.Add(suggestion);
            }
            if (report.TimedOut)
                Suggest($"已达{report.RoundCount}回合上限，检查持续输出。");
            if (allies.Length < 5)
                Suggest($"我方{allies.Length}人上阵，检查可用阵位。");
            if (FirstLoss != null)
            {
                var lost = allies.FirstOrDefault(u => u.Position == FirstLoss.Subject);
                if (lost != null && lost.Position >= 7)
                    Suggest($"后排{lost.Name}先阵亡，检查敌方攻击范围和站位。");
                else if (lost != null && lost.Position <= 3 && FirstLoss.Round <= 2)
                    Suggest($"前排{lost.Name}第{FirstLoss.Round}回合阵亡，补强防具或护盾。");
            }
            if (LostBeforeTactic > 0)
                Suggest($"{LostBeforeTactic}人在首次战法前阵亡，检查生存和战意。");
            decimal healing = foes.Sum(u => (decimal)u.Healing);
            decimal absorbed = foes.Sum(u => (decimal)u.Absorbed);
            decimal pressure = foes.Sum(u => (decimal)u.Taken);
            // Advice thresholds affect report text only. Use the same damage denominator.
            if (pressure > 0 && healing >= pressure / 4m)
                Suggest($"敌方有效治疗{healing:N0}，可尝试禁疗或集火。");
            if (pressure > 0 && absorbed >= pressure / 4m)
                Suggest($"敌方护盾吸收{absorbed:N0}，可搭配破盾词条。");
            if (UnusedLines >= 2)
                Suggest($"{UnusedLines}条词条未触发，检查技能与词条搭配。");
            if (advice.Count == 0 && MainThreat != null)
                Suggest($"优先检查{MainThreat.Name}的攻击目标和己方站位。");
        }
    }
}
