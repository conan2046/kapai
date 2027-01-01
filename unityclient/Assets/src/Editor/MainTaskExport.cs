#if UNITY_EDITOR_WIN
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace ProjectX.Editor
{
    public static class MainTaskExport
    {
        const string Menu = "Tools/ProjectX/主线任务/校验并导出";
        [MenuItem(Menu, true)]
        static bool CanExport() => !EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling;

        [MenuItem(Menu)]
        public static void Export()
        {
            string repo = Directory.GetParent(Application.dataPath).Parent.FullName;
            string shell = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ProgramFiles),
                "PowerShell", "7", "pwsh.exe");
            using (var process = new Process())
            {
                process.StartInfo = new ProcessStartInfo
                {
                    WorkingDirectory = repo,
                    FileName = File.Exists(shell) ? shell : "pwsh.exe",
                    Arguments = "-NoProfile -NonInteractive -File unitydata/tools/Export-UnityOwnedTables.ps1 -Group MainTask -Mode Client",
                    UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden,
                    RedirectStandardError = true, StandardErrorEncoding = Encoding.UTF8
                };
                process.Start();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();
                if (process.ExitCode != 0)
                {
                    Debug.LogError("主线任务导出失败，请检查 main_task.xlsx\n" + error);
                    return;
                }
            }
            AssetDatabase.ImportAsset("Assets/Resources/ProjectXData/Configs/main_task.json", ImportAssetOptions.ForceUpdate);
            Debug.Log("主线任务校验与导出完成。");
        }
    }
}
#endif
