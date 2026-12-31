using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using ProjectX.Core;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Editor
{
    [InitializeOnLoad]
    public static class EditorLocalServerBuildGuard
    {
        private static readonly HashSet<string> CompiledExtensions = new HashSet<string>(
            new[] { ".c", ".cc", ".cpp", ".h", ".hpp", ".inc" }, StringComparer.OrdinalIgnoreCase);
        private static bool buildInProgress;

        static EditorLocalServerBuildGuard()
        {
            EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
        }

        public static void EnsureFromMenu() => BuildGameplay();

        public static void EnsureForBatch()
        {
            int exitCode = EnsureGameplayBuilt(false) ? 0 : 1;
            EditorApplication.Exit(exitCode);
        }

        private static void HandlePlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode || Application.isBatchMode) return;
            if (buildInProgress || !EnsurePlayLibrary()) EditorApplication.isPlaying = false;
        }

        private const string DebugMenu = "Tools/ProjectX 应用/Play 使用 Debug 逻辑库";

        [MenuItem(DebugMenu, false, 113)]
        private static void ToggleDebugLibrary() => ProjectXApp.UseDebugGameplay = !ProjectXApp.UseDebugGameplay;

        [MenuItem(DebugMenu, true)]
        private static bool ValidateDebugLibrary()
        {
            Menu.SetChecked(DebugMenu, ProjectXApp.UseDebugGameplay);
            return !buildInProgress && !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        private static bool EnsurePlayLibrary()
        {
            if (ProjectXApp.UseDebugGameplay) return EnsureGameplayBuilt(false);
            try
            {
                // Reuse the incremental native library build only. It never builds a Player.
                string repo = Directory.GetParent(Application.dataPath).Parent.FullName;
                SteamWindowsBuild.EnsurePackagedGameplayBuilt(repo);
                return true;
            }
            catch (Exception error)
            {
                UnityEngine.Debug.LogError("[EditorLocalServerBuildGuard] Release 逻辑库构建失败，已取消 Play。\n" + error);
                return false;
            }
        }

        public static string GameplayBuildStatus { get; private set; } = "idle";

        [MenuItem("Tools/ProjectX 应用/构建单机逻辑库", priority = 111)]
        public static void BuildGameplay() => StartGameplayBuild(false);

        [MenuItem("Tools/ProjectX 应用/验证单机存档隔离", priority = 112)]
        public static void CheckGameplaySlots() => StartGameplayBuild(true);

        private static async void StartGameplayBuild(bool checkSlots)
        {
            if (buildInProgress || EditorApplication.isPlayingOrWillChangePlaymode) return;
            string root = Directory.GetParent(Application.dataPath).Parent.FullName;
            buildInProgress = true;
            GameplayBuildStatus = "building";
            EditorApplication.LockReloadAssemblies();
            try
            {
                bool ok = await System.Threading.Tasks.Task.Run(() => EnsureGameplayBuilt(true, root, checkSlots));
                GameplayBuildStatus = ok ? "success" : "failed";
            }
            catch (Exception error)
            {
                GameplayBuildStatus = "failed";
                UnityEngine.Debug.LogException(error);
            }
            finally
            {
                buildInProgress = false;
                EditorApplication.UnlockReloadAssemblies();
            }
        }

        private static bool EnsureGameplayBuilt(bool force, string gameplayRoot = null, bool checkSlots = false)
        {
            bool background = gameplayRoot != null;
            string repositoryRoot = gameplayRoot ?? Directory.GetParent(Application.dataPath)?.Parent?.FullName;
            if (string.IsNullOrWhiteSpace(repositoryRoot))
            {
                UnityEngine.Debug.LogError("[EditorLocalServerBuildGuard] 无法定位仓库根目录，已取消 Play。");
                return false;
            }

            string buildDirectory = Path.Combine(repositoryRoot, ".local", "gameplay-build");
            string executable = Path.Combine(buildDirectory, "Debug", "ProjectXGameplay.dll");
            if (!force && !NeedsBuild(repositoryRoot, executable)) return true;

            string buildScript = Path.Combine(repositoryRoot, "unityserver", "tools", "Build-UnityServer.ps1");
            if (!File.Exists(buildScript))
            {
                UnityEngine.Debug.LogError("[EditorLocalServerBuildGuard] 缺少逻辑库构建脚本：" + buildScript);
                return false;
            }

            Directory.CreateDirectory(buildDirectory);
            buildInProgress = true;
            if (!background) EditorUtility.DisplayProgressBar("ProjectX", "正在自动构建 SQLite 本地逻辑库…", 0.5f);
            try
            {
                string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
                string knownPwsh = Path.Combine(programFiles, "PowerShell", "7", "pwsh.exe");
                string pwsh = File.Exists(knownPwsh) ? knownPwsh : "pwsh.exe";
                var output = new StringBuilder();
                var errors = new StringBuilder();
                var startInfo = new ProcessStartInfo
                {
                    FileName = pwsh,
                    Arguments = "-NoProfile -ExecutionPolicy Bypass -File " + Quote(buildScript)
                        + " -BuildDir " + Quote(buildDirectory) + " -Embedded" + (checkSlots ? " -CheckSlots" : ""),
                    WorkingDirectory = repositoryRoot,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                using (var process = new Process { StartInfo = startInfo })
                {
                    process.OutputDataReceived += (_, args) => AppendLine(output, args.Data);
                    process.ErrorDataReceived += (_, args) => AppendLine(errors, args.Data);
                    if (!process.Start()) throw new InvalidOperationException("无法启动 PowerShell 7 构建进程。");
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();
                    process.WaitForExit();
                    File.WriteAllText(Path.Combine(buildDirectory, "build.log"), output.ToString() + errors, Encoding.UTF8);
                    if (process.ExitCode != 0 || !File.Exists(executable))
                    {
                        UnityEngine.Debug.LogError(
                            $"[EditorLocalServerBuildGuard] 逻辑库自动构建失败（exit={process.ExitCode}），已取消 Play。\n"
                            + Tail(output.ToString(), 80) + "\n" + Tail(errors.ToString(), 40));
                        return false;
                    }
                }
                UnityEngine.Debug.Log("[EditorLocalServerBuildGuard] 逻辑库自动构建完成：" + executable);
                return true;
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogError("[EditorLocalServerBuildGuard] 逻辑库自动构建异常，已取消 Play：" + exception);
                return false;
            }
            finally
            {
                if (!background) { EditorUtility.ClearProgressBar(); buildInProgress = false; }
            }
        }

        private static bool NeedsBuild(string repositoryRoot, string executable)
        {
            if (!File.Exists(executable)) return true;
            DateTime builtAt = File.GetLastWriteTimeUtc(executable);
            foreach (string input in BuildInputs(repositoryRoot))
                if (File.GetLastWriteTimeUtc(input) > builtAt) return true;
            return false;
        }

        private static IEnumerable<string> BuildInputs(string repositoryRoot)
        {
            string serverRoot = Path.Combine(repositoryRoot, "unityserver");
            string sourceRoot = Path.Combine(serverRoot, "src");
            foreach (string file in new[]
            {
                Path.Combine(serverRoot, "CMakeLists.txt"),
                Path.Combine(repositoryRoot, "unityserver", "tools", "Build-UnityServer.ps1")
            })
                if (File.Exists(file)) yield return file;
            foreach (string path in Directory.EnumerateFiles(Path.Combine(serverRoot, "embedded"), "*", SearchOption.AllDirectories))
                if (CompiledExtensions.Contains(Path.GetExtension(path))) yield return path;
            if (!Directory.Exists(sourceRoot)) yield break;
            foreach (string file in Directory.GetFiles(sourceRoot, "*", SearchOption.AllDirectories))
                if (CompiledExtensions.Contains(Path.GetExtension(file))) yield return file;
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
    }
}
