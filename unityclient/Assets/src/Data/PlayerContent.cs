using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ProjectX.Data
{
    // The index contains only logical addresses and dependency edges, never build times or content hashes.
    public sealed class PlayerContent : IDisposable
    {
        public const string DirectoryName = "ProjectXContent";
        public const string IndexName = "packs.json";
        public const int Format = 1;

        [Serializable]
        public sealed class Index
        {
            public int version;
            public Pack[] packs;
        }

        [Serializable]
        public sealed class Pack
        {
            public string name;
            public string[] dependencies;
            public string[] keys;
        }

        private readonly string directory;
        private readonly Dictionary<string, Pack> byKey = new Dictionary<string, Pack>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, AssetBundle> open = new Dictionary<string, AssetBundle>(StringComparer.Ordinal);
        private readonly Dictionary<string, string> paths = new Dictionary<string, string>(StringComparer.Ordinal);

        public PlayerContent(string directory)
        {
            this.directory = directory;
            string indexPath = Path.Combine(directory, IndexName);
            Index index = JsonUtility.FromJson<Index>(File.ReadAllText(indexPath));
            if (index == null || index.version != Format || index.packs == null || index.packs.Length == 0)
                throw new InvalidDataException("Invalid content index: " + indexPath);
            foreach (Pack pack in index.packs)
            {
                if (pack == null || string.IsNullOrEmpty(pack.name) || pack.keys == null || pack.dependencies == null
                    || !pack.name.EndsWith(".bundle", StringComparison.Ordinal)
                    || pack.name.IndexOfAny(new[] { ':', Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }) >= 0)
                    throw new InvalidDataException("Invalid pack entry: " + indexPath);
                string path = Path.Combine(directory, pack.name);
                if (!File.Exists(path)) throw new FileNotFoundException("Missing game content. Verify the installed files.", path);
                paths.Add(pack.name, path);
                foreach (string key in pack.keys) byKey.Add(key, pack);
            }
            foreach (Pack pack in index.packs)
                foreach (string dependency in pack.dependencies)
                    if (!paths.ContainsKey(dependency)) throw new InvalidDataException("Unknown pack: " + dependency);
        }

        private AssetBundle Open(string name)
        {
            if (open.TryGetValue(name, out AssetBundle bundle) && bundle != null) return bundle;
            bundle = AssetBundle.LoadFromFile(paths[name]);
            if (bundle == null) throw new InvalidDataException("Cannot open content pack: " + name);
            open[name] = bundle;
            return bundle;
        }

        private Object Read(string key, Type type)
        {
            if (!byKey.TryGetValue(key, out Pack pack)) return null;
            // All transitive dependencies are recorded at build time. Also handles cyclic references.
            foreach (string dependency in pack.dependencies) Open(dependency);
            Object result = Open(pack.name).LoadAsset(key, type);
            if (result == null) throw new InvalidDataException("Missing " + key + " in " + pack.name);
            return result;
        }

        public void Dispose()
        {
            foreach (AssetBundle bundle in open.Values)
                if (bundle != null) bundle.Unload(true);
            open.Clear();
        }

        // Editor play mode and ordinary non-Steam builds keep their original Resources workflow.
#if PROJECTX_SPLIT_CONTENT && !UNITY_EDITOR
        private static PlayerContent installed;
#endif
        public static Object Load(string key, Type type)
        {
#if PROJECTX_SPLIT_CONTENT && !UNITY_EDITOR
            if (installed == null)
                installed = new PlayerContent(Path.Combine(Application.streamingAssetsPath, DirectoryName));
            return installed.Read(key, type);
#else
            return Resources.Load(key, type);
#endif
        }

        // Prime the same asset that Load<T> will consume. Unity owns the asset
        // lifetime. Never instantiate a prefab or access Unity objects on a worker.
        public static System.Collections.IEnumerator Preload<T>(string key) where T : Object
        {
#if PROJECTX_SPLIT_CONTENT && !UNITY_EDITOR
            if (installed == null)
                installed = new PlayerContent(Path.Combine(Application.streamingAssetsPath, DirectoryName));
            if (!installed.byKey.TryGetValue(key, out Pack pack)) yield break;
            foreach (string dependency in pack.dependencies)
            {
                if (installed.open.ContainsKey(dependency)) continue;
                installed.Open(dependency);
                yield return null;
            }
            yield return installed.Open(pack.name).LoadAssetAsync<T>(key);
#else
            yield return Resources.LoadAsync<T>(key);
#endif
        }

        public static T Load<T>(string key) where T : Object => Load(key, typeof(T)) as T;
    }
}
