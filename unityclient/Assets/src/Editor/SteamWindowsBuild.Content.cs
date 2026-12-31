using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ProjectX.Data;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Editor
{
    public static partial class SteamWindowsBuild
    {
        public enum ContentSelection { Language, Config, Art, All }
        private const string ContentRoot = "ProjectX_Data/StreamingAssets/" + PlayerContent.DirectoryName + "/";
        private const string ConfigRoot = "ProjectX_Data/StreamingAssets/ProjectXGameplay/config/";
        private const string ManifestName = "steam-package-manifest.json";
        private const string PatchMenu = "Tools/ProjectX 应用/导出 Steam 资源补丁/";

        [MenuItem(PatchMenu + "语言")]
        private static void LanguagePatch() => SelectBaseline(ContentSelection.Language);
        [MenuItem(PatchMenu + "配置（客户端及玩法）")]
        private static void ConfigPatch() => SelectBaseline(ContentSelection.Config);
        [MenuItem(PatchMenu + "美术及界面")]
        private static void ArtPatch() => SelectBaseline(ContentSelection.Art);
        [MenuItem(PatchMenu + "全部资源")]
        private static void AllPatch() => SelectBaseline(ContentSelection.All);

        private static void SelectBaseline(ContentSelection selection)
        {
            string baseline = EditorUtility.OpenFilePanel("选择上次实际部署的 steam-package-manifest.json", "", "json");
            if (string.IsNullOrEmpty(baseline)) return;
            string delta = ExportContentPatch(baseline, selection);
            if (delta != null) EditorUtility.RevealInFinder(delta);
            else Debug.Log("[SteamContent] 所选资源与基线一致，没有需要更新的文件。");
        }

        public static string ExportContentPatch(string baseline, ContentSelection selection)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
                throw new InvalidOperationException("Exit Play mode and finish compilation first.");
            PackageManifest manifest = JsonUtility.FromJson<PackageManifest>(File.ReadAllText(baseline));
            if (manifest == null || manifest.schemaVersion != 2 || manifest.steamAppId != ProjectX.Core.SteamPlatform.AppId
                || manifest.unityVersion != Application.unityVersion || manifest.productVersion != PlayerSettings.bundleVersion
                || manifest.target != "Windows x64" || manifest.files == null
                || !manifest.files.Any(x => x.path == ContentRoot + PlayerContent.IndexName)
                || !manifest.files.Any(x => x.path == "ProjectX.exe"))
                throw new InvalidDataException("Expected a compatible split Windows build manifest. Build a new Player first.");
            string repo = Directory.GetParent(Application.dataPath).Parent.FullName;
            string work = Path.GetFullPath("Temp/SteamPatch-" + Guid.NewGuid().ToString("N"));
            try
            {
                bool tablesOnly = selection == ContentSelection.Language || selection == ContentSelection.Config;
                SteamContentBuild.Build(Path.Combine(work, ContentRoot), tablesOnly);
                if (selection == ContentSelection.Config || selection == ContentSelection.All)
                    PackageConfig(Path.Combine(repo, "unityserver", "config"), Path.Combine(work, ConfigRoot));
                ValidateReleaseTree(work);
                return WriteDelta(repo, manifest, work, selection);
            }
            finally
            {
                if (Directory.Exists(work)) Directory.Delete(work, true);
            }
        }

        // Detect added, renamed or re-keyed tables without rebuilding the art to reconstruct packs.json.
        private static string TableLayout(string indexPath)
        {
            var index = JsonUtility.FromJson<PlayerContent.Index>(File.ReadAllText(indexPath));
            index.packs = index.packs.Where(p => p.name.StartsWith("language", StringComparison.Ordinal)
                || p.name.StartsWith("config-", StringComparison.Ordinal)).ToArray();
            using (var hash = System.Security.Cryptography.SHA256.Create())
                return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(JsonUtility.ToJson(index))));
        }

        private static bool Selected(string path, ContentSelection selection)
        {
            if (path.StartsWith(ConfigRoot, StringComparison.Ordinal))
                return selection == ContentSelection.Config || selection == ContentSelection.All;
            if (!path.StartsWith(ContentRoot, StringComparison.Ordinal)) return false;
            if (selection == ContentSelection.All) return true;
            string name = path.Substring(ContentRoot.Length);
            if (name == PlayerContent.IndexName || name == "client-lua.bundle") return false;
            if (name.StartsWith("language", StringComparison.Ordinal)) return selection == ContentSelection.Language;
            if (name.StartsWith("config-", StringComparison.Ordinal)) return selection == ContentSelection.Config;
            return selection == ContentSelection.Art;
        }

        // Only generated paths are used for IO. Never trust paths from a user-selected manifest.
        private static string WriteDelta(string repo, PackageManifest manifest, string work, ContentSelection selection)
        {
            var entries = manifest.files.ToDictionary(e => e.path, StringComparer.OrdinalIgnoreCase);
            var files = Directory.GetFiles(work, "*", SearchOption.AllDirectories)
                .ToDictionary(path => RelativePath(work, path).Replace(Path.DirectorySeparatorChar, '/'),
                    StringComparer.OrdinalIgnoreCase);
            string index = ContentRoot + PlayerContent.IndexName;
            bool tablesOnly = selection == ContentSelection.Language || selection == ContentSelection.Config;
            if (selection == ContentSelection.All) manifest.tableLayout = TableLayout(files[index]);
            else if (tablesOnly ? manifest.tableLayout != TableLayout(files[index]) : entries[index].sha256 != HashFile(files[index]))
                throw new InvalidOperationException("资源键或依赖发生变化，请改用「全部资源」导出关联文件。");
            string removed = entries.Keys.FirstOrDefault(p => Selected(p, selection) && !files.ContainsKey(p));
            if (removed != null) throw new InvalidOperationException("补丁不能删除旧文件，请构建完整版本。缺少 " + removed);

            var changed = new List<string>();
            foreach (string path in files.Keys.Where(p => Selected(p, selection)).OrderBy(p => p, StringComparer.Ordinal))
            {
                string sha = HashFile(files[path]);
                if (entries.TryGetValue(path, out var old) && old.sha256 == sha) continue;
                changed.Add(path);
                entries[path] = new PackageEntry { path = path, sha256 = sha, bytes = new FileInfo(files[path]).Length };
            }
            if (changed.Count == 0) return null;
            manifest.contentRevision = checked(manifest.contentRevision + 1);
            string output = Path.Combine(repo, ".local", "steam-patches",
                DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + "-" + selection);
            if (Directory.Exists(output)) throw new IOException("Duplicate patch directory: " + output);
            foreach (string path in changed)
            {
                string target = Path.Combine(output, path);
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(files[path], target);
            }
            manifest.generatedAt = DateTime.UtcNow.ToString("o");
            manifest.files = entries.Values.OrderBy(x => x.path, StringComparer.OrdinalIgnoreCase).ToList();
            File.WriteAllText(Path.Combine(output, ManifestName), JsonUtility.ToJson(manifest, true)
                + Environment.NewLine, new UTF8Encoding(false));
            Debug.Log($"[SteamContent] {changed.Count} changed files ({changed.Sum(p => entries[p].bytes)} bytes) + manifest: {output}");
            return output;
        }
    }
}
