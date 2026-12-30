using System;
using System.Globalization;
using System.Linq;

namespace ProjectX.Data
{
    // Describe the prerequisite when no effect was committed. Never infer a
    // specific failed roll, missing target or cooldown from a zero count alone.
    public static class BattleContribution
    {
        private static string Percent(int bp) =>
            (bp / 100m).ToString("0.##", CultureInfo.InvariantCulture) + "%";

        public static string Requirement(BattleAffixLine row, EquipmentCatalog catalog)
        {
            if (!row.Active) return "同名词条只取最高阶一条";
            var line = catalog.ResolveLine(row.Affix, row.Tier, 0, 0);
            string chance = Percent(line.Value1);
            string threshold = Percent(line.Value2);
            return row.Affix switch
            {
                1 => "施加的护盾吸收伤害后消失",
                2 => "给自己套盾，另有友军在场",
                3 => "自身护盾吸收伤害后消失",
                4 => "行动结束时仍有护盾",
                5 => "治疗溢出且可生成护盾",
                6 => $"主动治疗生命低于{threshold}的目标",
                7 => "成功净化友军减益",
                8 => "主动复活友军成功",
                9 => "分担后自身与攻击者均存活",
                10 => "成功嘲讽目标",
                11 => "为友军分担伤害",
                12 => "开场减伤期受击，全队取最高",
                13 => "反击造成生命伤害",
                14 => "反震造成伤害后生成护盾",
                15 => $"反击后有{chance}概率缩短冷却",
                16 => $"单次损失至少{threshold}生命且存活",
                17 => "攻击生命低于30%的目标",
                18 => "命中且未暴击，暴击清层",
                19 => "非反击击杀，有溢伤及副目标",
                20 => $"击杀后有{chance}概率缩短冷却",
                21 or 22 => "同次行动追加攻击，反击除外",
                23 => row.Secondary > 0 ? "击杀后需再命中追加攻击" : "非反击击杀后追加攻击命中",
                24 => "完成两段及以上攻击",
                25 => "攻击持盾目标",
                26 => "击破目标护盾",
                27 => "法术攻击法防降低的目标",
                28 => "破盾或驱散敌方增益",
                29 => "开场加速期参与行动排序",
                30 => $"硬控成功后有{chance}概率延长",
                31 => $"控制被抵抗后有{chance}概率回意",
                32 => "攻击正被硬控的目标",
                33 => $"中毒达{line.Value2}层后有{chance}概率传播",
                34 => "灼烧结束或被驱散",
                35 => "攻击中毒、灼烧或流血目标",
                36 => "持续伤害扣血且自身存活",
                37 => "自己禁疗的目标受到主动治疗",
                38 or 58 => "成功给目标施加易伤",
                39 => "攻击带有负面状态的目标",
                40 or 51 => "成功驱散敌方增益",
                41 => "自己阵亡时仍有友军存活",
                42 => "非召唤单位阵亡且自身存活",
                43 => "召唤单位，全队取最高",
                44 => $"攻击禁复活目标，{chance}概率延长",
                45 => "开场存活且全队取最高",
                46 => "成功释放常规技",
                47 => "全队取最高，战法有可省战意",
                48 => $"战意达{line.Value2}且本回合未用战法时受击",
                49 => $"有效治疗生命低于{threshold}的友军",
                50 => "成功净化负面状态",
                52 => "分担伤害后存活",
                53 => "反震实际扣血且自身存活",
                54 => "反震扣血后可治疗另一友军",
                55 => "主攻击命中流血目标",
                56 => "主攻击击杀敌人",
                57 => "敌方反击或二次攻击，队内取最高",
                59 => "成功降低敌方攻击，队内取最高",
                60 => "产生有效治疗",
                61 => $"主攻命中持盾目标，{chance}概率回转",
                62 => "主攻破盾，另有存活敌人",
                63 => $"有效治疗后有{chance}概率回转",
                64 or 65 => "技能命中带有自身灼烧的目标",
                66 => "受到主攻实伤且存活，队内取最高",
                67 => "主攻击命中持盾目标",
                68 => "成功施加指定负面状态",
                _ => "查看装备词条的生效条件"
            };
        }

        public static string Diagnose(BattleReport report, BattleAffixLine row, EquipmentCatalog catalog)
        {
            string fallback=Result(row,catalog);
            if (row.Count>0 || !row.Active || report?.Party==null || !report.Detailed) return fallback;
            var party=report.Party;
            var member=party.AtPosition(row.Owner);
            if (member==null) return fallback;
            var unit=report.Units.FirstOrDefault(x=>x.Position==row.Owner);
            if (unit?.Kills==0 && row.Affix is 19 or 20 or 23 or 56) return "本场未击杀敌人";
            if (unit?.FirstDown==0 && row.Affix==41) return "本场未阵亡";
            if (unit?.Absorbed==0 && row.Affix==3) return "自身护盾未吸收伤害";
            if (unit?.Healing==0 && row.Affix is 49 or 60 or 63) return "本场未产生有效治疗";
            if (party.MechanismVersion!=2) return fallback;
            var facts=member.Facts;
            bool Has(AttackFacts value)=>(facts&value)!=0;
            if (row.Affix is 25 or 26 or 61 or 62 or 67)
            {
                if (party.ShieldsRaised==0 && !Has(AttackFacts.ShieldAttempt|AttackFacts.BrokeShield))
                    return "未记录到敌方施盾";
                if (row.Affix is 26 or 62 && !Has(AttackFacts.BrokeShield))
                {
                    if (party.Members.Any(x=>x!=member && (x.Facts&AttackFacts.BrokeShield)!=0))
                        return "护盾由队友击破";
                    if (party.Broken==0 && party.Dispelled>0) return "有护盾被驱散，未击破";
                    if (party.Broken==0 && party.Expired>0) return "有护盾到期，未击破";
                    return "未亲自击破敌方护盾";
                }
                if (!Has(AttackFacts.DidAttack)) return "未记录到对敌攻击";
                if (!Has(AttackFacts.HitShield))
                {
                    if (Has(AttackFacts.ShieldAttempt)) return "攻击持盾目标但未命中";
                    if (party.ShieldsRaised==1 && party.Broken==1 && Has(AttackFacts.BeforeShield) &&
                        Has(AttackFacts.AfterBreak) && !Has(AttackFacts.DuringShield))
                        return "施盾前出手，再出手时盾已破";
                    return "未命中持盾目标";
                }
                if (row.Affix is 61 or 67 && !Has(AttackFacts.PrimaryShield)) return "主攻击未命中持盾目标";
            }
            return row.Affix switch {
                7 or 50 when !Has(AttackFacts.Cleansed) => "未净化友方减益",
                40 or 51 when !Has(AttackFacts.Purged) => "未驱散敌方增益",
                28 when !Has(AttackFacts.Purged|AttackFacts.BrokeShield) => "未破盾或驱散敌方增益",
                13 or 15 when !Has(AttackFacts.CounterHit) => "未记录到反击命中",
                17 when !Has(AttackFacts.HitLow) => "未命中生命低于30%的敌人",
                21 or 22 when !Has(AttackFacts.ExtraHit) => "未记录到追加攻击命中",
                34 or 64 or 65 when !Has(AttackFacts.AppliedBurn) => "未记录到自身施加灼烧",
                56 when !Has(AttackFacts.PrimaryKill) => "未记录到主攻击击杀",
                _ => fallback
            };
        }

        public static string Result(BattleAffixLine row, EquipmentCatalog catalog)
        {
            if (row.Count == 0) return Requirement(row, catalog);
            string n = row.Amount.ToString("N0", CultureInfo.InvariantCulture);
            string other = row.Secondary.ToString("N0", CultureInfo.InvariantCulture);
            switch (row.Affix)
            {
                case 1: case 9: case 19: case 34: case 62: case 64: case 65:
                    return row.Secondary > 0 ? $"扣血 {n}，护盾吸收 {other}" : $"造成 {n} 生命伤害";
                case 2: case 5: case 14: case 51: case 52:
                    return $"护盾 {n}，吸收 {other}";
                case 3: case 10: case 13: case 36: case 54:
                    return row.Amount == 0 ? "生效，实际回血为 0" : $"实际恢复 {n} 生命";
                case 4: case 24: case 28: case 31: case 45: case 46: case 49: case 53: case 55: case 56: case 57:
                    return $"合计获得 {n} 战意";
                case 47: return $"合计节省 {n} 战意";
                case 15: case 20: case 61: case 63: return $"冷却合计减少 {n} 回合";
                case 30: case 44: return $"合计延长 {n} 回合";
                case 18: case 42: case 66: case 67: case 68:
                    return $"最高 {row.Peak} 层，末次 {row.Last} 层";
                case 7: case 8: case 16: case 26: case 33: case 37: case 38: case 40:
                case 41: case 50: case 58: case 59: case 60:
                    return $"成功附加 {n} 次状态";
                case 6: return $"覆盖 {row.Count} 次主动治疗";
                case 11: return $"参与 {row.Count} 次分担";
                case 12: case 48: return $"覆盖 {row.Count} 次受击";
                case 23: return $"获得 {other} 次，消耗 {row.Count} 次";
                case 29: return $"加速参与 {row.Count} 回合排序";
                case 43: return $"强化攻击 {n} 次，生命 {other} 次";
                default: return $"覆盖 {row.Count} 次攻击";
            }
        }
    }
}
