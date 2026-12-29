using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Newtonsoft.Json;
using ProjectX.Foundation;
using UnityEngine;
using F = ProjectX.Data.AffixSource;

namespace ProjectX.Data
{
    // Uses the same skill and break rows as HeroCatalog and SPet::CalculateAttr.
    // Only the current team is evaluated here. Never apply this to an old report.
    public static class AffixSkillSources
    {
        private static readonly Dictionary<int, F> active = new Dictionary<int, F>();
        private static readonly Dictionary<int, F> additive = new Dictionary<int, F>();
        private static readonly Dictionary<int, F> skills = new Dictionary<int, F>();
        private static readonly Dictionary<int, HeroBookCatalog.RawHero> rows = new Dictionary<int, HeroBookCatalog.RawHero>();
        private static readonly Lazy<Dictionary<int,F>> extra = new Lazy<Dictionary<int,F>>(CombatEffects);

        private static F Buff(int id)
        {
            F source = id switch
            {
                1 => F.Taunt | F.Control,
                2 or 3 or 4 or 5 or 6 or 7 or 191 => F.Control,
                8 or 9 or 10 => F.Poison | F.Mark,
                11 => F.Burn | F.Mark,
                21 or 22 or 23 => F.Vulnerable | F.Mark,
                26 or 27 or 49 or 50 => F.Weaken | F.Mark,
                28 or 29 => F.MagicDown | F.Mark,
                30 or 40 => F.Mark,
                37 or 38 => F.Reflect,
                41 => F.Guard,
                42 or 43 => F.Shield,
                44 => F.AntiHeal,
                46 => F.Bleed | F.Mark,
                47 => F.Extra | F.Multi,
                56 => F.NoRevive,
                _ => F.None
            };
            return (source & (F.Mark | F.Control | F.AntiHeal)) != 0 || id is 36 or 53 ? source | F.Debuff : source;
        }

        internal static void Effect(int id, XElement effect, bool primary)
        {
            int kind = (int?)effect.Attribute("type") ?? 0;
            int buff = (int?)effect.Attribute("buffid") ?? 0;
            if (primary)
            {
                active[id] = kind switch
                {
                    3 or 7 => F.ActiveHeal | F.Healing,
                    6 => F.Revive,
                    9 => Buff(buff),
                    10 => F.Purge,
                    _ => F.None
                };
                return;
            }
            additive[id] = kind switch
            {
                101 or 132 or 147 => Buff(buff),
                106 or 126 => F.Counter,
                114 => F.Purge,
                115 or 125 or 154 => F.Cleanse,
                133 => F.Guard,
                _ => F.None
            };
            // A self or whole-team shield can be used for self-shield effects.
            if ((additive[id] & F.Shield) != 0)
            {
                int trigger = (int?)effect.Attribute("trigger") ?? 0;
                if (trigger is 11 or 18 or 19 or 21) additive[id] |= F.SelfShield;
                if (kind == 147 || trigger is 18 or 19 or 21) additive[id] |= F.AllyShield;
            }
        }

        internal static void Index(IDictionary<int,XElement> definitions, HeroBookCatalog.RawHero hero)
        {
            rows[hero.id] = hero;
            foreach (int id in Unlocked(hero, int.MaxValue))
            {
                if (skills.ContainsKey(id) || !definitions.TryGetValue(id, out var row)) continue;
                F flags = F.None;
                foreach (string pair in (row.Attribute("effect")?.Value ?? "").Split(';'))
                {
                    string[] parts = pair.Split('-');
                    if (parts.Length != 2 || !int.TryParse(parts[1], out int part)) continue;
                    if (parts[0] == "1" && active.TryGetValue(part, out var a)) flags |= a;
                    if (parts[0] == "2" && additive.TryGetValue(part, out var b)) flags |= b;
                }
                skills[id] = flags;
            }
        }

        private static IEnumerable<int> Unlocked(HeroBookCatalog.RawHero row, int level)
        {
            foreach (int skill in row.skills ?? Array.Empty<int>()) if (skill > 0) yield return skill;
            if (row.breakattr == null) yield break;
            for (int i = 1; i < Math.Min(level, row.breakattr.Length); ++i)
                foreach (var entry in row.breakattr[i] ?? Array.Empty<int[]>())
                    if (entry?.Length == 3 && entry[0] == 3 && entry[2] > 0) yield return entry[1];
        }

        private sealed class Rule
        {
            public int skill_id { get; set; }
            public string op { get; set; }
            public int argument { get; set; }
            public string target { get; set; }
            public string @event { get; set; }
        }

        private static Dictionary<int,F> CombatEffects()
        {
            var result = new Dictionary<int,F>();
            TextAsset source = ResourceLoader.Load<TextAsset>("ProjectXData/Configs/combat_effect");
            if (!source) return result;
            // Ignore global hooks and equipment-specific effects. Only named
            // skills qualify. Never count repeated casts as combo segments.
            foreach (var rule in JsonConvert.DeserializeObject<Rule[]>(source.text) ?? Array.Empty<Rule>())
            {
                if (rule.skill_id <= 0 || rule.skill_id >= 5000) continue;
                F f = rule.op switch
                {
                    "shield" => F.Shield,
                    "buff" => Buff(rule.argument),
                    "heal" => F.Healing,
                    "cleanse" => F.Cleanse,
                    _ => F.None
                };
                if ((f & F.Shield) != 0 && rule.target is "self" or "self_any") f |= F.SelfShield;
                if ((f & F.Shield) != 0 && (rule.target is "allies" or "lowest_ally_current_hp" or
                    "lowest_other_ally_current_hp" || (rule.target == "target" && rule.@event == "after_heal")))
                    f |= F.AllyShield;
                result.TryGetValue(rule.skill_id, out F previous);
                result[rule.skill_id] = previous | f;
            }
            return result;
        }

        public static F For(int hero, int breakLevel)
        {
            if (!HeroCatalog.TryGet(hero, out _) || !rows.TryGetValue(hero, out var row)) return F.None;
            F result = row.attack_type == 2 ? F.Spell : F.None;
            foreach (int id in Unlocked(row, breakLevel))
            {
                if (!skills.TryGetValue(id, out var f)) continue;
                result |= f;
                if (extra.Value.TryGetValue(id, out var other)) result |= other;
            }
            return result;
        }

        public static IReadOnlyDictionary<int,F> Team(FormationStore formation, HeroStore heroes) =>
            formation.CombatHeroes.Where(id => id > 0).Distinct().ToDictionary(id => id,
                id => heroes.TryGet(id, out var hero) ? For(id, hero.BreakLevel) : F.None);
    }
}
