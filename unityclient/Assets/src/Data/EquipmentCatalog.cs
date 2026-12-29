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
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("parts")] public int[] Parts { get; set; }
        [JsonProperty("quality_min")] public int Minimum { get; set; }
        [JsonProperty("passive_skill_id")] public int Skill { get; set; }
        [JsonProperty("value1")] public int[] Values { get; set; }
        [JsonProperty("value2")] public int[] Secondary { get; set; }
        public bool Allows(EquipmentDefinition item) => Skill > 0 && Minimum <= item.Quality && Array.IndexOf(Parts, item.Part) >= 0;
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

        public int AffixQuality(int id) => affixDescriptions.TryGetValue(id, out var line) ? line.Minimum : 1;
        public IEnumerable<int> SelectableAffixes(int part) => affixDescriptions.Values
            .Where(a => a.Skill > 0 && a.Id > 0 && a.Id <= 68 && (part == 0 || Array.IndexOf(a.Parts, part) >= 0))
            .OrderBy(a => a.Id).Select(a => a.Id);

        public bool CanReceive(EquipmentDefinition item, int id)
            => affixDescriptions.TryGetValue(id, out var def) && def.Allows(item);

        public int RemainingAffixes(HeroEquipmentRecord item) =>
            affixDescriptions.Values.Count(a => a.Allows(item.Definition) && !item.Lines.Any(x => x.Id == a.Id));

        public HeroEquipmentAffix ResolveLine(int id, int tier, uint seed, int mask)
        {
            if (!affixDescriptions.TryGetValue(id, out var line) || tier < 1 || tier > 3)
                return new HeroEquipmentAffix(seed, id, tier, mask, "", "失效词条", "", 0, 0);
            return new HeroEquipmentAffix(seed, id, tier, mask, line.Key, line.Name,
                line.CombatDescriptions[tier-1], line.Values[tier-1], line.Secondary[tier-1]);
        }

        public string GetAffixSummary(HeroEquipmentAffix line)
        {
            // One-line summaries for the ten-roll grid. Values come from the same tier as the comparison.
            string p = (line.Value1 / 100m).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            string q = (line.Value2 / 100m).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            switch (line.Key)
            {
                case "SHIELD-01": return $"自施护盾消失，按吸收量的{p}%伤害敌方全体。";
                case "SHIELD-02": return $"自施护盾的{p}%分享给低血量友军。";
                case "SHIELD-03": return $"护盾吸收伤害后消失，自身回血{p}%。";
                case "SHIELD-04": return $"行动结束仍有护盾，获得{line.Value1}战意。";
                case "HEAL-01": return $"将溢出治疗的{p}%转为护盾。";
                case "HEAL-02": return $"对生命低于{q}%的目标主动治疗量+{p}%。";
                case "HEAL-03": return $"净化友方减益后，目标获得{p}%免伤。";
                case "HEAL-04": return $"主动复活成功后，目标获得{p}%免伤。";
                case "GUARD-01": return $"援护后反击，造成自身攻击{p}%的伤害。";
                case "GUARD-02": return $"成功嘲讽后，恢复自身生命上限的{p}%。";
                case "GUARD-03": return $"分担伤害时额外减伤{p}%。";
                case "GUARD-04": return $"开战前两回合，全队减伤+{p}%。";
                case "COUNTER-01": return $"反击造成生命损失后，回复该值的{p}%。";
                case "COUNTER-02": return $"反震后将伤害的{p}%转为护盾。";
                case "COUNTER-03": return $"反击后有{p}%概率缩短常规技能冷却。";
                case "COUNTER-04": return $"受到重创后，反震概率和伤害提高{p}%。";
                case "CRIT-01": return "攻击残血目标时，暴击率和暴击伤害提高。";
                case "CRIT-02": return $"命中未暴击可叠加暴击率，最多{line.Value2}层。";
                case "CRIT-03": return $"非反击击杀时，溢出伤害的{p}%溅射。";
                case "CRIT-04": return $"击杀后有{p}%概率缩短主动技能冷却。";
                case "COMBO-01": return $"每段追加攻击增伤{p}%，最多{line.Value2}层。";
                case "COMBO-02": return "追加攻击提高命中率和伤害，反击除外。";
                case "COMBO-03": return $"非反击击杀后，下次追加攻击增伤{p}%。";
                case "COMBO-04": return $"打出多段攻击后，获得{line.Value1}战意。";
                case "BREAK-01": return $"攻击持盾目标时，伤害提高{p}%。";
                case "BREAK-02": return $"破盾后使目标受到的伤害提高{p}%。";
                case "BREAK-03": return $"法术攻击法防降低的目标，忽略{p}%防御。";
                case "BREAK-04": return $"破盾或驱散敌方增益后，获得{line.Value1}战意。";
                case "CONTROL-01": return $"开战前两回合，速度提高{p}%。";
                case "CONTROL-02": return $"硬控成功后，有{p}%概率延长控制。";
                case "CONTROL-03": return $"控制被抵抗时，有{p}%概率获得{line.Value2}战意。";
                case "CONTROL-04": return "攻击被硬控的目标时，提高命中率和伤害。";
                case "DOT-01": return $"敌方中毒达到{line.Value2}层，有{p}%概率传毒。";
                case "DOT-02": return $"灼烧移除时结算剩余伤害的{p}%。";
                case "DOT-03": return $"攻击中毒、灼烧或流血目标时增伤{p}%。";
                case "DOT-04": return $"持续伤害造成生命损失时，回复该值的{p}%。";
                case "DEBUFF-01": return $"禁疗目标受到主动治疗后，减速{p}%。";
                case "DEBUFF-02": return $"成功施加易伤后，目标双防降低{p}%。";
                case "DEBUFF-03": return $"目标每有一类负面状态，伤害提高{p}%。";
                case "DEBUFF-04": return $"驱散敌方增益后，自身攻击提高{p}%。";
                case "DEATH-01": return $"阵亡后，其他存活队友获得{p}%免伤。";
                case "DEATH-02": return $"每有非召唤单位阵亡，自身攻击提高{p}%。";
                case "DEATH-03": return $"召唤物攻击提高{p}%，生命提高{q}%。";
                case "DEATH-04": return $"直接攻击时有{p}%概率延长禁复活。";
                case "TACTIC-01": return $"开战时，同队最高阶携带者获得{line.Value1}战意。";
                case "TACTIC-02": return $"使用常规技后，获得{line.Value1}战意。";
                case "TACTIC-03": return $"战法消耗降低{line.Value1}战意，同队取最高。";
                case "TACTIC-04": return $"战意至少{line.Value2}且未释放战法时减伤{p}%。";
                case "HEAL-05": return $"治疗生命低于{q}%的友军，获得{line.Value1}战意。";
                case "CLEANSE-01": return $"净化负面状态后，自身增伤提高{p}%。";
                case "BREAK-05": return "驱散增益后，为生命最低的友军提供护盾。";
                case "GUARD-05": return $"分担伤害后存活，获得生命上限{p}%的护盾。";
                case "COUNTER-05": return $"反震造成生命损失且存活，获得{line.Value1}战意。";
                case "COUNTER-06": return "反震造成生命损失后，治疗生命最低的友军。";
                case "DOT-05": return $"主攻击命中流血目标后，获得{line.Value1}战意。";
                case "TACTIC-05": return $"主攻击击杀目标后，额外获得{line.Value1}战意。";
                case "TACTIC-06": return $"敌方反击或二次攻击时，获得{line.Value1}战意。";
                case "DEBUFF-05": return $"施加易伤后，使目标减速{p}%。";
                case "GUARD-06": return $"成功降低敌方攻击后，全队减伤提高{p}%。";
                case "HEAL-06": return $"有效治疗后，目标物防提高{p}%。";
                case "BREAK-06": return "主攻击命中持盾目标时可能缩短常规技冷却。";
                case "BREAK-07": return "主攻击破盾后，向另一名敌人溅射伤害。";
                case "HEAL-07": return $"有效治疗后有{p}%概率缩短复活技能冷却。";
                case "DOT-06": return $"保留灼烧，额外结算剩余伤害的{p}%。";
                case "DOT-07": return $"消耗灼烧，额外结算剩余伤害的{p}%。";
                case "GUARD-07": return "受到主攻击后存活，叠加鼓舞提高全队攻击。";
                case "BREAK-08": return $"主攻击命中持盾目标后，攻击提高{p}%。";
                case "DEBUFF-06": return "施加指定减益后，提高本次行动的后续伤害。";
                default: return "选中后查看详细效果。";
            }
        }

        public string GetAffixDescription(HeroEquipmentAffix affix)
        {
            if (!affixDescriptions.TryGetValue(affix.Id, out EquipmentAffixDescription definition)
                || definition.Key != affix.Key || affix.Tier < 1
                || definition.CombatDescriptions == null || affix.Tier > definition.CombatDescriptions.Length)
                return "词条说明暂不可用。";
            string description = definition.CombatDescriptions[affix.Tier - 1];
            return string.IsNullOrWhiteSpace(description) ? "词条说明暂不可用。" :
                description.Replace("\r", "").Replace("\n", "");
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
