using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UnityEngine;

namespace ProjectX.Data
{
    public sealed class WorldChapterVisualDefinition
    {
        public uint Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BundleId { get; set; }
        public int BossRewardId { get; set; }
        public string Background { get; set; } = string.Empty;
        public string ButtonImage { get; set; } = string.Empty;
        public Vector2 Position { get; set; }
    }

    public sealed class WorldMapVisualDefinition
    {
        public int Id { get; set; }
        public string Folder { get; set; } = string.Empty;
        public Vector2[] RoleCoordinates { get; set; } = Array.Empty<Vector2>();
        public Vector2[] MonsterCoordinates { get; set; } = Array.Empty<Vector2>();
        public Vector2[] CameraCoordinates { get; set; } = Array.Empty<Vector2>();
        public Vector2 Size { get; set; }
    }

    public sealed class ChapterGearDrop
    {
        public int Equipment, Chance, Pieces, Bonus, First, Second, Weight;
        public string Theme;
    }

    public sealed class WorldStageVisualDefinition
    {
        public uint MapId { get; set; }
        public uint Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Quality { get; set; }
        public int MonsterPicture { get; set; }
        public float MonsterScale { get; set; } = 1f;
        public int Hope { get; set; }
        public int LevelLimit { get; set; }
        public int MaxAttempts { get; set; }
        public int FirstEquipmentId { get; set; }
        public ChapterGearDrop Drop { get; set; }
        public WorldConfiguredReward[] ShowRewards { get; set; } = Array.Empty<WorldConfiguredReward>();
    }

    public readonly struct WorldConfiguredReward
    {
        public WorldConfiguredReward(int type, int id, int amount)
        {
            Type = type;
            Id = id;
            Amount = amount;
        }

        public int Type { get; }
        public int Id { get; }
        public int Amount { get; }
    }

    public sealed class WorldAchievementDefinition
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public int Condition { get; set; }
        public WorldConfiguredReward Reward { get; set; }
    }

    public static class WorldVisualCatalog
    {
        private sealed class StageSource
        {
            public uint MapId;
            public string Name;
            public string Description;
            public int Quality;
            public int FightId;
            public int Hope;
            public int LevelLimit;
            public int MaxAttempts;
            public int FirstEquipmentId;
            public ChapterGearDrop Drop;
            public WorldConfiguredReward[] ShowRewards;
        }

        private readonly struct MonsterSource
        {
            public MonsterSource(int picture, float scale)
            {
                Picture = picture;
                Scale = scale;
            }

            public int Picture { get; }
            public float Scale { get; }
        }

        private static readonly Dictionary<uint, WorldChapterVisualDefinition> Chapters =
            new Dictionary<uint, WorldChapterVisualDefinition>();
        private static readonly Dictionary<int, WorldMapVisualDefinition> Maps =
            new Dictionary<int, WorldMapVisualDefinition>();
        private static readonly Dictionary<uint, WorldStageVisualDefinition> Stages =
            new Dictionary<uint, WorldStageVisualDefinition>();
        private static readonly Dictionary<uint, WorldConfiguredReward[]> BoxRewards =
            new Dictionary<uint, WorldConfiguredReward[]>();
        private static readonly Dictionary<int, List<WorldAchievementDefinition>> Achievements =
            new Dictionary<int, List<WorldAchievementDefinition>>();
        private static readonly Dictionary<int, int> PlayerExperienceLimits = new Dictionary<int, int>();
        private static bool loaded;
        private static bool experienceLoaded;

        public static IEnumerable<WorldStageVisualDefinition> MainGearStages
        {
            get { EnsureLoaded(); return Stages.Values.Where(s=>s.Drop!=null && s.MapId>=1001 && s.MapId<2000); }
        }

        public static bool TryGetChapter(uint id, out WorldChapterVisualDefinition value)
        {
            EnsureLoaded();
            return Chapters.TryGetValue(id, out value);
        }

        public static bool TryGetMap(int id, out WorldMapVisualDefinition value)
        {
            EnsureLoaded();
            return Maps.TryGetValue(id, out value);
        }

        // Chapter lengths vary, and a player can be replaying a different chapter.
        public static int MainStageCount(uint chapterId)
        {
            EnsureLoaded();
            return Stages.Values.Count(s => s.MapId == chapterId);
        }

        public static bool TryGetMainStagePosition(uint id, out uint chapter, out int step)
        {
            chapter = 0;
            step = 0;
            if (id == 0 || !TryGetStage(id, out var stage) || stage.MapId <= 1000 || stage.MapId >= 2000)
                return false;
            chapter = stage.MapId - 1000;
            step = Stages.Values.Count(s => s.MapId == stage.MapId && s.Id <= id);
            return true;
        }

        public static bool TryGetStage(uint id, out WorldStageVisualDefinition value)
        {
            EnsureLoaded();
            return Stages.TryGetValue(id, out value);
        }

        public static void PreloadPlayerExperience()
        {
            // The first HUD refresh can precede the realm snapshot. It only needs this small table.
            if (!experienceLoaded)
            {
                string experience = Load("exp_dat");
                if (!string.IsNullOrEmpty(experience)) ParseExperience(experience);
                experienceLoaded = true;
            }
        }

        public static int GetPlayerExperienceLimit(int level)
        {
            PreloadPlayerExperience();
            return PlayerExperienceLimits.TryGetValue(level, out int value) ? value : 0;
        }

        public static bool TryGetBoxRewards(uint id, out WorldConfiguredReward[] value)
        {
            EnsureLoaded();
            return BoxRewards.TryGetValue(id, out value);
        }

        public static IReadOnlyList<WorldAchievementDefinition> GetAchievements(int type)
        {
            EnsureLoaded();
            return Achievements.TryGetValue(type, out List<WorldAchievementDefinition> values)
                ? values : Array.Empty<WorldAchievementDefinition>();
        }

        private static readonly string[] WorldTables =
        {
            "monster_boss_basic_dat", "maplist_dat", "fight_config_dat", "bigmap_dat", "map_res_dat",
            "main_dungeon_fight_dat", "main_dungeon_monster_dat", "reward_fixed_dat", "map_achievement_dat"
        };
        private static Task loading;

        // Read Unity assets on the main thread, then parse only immutable text.
        // The catalog is shared by every slot. Never publish partial dictionaries.
        public static System.Collections.IEnumerator Preload(Func<bool> stillCurrent)
        {
            if (loaded || loading != null) yield break;
            var tables = new Dictionary<string, string>();
            foreach (string name in WorldTables)
            {
                yield return PlayerContent.Preload<TextAsset>("ProjectXData/World/" + name);
                if (loaded || loading != null || !stillCurrent()) yield break;
                tables.Add(name, Load(name));
                yield return null;
                if (loaded || loading != null || !stillCurrent()) yield break;
            }
            loading = Task.Run(() => ParseWorld(tables));
            while (!loaded && !loading.IsCompleted) yield return null;
            EnsureLoaded();
        }

        private static void EnsureLoaded()
        {
            if (loaded) return;
            // A direct entry before warmup must use the same parser and wait for
            // any in-flight parse instead of racing it or parsing a second copy.
            if (loading == null) ParseWorld(WorldTables.ToDictionary(name => name, Load));
            else loading.GetAwaiter().GetResult();
            loaded = true;
            loading = null;
        }

        private static void ParseWorld(Dictionary<string, string> tables)
        {
            string bigMap = tables["bigmap_dat"];
            string mapRes = tables["map_res_dat"];
            string mapList = tables["maplist_dat"];
            string fightConfig = tables["fight_config_dat"];
            string monsters = tables["monster_boss_basic_dat"];
            string mainFights = tables["main_dungeon_fight_dat"];
            string mainMonsters = tables["main_dungeon_monster_dat"];
            string boxRewards = tables["reward_fixed_dat"];
            string achievements = tables["map_achievement_dat"];
            if (string.IsNullOrEmpty(bigMap) || string.IsNullOrEmpty(mapRes)
                || string.IsNullOrEmpty(mapList) || string.IsNullOrEmpty(fightConfig)
                || string.IsNullOrEmpty(monsters) || string.IsNullOrEmpty(mainFights)
                || string.IsNullOrEmpty(mainMonsters))
            {
                throw new InvalidOperationException("[World] Unity world visual configuration is missing from Resources/ProjectXData/World.");
            }

            ParseChapters(bigMap);
            ParseMaps(mapRes);
            if (!string.IsNullOrEmpty(boxRewards)) ParseBoxRewards(boxRewards);
            if (!string.IsNullOrEmpty(achievements)) ParseAchievements(achievements);

            var fightMonsters = new Dictionary<int, int>();
            // Main dungeon projections are exported from the same formal Excel as the server.
            foreach (string source in new[] { fightConfig, mainFights })
            foreach (string entry in SplitEntries(source))
            {
                if (TryGetInt(entry, "id", out int id) && TryGetInt(entry, "show", out int show))
                    fightMonsters[id] = show;
            }

            var monsterPictures = new Dictionary<int, MonsterSource>();
            foreach (string source in new[] { monsters, mainMonsters })
            foreach (string entry in SplitEntries(source))
            {
                if (TryGetInt(entry, "id", out int id) && TryGetInt(entry, "pic", out int picture)
                    && TryGetInt(entry, "scale", out int scale))
                    monsterPictures[id] = new MonsterSource(picture, scale / 100f);
            }

            var stageSources = new Dictionary<uint, StageSource>();
            foreach (string entry in SplitEntries(mapList))
            {
                if (!TryGetInt(entry, "ID", out int id)
                    || !TryGetInt(entry, "fightID", out int fightId)) continue;
                if (!TryGetInt(entry, "type", out int quality))
                    TryGetInt(entry, "quality", out quality); // compatibility while a staged config is still deployed
                TryGetString(entry, "Des", out string description);
                TryGetString(entry, "Name", out string name);
                TryGetInt(entry, "Hope", out int hope);
                bool hasLevelLimit = TryGetInt(entry, "Levellimit", out int levelLimit);
                TryGetInt(entry, "AttackCount", out int maxAttempts);
                TryGetInt(entry, "first_equip", out int firstEquipmentId);
                ChapterGearDrop drop = null;
                if (TryGetInt(entry, "loot_equip", out int gear) && gear > 0)
                {
                    drop = new ChapterGearDrop { Equipment = gear };
                    TryGetInt(entry, "loot_chance", out drop.Chance);
                    TryGetInt(entry, "loot_num", out drop.Pieces);
                    TryGetInt(entry, "loot_bonus", out drop.Bonus);
                    TryGetInt(entry, "loot_a", out drop.First);
                    TryGetInt(entry, "loot_b", out drop.Second);
                    TryGetInt(entry, "loot_weight", out drop.Weight);
                    TryGetString(entry, "loot_theme", out drop.Theme);
                }
                TryGetInt(entry, "mapid", out int mapId);
                stageSources[(uint)id] = new StageSource
                {
                    MapId = (uint)Math.Max(0,mapId),
                    Name = name ?? string.Empty,
                    Quality = quality,
                    Description = description ?? string.Empty,
                    FightId = fightId,
                    Hope = hope,
                    LevelLimit = hasLevelLimit ? levelLimit : int.MaxValue,
                    MaxAttempts = maxAttempts,
                    FirstEquipmentId = firstEquipmentId,
                    Drop = drop,
                    ShowRewards = ParseTriples(GetBraceField(entry, "show_reward"))
                };
            }

            foreach (KeyValuePair<uint, StageSource> pair in stageSources)
            {
                fightMonsters.TryGetValue(pair.Value.FightId, out int monsterId);
                monsterPictures.TryGetValue(monsterId, out MonsterSource monster);
                Stages[pair.Key] = new WorldStageVisualDefinition
                {
                    MapId = pair.Value.MapId,
                    Id = pair.Key,
                    Name = pair.Value.Name,
                    Description = pair.Value.Description,
                    Quality = pair.Value.Quality,
                    MonsterPicture = monster.Picture,
                    MonsterScale = monster.Scale <= 0f ? 1f : monster.Scale,
                    Hope = pair.Value.Hope,
                    LevelLimit = pair.Value.LevelLimit,
                    MaxAttempts = pair.Value.MaxAttempts,
                    FirstEquipmentId = pair.Value.FirstEquipmentId,
                    Drop = pair.Value.Drop,
                    ShowRewards = pair.Value.ShowRewards ?? Array.Empty<WorldConfiguredReward>()
                };
            }
        }

        private static void ParseChapters(string source)
        {
            foreach (string entry in SplitEntries(source))
            {
                if (!TryGetInt(entry, "Id", out int rawId) || !TryGetInt(entry, "BundleId", out int bundleId)
                    || !TryGetString(entry, "World_bg", out string background)
                    || !TryGetString(entry, "btn_Image", out string buttonImage)) continue;
                TryGetInt(entry, "MapType", out int mapType);
                // Biography chapters use the scroll, with no world map button coordinates.
                if (!TryGetPair(entry, "Position_btn", out Vector2 position) && mapType != 4) continue;
                TryGetInt(entry, "boss_reward", out int bossRewardId);
                TryGetString(entry, "Name", out string name);
                uint id = (uint)rawId;
                Chapters[id] = new WorldChapterVisualDefinition
                {
                    Id = id,
                    Name = name ?? string.Empty,
                    BundleId = bundleId,
                    BossRewardId = bossRewardId,
                    Background = background,
                    Position = position,
                    ButtonImage = buttonImage
                };
            }
        }

        private static void ParseMaps(string source)
        {
            foreach (string entry in SplitEntries(source))
            {
                if (!TryGetInt(entry, "id", out int id) || !TryGetString(entry, "name", out string folder))
                    continue;
                Vector2[] size = ParsePairs(GetBraceField(entry, "map_size"));
                Maps[id] = new WorldMapVisualDefinition
                {
                    Id = id,
                    Folder = folder,
                    RoleCoordinates = ParsePairs(GetBraceField(entry, "role_coor")),
                    MonsterCoordinates = ParsePairs(GetBraceField(entry, "monster_coor")),
                    CameraCoordinates = ParsePairs(GetBraceField(entry, "camera_coor")),
                    Size = size.Length == 0 ? new Vector2(5500f, 1500f) : size[0]
                };
            }
        }

        private static void ParseExperience(string source)
        {
            foreach (string entry in SplitEntries(source))
                if (TryGetInt(entry, "level", out int level) && TryGetInt(entry, "exp", out int amount))
                    PlayerExperienceLimits[level] = amount;
        }

        private static void ParseBoxRewards(string source)
        {
            foreach (string entry in SplitEntries(source))
            {
                if (!TryGetInt(entry, "ID", out int id)) continue;
                BoxRewards[(uint)id] = ParseTriples(GetBraceField(entry, "reward"));
            }
        }

        private static void ParseAchievements(string source)
        {
            foreach (string entry in SplitEntries(source))
            {
                if (!TryGetInt(entry, "id", out int id) || !TryGetInt(entry, "type", out int type)
                    || !TryGetInt(entry, "condition", out int condition)) continue;
                WorldConfiguredReward reward = ParseTriples(GetBraceField(entry, "reward")).FirstOrDefault();
                if (!Achievements.TryGetValue(type, out List<WorldAchievementDefinition> list))
                {
                    list = new List<WorldAchievementDefinition>();
                    Achievements[type] = list;
                }
                list.Add(new WorldAchievementDefinition
                {
                    Id = id,
                    Type = type,
                    Condition = condition,
                    Reward = reward
                });
            }
            foreach (List<WorldAchievementDefinition> list in Achievements.Values)
                list.Sort((left, right) => left.Id.CompareTo(right.Id));
        }

        private static IEnumerable<string> SplitEntries(string source)
        {
            int depth = 0;
            int entryStart = -1;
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
                if (value == '"')
                {
                    inString = true;
                    continue;
                }
                if (value == '{')
                {
                    depth++;
                    if (depth == 2) entryStart = index;
                    continue;
                }
                if (value != '}') continue;
                if (depth == 2 && entryStart >= 0)
                {
                    yield return source.Substring(entryStart, index - entryStart + 1);
                    entryStart = -1;
                }
                if (depth > 0) depth--;
            }
        }

        // The map has more integer fields than the shared regex cache holds.
        // Reuse each pattern across rows, including concurrent HUD experience reads.
        private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Regex> IntegerFields =
            new System.Collections.Concurrent.ConcurrentDictionary<string, Regex>();

        private static bool TryGetInt(string entry, string name, out int value)
        {
            Match match = IntegerFields.GetOrAdd(name, key => new Regex(@"\b" + Regex.Escape(key) + @"\s*=\s*(-?\d+)")).Match(entry);
            value = match.Success ? ParseInt(match.Groups[1].Value) : 0;
            return match.Success;
        }

        private static bool TryGetString(string entry, string name, out string value)
        {
            Match match = Regex.Match(entry, @"\b" + Regex.Escape(name) + @"\s*=\s*""((?:\\.|[^""])*)""");
            value = match.Success ? UnescapeLua(match.Groups[1].Value) : null;
            return match.Success;
        }

        private static bool TryGetPair(string entry, string name, out Vector2 value)
        {
            Match match = Regex.Match(entry, @"\b" + Regex.Escape(name)
                + @"\s*=\s*\{\s*(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\s*\}");
            value = match.Success
                ? new Vector2(ParseFloat(match.Groups[1].Value), ParseFloat(match.Groups[2].Value))
                : Vector2.zero;
            return match.Success;
        }

        private static WorldConfiguredReward[] ParseTriples(string source)
        {
            if (string.IsNullOrEmpty(source)) return Array.Empty<WorldConfiguredReward>();
            var values = new List<WorldConfiguredReward>();
            foreach (Match match in Regex.Matches(source,
                @"\{\s*(-?\d+)\s*,\s*(-?\d+)\s*,\s*(-?\d+)\s*\}"))
            {
                values.Add(new WorldConfiguredReward(ParseInt(match.Groups[1].Value),
                    ParseInt(match.Groups[2].Value), ParseInt(match.Groups[3].Value)));
            }
            return values.ToArray();
        }

        private static string GetBraceField(string entry, string name)
        {
            Match match = Regex.Match(entry, @"\b" + Regex.Escape(name) + @"\s*=\s*\{");
            if (!match.Success) return string.Empty;
            int start = entry.IndexOf('{', match.Index);
            int depth = 0;
            for (int index = start; index < entry.Length; index++)
            {
                if (entry[index] == '{') depth++;
                else if (entry[index] == '}' && --depth == 0)
                    return entry.Substring(start, index - start + 1);
            }
            return string.Empty;
        }

        private static Vector2[] ParsePairs(string value)
        {
            var result = new List<Vector2>();
            foreach (Match match in Regex.Matches(value,
                         @"\{\s*(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\s*\}"))
                result.Add(new Vector2(ParseFloat(match.Groups[1].Value), ParseFloat(match.Groups[2].Value)));
            return result.ToArray();
        }

        private static string Load(string name) =>
            ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/World/" + name)?.text ?? string.Empty;

        private static int ParseInt(string value) =>
            int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);

        private static float ParseFloat(string value) =>
            float.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);

        private static string UnescapeLua(string value) => value
            .Replace("\\n", "\n")
            .Replace("\\\"", "\"")
            .Replace("\\\\", "\\");
    }
}
