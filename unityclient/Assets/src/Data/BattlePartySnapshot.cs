using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using ProjectX.Foundation;

namespace ProjectX.Data
{
    [Flags]
    public enum AttackFacts : ushort
    {
        BeforeShield=1, DuringShield=2, AfterBreak=4, ShieldAttempt=8,
        HitShield=16, BrokeShield=32, PrimaryShield=64, CounterHit=128,
        ExtraHit=256, Cleansed=512, Purged=1024, AppliedBurn=2048,
        HitLow=4096, Landed=8192, DidAttack=16384, PrimaryKill=32768
    }

    public sealed class BattleWornItem
    {
        public byte Slot;
        public uint Instance, Equipment;
    }

    public sealed class BattlePartyMember
    {
        public ushort Hero;
        public byte Position, PartySlot, Strategy;
        public AttackFacts Facts;
        public List<BattleWornItem> Gear = new List<BattleWornItem>();

        [JsonIgnore] public string StrategyName => HeroBuildSelection.StrategyName(Strategy);
        public BattleWornItem AtSlot(int slot) => Gear.FirstOrDefault(item => item.Slot == slot);
    }

    // Independent of the live player, bag and formation. Affix rolls (including
    // inactive sources) already live on the report, keyed by Position and Slot.
    public sealed class BattlePartySnapshot
    {
        public byte MapType;
        public byte MechanismVersion;
        public ushort GroupCasts, FirstRestoration, MissingBeforeHeal;
        public ulong Restored;
        public ushort ShieldsRaised, Broken, Expired, Dispelled;
        public ushort Formation, FormationLevel;
        public List<BattlePartyMember> Members = new List<BattlePartyMember>();

        public BattlePartyMember AtPosition(int position) => Members.FirstOrDefault(m => m.Position == position);
        public BattlePartyMember ForHero(int hero) => Members.FirstOrDefault(m => m.Hero == hero);

        internal static BattlePartySnapshot Read(BattleReport report, IProtocolMessageReader reader)
        {
            byte version=reader.ReadByte();
            if (version<1 || version>3) return null;
            if (reader.ReadUInt() != report.FightId || reader.ReadUInt() != report.Stage)
                throw new InvalidDataException("Party snapshot belongs to another fight.");
            var party = new BattlePartySnapshot
            {
                MapType = reader.ReadByte(), Formation = reader.ReadUShort(), FormationLevel = reader.ReadUShort()
            };
            int count = reader.ReadByte();
            if (count > 9) throw new InvalidDataException("Too many formation members.");
            for (int i = 0; i < count; ++i)
            {
                var member = new BattlePartyMember
                {
                    Position = reader.ReadByte(), PartySlot = reader.ReadByte(),
                    Hero = reader.ReadUShort(), Strategy = reader.ReadByte()
                };
                int slots = reader.ReadByte();
                if (slots > 6) throw new InvalidDataException("Too many equipment slots.");
                for (int j = 0; j < slots; ++j)
                    member.Gear.Add(new BattleWornItem
                    {
                        Slot = reader.ReadByte(), Instance = reader.ReadUInt(), Equipment = reader.ReadUInt()
                    });
                party.Members.Add(member);
            }
            if (version>=2)
            {
                party.MechanismVersion=reader.ReadByte();
                party.GroupCasts=reader.ReadUShort();
                party.FirstRestoration=reader.ReadUShort();
                party.MissingBeforeHeal=reader.ReadUShort();
                party.Restored=reader.ReadULongInt();
                party.ShieldsRaised=reader.ReadUShort();
                party.Broken=reader.ReadUShort();
                party.Expired=reader.ReadUShort();
                party.Dispelled=reader.ReadUShort();
                if (version>=3)
                    foreach (var member in party.Members) member.Facts=(AttackFacts)reader.ReadUShort();
            }
            if (reader.Remaining != 0 || !party.Matches(report))
                throw new InvalidDataException("Inconsistent battle party snapshot.");
            return party;
        }

        internal bool Matches(BattleReport report)
        {
            if (!report.Detailed || Members == null || Members.Count == 0 || Members.Count > 9) return false;
            var positions = new HashSet<byte>();
            var slots = new HashSet<byte>();
            var heroes = new HashSet<ushort>();
            var instances = new HashSet<(bool Artifact, uint Instance)>();
            foreach (var member in Members)
            {
                if (member == null || member.Position == 0 || member.Position > 9 ||
                    member.PartySlot == 0 || member.PartySlot > 9 || member.Hero == 0 ||
                    !HeroBuildSelection.ValidStrategy(member.Strategy) ||
                    !positions.Add(member.Position) || !slots.Add(member.PartySlot) || !heroes.Add(member.Hero) ||
                    !report.Units.Any(u => u.Position == member.Position) ||
                    member.Gear == null || member.Gear.Count > 6) return false;
                int mask = 0;
                foreach (var item in member.Gear)
                {
                    if (item == null || item.Instance == 0 || item.Equipment == 0 ||
                        item.Slot == 0 || item.Slot > 6 || (mask & (1 << item.Slot)) != 0 ||
                        !instances.Add((item.Slot > 4, item.Instance))) return false;
                    mask |= 1 << item.Slot;
                }
            }
            foreach (var line in report.Lines)
                if (line.Owner <= 9 && AtPosition(line.Owner)?.AtSlot(line.Slot)?.Equipment != line.Equipment)
                    return false;
            return true;
        }
    }
}
