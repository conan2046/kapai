#if USE_UNI_LUA
using LuaAPI = UniLua.Lua;
using RealStatePtr = UniLua.ILuaState;
using LuaCSFunction = UniLua.CSharpFunctionDelegate;
#else
using LuaAPI = XLua.LuaDLL.Lua;
using RealStatePtr = System.IntPtr;
using LuaCSFunction = XLua.LuaDLL.lua_CSFunction;
#endif

using XLua;
using System.Collections.Generic;


namespace XLua.CSObjectWrap
{
    using Utils = XLua.Utils;
    public class ProjectXLuaRuntimeFirstPlayableLoopBridgeWrap
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(ProjectX.LuaRuntime.FirstPlayableLoopBridge);
			Utils.BeginObjectRegister(type, L, translator, 0, 10, 0, 0);

			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Connect", _m_Connect);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Send", _m_Send);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsAutomation", _m_IsAutomation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowLoginUi", _m_ShowLoginUi);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindLoginClick", _m_BindLoginClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowMainUi", _m_ShowMainUi);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindBagClick", _m_BindBagClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetStatus", _m_SetStatus);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Complete", _m_Complete);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Fail", _m_Fail);





			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 3, 4, 0);


            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "BagPath", ProjectX.LuaRuntime.FirstPlayableLoopBridge.BagPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "LoginButtonPath", ProjectX.LuaRuntime.FirstPlayableLoopBridge.LoginButtonPath);

			Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Instance", _g_get_Instance);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "LastRunCompleted", _g_get_LastRunCompleted);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "LastRunFailed", _g_get_LastRunFailed);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "LastRunStatus", _g_get_LastRunStatus);



			Utils.EndClassRegister(type, L, translator);
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {

			try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
				if(LuaAPI.lua_gettop(L) == 1)
				{

					var gen_ret = new ProjectX.LuaRuntime.FirstPlayableLoopBridge();
					translator.Push(L, gen_ret);

					return 1;
				}

			}
			catch(System.Exception gen_e) {
				return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
			}
            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.LuaRuntime.FirstPlayableLoopBridge constructor!");

        }








        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Connect(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {
                    string _host = LuaAPI.lua_tostring(L, 2);
                    int _port = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.Connect( _host, _port );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Send(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {
                    ProjectX.Network.LegacyTcpMessage _message = (ProjectX.Network.LegacyTcpMessage)translator.GetObject(L, 2, typeof(ProjectX.Network.LegacyTcpMessage));

                    gen_to_be_invoked.Send( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsAutomation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.IsAutomation(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowLoginUi(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowLoginUi(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindLoginClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindLoginClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowMainUi(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowMainUi(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindBagClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindBagClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetStatus(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetStatus( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Complete(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.Complete( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Fail(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.LuaRuntime.FirstPlayableLoopBridge gen_to_be_invoked = (ProjectX.LuaRuntime.FirstPlayableLoopBridge)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.Fail( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }




        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Instance(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, ProjectX.LuaRuntime.FirstPlayableLoopBridge.Instance);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_LastRunCompleted(RealStatePtr L)
        {
		    try {

			    LuaAPI.lua_pushboolean(L, ProjectX.LuaRuntime.FirstPlayableLoopBridge.LastRunCompleted);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_LastRunFailed(RealStatePtr L)
        {
		    try {

			    LuaAPI.lua_pushboolean(L, ProjectX.LuaRuntime.FirstPlayableLoopBridge.LastRunFailed);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_LastRunStatus(RealStatePtr L)
        {
		    try {

			    LuaAPI.lua_pushstring(L, ProjectX.LuaRuntime.FirstPlayableLoopBridge.LastRunStatus);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }







    }
}
