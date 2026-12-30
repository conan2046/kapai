using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using ProjectX.Foundation;

namespace ProjectX.Data
{
    public enum BattleLifeKind : byte { Down = 1, Revived, SelfRevived }
    public enum BattleFilter { All, Victory, Defeat, Boss }

    public sealed class BattleLifeEvent
    {
        public ushort Round;
        public BattleLifeKind Kind;
        public byte Subject, Source;
    }

    public sealed class BattleAffixLine
    {
        public byte Owner, Slot, Tier;
        public uint Equipment;
        public ushort Affix, Peak, Last;
        public bool Active;
        public uint Count;
        public ulong Amount, Secondary;
    }

    public sealed class BattleAffixCue
    {
        public ushort Round;
        public byte Line, Actor, Target;
        public uint Amount;
        // Pairs with WorldBattleActionRecord.RoundAction. Zero is unbound
        // (opening/standalone effect, or a v1 packet without action timing).
        public byte RoundAction;
    }

    public sealed class BattleUnitTotals
    {
        public byte Position, Quality, Type;
        public string Name;
        public uint Picture;
        public ulong Damage, Taken, Healing;
        public ulong FinalHp, MaxHp, Absorbed;
        public ushort Kills, Tactics, FirstDown, Revivals, FirstTactic;
        [JsonIgnore] public bool Enemy => Position > 9;
    }

    // Detached from playback, rewards, item inventory and the mutable current formation.
    public sealed class BattleReport
    {
        public uint FightId, Chapter, Stage;
        public byte FightType, StageKind;
        public int RoundCount, StageIndex;
        public bool Won, Detailed, TimedOut;
        public string FriendlyName, EnemyName;
        public long UtcTicks;
        public BattlePartySnapshot Party;
        // A rematch carries only the original summary, never its own history.
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BattleReport BeforeHunt { get; internal set; }
        public string StrategyAt(int position) => Party?.AtPosition(position)?.StrategyName ?? "未记录";
        public IEnumerable<BattleAffixLine> RollsAt(int position, int slot) =>
            Lines.Where(line => line.Owner == position && line.Slot == slot);
        public List<BattleUnitTotals> Units = new List<BattleUnitTotals>();
        public List<BattleAffixLine> Lines = new List<BattleAffixLine>();
        public List<BattleLifeEvent> Events = new List<BattleLifeEvent>();
        [JsonIgnore] public bool Story => FightType == 19;
        [JsonIgnore] public bool Boss => StageKind == 3;
        [JsonIgnore] public bool Recorded { get; internal set; }
        [JsonIgnore] public List<BattleAffixCue> Cues { get; private set; } = new List<BattleAffixCue>();

        internal BattleReport Summary()
        {
            var copy = (BattleReport)MemberwiseClone();
            copy.Cues = new List<BattleAffixCue>();
            return copy;
        }

        public decimal Share(BattleUnitTotals unit, Func<BattleUnitTotals,ulong> metric)
        {
            decimal total = Units.Where(u => u.Enemy == unit.Enemy).Sum(u => (decimal)metric(u));
            return total > 0 ? metric(unit) / total : 0m;
        }

        public bool Leads(BattleUnitTotals unit, Func<BattleUnitTotals,ulong> metric) =>
            metric(unit) > 0 && !Units.Any(u => u.Enemy == unit.Enemy && metric(u) > metric(unit));

        internal static BattleReport Snapshot(WorldBattleReplayStore replay, int rounds, IProtocolMessageReader detail)
        {
            var data = new BattleReport
            {
                FightId = replay.FightId, FightType = replay.FightType, Won = replay.Won,
                FriendlyName = replay.FriendlyName, EnemyName = replay.EnemyName,
                UtcTicks = DateTime.UtcNow.Ticks, RoundCount = rounds
            };
            foreach (var u in replay.Units.Where(u => u.HasStatistics))
                data.Units.Add(new BattleUnitTotals
                {
                    Position = u.Position, Quality = u.Quality, Name = u.Name, Picture = u.Picture, Type = u.Type,
                    Damage = u.DamageDealt, Taken = u.DamageTaken, Healing = u.Healing, MaxHp = u.MaxHp
                });
            // Legacy battles have no final HP, activation, death or shield information.
            if (detail == null) return data;
            byte version = detail.ReadByte();
            if (version != 1 && version != 2) return data;
            if (detail.ReadUInt() != data.FightId) throw new InvalidDataException("Battle report fight mismatch.");
            data.RoundCount = detail.ReadUShort();
            data.TimedOut = detail.ReadByte() != 0;
            data.Chapter = detail.ReadUInt();
            data.Stage = detail.ReadUInt();
            data.StageIndex = detail.ReadByte();
            data.StageKind = detail.ReadByte();
            int count = detail.ReadByte();
            var positions = new HashSet<byte>();
            for (int i = 0; i < count; ++i)
            {
                byte position = detail.ReadByte();
                var u = data.Units.FirstOrDefault(v => v.Position == position);
                if (u == null || !positions.Add(position))
                    throw new InvalidDataException("Battle report unit mismatch.");
                u.FinalHp = detail.ReadULongInt();
                u.MaxHp = detail.ReadULongInt();
                u.Absorbed = detail.ReadULongInt();
                u.Healing = detail.ReadULongInt();
                u.Kills = detail.ReadUShort();
                u.Tactics = detail.ReadUShort();
                u.FirstDown = detail.ReadUShort();
                u.Revivals = detail.ReadUShort();
                u.FirstTactic = detail.ReadUShort();
            }
            if (positions.Count != data.Units.Count) throw new InvalidDataException("Missing battle totals.");
            count = detail.ReadByte();
            for (int i = 0; i < count; ++i)
            {
                var row = new BattleAffixLine
                {
                    Owner = detail.ReadByte(), Slot = detail.ReadByte(), Equipment = detail.ReadUInt(),
                    Affix = detail.ReadUShort(), Tier = detail.ReadByte(), Active = detail.ReadByte() != 0,
                    Count = detail.ReadUInt(), Amount = detail.ReadULongInt(), Secondary = detail.ReadULongInt(),
                    Peak = detail.ReadUShort(), Last = detail.ReadUShort()
                };
                if (!positions.Contains(row.Owner) || row.Equipment == 0 || row.Affix == 0 || row.Tier == 0)
                    throw new InvalidDataException("Unknown affix source.");
                data.Lines.Add(row);
            }
            count = detail.ReadUShort();
            for (int i = 0; i < count; ++i)
                data.Events.Add(new BattleLifeEvent
                {
                    Round = detail.ReadUShort(), Kind = (BattleLifeKind)detail.ReadByte(),
                    Subject = detail.ReadByte(), Source = detail.ReadByte()
                });
            count = detail.ReadUShort();
            for (int i = 0; i < count; ++i)
            {
                var cue = new BattleAffixCue
                {
                    Round = detail.ReadUShort(), Line = detail.ReadByte(), Actor = detail.ReadByte(),
                    Target = detail.ReadByte(), Amount = detail.ReadUInt(),
                    RoundAction = version == 2 ? detail.ReadByte() : (byte)0
                };
                if (cue.Line >= data.Lines.Count) throw new InvalidDataException("Unknown battle cue.");
                data.Cues.Add(cue);
            }
            if (detail.Remaining != 0) throw new InvalidDataException("Unexpected battle detail bytes.");
            data.Detailed = true;
            return data;
        }
    }
}
