using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using ProjectX.Diagnostics;
using UnityEngine;

namespace ProjectX.Data
{
    [Serializable]
    internal sealed class ShopDefinition
    {
        [JsonProperty("id")] public ushort Id { get; set; }
        [JsonProperty("type")] public byte Type { get; set; }
        [JsonProperty("cell")] public byte Grid { get; set; }
        [JsonProperty("itemid")] public int[] Item { get; set; }
        [JsonProperty("count")] public int[] Count { get; set; }
        [JsonProperty("price")] public int[][] Price { get; set; }
        [JsonProperty("first_price")] public int FirstPrice { get; set; }
        [JsonProperty("price_real")] public int[] PricePercentages { get; set; }
    }

    [Serializable]
    internal sealed class ShopItemDefinition
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("des")] public string Description { get; set; }
        [JsonProperty("pic")] public int Picture { get; set; }
        [JsonProperty("quality")] public int Quality { get; set; }
        [JsonProperty("type")] public int Type { get; set; }
        [JsonProperty("item_from")] public string Source { get; set; }
    }

    [Serializable]
    internal sealed class SynthesisDefinition
    {
        [JsonProperty("id")] public int Id { get; set; }
        [JsonProperty("type")] public int Type { get; set; }
        [JsonProperty("item")] public int[][] Items { get; set; }
    }

    public sealed class ShopCatalog
    {
        private readonly Dictionary<ushort, ShopDefinition> shops = new Dictionary<ushort, ShopDefinition>();
        private readonly Dictionary<int, ShopItemDefinition> items = new Dictionary<int, ShopItemDefinition>();
        private readonly Dictionary<int, ShopItemDefinition> cocosItems = new Dictionary<int, ShopItemDefinition>();
        private bool cocosItemsLoaded;
        private readonly Dictionary<int, SynthesisDefinition> synthesis =
            new Dictionary<int, SynthesisDefinition>();
        private readonly Dictionary<int, int> synthesisCosts = new Dictionary<int, int>();

        public ShopCatalog()
        {
            Load("ProjectXData/Configs/shop", shops, value => value.Id);
            Load("ProjectXData/Configs/item", items, value => value.Id);
            Load("ProjectXData/Configs/hecheng", synthesis, value => value.Id);
            foreach (SynthesisDefinition definition in synthesis.Values)
            {
                if (definition.Type != 2 && definition.Type != 4) continue;
                int itemId = definition.Items != null && definition.Items.Length > 0
                    ? Value(definition.Items[0], 0)
                    : 0;
                int cost = definition.Items != null && definition.Items.Length > 0
                    ? Value(definition.Items[0], 2)
                    : 0;
                if (itemId > 0 && cost > 0) synthesisCosts[itemId] = cost;
            }
        }

        public int GetDisplayItemId(ushort id)
        {
            ShopDefinition definition = Get(id);
            if (definition.Item == null || definition.Item.Length == 0) return 0;
            return definition.Item[0];
        }

        public int GetSynthesisCost(int itemId) =>
            synthesisCosts.TryGetValue(itemId, out int cost) ? cost : 0;

        public RewardRecord DescribeReward(int type, int id, uint amount)
        {
            EnsureCocosItems();
            int displayId = id > 0 ? id : type;
            ShopItemDefinition item = FindCocosItem(displayId) ?? FindCocosItem(type)
                ?? FindItem(displayId) ?? FindItem(type);
            return new RewardRecord(type, checked((uint)Math.Max(0, id)), amount,
                NonEmpty(item?.Name, $"奖励 #{(id > 0 ? id : type)}"), item?.Picture ?? 0,
                item?.Quality ?? 0);
        }

        public RewardRecord DescribeServerReward(int type, int id, uint amount)
        {
            int displayId = id > 0 ? id : type;
            ShopItemDefinition item = FindItem(displayId) ?? FindItem(type);
            return new RewardRecord(type, checked((uint)Math.Max(0, id)), amount,
                NonEmpty(item?.Name, $"奖励 #{displayId}"), item?.Picture ?? 0,
                item?.Quality ?? 0);
        }

        public bool TryGetItemPresentation(int itemId, out string description, out string source)
        {
            EnsureCocosItems();
            ShopItemDefinition item = FindCocosItem(itemId) ?? FindItem(itemId);
            description = item?.Description ?? string.Empty;
            source = item?.Source ?? string.Empty;
            return item != null;
        }

        public bool TryGetServerItemPresentation(int itemId, out string description, out string source)
        {
            ShopItemDefinition item = FindItem(itemId);
            description = item?.Description ?? string.Empty;
            source = item?.Source ?? string.Empty;
            return item != null;
        }

        public bool IsCocosHeroSoul(int itemId)
        {
            EnsureCocosItems();
            ShopItemDefinition item = FindCocosItem(itemId);
            return item != null && item.Type == 2;
        }

        // The legacy Lua entries for these IDs disagree with the single-player item table.
        public static bool UsesNativePresentation(int id) =>
            id == 400 || id == 402 || (id >= 851 && id <= 855) || (id >= 1000 && id <= 1002)
            || (id >= 2401 && id <= 2462) || (id >= 4605 && id <= 4644);

        private ShopItemDefinition FindCocosItem(int id) =>
            UsesNativePresentation(id) ? FindItem(id) :
            cocosItems.TryGetValue(id, out ShopItemDefinition value) ? value : null;

        private void EnsureCocosItems()
        {
            if (cocosItemsLoaded) return;
            cocosItemsLoaded = true;
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>("Lua/Data/ItemCatalog.lua")
                ?? ProjectX.Foundation.ResourceLoader.Load<TextAsset>("Lua/Data/ItemCatalog");
            if (asset == null) return;
            foreach (string entry in SplitLuaEntries(asset.text))
            {
                Match idMatch = Regex.Match(entry, @"\bid\s*=\s*(-?\d+)");
                Match nameMatch = Regex.Match(entry, @"\bname\s*=\s*""([^""]*)""");
                Match descriptionMatch = Regex.Match(entry, @"\bdes\s*=\s*""([^""]*)""");
                Match pictureMatch = Regex.Match(entry, @"\bpic\s*=\s*(-?\d+)");
                Match qualityMatch = Regex.Match(entry, @"\bquality\s*=\s*(-?\d+)");
                Match typeMatch = Regex.Match(entry, @"\btype\s*=\s*(-?\d+)");
                Match sourceMatch = Regex.Match(entry, @"\bitem_from\s*=\s*""([^""]*)""");
                if (!idMatch.Success) continue;
                int itemId = int.Parse(idMatch.Groups[1].Value);
                cocosItems[itemId] = new ShopItemDefinition
                {
                    Id = itemId,
                    Name = nameMatch.Success ? nameMatch.Groups[1].Value : string.Empty,
                    Description = descriptionMatch.Success ? descriptionMatch.Groups[1].Value : string.Empty,
                    Picture = pictureMatch.Success ? int.Parse(pictureMatch.Groups[1].Value) : 0,
                    Quality = qualityMatch.Success ? int.Parse(qualityMatch.Groups[1].Value) : 0,
                    Type = typeMatch.Success ? int.Parse(typeMatch.Groups[1].Value) : 0,
                    Source = sourceMatch.Success ? sourceMatch.Groups[1].Value : string.Empty
                };
            }
        }

        private static IEnumerable<string> SplitLuaEntries(string source)
        {
            int depth = 0;
            int start = -1;
            bool inString = false;
            bool escaped = false;
            for (int index = 0; index < source.Length; index++)
            {
                char value = source[index];
                if (inString)
                {
                    if (escaped) escaped = false;
                    else if (value == '\\') escaped = true;
                    else if (value == '"') inString = false;
                    continue;
                }
                if (value == '"') { inString = true; continue; }
                if (value == '{')
                {
                    depth++;
                    if (depth == 2) start = index;
                }
                else if (value == '}')
                {
                    if (depth == 2 && start >= 0)
                    {
                        yield return source.Substring(start, index - start + 1);
                        start = -1;
                    }
                    if (depth > 0) depth--;
                }
            }
        }

        public bool IsShard(int itemId)
        {
            ShopItemDefinition item = FindItem(itemId);
            return item != null && (item.Type == 2 || item.Type == 7);
        }

        public ShopRecord Build(byte grid, ushort id, ushort buyCount, string fallbackName,
            string fallbackDescription, int fallbackPicture, int fallbackQuality)
        {
            EnsureCocosItems();
            ShopDefinition definition = Get(id);
            int rewardType = Value(definition.Item, 0);
            int rewardId = Value(definition.Item, 1);
            uint rewardAmount = checked((uint)Math.Max(0, Value(definition.Item, 2)));
            int configuredCostType = definition.Price != null && definition.Price.Length > 0
                ? Value(definition.Price[0], 0)
                : 0;
            // The authoritative server NoLockDelCostMaterial path charges both HDAT_BANG_YB/60001
            // and HDAT_YB/60003 through AddTongBao(type=0), so the displayed balance must follow
            // the actual unbound-premium update (60003) rather than the legacy icon/config id.
            int costType = configuredCostType == CurrencyIds.BoundPremium
                ? CurrencyIds.Premium
                : configuredCostType;
            int baseCost = definition.Price != null && definition.Price.Length > 0
                ? Value(definition.Price[0], 2)
                : 0;
            int limit = definition.Count != null && definition.Count.Length > 1
                ? definition.Count[1]
                : -1;

            ShopItemDefinition item = FindItem(rewardType);
            if (UsesNativePresentation(rewardType) && item != null)
            {
                fallbackName = item.Name;
                fallbackDescription = item.Description;
                fallbackPicture = item.Picture;
                fallbackQuality = item.Quality;
            }
            ShopItemDefinition cocosItem = FindCocosItem(rewardType);
            ShopItemDefinition currency = FindItem(configuredCostType) ?? FindItem(costType);
            // The shipped Lua catalog is the visual authority for normal items, while
            // hero-soul entries (item type 2) intentionally use their item-id portrait
            // from the current JSON catalog. This mirrors Cocos GetItemCellValue output.
            int picture = cocosItem?.Type == 2 && cocosItem.Picture > 0
                ? cocosItem.Picture
                : fallbackPicture > 0 ? fallbackPicture : item?.Picture ?? 0;
            return new ShopRecord(grid, id, buyCount, rewardType, rewardId, rewardAmount,
                NonEmpty(fallbackName, item?.Name, $"商品 #{rewardType}"),
                NonEmpty(fallbackDescription, item?.Description, "暂无描述"),
                picture,
                fallbackQuality > 0 ? fallbackQuality : item?.Quality ?? 0,
                costType, currency?.Picture ?? 0, NonEmpty(currency?.Name, $"货币 #{costType}"),
                baseCost, limit, definition.PricePercentages, firstPrice: definition.FirstPrice);
        }

        public void Clear()
        {
            shops.Clear();
            items.Clear();
            synthesis.Clear();
            synthesisCosts.Clear();
        }

        private ShopDefinition Get(ushort id) => shops.TryGetValue(id, out ShopDefinition value)
            ? value
            : throw new InvalidOperationException($"Shop config is missing id={id}.");

        private ShopItemDefinition FindItem(int id) =>
            items.TryGetValue(id, out ShopItemDefinition value) ? value : null;

        private static int Value(int[] values, int index) =>
            values != null && index >= 0 && index < values.Length ? values[index] : 0;

        private static string NonEmpty(params string[] values)
        {
            foreach (string value in values)
                if (!string.IsNullOrWhiteSpace(value)) return value;
            return string.Empty;
        }

        private static void Load<T, TKey>(string resourcePath, IDictionary<TKey, T> target, Func<T, TKey> key)
            where T : class
        {
            TextAsset asset = ProjectX.Foundation.ResourceLoader.Load<TextAsset>(resourcePath);
            if (asset == null) throw new InvalidOperationException($"Shop config is missing: Resources/{resourcePath}.json");
            T[] values = JsonConvert.DeserializeObject<T[]>(asset.text) ?? Array.Empty<T>();
            foreach (T value in values)
                if (value != null) target[key(value)] = value;
            ClientLog.Info("Config", $"Loaded {resourcePath}", $"{target.Count} records");
        }
    }
}
