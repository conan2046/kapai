using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProjectX.Diagnostics;
using UnityEngine;

namespace ProjectX.Data
{
    [Serializable]
    public sealed class EquipmentDefinition
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("part")] public int Part { get; set; }
        [JsonProperty("suit")] public int Suit { get; set; }
        [JsonProperty("quality")] public int Quality { get; set; }
        [JsonProperty("pic")] public string Picture { get; set; }
        [JsonProperty("des")] public string Description { get; set; }
        [JsonProperty("item_from")] public string Source { get; set; }
        [JsonProperty("shenzhu_cost")] public int DivineCostItemId { get; set; }
        [JsonProperty("equip")] public int CanEquip { get; set; }
        [JsonProperty("exp")] public int ExperienceValue { get; set; }
        [JsonProperty("attr")] public int[] BaseAttribute { get; set; }
        [JsonProperty("atrr_qianghua")] public JToken StrengthAttributeData { get; set; }
        [JsonProperty("attr_jinglian")] public int[][] RefineAttributes { get; set; }
        [JsonProperty("attr_juexing")] public int[][] AwakenAttributes { get; set; }
        [JsonProperty("attr_shenzhu")] public int[][] DivineAttributes { get; set; }

        public int[] GetPrimaryStrengthAttribute()
        {
            if (!(StrengthAttributeData is JArray values) || values.Count == 0)
                return Array.Empty<int>();
            JArray pair = values[0] as JArray ?? values;
            return pair.Count >= 2 ? new[] { pair[0].Value<int>(), pair[1].Value<int>() } : Array.Empty<int>();
        }

        public static EquipmentDefinition Missing(int id, HeroEquipmentKind kind) => new EquipmentDefinition
        {
            Id = id,
            Name = kind == HeroEquipmentKind.FaBao ? $"法宝 #{id}" : $"装备 #{id}",
            Part = 0,
            Picture = string.Empty,
            Description = "配置缺失",
        };
    }

    [Serializable]
    public sealed class EquipmentAffixDescription
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("key")] public string Key { get; set; }
        [JsonProperty("combat_descriptions")] public string[] CombatDescriptions { get; set; }
    }

    [Serializable]
    public sealed class EquipmentArtifactMechanism
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("exclusive_group")] public string ExclusiveGroup { get; set; }
        [JsonProperty("selection_rank")] public int SelectionRank { get; set; }
        [JsonProperty("enabled")] public int Enabled { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
    }

    [Serializable]
    public sealed class EquipmentCombatSlot
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("kind")] public string Kind { get; set; }
        [JsonProperty("priority")] public int Priority { get; set; }
    }

    [Serializable]
    public sealed class EquipmentSuitDefinition
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("suit")] public int[][][] Effects { get; set; }
    }

    [Serializable]
    public sealed class EquipmentStrengthDefinition
    {
        [JsonProperty("level")] public int Level { get; set; }
        [JsonProperty("cost")] public int[] Cost { get; set; }
    }

    [Serializable]
    public sealed class EquipmentComposeDefinition
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("type")] public int Type { get; set; }
        [JsonProperty("item")] public int[][] Items { get; set; }
        [JsonProperty("target")] public int[] Target { get; set; }
    }

    [Serializable]
    public sealed class FaBaoSearchDefinition
    {
        public int ComposeId { get; set; }
        public int FaBaoId { get; set; }
        public int[] FragmentIds { get; set; }
        public int[] FragmentCosts { get; set; }
    }

    [Serializable]
    public sealed class EquipmentRefineDefinition
    {
        [JsonProperty("level")] public int Level { get; set; }
        [JsonProperty("exp")] public int Experience { get; set; }
    }

    [Serializable]
    public sealed class EquipmentAwakenDefinition
    {
        [JsonProperty("level")] public int Level { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("cost")] public int[][] Cost { get; set; }
        [JsonProperty("attr_add")] public int[][] AdditionalAttributes { get; set; }
    }

    [Serializable]
    public sealed class EquipmentDivineDefinition
    {
        [JsonProperty("level")] public int Level { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("cost_count")] public int FragmentCount { get; set; }
        [JsonProperty("money")] public int[][] Money { get; set; }
        [JsonProperty("skill_add")] public int[][] PartSkills { get; set; }
    }

    [Serializable]
    public sealed class EquipmentMaterialDefinition
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("des")] public string Description { get; set; }
        [JsonProperty("pic")] public int Picture { get; set; }
        [JsonProperty("quality")] public int Quality { get; set; }
        [JsonProperty("type")] public int Type { get; set; }
        [JsonProperty("sub_value")] public int[][] Values { get; set; }
        [JsonProperty("use_type")] public int UseType { get; set; }
        [JsonProperty("use_jump")] public int UseJump { get; set; }
        [JsonProperty("sort_priority")] public int SortPriority { get; set; }
        [JsonProperty("max_stack")] public int MaxStack { get; set; } = 65000;
        [JsonProperty("item_from")] public string ItemFrom { get; set; }
        public int RefineExperience => Values != null && Values.Length > 0 && Values[0] != null && Values[0].Length > 1
            ? Values[0][1] : 0;
    }

    [Serializable]
    public sealed class EquipmentQualityDefinition
    {
        [JsonProperty("quality")] public int Quality { get; set; }
        [JsonProperty("jinglian_ratio")] public int RefineRatio { get; set; }
        [JsonProperty("qianghua_ratio")] public int StrengthRatio { get; set; }
        [JsonProperty("fabao_qianghua")] public int FaBaoStrengthRatio { get; set; }
    }

    [Serializable]
    public sealed class FaBaoStrengthDefinition
    {
        [JsonProperty("level")] public int Level { get; set; }
        [JsonProperty("exp")] public int Experience { get; set; }
    }

    [Serializable]
    public sealed class FaBaoRefineDefinition
    {
        [JsonProperty("level")] public int Level { get; set; }
        [JsonProperty("cost")] public int[][] Cost { get; set; }
    }

    [Serializable]
    public sealed class EquipmentMasterDefinition
    {
        [JsonProperty("type")] public int Type { get; set; }
        [JsonProperty("level")] public int Level { get; set; }
        [JsonProperty("condition")] public int Condition { get; set; }
        [JsonProperty("attr")] public int[][] Attributes { get; set; }
    }

    public sealed class EquipmentCatalog
    {
        private readonly Dictionary<int, EquipmentDefinition> equipment = new Dictionary<int, EquipmentDefinition>();
        private readonly Dictionary<int, EquipmentDefinition> faBao = new Dictionary<int, EquipmentDefinition>();
        private readonly Dictionary<int, EquipmentAffixDescription> affixDescriptions = new Dictionary<int, EquipmentAffixDescription>();
        private readonly Dictionary<int, EquipmentArtifactMechanism> artifactMechanisms = new Dictionary<int, EquipmentArtifactMechanism>();
        private readonly Dictionary<int, EquipmentCombatSlot> combatSlots = new Dictionary<int, EquipmentCombatSlot>();
        private readonly Dictionary<int, EquipmentStrengthDefinition> strength = new Dictionary<int, EquipmentStrengthDefinition>();
        private readonly Dictionary<int, EquipmentSuitDefinition> suits = new Dictionary<int, EquipmentSuitDefinition>();
        private readonly Dictionary<int, int> equipmentByFragment = new Dictionary<int, int>();
        private readonly Dictionary<int, int> fragmentComposeCost = new Dictionary<int, int>();
        private readonly Dictionary<int, FaBaoSearchDefinition> faBaoSearch = new Dictionary<int, FaBaoSearchDefinition>();
        private readonly Dictionary<int, EquipmentRefineDefinition> refine = new Dictionary<int, EquipmentRefineDefinition>();
        private readonly Dictionary<int, EquipmentAwakenDefinition> awaken = new Dictionary<int, EquipmentAwakenDefinition>();
        private readonly Dictionary<int, EquipmentDivineDefinition> divine = new Dictionary<int, EquipmentDivineDefinition>();
        private readonly Dictionary<int, EquipmentMaterialDefinition> items = new Dictionary<int, EquipmentMaterialDefinition>();
        private readonly Dictionary<int, EquipmentMaterialDefinition> refineMaterials = new Dictionary<int, EquipmentMaterialDefinition>();
        private readonly Dictionary<int, EquipmentQualityDefinition> qualities = new Dictionary<int, EquipmentQualityDefinition>();
        private readonly Dictionary<int, FaBaoStrengthDefinition> faBaoStrength = new Dictionary<int, FaBaoStrengthDefinition>();
        private readonly Dictionary<int, FaBaoRefineDefinition> faBaoRefine = new Dictionary<int, FaBaoRefineDefinition>();
        private readonly Dictionary<int, Dictionary<int, EquipmentMasterDefinition>> masters =
            new Dictionary<int, Dictionary<int, EquipmentMasterDefinition>>();

        public EquipmentCatalog()
        {
            Load("ProjectXData/Configs/equip", equipment);
            Load("ProjectXData/Configs/fabao", faBao);
            TextAsset affixAsset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/equipment_affix");
            if (affixAsset == null) throw new InvalidOperationException("Equipment affix descriptions are missing.");
            foreach (EquipmentAffixDescription value in JsonConvert.DeserializeObject<EquipmentAffixDescription[]>(affixAsset.text)
                ?? Array.Empty<EquipmentAffixDescription>())
                if (value != null && value.Id > 0) affixDescriptions[value.Id] = value;
            LoadArtifactMechanisms();
            LoadStrength();
            LoadSuits();
            LoadComposition();
            LoadCultivation();
            LoadFaBaoCultivation();
            LoadMasters();
        }

        public EquipmentDefinition GetEquipment(int id)
            => equipment.TryGetValue(id, out EquipmentDefinition value)
                ? value : EquipmentDefinition.Missing(id, HeroEquipmentKind.Equipment);

        public string GetAffixDescription(HeroEquipmentAffix affix)
        {
            if (!affixDescriptions.TryGetValue(affix.Id, out EquipmentAffixDescription definition)
                || definition.Key != affix.Key || affix.Tier < 1
                || definition.CombatDescriptions == null || affix.Tier > definition.CombatDescriptions.Length)
                return "词条说明暂不可用。";
            string description = definition.CombatDescriptions[affix.Tier - 1];
            return string.IsNullOrWhiteSpace(description) ? "词条说明暂不可用。" : description;
        }

        private void LoadArtifactMechanisms()
        {
            TextAsset mechanisms = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/combat_artifact");
            TextAsset slots = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/combat_loadout_slot");
            if (mechanisms == null || slots == null)
                throw new InvalidOperationException("Artifact mechanism or loadout slot configuration is missing.");
            foreach (EquipmentArtifactMechanism value in JsonConvert.DeserializeObject<EquipmentArtifactMechanism[]>(mechanisms.text)
                ?? Array.Empty<EquipmentArtifactMechanism>())
                if (value != null && value.Id > 0) artifactMechanisms[value.Id] = value;
            foreach (EquipmentCombatSlot value in JsonConvert.DeserializeObject<EquipmentCombatSlot[]>(slots.text)
                ?? Array.Empty<EquipmentCombatSlot>())
                if (value != null && value.Id > 0) combatSlots[value.Id] = value;
        }

        public EquipmentArtifactMechanism GetArtifactMechanism(int templateId)
            => artifactMechanisms.TryGetValue(templateId, out EquipmentArtifactMechanism value) ? value : null;

        public FaBaoRecord? GetSelectedArtifactMechanism(FaBaoRecord item, IEnumerable<FaBaoRecord> inventory)
        {
            EquipmentArtifactMechanism mechanism = GetArtifactMechanism(item.TemplateId);
            if (item.FormationPosition <= 0 || mechanism == null) return null;
            FaBaoRecord? winner = null;
            int bestRank = int.MinValue;
            // Match the server: slot order breaks ties; selection precedes the enabled check.
            foreach (FaBaoRecord candidate in inventory
                .Where(value => value.FormationPosition == item.FormationPosition
                    && combatSlots.TryGetValue(value.Slot, out EquipmentCombatSlot slot) && slot.Kind == "artifact")
                .OrderBy(value => combatSlots[value.Slot].Priority))
            {
                EquipmentArtifactMechanism config = GetArtifactMechanism(candidate.TemplateId);
                if (config == null || config.ExclusiveGroup != mechanism.ExclusiveGroup) continue;
                if (winner.HasValue && config.SelectionRank <= bestRank) continue;
                winner = candidate;
                bestRank = config.SelectionRank;
            }
            return winner;
        }

        public string GetArtifactDescription(FaBaoRecord item, IEnumerable<FaBaoRecord> inventory)
        {
            EquipmentArtifactMechanism mechanism = GetArtifactMechanism(item.TemplateId);
            if (mechanism == null) return "特殊机制信息暂不可用。";
            string status;
            if (mechanism.Enabled == 0) status = "暂未开放";
            else if (item.FormationPosition <= 0) status = "未穿戴";
            else
            {
                FaBaoRecord? winner = GetSelectedArtifactMechanism(item, inventory);
                status = !winner.HasValue ? "无法确认"
                    : winner.Value.Uid == item.Uid ? "已选用，入场后按条件生效"
                    : $"未选用：{winner.Value.Definition.Name}优先";
            }
            string description = string.IsNullOrWhiteSpace(mechanism.Description)
                ? "机制说明暂不可用。" : mechanism.Description.Trim();
            return description + "\n状态：" + status + "\n两件属性均计入，特殊机制仅选一件。";
        }

        public EquipmentDefinition GetFaBao(int id)
            => faBao.TryGetValue(id, out EquipmentDefinition value)
                ? value : EquipmentDefinition.Missing(id, HeroEquipmentKind.FaBao);

        public EquipmentDefinition GetEquipmentByFragment(int itemId)
        {
            return equipmentByFragment.TryGetValue(itemId, out int equipmentId)
                ? GetEquipment(equipmentId)
                : EquipmentDefinition.Missing(itemId, HeroEquipmentKind.Equipment);
        }

        public IEnumerable<int> EquipmentFragmentIds => equipmentByFragment.Keys;
        public bool IsEquipmentFragment(int itemId) => equipmentByFragment.ContainsKey(itemId);
        public int GetEquipmentComposeCost(int itemId)
            => fragmentComposeCost.TryGetValue(itemId, out int value) ? value : 0;

        public IReadOnlyList<FaBaoSearchDefinition> GetFaBaoSearches()
        {
            List<FaBaoSearchDefinition> values = new List<FaBaoSearchDefinition>(faBaoSearch.Values);
            values.Sort((left, right) =>
            {
                int quality = GetFaBao(right.FaBaoId).Quality.CompareTo(GetFaBao(left.FaBaoId).Quality);
                return quality != 0 ? quality : left.FaBaoId.CompareTo(right.FaBaoId);
            });
            return values;
        }

        public FaBaoSearchDefinition GetFaBaoSearch(int faBaoId)
            => faBaoSearch.TryGetValue(faBaoId, out FaBaoSearchDefinition value) ? value : null;

        public EquipmentRefineDefinition GetRefine(int level)
            => refine.TryGetValue(level, out EquipmentRefineDefinition value) ? value : null;

        public EquipmentAwakenDefinition GetAwaken(int level)
            => awaken.TryGetValue(level, out EquipmentAwakenDefinition value) ? value : null;

        public IReadOnlyList<int[]> GetAwakenAdditionalAttributes(int part, int level)
        {
            var totals = new SortedDictionary<int, int>();
            foreach (EquipmentAwakenDefinition stage in awaken.Values.Where(value => value.Level <= level))
                foreach (int[] attribute in stage.AdditionalAttributes ?? Array.Empty<int[]>())
                {
                    if (attribute == null || attribute.Length != 3 || attribute[0] != part) continue;
                    totals.TryGetValue(attribute[1], out int current);
                    totals[attribute[1]] = checked(current + attribute[2]);
                }
            return totals.Select(value => new[] { value.Key, value.Value }).ToArray();
        }

        public IEnumerable<EquipmentDivineDefinition> DivineLevels => divine.Values.OrderBy(row => row.Level);

        public EquipmentDivineDefinition GetDivine(int level)
            => divine.TryGetValue(level, out EquipmentDivineDefinition value) ? value : null;

        public int GetRefineMaterialExperience(int itemId)
            => refineMaterials.TryGetValue(itemId, out EquipmentMaterialDefinition value) ? value.RefineExperience : 0;

        public EquipmentMaterialDefinition GetItem(int itemId)
            => items.TryGetValue(itemId, out EquipmentMaterialDefinition value) ? value : null;

        // High-quality FaBao can exceed Int32 during multiplication even when the cost fits.
        private static int ApplyQualityRatio(int amount, int basisPoints)
            => checked((int)((long)amount * basisPoints / 10000));

        public int GetRefineExperience(int level, int quality)
        {
            if (!refine.TryGetValue(level, out EquipmentRefineDefinition value)) return 0;
            int ratio = qualities.TryGetValue(quality, out EquipmentQualityDefinition definition)
                ? definition.RefineRatio : 10000;
            return ApplyQualityRatio(value.Experience, ratio);
        }

        public IReadOnlyList<int> GetRefineMaterialIds()
        {
            List<int> values = new List<int>(refineMaterials.Keys);
            values.Sort();
            return values;
        }

        public IReadOnlyList<EquipmentDefinition> GetEquipmentSuit(int suitId)
        {
            List<EquipmentDefinition> result = new List<EquipmentDefinition>();
            foreach (EquipmentDefinition value in equipment.Values)
                if (value.Suit == suitId) result.Add(value);
            result.Sort((left, right) => left.Part.CompareTo(right.Part));
            return result;
        }

        public EquipmentSuitDefinition GetSuit(int suitId)
            => suits.TryGetValue(suitId, out EquipmentSuitDefinition value) ? value : null;

        public int GetStrengthCost(int nextLevel, int quality)
        {
            if (!strength.TryGetValue(nextLevel, out EquipmentStrengthDefinition value)
                || value.Cost == null || value.Cost.Length < 3) return 0;
            int ratio = qualities.TryGetValue(quality, out EquipmentQualityDefinition definition)
                ? definition.StrengthRatio : 0;
            return ApplyQualityRatio(value.Cost[2], ratio);
        }

        public int MaxStrengthLevel => strength.Count;
        public int MaxRefineLevel => refine.Keys.DefaultIfEmpty(0).Max();
        public int MaxFaBaoRefineLevel => faBaoRefine.Values
            .Where(value => value.Cost != null && value.Cost.Length > 0)
            .Select(value => value.Level).DefaultIfEmpty(0).Max();

        public int MaxFaBaoStrengthLevel => faBaoStrength.Count == 0 ? 0 : faBaoStrength.Keys.Max();

        public int GetFaBaoStrengthExperience(int level, int quality)
        {
            if (!faBaoStrength.TryGetValue(level, out FaBaoStrengthDefinition value)) return 0;
            int ratio = qualities.TryGetValue(quality, out EquipmentQualityDefinition definition)
                && definition.FaBaoStrengthRatio > 0 ? definition.FaBaoStrengthRatio : 10000;
            return ApplyQualityRatio(value.Experience, ratio);
        }

        public FaBaoRefineDefinition GetFaBaoRefine(int level)
            => faBaoRefine.TryGetValue(level, out FaBaoRefineDefinition value) ? value : null;

        public EquipmentMasterDefinition GetMaster(int type, int level)
            => masters.TryGetValue(type, out Dictionary<int, EquipmentMasterDefinition> values)
                && values.TryGetValue(level, out EquipmentMasterDefinition value) ? value : null;

        public int GetMasterLevel(int type, int minimumCultivationLevel)
        {
            if (!masters.TryGetValue(type, out Dictionary<int, EquipmentMasterDefinition> values)) return 0;
            int result = 0;
            foreach (EquipmentMasterDefinition value in values.Values)
                if (value.Condition <= minimumCultivationLevel && value.Level > result) result = value.Level;
            return result;
        }

        public void Clear()
        {
            equipment.Clear(); faBao.Clear(); strength.Clear(); suits.Clear(); equipmentByFragment.Clear(); fragmentComposeCost.Clear();
            faBaoSearch.Clear();
            refine.Clear(); awaken.Clear(); divine.Clear(); items.Clear(); refineMaterials.Clear(); qualities.Clear();
            faBaoStrength.Clear(); faBaoRefine.Clear(); masters.Clear();
        }

        private void LoadFaBaoCultivation()
        {
            LoadByLevel("ProjectXData/Configs/fabao_qianghua", faBaoStrength);
            LoadByLevel("ProjectXData/Configs/fabao_jinglian", faBaoRefine);
            ClientLog.Info("Config", "Loaded FaBao cultivation configs",
                $"strength={faBaoStrength.Count}, refine={faBaoRefine.Count}");
        }

        private void LoadMasters()
        {
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/master");
            if (asset == null) throw new InvalidOperationException("Equipment master config is missing: Resources/ProjectXData/Configs/master.json");
            EquipmentMasterDefinition[] values = JsonConvert.DeserializeObject<EquipmentMasterDefinition[]>(asset.text)
                ?? Array.Empty<EquipmentMasterDefinition>();
            foreach (EquipmentMasterDefinition value in values)
            {
                if (value == null || value.Type < 1 || value.Level < 1) continue;
                if (!masters.TryGetValue(value.Type, out Dictionary<int, EquipmentMasterDefinition> group))
                {
                    group = new Dictionary<int, EquipmentMasterDefinition>();
                    masters[value.Type] = group;
                }
                group[value.Level] = value;
            }
            ClientLog.Info("Config", "Loaded ProjectXData/Configs/master", $"types={masters.Count}, records={values.Length}");
        }

        private void LoadCultivation()
        {
            LoadByLevel("ProjectXData/Configs/equip_jinglian", refine);
            LoadByLevel("ProjectXData/Configs/equip_juexing", awaken);
            LoadByLevel("ProjectXData/Configs/equip_shenzhu", divine);
            TextAsset qualityAsset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/quality");
            if (qualityAsset == null) throw new InvalidOperationException("Equipment quality config is missing: Resources/ProjectXData/Configs/quality.json");
            EquipmentQualityDefinition[] qualityValues = JsonConvert.DeserializeObject<EquipmentQualityDefinition[]>(qualityAsset.text)
                ?? Array.Empty<EquipmentQualityDefinition>();
            foreach (EquipmentQualityDefinition value in qualityValues)
                if (value != null && value.Quality > 0 && value.RefineRatio > 0) qualities[value.Quality] = value;
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/item");
            if (asset == null) throw new InvalidOperationException("Equipment material config is missing: Resources/ProjectXData/Configs/item.json");
            EquipmentMaterialDefinition[] values = JsonConvert.DeserializeObject<EquipmentMaterialDefinition[]>(asset.text)
                ?? Array.Empty<EquipmentMaterialDefinition>();
            foreach (EquipmentMaterialDefinition value in values)
            {
                if (value == null || value.Id <= 0) continue;
                items[value.Id] = value;
                if (value.Type == 4 && value.RefineExperience > 0)
                    refineMaterials[value.Id] = value;
            }
            ClientLog.Info("Config", "Loaded equipment cultivation configs",
                $"refine={refine.Count}, awaken={awaken.Count}, divine={divine.Count}, materials={refineMaterials.Count}, qualities={qualities.Count}");
        }

        private static void LoadByLevel<T>(string resourcePath, IDictionary<int, T> target) where T : class
        {
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>(resourcePath);
            if (asset == null) throw new InvalidOperationException($"Equipment cultivation config is missing: Resources/{resourcePath}.json");
            JArray values = JArray.Parse(asset.text);
            foreach (JToken token in values)
            {
                int level = token.Value<int?>("level") ?? -1;
                T value = token.ToObject<T>();
                if (level >= 0 && value != null) target[level] = value;
            }
        }

        private void LoadComposition()
        {
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/hecheng");
            if (asset == null) throw new InvalidOperationException("Equipment composition config is missing: Resources/ProjectXData/Configs/hecheng.json");
            EquipmentComposeDefinition[] values = JsonConvert.DeserializeObject<EquipmentComposeDefinition[]>(asset.text)
                ?? Array.Empty<EquipmentComposeDefinition>();
            foreach (EquipmentComposeDefinition value in values)
            {
                if (value == null || value.Items == null || value.Target == null || value.Target.Length < 2) continue;
                if (value.Type == 8 && value.Target[1] > 0)
                {
                    List<int> fragmentIds = new List<int>();
                    List<int> fragmentCosts = new List<int>();
                    foreach (int[] item in value.Items)
                    {
                        if (item == null || item.Length < 3 || item[0] <= 0 || item[2] <= 0) continue;
                        fragmentIds.Add(item[0]);
                        fragmentCosts.Add(item[2]);
                    }
                    if (fragmentIds.Count > 0)
                        faBaoSearch[value.Target[1]] = new FaBaoSearchDefinition
                        {
                            ComposeId = value.Id,
                            FaBaoId = value.Target[1],
                            FragmentIds = fragmentIds.ToArray(),
                            FragmentCosts = fragmentCosts.ToArray(),
                        };
                    continue;
                }
                if (value.Type != 4 || value.Items.Length != 1 || value.Items[0] == null
                    || value.Items[0].Length < 3 || value.Target[0] <= 0) continue;
                int fragmentId = value.Items[0][0];
                if (fragmentId > 0)
                {
                    equipmentByFragment[fragmentId] = value.Target[0];
                    fragmentComposeCost[fragmentId] = value.Items[0][2];
                }
            }
            ClientLog.Info("Config", "Loaded equipment fragment composition", $"{equipmentByFragment.Count} records");
        }

        private void LoadSuits()
        {
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/suit");
            if (asset == null) throw new InvalidOperationException("Equipment suit config is missing: Resources/ProjectXData/Configs/suit.json");
            EquipmentSuitDefinition[] values = JsonConvert.DeserializeObject<EquipmentSuitDefinition[]>(asset.text)
                ?? Array.Empty<EquipmentSuitDefinition>();
            foreach (EquipmentSuitDefinition value in values)
                if (value != null && value.Id > 0) suits[value.Id] = value;
            ClientLog.Info("Config", "Loaded ProjectXData/Configs/suit", $"{suits.Count} records");
        }

        private void LoadStrength()
        {
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/equip_qianghua");
            if (asset == null) throw new InvalidOperationException("Equipment strength config is missing: Resources/ProjectXData/Configs/equip_qianghua.json");
            EquipmentStrengthDefinition[] values = JsonConvert.DeserializeObject<EquipmentStrengthDefinition[]>(asset.text)
                ?? Array.Empty<EquipmentStrengthDefinition>();
            foreach (EquipmentStrengthDefinition value in values)
                if (value != null && value.Level > 0) strength[value.Level] = value;
            ClientLog.Info("Config", "Loaded ProjectXData/Configs/equip_qianghua", $"{strength.Count} records");
        }

        private static void Load(string resourcePath, IDictionary<int, EquipmentDefinition> target)
        {
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>(resourcePath);
            if (asset == null) throw new InvalidOperationException($"Equipment config is missing: Resources/{resourcePath}.json");
            EquipmentDefinition[] values = JsonConvert.DeserializeObject<EquipmentDefinition[]>(asset.text)
                ?? Array.Empty<EquipmentDefinition>();
            foreach (EquipmentDefinition value in values)
                if (value != null && value.Id > 0) target[value.Id] = value;
            ClientLog.Info("Config", $"Loaded {resourcePath}", $"{target.Count} records");
        }
    }
}
