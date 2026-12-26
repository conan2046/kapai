#if USE_UNI_LUA
using LuaAPI = UniLua.Lua;
using RealStatePtr = UniLua.ILuaState;
using LuaCSFunction = UniLua.CSharpFunctionDelegate;
#else
using LuaAPI = XLua.LuaDLL.Lua;
using RealStatePtr = System.IntPtr;
using LuaCSFunction = XLua.LuaDLL.lua_CSFunction;
#endif

using System;
using System.Collections.Generic;
using System.Reflection;


namespace XLua.CSObjectWrap
{
    public class XLua_Gen_Initer_Register__
	{


        static void wrapInit0(LuaEnv luaenv, ObjectTranslator translator)
        {

            translator.DelayWrapLoader(typeof(ProjectX.LuaRuntime.FirstPlayableLoopBridge), ProjectXLuaRuntimeFirstPlayableLoopBridgeWrap.__Register);


            translator.DelayWrapLoader(typeof(ProjectX.Core.ProjectXApp), ProjectXCoreProjectXAppWrap.__Register);



        }

        static void Init(LuaEnv luaenv, ObjectTranslator translator)
        {

            wrapInit0(luaenv, translator);


        }

	    static XLua_Gen_Initer_Register__()
        {
		    XLua.LuaEnv.AddIniter(Init);
		}


	}

}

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
