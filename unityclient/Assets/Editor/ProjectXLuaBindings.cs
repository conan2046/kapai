using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using CSObjectWrapEditor;
using ProjectX.Core;
using XLua;

// Called by XLua/Generate Code. Keep xLua partial classes in XLuaManaged and game
// wrappers in the higher-level assembly so XLuaManaged never references ProjectX.Core.
internal static class ProjectXLuaBindings
{
    // Development-only API is absent in the release assembly. xLua resolves these
    // members lazily for validation scripts without emitting unconditional C# calls.
    [DoNotGen]
    public static Dictionary<Type, List<string>> DevelopmentApi
    {
        get
        {
            var app = typeof(ProjectXApp);
            var names = app.GetMembers(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                                       BindingFlags.DeclaredOnly)
                .Select(m => m.Name)
                .Where(n => n.Contains("Validation") || n.StartsWith("Validate", StringComparison.Ordinal)
                    || n.Contains("G4") || n.StartsWith("CompleteDrawClosure", StringComparison.Ordinal))
                .ToList();
            names.AddRange(new[] {
                "SelectBagItem", "InvokeBagControl", "GetValidatedControlIds", "PrepareSettingsVisualState",
                "RestoreSettingsVisualPreferences", "BeginDrawClosureBagRefresh",
                "CaptureWorldMapAndContinue", "CaptureWorldBattleAndRefresh",
                "IsSnapshotContextReady", "AppStateName", "LocalUserId", "PlayerRoleId", "PlayerName",
                "IsNetworkDisconnectedOrFaulted", "PacketObserved"
            });
            return new Dictionary<Type, List<string>> { [app] = names };
        }
    }

    [GenCodeMenu]
    public static void SeparateRuntimeBindings()
    {
        string root = Path.GetFullPath(GeneratorConfig.common_path).TrimEnd(Path.DirectorySeparatorChar);
        string expected = Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, "XLua", "Gen"));
        if (!string.Equals(root, expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Unexpected xLua generation directory: " + root);
        string runtime = Directory.CreateDirectory(Path.Combine(root, "Runtime")).FullName;
        File.WriteAllText(Path.Combine(root, "ProjectX.LuaBindings.asmdef"), @"{
    ""name"": ""ProjectX.LuaBindings"",
    ""references"": [
        ""XLuaManaged"",
        ""ProjectX.Core"",
        ""ProjectX.Network"",
        ""ProjectX.Data""
    ]
}
", new UTF8Encoding(false));
        string registration = Path.Combine(root, "XLuaGenAutoRegister.cs");
        string text = File.ReadAllText(registration).Replace("\r\n", "\n");
        int translator = text.IndexOf("namespace XLua\n{", StringComparison.Ordinal);
        int globals = text.IndexOf("internal partial class InternalGlobals", StringComparison.Ordinal);
        if (translator < 0 || globals <= translator || !text.Contains("XLua.LuaEnv.AddIniter(Init)"))
            throw new InvalidDataException("Unexpected xLua register template. Check the assembly split.");

        // A partial ObjectTranslator cannot construct a game type across this assembly boundary.
        // Invoke the generated registrar's static constructor before the first LuaEnv instead.
        string game = text.Substring(0, translator) + @"
internal static class ProjectXLuaRegistration
{
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
#endif
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(
            typeof(XLua.CSObjectWrap.XLua_Gen_Initer_Register__).TypeHandle);
    }
}
";
        File.WriteAllText(registration, game, new UTF8Encoding(false));
        string imports = text.Substring(0, text.IndexOf("namespace XLua.CSObjectWrap", StringComparison.Ordinal));
        File.WriteAllText(Path.Combine(runtime, "GeneratedGlobals.cs"),
            imports + "namespace XLua\n{\n    " + text.Substring(globals), new UTF8Encoding(false));
        File.WriteAllText(Path.Combine(runtime, "XLuaManaged.asmref"),
            "{\n    \"reference\": \"XLuaManaged\"\n}\n", new UTF8Encoding(false));
        foreach (string name in new[] { "DelegatesGensBridge.cs", "PackUnpack.cs", "WrapPusher.cs" })
        {
            string source = Path.Combine(root, name);
            string target = Path.Combine(runtime, name);
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    if (File.Exists(target)) File.Replace(source, target, null);
                    else File.Move(source, target);
                    break;
                }
                catch (IOException) when (attempt < 2 && File.Exists(source))
                {
                    System.Threading.Thread.Sleep(100);
                }
            }
        }
    }
}

// Fail before packaging if the generated scripts were cleared or not compiled.
internal sealed class ProjectXLuaBuildCheck : UnityEditor.Build.IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(UnityEditor.Build.Reporting.BuildReport report)
    {
        if (!DelegateBridge.Gen_Flag ||
            Type.GetType("XLua.CSObjectWrap.ProjectXCoreProjectXAppWrap, ProjectX.LuaBindings") == null ||
            Type.GetType("XLua.CSObjectWrap.ProjectXLuaRuntimeFirstPlayableLoopBridgeWrap, ProjectX.LuaBindings") == null)
            throw new UnityEditor.Build.BuildFailedException(
                "缺少已编译的 XLua 绑定。请先执行 XLua/Generate Code 并等待编译完成。");
    }
}
