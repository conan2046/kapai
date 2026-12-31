using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ProjectX.Data;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Editor
{
    internal static class SteamContentBuild
    {
        private const string ResourcesRoot = "Assets/Resources/";
        private const string References = ResourcesRoot + "AssetReferences/";
        private const string Tables = ResourcesRoot + "ProjectXData/";
        private const string AtlasRoot = "Assets/Art/Atlases/";
        private const string Parked = "Assets/ProjectXPlayerBuildInputs";
        private const string Cache = "Library/ProjectXSteam/Packs";

        private static string Name(string label) =>
            Regex.Replace(label.ToLowerInvariant(), @"[^a-z0-9_-]+", "-").Trim('-') + ".bundle";

        private static string Address(string path) => path.StartsWith(ResourcesRoot, StringComparison.Ordinal)
            ? path.Substring(ResourcesRoot.Length, path.Length - ResourcesRoot.Length - Path.GetExtension(path).Length)
            : path;

        private static string Group(string path)
        {
            if (path.StartsWith(Tables, StringComparison.Ordinal))
            {
                string table = Address(path).Substring("ProjectXData/".Length);
                if (table.StartsWith("Localization/", StringComparison.Ordinal))
                    return table == "Localization/Catalog" ? "language" : "language-opencc";
                return "config-" + table;
            }
            if (path.StartsWith(References, StringComparison.Ordinal))
            {
                string[] label = path.Substring(References.Length).Split('/');
                return "ref-" + string.Join("-", label.Take(Math.Min(label.Length - 1, 2)));
            }
            if (path.StartsWith(ResourcesRoot + "Lua/", StringComparison.Ordinal)) return "client-lua";
            string[] parts = path.Split('/');
            if (parts[1] == "Prefabs") return "prefabs-" + parts[2];
            if (parts[1] == "Animations") return "clips-" + parts[2];
            if (parts[1] != "Art") return "shared";
            string file = Path.GetFileNameWithoutExtension(path);
            switch (parts[2])
            {
                case "World": return "world-" + (parts.Length > 4 ? parts[3] + "-" + parts[4] : parts[3]);
                case "Icons": return "icons-loose-" + parts[3];
                case "AnimationFrames":
                    string family = parts[3] == "World" ? parts[4] : parts[3];
                    // Fixed buckets keep a new monster or effect from shifting the other files.
                    uint hash = 0;
                    foreach (char c in file) hash = unchecked(hash * 31 + c);
                    return "frames-" + family + "-" + (hash % (family == "BattleModels" || family == "BattleEffects" || family == "HeroModels" ? 16 : 4));
                case "Backgrounds": return "background-" + file;
                case "Audio": return "audio-" + file;
                case "Fonts": return "font-" + file;
                case "Spine": return "spine-" + parts[3] + (parts.Length > 5 ? "-" + parts[4] : "");
                case "UI": return "ui-loose-" + parts[3];
                default: return "art-" + parts[2];
            }
        }

        private static AssetBundleBuild[] Plan(bool tablesOnly)
        {
            string[] all = AssetDatabase.GetAllAssetPaths();
            string[] roots = all.Where(p => p.StartsWith(ResourcesRoot, StringComparison.Ordinal)
                && !AssetDatabase.IsValidFolder(p) && (!tablesOnly || p.StartsWith(Tables, StringComparison.Ordinal))).ToArray();
            if (!roots.Contains(Tables + "Localization/Catalog.txt") ||
                (!tablesOnly && !roots.Contains(References + "UiPrefabs/Catalog.asset")))
                throw new InvalidDataException("Missing localization or prefab catalog.");
            var names = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (string path in roots)
            {
                if (!path.StartsWith(References, StringComparison.Ordinal)
                    && !path.StartsWith(Tables, StringComparison.Ordinal)
                    && !path.StartsWith(ResourcesRoot + "Lua/", StringComparison.Ordinal))
                    throw new InvalidDataException("Unassigned resource: " + path);
                names.Add(path, Name(Group(path)));
            }

            if (!tablesOnly) AddArt(all, roots, names);
            return ToBuildMap(names);
        }

        private static void AddArt(string[] all, string[] roots, Dictionary<string, string> names)
        {
            var used = new HashSet<string>(AssetDatabase.GetDependencies(roots, true), StringComparer.Ordinal);
            foreach (string atlas in all.Where(path => path.StartsWith(AtlasRoot, StringComparison.Ordinal)
                         && path.EndsWith(".spriteatlasv2", StringComparison.Ordinal)))
            {
                string bundle = Name("atlas-" + Path.GetFileNameWithoutExtension(atlas));
                names.Add(atlas, bundle);
                foreach (string texture in AssetDatabase.GetDependencies(atlas, false))
                {
                    if (!used.Contains(texture) || AssetDatabase.IsValidFolder(texture)
                        || AssetDatabase.GetMainAssetTypeAtPath(texture) != typeof(Texture2D)) continue;
                    if (names.TryGetValue(texture, out string other) && other != bundle)
                        throw new InvalidDataException("Multiple atlas owners: " + texture);
                    names[texture] = bundle;
                }
            }
            foreach (string path in used)
            {
                if (names.ContainsKey(path) || !path.StartsWith("Assets/", StringComparison.Ordinal)
                    || path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || AssetDatabase.IsValidFolder(path)) continue;
                names.Add(path, Name(Group(path)));
            }
            // A reference may point to both a Texture2D and its Sprite. Keep the wrapper with its
            // target to avoid a second embedded texture and opening an entire category on first use.
            foreach (string path in roots.Where(p => p.StartsWith(References, StringComparison.Ordinal)))
            {
                string[] owners = AssetDatabase.GetDependencies(path, false)
                    .Where(p => names.ContainsKey(p) && !p.StartsWith(ResourcesRoot, StringComparison.Ordinal))
                    .Select(p => names[p]).Distinct().ToArray();
                if (owners.Length == 1) names[path] = owners[0];
            }
        }

        private static AssetBundleBuild[] ToBuildMap(Dictionary<string, string> names)
        {
            return names.GroupBy(pair => pair.Value).OrderBy(group => group.Key, StringComparer.Ordinal)
                .Select(group =>
                {
                    string[] assets = group.Select(pair => pair.Key).OrderBy(x => x, StringComparer.Ordinal).ToArray();
                    return new AssetBundleBuild
                    {
                        assetBundleName = group.Key,
                        assetNames = assets,
                        addressableNames = assets.Select(Address).ToArray()
                    };
                }).ToArray();
        }

        public static string Build(string destination, bool tablesOnly = false)
        {
            if (Directory.Exists(destination)) throw new IOException("Content output already exists: " + destination);
            string cache = tablesOnly ? "Library/ProjectXSteam/Tables" : Cache;
            Directory.CreateDirectory(cache);
            AssetBundleBuild[] plan = Plan(tablesOnly);
            const BuildAssetBundleOptions options = BuildAssetBundleOptions.StrictMode
                | BuildAssetBundleOptions.UseContentHash | BuildAssetBundleOptions.ChunkBasedCompression
                | BuildAssetBundleOptions.StripUnatlasedSpriteCopies
                | BuildAssetBundleOptions.DisableLoadAssetByFileName
                | BuildAssetBundleOptions.DisableLoadAssetByFileNameWithExtension;
            AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(cache, plan, options, BuildTarget.StandaloneWindows64);
            if (!manifest || manifest.GetAllAssetBundles().Length != plan.Length)
                throw new InvalidDataException("Incomplete Steam content build.");
            var index = new PlayerContent.Index
            {
                version = PlayerContent.Format,
                packs = plan.Select(map => new PlayerContent.Pack
                {
                    name = map.assetBundleName,
                    dependencies = manifest.GetAllDependencies(map.assetBundleName).OrderBy(s => s, StringComparer.Ordinal).ToArray(),
                    keys = map.assetNames.Where(path => path.StartsWith(ResourcesRoot, StringComparison.Ordinal))
                        .Select(Address).ToArray()
                }).ToArray()
            };
            Directory.CreateDirectory(destination);
            foreach (var pack in index.packs)
                File.Copy(Path.Combine(cache, pack.name), Path.Combine(destination, pack.name));
            File.WriteAllText(Path.Combine(destination, PlayerContent.IndexName), JsonUtility.ToJson(index), new UTF8Encoding(false));
            using (new PlayerContent(destination)) { } // Check names, dependency closure and physical files.
            Debug.Log($"[SteamContent] {index.packs.Length} bundles, {index.packs.Sum(p => p.keys.Length)} keys");
            return Path.GetFullPath(Path.Combine(cache, Path.GetFileName(cache) + ".manifest"));
        }

        // Resources is the authoritative Editor/export location. Remove its special folder semantics
        // for this Player only. Move the whole folder with its GUID and always restore on failure.
        private const string Source = "Assets/Resources";
        private const string Marker = "Library/ProjectXSteam/parked-guid";
        private static string staged;

        public sealed class StreamingContent : UnityEditor.Build.BuildPlayerProcessor
        {
            public override void PrepareForBuild(UnityEditor.Build.BuildPlayerContext context)
            {
                if (staged != null) context.AddAdditionalPathToStreamingAssets(staged, PlayerContent.DirectoryName);
            }
        }

        [InitializeOnLoadMethod]
        private static void RecoverInterruptedBuild()
        {
            if (File.Exists(Marker) && !BuildPipeline.isBuildingPlayer)
                EditorApplication.delayCall += Restore;
        }

        private static void Restore()
        {
            if (!File.Exists(Marker)) return;
            string guid = File.ReadAllText(Marker);
            if (AssetDatabase.AssetPathToGUID(Source) != guid || !Directory.Exists(Source))
            {
                if (AssetDatabase.AssetPathToGUID(Parked) != guid || Directory.Exists(Source))
                    throw new IOException("Cannot safely restore " + Source + ". Check " + Parked);
                string error = AssetDatabase.MoveAsset(Parked, Source);
                if (error.Length != 0) throw new IOException(error);
            }
            File.Delete(Marker);
        }

        public static UnityEditor.Build.Reporting.BuildReport BuildPlayer(BuildPlayerOptions options, Action<string> onContentBuilt)
        {
            Restore();
            if (!Directory.Exists(Source) || Directory.Exists(Parked) || File.Exists(Parked + ".meta"))
                throw new IOException("Steam build input path conflict.");
            string temp = Path.GetFullPath("Temp/ProjectXContent-" + Guid.NewGuid().ToString("N"));
            try
            {
                options.assetBundleManifestPath = Build(temp);
                onContentBuilt(temp);
                options.options |= BuildOptions.DetailedBuildReport;
                options.extraScriptingDefines = new[] { "PROJECTX_SPLIT_CONTENT" };
                File.WriteAllText(Marker, AssetDatabase.AssetPathToGUID(Source));
                string error = AssetDatabase.MoveAsset(Source, Parked);
                if (error.Length != 0) throw new IOException(error);
                staged = temp;
                return BuildPipeline.BuildPlayer(options);
            }
            finally
            {
                staged = null;
                Restore();
                if (Directory.Exists(temp)) Directory.Delete(temp, true);
            }
        }
    }
}
