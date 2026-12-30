using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    public enum HeroEquipmentKind
    {
        Equipment = 1,
        FaBao = 2,
    }

    public readonly struct CultivationLevel
    {
        public CultivationLevel(int type, int level) { Type = type; Level = level; }
        public int Type { get; }
        public int Level { get; }
    }

    public readonly struct HeroEquipmentAffix
    {
        public HeroEquipmentAffix(uint seed, int id, int tier, int lockMask, string key, string name,
            string description, int value1, int value2)
        {
            Seed = seed;
            Id = id;
            Tier = tier;
            LockMask = lockMask;
            Key = key ?? string.Empty;
            Name = name ?? string.Empty;
            Description = description ?? string.Empty;
            Value1 = value1;
            Value2 = value2;
        }

        public uint Seed { get; }
        public int Id { get; }
        public int Tier { get; }
        public int LockMask { get; }
        public string Key { get; }
        public string Name { get; }
        public string Description { get; }
        public int Value1 { get; }
        public int Value2 { get; }
        public bool IsValid => Id > 0 && Tier > 0;
        public static HeroEquipmentAffix None => default;
    }

    public readonly struct HeroEquipmentRecord
    {
        public HeroEquipmentRecord(uint uid, int templateId, int formationPosition, uint experience,
            IReadOnlyList<CultivationLevel> cultivation, int baseAttributeType, uint baseAttributeValue,
            int strengthAttributeType, uint strengthAttributeValue, EquipmentDefinition definition,
            HeroEquipmentAffix affix, HeroEquipmentAffix[] lines = null, int pendingSlot = 0,
            HeroEquipmentAffix[] offers = null)
        {
            Uid = uid;
            TemplateId = templateId;
            FormationPosition = formationPosition;
            Experience = experience;
            Cultivation = cultivation ?? Array.Empty<CultivationLevel>();
            BaseAttributeType = baseAttributeType;
            BaseAttributeValue = baseAttributeValue;
            StrengthAttributeType = strengthAttributeType;
            StrengthAttributeValue = strengthAttributeValue;
            Definition = definition ?? EquipmentDefinition.Missing(templateId, HeroEquipmentKind.Equipment);
            Affix = affix;
            Lines = lines ?? (affix.IsValid ? new[] { affix } : Array.Empty<HeroEquipmentAffix>());
            PendingSlot = pendingSlot;
            Offers = offers ?? Array.Empty<HeroEquipmentAffix>();
        }

        public uint Uid { get; }
        public int TemplateId { get; }
        public int FormationPosition { get; }
        public int Slot => Definition.Part;
        public uint Experience { get; }
        public IReadOnlyList<CultivationLevel> Cultivation { get; }
        public int BaseAttributeType { get; }
        public uint BaseAttributeValue { get; }
        public int StrengthAttributeType { get; }
        public uint StrengthAttributeValue { get; }
        public EquipmentDefinition Definition { get; }
        public HeroEquipmentAffix Affix { get; }
        public HeroEquipmentAffix[] Lines { get; }
        public int PendingSlot { get; }
        public HeroEquipmentAffix[] Offers { get; }
        public bool Favorite => (Affix.LockMask & 2) != 0;
        public bool Locked => (Affix.LockMask & 1) != 0;
        public bool Protected => Affix.LockMask != 0 || PendingSlot != 0;
        public int GetLevel(int type) => Cultivation.FirstOrDefault(item => item.Type == type).Level;

        public HeroEquipmentRecord WithFormation(int formationPosition)
            => new HeroEquipmentRecord(Uid, TemplateId, formationPosition, Experience, Cultivation,
                BaseAttributeType, BaseAttributeValue, StrengthAttributeType, StrengthAttributeValue, Definition, Affix, Lines, PendingSlot, Offers);
    }

    public readonly struct FaBaoRecord
    {
        public FaBaoRecord(uint uid, int templateId, int formationPosition, int slot, uint experience,
            IReadOnlyList<CultivationLevel> cultivation, EquipmentDefinition definition)
        {
            Uid = uid;
            TemplateId = templateId;
            FormationPosition = formationPosition;
            Slot = slot;
            Experience = experience;
            Cultivation = cultivation ?? Array.Empty<CultivationLevel>();
            Definition = definition ?? EquipmentDefinition.Missing(templateId, HeroEquipmentKind.FaBao);
        }

        public uint Uid { get; }
        public int TemplateId { get; }
        public int FormationPosition { get; }
        public int Slot { get; }
        public uint Experience { get; }
        public IReadOnlyList<CultivationLevel> Cultivation { get; }
        public EquipmentDefinition Definition { get; }
        public int GetLevel(int type) => Cultivation.FirstOrDefault(item => item.Type == type).Level;

        public bool CanEquip => Definition != null && Definition.CanEquip != 0;

        public FaBaoRecord WithFormation(int formationPosition, int slot)
            => new FaBaoRecord(Uid, TemplateId, formationPosition, slot, Experience, Cultivation, Definition);
    }

    // Display slots own equipment. A combat position can change independently
    // when a hero moves on the battlefield. Keep a read-only preview and
    // validate both owners and both instances again at explicit confirmation.
    public sealed class EquipmentPreview
    {
        public readonly int Position, Hero, PreviousOwner;
        public readonly HeroEquipmentRecord Current, Candidate;

        private EquipmentPreview(int pos,int hero,int owner,HeroEquipmentRecord current,HeroEquipmentRecord candidate)
        {
            Position=pos; Hero=hero; PreviousOwner=owner; Current=current; Candidate=candidate;
        }

        public static EquipmentPreview Select(HeroEquipmentStore bag,Func<int,int> heroAt,int pos,uint uid)
        {
            if (pos<1 || pos>5 || heroAt==null || !bag.HasAuthoritativeState || !bag.TryGet(uid,out var item) ||
                item.Slot<1 || item.Slot>4 || item.PendingSlot!=0) return null;
            int hero=heroAt(pos);
            int previous=item.FormationPosition==0 ? 0 : heroAt(item.FormationPosition);
            if (hero<=0 || item.FormationPosition!=0 && previous<=0) return null;
            var current=bag.Items.FirstOrDefault(x=>x.FormationPosition==pos && x.Slot==item.Slot);
            return new EquipmentPreview(pos,hero,previous,current,item);
        }

        private static bool Same(HeroEquipmentRecord a,HeroEquipmentRecord b)
        {
            if(a.Uid==0 || b.Uid==0)return a.Uid==b.Uid;
            return a.Uid==b.Uid && a.TemplateId==b.TemplateId && a.FormationPosition==b.FormationPosition &&
                a.BaseAttributeType==b.BaseAttributeType && a.BaseAttributeValue==b.BaseAttributeValue &&
                a.StrengthAttributeValue==b.StrengthAttributeValue && a.PendingSlot==b.PendingSlot &&
                a.Cultivation.SequenceEqual(b.Cultivation) && a.Lines.SequenceEqual(b.Lines);
        }

        public bool CanWear(HeroEquipmentStore bag,Func<int,int> heroAt)
        {
            if(Current.Uid==Candidate.Uid || Current.PendingSlot!=0) return false;
            var now=Select(bag,heroAt,Position,Candidate.Uid);
            return now!=null && now.Hero==Hero && now.PreviousOwner==PreviousOwner &&
                Same(Current,now.Current) && Same(Candidate,now.Candidate);
        }
    }

    public sealed class HeroEquipmentStore
    {
        public int LootFilter { get; set; }
        public int Protection { get; set; }
        public readonly uint[] Wanted = new uint[3];
        public bool HasAuthoritativeState { get; private set; }
        private readonly Dictionary<uint, HeroEquipmentRecord> records = new Dictionary<uint, HeroEquipmentRecord>();
        public event Action Changed;
        public int Count => records.Count;
        public IReadOnlyList<HeroEquipmentRecord> Items => records.Values
            .OrderBy(item => item.FormationPosition == 0 ? int.MaxValue : item.FormationPosition)
            .ThenBy(item => item.Slot).ThenByDescending(item => item.Definition.Quality).ThenBy(item => item.Uid)
            .ToArray();

        public void Replace(IEnumerable<HeroEquipmentRecord> values)
        {
            HasAuthoritativeState = true;
            records.Clear();
            foreach (HeroEquipmentRecord value in values ?? Array.Empty<HeroEquipmentRecord>())
                if (value.Uid > 0) records[value.Uid] = value;
            Changed?.Invoke();
        }

        public void Upsert(HeroEquipmentRecord value)
        {
            if (value.Uid == 0) return;
            records[value.Uid] = value;
            Changed?.Invoke();
        }

        public bool SetFormation(uint uid, int formationPosition)
        {
            if (!records.TryGetValue(uid, out HeroEquipmentRecord value)) return false;
            records[uid] = value.WithFormation(formationPosition);
            Changed?.Invoke();
            return true;
        }

        public bool TryGet(uint uid, out HeroEquipmentRecord value) => records.TryGetValue(uid, out value);
        public void Clear()
        {
            LootFilter = Protection = 0;
            Array.Clear(Wanted, 0, Wanted.Length);
            HasAuthoritativeState = false;
            records.Clear();
            Changed?.Invoke();
        }
    }

    public sealed class FaBaoStore
    {
        public bool HasAuthoritativeState { get; private set; }
        private readonly Dictionary<uint, FaBaoRecord> records = new Dictionary<uint, FaBaoRecord>();
        public event Action Changed;
        public int Count => records.Count;
        public IReadOnlyList<FaBaoRecord> Items => records.Values
            .OrderBy(item => item.FormationPosition == 0 ? int.MaxValue : item.FormationPosition)
            .ThenBy(item => item.Slot).ThenByDescending(item => item.Definition.Quality).ThenBy(item => item.Uid)
            .ToArray();

        public void Replace(IEnumerable<FaBaoRecord> values)
        {
            HasAuthoritativeState = true;
            records.Clear();
            foreach (FaBaoRecord value in values ?? Array.Empty<FaBaoRecord>())
                if (value.Uid > 0) records[value.Uid] = value;
            Changed?.Invoke();
        }

        public void Upsert(FaBaoRecord value)
        {
            if (value.Uid == 0) return;
            records[value.Uid] = value;
            Changed?.Invoke();
        }

        public bool SetFormation(uint uid, int formationPosition, int slot)
        {
            if (!records.TryGetValue(uid, out FaBaoRecord value)) return false;
            records[uid] = value.WithFormation(formationPosition, slot);
            Changed?.Invoke();
            return true;
        }

        public bool TryGet(uint uid, out FaBaoRecord value) => records.TryGetValue(uid, out value);
        public void Clear() { HasAuthoritativeState = false; records.Clear(); Changed?.Invoke(); }
    }

    // Read-only mirror of the server's /319 op24/25/26/27 master state.
    // It is intentionally separate from EquipmentCatalog: catalog data gives
    // labels/attributes, while this store owns only the authoritative level.
    public sealed class EnhanceMasterStore
    {
        private readonly Dictionary<int, int[]> levels = new Dictionary<int, int[]>();
        public event Action Changed;

        public bool TryGetLevel(int formationPosition, int type, out int level)
        {
            level = 0;
            if (type < 1 || type > 6 || !levels.TryGetValue(formationPosition, out int[] values)) return false;
            level = values[type - 1];
            return true;
        }

        public void SetPosition(int formationPosition, int level1, int level2, int level3,
            int level4, int level5, int level6)
        {
            if (formationPosition < 1) return;
            levels[formationPosition] = new[] { level1, level2, level3, level4, level5, level6 };
            Changed?.Invoke();
        }

        public void Clear()
        {
            levels.Clear();
            Changed?.Invoke();
        }
    }
}
