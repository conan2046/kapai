using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ProjectX.Editor
{
    public static partial class SteamWindowsBuild
    {
        private static readonly HashSet<string> GameplayBuildExtensions = new HashSet<string>(
            new[] { ".c", ".cc", ".cpp", ".h", ".hpp", ".inc" }, StringComparer.OrdinalIgnoreCase);

        [Serializable]
        private sealed class PackageEntry
        {
            public string path;
            public long bytes;
            public string sha256;
        }

        [Serializable]
        private sealed class PackageManifest
        {
            public int schemaVersion = 2;
            public string generatedAt;
            public string productVersion;
            public int contentRevision;
            public string unityVersion;
            public string target = "Windows x64";
            public string compression;
            public string tableLayout;
            public string clientEntry = "ProjectX.exe";
            public uint steamAppId = ProjectX.Core.SteamPlatform.AppId;
            public string steamSdk = "1.65";
            public string gameplayLibrary = "ProjectX_Data/StreamingAssets/ProjectXGameplay/ProjectXGameplay.dll";
            public string database = "Application.persistentDataPath/Saves/SlotNN/projectx.db";
            public List<PackageEntry> files = new List<PackageEntry>();
        }

        [MenuItem("Tools/ProjectX 应用/构建 Steam Windows 包", priority = 120)]
        public static void BuildMenu() => Build(false);

        public static void BuildBatch() => Build(true);

        public static void BuildForUpload(string directory)
        {
            if (!Path.IsPathRooted(directory) || Directory.Exists(directory))
                throw new IOException("Steam uploads need a new absolute output directory.");
            Build(false, Path.Combine(directory, "ProjectX.exe"));
        }

        public static void BuildOfflineCheck(string scenario, string runId)
        {
            if (scenario == "desktop")
            {
                string check = Path.Combine(Application.temporaryCachePath, "ProjectX-Checks",
                    Guid.ParseExact(runId,"N").ToString("N"));
                if (!File.Exists(Path.Combine(check,"setup.txt")) ||
                    !File.Exists(Path.Combine(check,"Saves","Slot01","projectx.db")))
                    throw new InvalidOperationException("A prepared desktop validation slot is required.");
                using (File.Open(Path.Combine(check,"started"),FileMode.CreateNew,FileAccess.Write)) { }
            }
            string directory = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName,
                ".local", "steam-offline", DateTime.Now.ToString("yyyyMMdd-HHmmss"), "ProjectX");
            if (Directory.Exists(directory)) throw new IOException("Check output already exists.");
            SessionState.SetString("ProjectX.CheckPackage", directory);
            if (!new[]{"normal","retry","loss","resume","frontier","last","both","desktop"}.Contains(scenario)) throw new ArgumentException();
            const string env = "PROJECTX_OFFLINE_CHECK";
            string previous = Environment.GetEnvironmentVariable(env);
            try
            {
                Environment.SetEnvironmentVariable(env, scenario + "|" + Guid.ParseExact(runId, "N").ToString("N"));
                Build(false, Path.Combine(directory, "ProjectX.exe"), offlineCheck: true);
            }
            finally { Environment.SetEnvironmentVariable(env, previous); }
        }

        private static void Build(bool exitEditor, string outputExe = null, bool offlineCheck = false)
        {
            int exitCode = 1;
            string original = PlayerSettings.bundleVersion;
            BuildStamp next = null;
            try
            {
                string repositoryRoot = Directory.GetParent(Application.dataPath)?.Parent?.FullName
                    ?? throw new InvalidOperationException("Repository root could not be resolved.");
                outputExe = outputExe ?? ResolveOutputPath(repositoryRoot);
                if (!File.Exists(SteamLibrary(repositoryRoot)))
                    throw new FileNotFoundException("Steamworks SDK 1.65 win64 runtime is missing.", SteamLibrary(repositoryRoot));
                EnsurePackagedGameplayBuilt(repositoryRoot);
                ValidatePreflight(repositoryRoot, outputExe);
                Directory.CreateDirectory(Path.GetDirectoryName(outputExe));
                BootstrapSceneBuilder.PrepareSteamPlayer();
                PlayerSettings.companyName = "Xuancai";
                PlayerSettings.productName = "ProjectX";
                PlayerSettings.SetArchitecture(BuildTargetGroup.Standalone, 1);

                var options = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                    locationPathName = outputExe,
                    target = BuildTarget.StandaloneWindows64,
                    options = offlineCheck ? BuildOptions.AutoRunPlayer : BuildOptions.None
                };
                BuildReport report = SteamContentBuild.BuildPlayer(options, packs =>
                {
                    if (offlineCheck) return;
                    next = NextVersion(original, BuildFingerprint(repositoryRoot, packs, options.scenes));
                    PlayerSettings.bundleVersion = next.version;
                });
                if (report.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException($"Unity player build failed: {report.summary.result}");

                if (!offlineCheck) FinishPackage(repositoryRoot, outputExe);
                else if (!File.Exists(Path.Combine(Path.GetDirectoryName(outputExe), "steam-package-manifest.json")))
                    throw new IOException("Check package was not assembled.");
                if (!offlineCheck) SaveStamp(next);
                exitCode = 0;
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogError("[SteamWindowsBuild] " + exception);
                if (!exitEditor) throw;
            }
            finally
            {
                if (exitCode != 0 && PlayerSettings.bundleVersion != original) PlayerSettings.bundleVersion = original;
                EditorUtility.ClearProgressBar();
                if (exitEditor) EditorApplication.Exit(exitCode);
            }
        }

        [UnityEditor.Callbacks.PostProcessBuild(99999)]
        private static void PrepareCheck(BuildTarget target, string output)
        {
#if UNITY_EDITOR_WIN
            string scenario = Environment.GetEnvironmentVariable("PROJECTX_OFFLINE_CHECK")?.Split('|')[0];
            if (string.IsNullOrEmpty(scenario) || target != BuildTarget.StandaloneWindows64
                || !string.Equals(Path.GetFullPath(output), Path.Combine(SessionState.GetString("ProjectX.CheckPackage", ""), "ProjectX.exe"), StringComparison.OrdinalIgnoreCase)) return;
            FinishPackage(Directory.GetParent(Application.dataPath).Parent.FullName, output);
            bool finalCheck = scenario == "last" || scenario == "both";
            if (scenario == "loss" || scenario == "retry" || finalCheck)
            {
                string path = Path.Combine(Path.GetDirectoryName(output), "ProjectX_Data", "StreamingAssets", "ProjectXGameplay", "config", "json", "maplist.json");
                var maps = Newtonsoft.Json.Linq.JArray.Parse(File.ReadAllText(path));
                var boss = maps.Where(n => (int)n["mapid"] >= 1001 && (int)n["mapid"] < 2000 && (int)n["type"] == 3)
                    .OrderByDescending(n => (int)n["mapid"]).First();
                var first = maps.Single(n => (int)n["ID"] == 10001);
                if (finalCheck) boss["fightID"] = first["fightID"];
                else first["fightID"] = boss["fightID"];
                File.WriteAllText(path, maps.ToString(Newtonsoft.Json.Formatting.None), new UTF8Encoding(false));
                UnityEngine.Debug.Log($"[SteamCheck] Disposable {scenario} fixture {boss["Name"]} {boss["fightID"]}");
            }
            SteamOfflineAudit.Arm(output);
#endif
        }

        private static string SteamLibrary(string root) =>
            Path.Combine(root, "tools", "steamworks_sdk_165", "sdk", "redistributable_bin", "win64", "steam_api64.dll");

        private static void FinishPackage(string repositoryRoot, string outputExe)
        {
            string outputDirectory = Path.GetDirectoryName(outputExe);
            RemoveDoNotShipArtifacts(outputDirectory);
            // Copy just the Valve redistributable next to the executable, before hashing the release tree.
            File.Copy(SteamLibrary(repositoryRoot), Path.Combine(outputDirectory, "steam_api64.dll"), true);
            string dataDirectory = Path.Combine(outputDirectory, Path.GetFileNameWithoutExtension(outputExe) + "_Data");
            PackageGameplay(repositoryRoot, Path.Combine(dataDirectory, "StreamingAssets", "ProjectXGameplay"));
            ValidateReleaseTree(outputDirectory);
            string packageManifest = WritePackageManifest(outputDirectory);
            UnityEngine.Debug.Log($"[SteamWindowsBuild:Split] Passed: {outputExe} manifest={packageManifest}");
        }

        internal static void PrepareGameplayCheck(string repositoryRoot, string destination)
        {
            if (Directory.Exists(destination))
                throw new InvalidOperationException("Packaged check needs a fresh staging directory.");
            EnsurePackagedGameplayBuilt(repositoryRoot);
            PackageGameplay(repositoryRoot, destination);
            ValidateReleaseTree(destination);
        }

        private static void PackageGameplay(string repositoryRoot, string serverRoot)
        {
            string buildRoot = Path.Combine(repositoryRoot, ".local", "unity-steam-gameplay-build", "Release");
            string executable = Path.Combine(buildRoot, "ProjectXGameplay.dll");
            string config = Path.Combine(repositoryRoot, "unityserver", "config");
            string scripts = Path.Combine(repositoryRoot, "unityserver", "script");
            string schema = Path.Combine(repositoryRoot, "unityserver", "sql", "sqlite", "001_initial_schema.sql");
            foreach (string required in new[] { executable, schema })
                if (!File.Exists(required)) throw new FileNotFoundException("Steam gameplay runtime input is missing.", required);
            foreach (string required in new[] { config, scripts })
                if (!Directory.Exists(required)) throw new DirectoryNotFoundException(required);

            if (Directory.Exists(serverRoot)) Directory.Delete(serverRoot, true);
            Directory.CreateDirectory(serverRoot);
            foreach (string dll in Directory.GetFiles(buildRoot, "*.dll", SearchOption.TopDirectoryOnly))
            {
                string fileName = Path.GetFileName(dll);
                if (fileName == "ProjectXGameplay.dll" || fileName == "lua51.dll" || fileName == "z.dll"
                    || fileName.StartsWith("boost_serialization-", StringComparison.OrdinalIgnoreCase)
                    || fileName.StartsWith("boost_thread-", StringComparison.OrdinalIgnoreCase))
                    File.Copy(dll, Path.Combine(serverRoot, fileName), true);
            }
            string installedConfig = Path.Combine(serverRoot, "config");
            PackageConfig(config, installedConfig);
            CopyDirectory(scripts, Path.Combine(serverRoot, "script"));
            Directory.CreateDirectory(Path.Combine(serverRoot, "sqlite"));
            File.Copy(schema, Path.Combine(serverRoot, "sqlite", Path.GetFileName(schema)), true);

            if (Directory.GetFiles(serverRoot, "*.pdb", SearchOption.AllDirectories).Length != 0)
                throw new InvalidOperationException("Steam gameplay package contains PDB files.");
            if (Directory.GetFiles(serverRoot, "mysqld.exe", SearchOption.AllDirectories).Length != 0)
                throw new InvalidOperationException("Steam gameplay package must not contain a MySQL server process.");
        }

        private static void PackageConfig(string config, string installedConfig)
        {
            CopyDirectory(config, installedConfig, "config");
            // Keep gameplay settings only. Never ship database credentials or service endpoints.
            var keys = new HashSet<string>(StringComparer.Ordinal)
                { "server_id", "server_type", "script_dir", "client_version", "local_test", "local_test_fight_seed" };
            var settings = File.ReadLines(Path.Combine(config, "config"))
                .SkipWhile(line => line.Trim() != "[server]").Skip(1)
                .TakeWhile(line => !line.TrimStart().StartsWith("[", StringComparison.Ordinal))
                .Where(line => line.Contains("=") && keys.Contains(line.Split('=')[0].Trim()));
            File.WriteAllLines(Path.Combine(installedConfig, "config"),
                new[] { "[server]" }.Concat(settings), new UTF8Encoding(false));
        }

        private static string WritePackageManifest(string outputDirectory)
        {
            var manifest = new PackageManifest
            {
                generatedAt = DateTime.UtcNow.ToString("o"),
                productVersion = PlayerSettings.bundleVersion,
                unityVersion = Application.unityVersion,
                tableLayout = TableLayout(Path.Combine(outputDirectory, ContentRoot, ProjectX.Data.PlayerContent.IndexName)),
                compression = "Player Default, content LZ4"
            };
            string manifestPath = Path.Combine(outputDirectory, "steam-package-manifest.json");
            IEnumerable<string> files = Directory.GetFiles(outputDirectory, "*", SearchOption.AllDirectories)
                .Where(file => !string.Equals(Path.GetFullPath(file), Path.GetFullPath(manifestPath),
                    StringComparison.OrdinalIgnoreCase));
            foreach (string file in files.OrderBy(value => value, StringComparer.OrdinalIgnoreCase))
            {
                var info = new FileInfo(file);
                manifest.files.Add(new PackageEntry
                {
                    path = RelativePath(outputDirectory, file).Replace('\\', '/'),
                    bytes = info.Length,
                    sha256 = HashFile(file)
                });
            }
            File.WriteAllText(manifestPath, JsonUtility.ToJson(manifest, true) + Environment.NewLine);
            return manifestPath;
        }

        private static void RemoveDoNotShipArtifacts(string outputDirectory)
        {
            foreach (string directory in Directory.GetDirectories(outputDirectory, "*DoNotShip*",
                         SearchOption.TopDirectoryOnly))
                Directory.Delete(directory, true);
        }

        private static void ValidateReleaseTree(string outputDirectory)
        {
            string[] forbiddenDirectories = Directory.GetDirectories(outputDirectory, "*DoNotShip*",
                SearchOption.AllDirectories);
            if (forbiddenDirectories.Length != 0)
                throw new InvalidOperationException("Steam package contains DoNotShip directories: "
                    + string.Join(", ", forbiddenDirectories));

            string[] forbiddenFiles = Directory.GetFiles(outputDirectory, "*", SearchOption.AllDirectories)
                .Where(file => string.Equals(Path.GetExtension(file), ".pdb", StringComparison.OrdinalIgnoreCase)
                    || new[] { "steam_appid.txt", "kapai.exe", "libmysql.dll", "mysqld.exe", "pwsh.exe", "powershell.exe" }.Contains(
                        Path.GetFileName(file), StringComparer.OrdinalIgnoreCase))
                .ToArray();
            if (forbiddenFiles.Length != 0)
                throw new InvalidOperationException("Steam package contains development-only files: "
                    + string.Join(", ", forbiddenFiles));
        }

        private static void ValidatePreflight(string repositoryRoot, string outputExe)
        {
            string projectVersionPath = Path.Combine(repositoryRoot, "unityclient", "ProjectSettings", "ProjectVersion.txt");
            if (!File.Exists(projectVersionPath))
                throw new FileNotFoundException("Unity project version file is missing.", projectVersionPath);
            string editorVersion = File.ReadLines(projectVersionPath)
                .FirstOrDefault(line => line.StartsWith("m_EditorVersion:", StringComparison.Ordinal))?
                .Substring("m_EditorVersion:".Length).Trim();
            if (string.IsNullOrWhiteSpace(editorVersion)
                || !string.Equals(editorVersion, Application.unityVersion, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    $"Unity Editor version mismatch: project={editorVersion ?? "<missing>"}, editor={Application.unityVersion}.");

            if (string.IsNullOrWhiteSpace(PlayerSettings.bundleVersion))
                throw new InvalidOperationException("PlayerSettings.bundleVersion must be set before a Steam Release build.");
            if (!outputExe.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Steam Windows build output must be an .exe path.");
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
                throw new InvalidOperationException("Windows x64 Build Support is not installed in this Unity Editor.");

            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).ToArray();
            if (scenes.Length == 0 || !scenes.Any(scene => string.Equals(
                    Path.GetFileName(scene.path), "Bootstrap.unity", StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Steam Release scenes must include the Bootstrap scene.");
            foreach (EditorBuildSettingsScene scene in scenes)
            {
                string scenePath = Path.Combine(repositoryRoot, "unityclient", scene.path);
                if (!File.Exists(scenePath))
                    throw new FileNotFoundException("An enabled Steam build scene is missing.", scenePath);
            }

            string serverBuildRoot = Path.Combine(repositoryRoot, ".local", "unity-steam-gameplay-build", "Release");
            string[] requiredFiles =
            {
                Path.Combine(serverBuildRoot, "ProjectXGameplay.dll"),
                Path.Combine(repositoryRoot, "unityserver", "sql", "sqlite", "001_initial_schema.sql")
            };
            foreach (string required in requiredFiles)
                if (!File.Exists(required)) throw new FileNotFoundException("Steam Release input is missing.", required);
            foreach (string requiredDirectory in new[]
                     {
                         Path.Combine(repositoryRoot, "unityserver", "config"),
                         Path.Combine(repositoryRoot, "unityserver", "script")
                     })
                if (!Directory.Exists(requiredDirectory))
                    throw new DirectoryNotFoundException("Steam Release input directory is missing: " + requiredDirectory);
        }

        internal static void EnsurePackagedGameplayBuilt(string repositoryRoot)
        {
            string buildDirectory = Path.Combine(repositoryRoot, ".local", "unity-steam-gameplay-build");
            string executable = Path.Combine(buildDirectory, "Release", "ProjectXGameplay.dll");
            if (!NeedsGameplayBuild(repositoryRoot, executable)) return;

            string buildScript = Path.Combine(repositoryRoot, "unityserver", "tools", "Build-UnityServer.ps1");
            if (!File.Exists(buildScript))
                throw new FileNotFoundException("Steam gameplay build script is missing.", buildScript);
            string vcpkgRoot = Path.Combine(repositoryRoot, "tools", "local", "vcpkg");
            string vcpkgToolchain = Path.Combine(vcpkgRoot, "scripts", "buildsystems", "vcpkg.cmake");
            if (!File.Exists(vcpkgToolchain))
                throw new FileNotFoundException("C-worktree vcpkg toolchain is missing; refusing shared external toolchains.",
                    vcpkgToolchain);

            string cachePath = Path.Combine(buildDirectory, "CMakeCache.txt");
            if (File.Exists(cachePath)
                && !File.ReadAllLines(cachePath).Any(line => string.Equals(
                    line.Replace('\\', '/'), "CMAKE_HOME_DIRECTORY:INTERNAL="
                    + Path.Combine(repositoryRoot, "unityserver").Replace('\\', '/'), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(
                    "Steam gameplay cache uses another source tree; choose a fresh Unity build directory.");

            string knownPwsh = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "PowerShell", "7", "pwsh.exe");
            string pwsh = File.Exists(knownPwsh) ? knownPwsh : "pwsh.exe";
            var output = new StringBuilder();
            var errors = new StringBuilder();
            var startInfo = new ProcessStartInfo
            {
                FileName = pwsh,
                Arguments = "-NoProfile -ExecutionPolicy Bypass -File " + Quote(buildScript)
                    + " -Embedded -Configuration Release -BuildDir " + Quote(Path.Combine(".local", "unity-steam-gameplay-build"))
                    + " -VcpkgRoot " + Quote(vcpkgRoot),
                WorkingDirectory = repositoryRoot,
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using (var process = new Process { StartInfo = startInfo })
            {
                process.OutputDataReceived += (_, args) => AppendLine(output, args.Data);
                process.ErrorDataReceived += (_, args) => AppendLine(errors, args.Data);
                if (!process.Start()) throw new InvalidOperationException("Could not start PowerShell 7 server build.");
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                process.WaitForExit();
                if (process.ExitCode != 0 || !File.Exists(executable))
                    throw new InvalidOperationException(
                        $"Steam gameplay build failed (exit={process.ExitCode}).\n"
                        + Tail(errors.Length > 0 ? errors.ToString() : output.ToString(), 80));
            }
        }

        private static bool NeedsGameplayBuild(string repositoryRoot, string executable)
        {
            if (!File.Exists(executable)) return true;
            DateTime builtAt = File.GetLastWriteTimeUtc(executable);
            foreach (string input in GameplayBuildInputs(repositoryRoot))
                if (File.GetLastWriteTimeUtc(input) > builtAt) return true;
            return false;
        }

        private static IEnumerable<string> GameplayBuildInputs(string repositoryRoot)
        {
            string serverRoot = Path.Combine(repositoryRoot, "unityserver");
            string sourceRoot = Path.Combine(serverRoot, "src");
            foreach (string input in new[]
                     {
                         Path.Combine(serverRoot, "CMakeLists.txt"),
                         Path.Combine(repositoryRoot, "unityserver", "tools", "Build-UnityServer.ps1")
                     })
                if (File.Exists(input)) yield return input;
            foreach (string path in Directory.EnumerateFiles(Path.Combine(serverRoot, "embedded"), "*", SearchOption.AllDirectories))
                if (GameplayBuildExtensions.Contains(Path.GetExtension(path))) yield return path;
            if (!Directory.Exists(sourceRoot)) yield break;
            foreach (string file in Directory.GetFiles(sourceRoot, "*", SearchOption.AllDirectories))
                if (GameplayBuildExtensions.Contains(Path.GetExtension(file))) yield return file;
        }

        private static void AppendLine(StringBuilder builder, string line)
        {
            if (line == null) return;
            lock (builder) builder.AppendLine(line);
        }

        private static string Quote(string value) => "\"" + value.Replace("\"", "\\\"") + "\"";

        private static string Tail(string value, int maximumLines)
        {
            string[] lines = (value ?? string.Empty).Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            return string.Join(Environment.NewLine, lines.Skip(Math.Max(0, lines.Length - maximumLines)));
        }

        private static void CopyDirectory(string source, string destination, string exclude = null)
        {
            Directory.CreateDirectory(destination);
            foreach (string directory in Directory.GetDirectories(source, "*", SearchOption.AllDirectories))
                Directory.CreateDirectory(Path.Combine(destination, RelativePath(source, directory)));
            foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                if (string.Equals(RelativePath(source, file), exclude, StringComparison.OrdinalIgnoreCase)) continue;
                string target = Path.Combine(destination, RelativePath(source, file));
                Directory.CreateDirectory(Path.GetDirectoryName(target));
                File.Copy(file, target, true);
            }
        }

        private static string ResolveOutputPath(string repositoryRoot)
        {
            const string prefix = "-projectXSteamBuildPath=";
            string argument = Environment.GetCommandLineArgs().FirstOrDefault(value =>
                value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
            return string.IsNullOrWhiteSpace(argument)
                ? Path.Combine(repositoryRoot, ".local", "steam-build", "ProjectX", "ProjectX.exe")
                : Path.GetFullPath(argument.Substring(prefix.Length));
        }

        private static string RelativePath(string root, string path)
        {
            string rootUri = new Uri(Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar).AbsoluteUri;
            return Uri.UnescapeDataString(new Uri(rootUri).MakeRelativeUri(new Uri(Path.GetFullPath(path))).ToString())
                .Replace('/', Path.DirectorySeparatorChar);
        }

        private static string HashFile(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
                return string.Concat(sha.ComputeHash(stream).Select(value => value.ToString("x2")));
        }
    }
}
