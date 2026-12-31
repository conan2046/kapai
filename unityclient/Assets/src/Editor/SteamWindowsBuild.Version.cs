using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Editor
{
    public static partial class SteamWindowsBuild
    {
        // Keep this small record with the project, not with a developer's temporary build directory.
        [Serializable]
        private sealed class BuildStamp
        {
            public string version;
            public string inputs;
        }

        private const string VersionFile = "ProjectSettings/ProjectXSteamVersion.json";

        private static BuildStamp NextVersion(string current, string inputs)
        {
            var previous = File.Exists(VersionFile)
                ? JsonUtility.FromJson<BuildStamp>(File.ReadAllText(VersionFile)) : null;
            if (previous != null && previous.inputs == inputs && previous.version == current)
                return previous;
            if (!Version.TryParse(current, out Version basis) || basis.Revision >= 0)
                throw new InvalidDataException("Expected a Windows client version in major.minor[.patch] format.");
            int patch = checked(Math.Max(0, basis.Build) + 1);
            return new BuildStamp { version = $"{basis.Major}.{basis.Minor}.{patch}", inputs = inputs };
        }

        private static void SaveStamp(BuildStamp stamp)
        {
            string json = JsonUtility.ToJson(stamp, true) + Environment.NewLine;
            if (File.Exists(VersionFile) && File.ReadAllText(VersionFile) == json) return;
            string temp = VersionFile + ".tmp";
            File.WriteAllText(temp, json, new UTF8Encoding(false));
            if (File.Exists(VersionFile)) File.Replace(temp, VersionFile, null);
            else File.Move(temp, VersionFile);
        }

        // Fingerprint stable inputs, excluding build IDs, absolute output paths and timestamps.
        private static string BuildFingerprint(string repo, string packs, string[] scenes)
        {
            var lines = new StringBuilder(Application.unityVersion);
            foreach (string scene in scenes)
                lines.AppendLine(scene + ":" + AssetDatabase.GetAssetDependencyHash(scene));
            void AddFiles(string root, IEnumerable<string> files)
            {
                foreach (string file in files.OrderBy(x => x, StringComparer.Ordinal))
                    lines.AppendLine(RelativePath(root, file) + ":" + HashFile(file));
            }
            string project = Directory.GetParent(Application.dataPath).FullName;
            AddFiles(packs, Directory.GetFiles(packs));
            AddFiles(project, AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/", StringComparison.Ordinal)
                && p.IndexOf("/Editor/", StringComparison.OrdinalIgnoreCase) < 0
                && (p.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) || p.EndsWith(".asmdef", StringComparison.OrdinalIgnoreCase)
                    || p.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))));
            AddFiles(project, new[] { "Packages/manifest.json", "Packages/packages-lock.json",
                "ProjectSettings/GraphicsSettings.asset", "ProjectSettings/QualitySettings.asset" });
            foreach (string line in File.ReadLines("ProjectSettings/ProjectSettings.asset"))
                if (!line.TrimStart().StartsWith("bundleVersion:", StringComparison.Ordinal)) lines.AppendLine(line);
            lines.AppendLine(HashFile(SteamLibrary(repo)));
            string gameplay = Path.GetFullPath("Temp/ProjectXVersion-" + Guid.NewGuid().ToString("N"));
            try
            {
                PackageGameplay(repo, gameplay);
                AddFiles(gameplay, Directory.GetFiles(gameplay, "*", SearchOption.AllDirectories));
            }
            finally
            {
                if (Directory.Exists(gameplay)) Directory.Delete(gameplay, true);
            }
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(lines.ToString())));
        }
    }
}
