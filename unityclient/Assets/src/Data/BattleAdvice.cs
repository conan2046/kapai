using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    public enum BattleAdjustment { Position, Equipment, Retry, Strategy, Plans }

    public readonly struct BattleAdvice
    {
        public readonly int Hero, Position, Slot;
        public readonly string Text;
        public readonly BattleAdjustment Focus;
        private BattleAdvice(BattleReport report, int position, int slot, BattleAdjustment focus, string text)
        {
            Hero = report.Party?.AtPosition(position)?.Hero ?? 0;
            Position = position; Slot = slot; Text = text; Focus = focus;
        }

        public static IReadOnlyList<BattleAdvice> Explain(BattleReport report, BattleAnalysis analysis, EquipmentCatalog items)
        {
            var result = new List<BattleAdvice>(3);
            if (!report.Detailed || report.Won) return result;
            var friends = report.Units.Where(u => !u.Enemy &&
                (report.Party == null || report.Party.AtPosition(u.Position) != null)).ToArray();
            var loss = friends.FirstOrDefault(u => u.Position == analysis.FirstLoss?.Subject);
            if (loss != null)
            {
                string tactic = loss.Tactics == 0 ? "，未能施放战法" : "";
                result.Add(new BattleAdvice(report, loss.Position, 2, BattleAdjustment.Position,
                    $"{loss.Name}第 {analysis.FirstLoss.Round} 回合率先阵亡{tactic}。可先调整站位，再查看防具和自动策略。"));
            }
            var idle = friends.Where(u => u != loss && u.Tactics == 0).OrderBy(u=>u.Position).FirstOrDefault();
            if (idle != null)
                result.Add(new BattleAdvice(report, idle.Position, 4, BattleAdjustment.Strategy,
                    $"{idle.Name}本场 {report.RoundCount} 回合未施放战法，可查看技能解锁、战意消耗和自动策略。"));
            foreach (var line in report.Lines.Where(l=>l.Owner<=9 && l.Count==0).OrderBy(l=>l.Active))
            {
                var owner = friends.FirstOrDefault(u => u.Position == line.Owner);
                if (owner == null) continue;
                var fit = AffixCompatibility.Assess(items,items.GetEquipment((int)line.Equipment),
                    line.Affix,line.Tier,observed:line);
                if (string.IsNullOrEmpty(fit.Requirement)) continue;
                string name = items.ResolveLine(line.Affix,line.Tier,0,0).Name;
                result.Add(new BattleAdvice(report, line.Owner, line.Slot, BattleAdjustment.Equipment,
                    $"{owner.Name}的「{name}」本场未生效。" +
                    (line.Active ? "触发条件为" : "") + fit.Requirement + "。可查看对应部位的装备。"));
                break;
            }
            return result;
        }
    }
}
