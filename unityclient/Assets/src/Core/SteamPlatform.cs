using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ProjectX.Core
{
    /// <summary>Steamworks 1.65, owned by the persistent ProjectXApp, independent of save slots.</summary>
    public static class SteamPlatform
    {
        public const uint AppId = 4951990;
        public static bool IsInitialized { get; private set; }
        public static ulong UserId { get; private set; }

        // The flat exports are versioned. Keep them in sync with the SDK used by SteamWindowsBuild.
        private const string Library = "steam_api64";
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SteamAPI_InitFlat(IntPtr error);
        internal static bool SameOnlineUser(ulong expected)
        {
            if (!IsInitialized || UserId != expected) return false;
            var user = SteamAPI_SteamUser_v023();
            return user != IntPtr.Zero && SteamAPI_ISteamUser_BLoggedOn(user) && SteamAPI_ISteamUser_GetSteamID(user) == expected;
        }
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_Shutdown();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_SteamUtils_v011();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern uint SteamAPI_ISteamUtils_GetAppID(IntPtr utils);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_SteamUser_v023();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SteamAPI_ISteamUser_GetSteamID(IntPtr user);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUser_BLoggedOn(IntPtr user);

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_SteamApps_v009();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_ISteamApps_GetCurrentGameLanguage(IntPtr apps);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_ISteamApps_GetAvailableGameLanguages(IntPtr apps);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_ISteamUtils_GetSteamUILanguage(IntPtr utils);

        internal static string Language()
        {
            if (!IsInitialized) return null;
            try
            {
                var apps = SteamAPI_SteamApps_v009();
                var utils = SteamAPI_SteamUtils_v011();
                string ui = utils == IntPtr.Zero ? null : Marshal.PtrToStringAnsi(SteamAPI_ISteamUtils_GetSteamUILanguage(utils));
                if (apps == IntPtr.Zero) return ui;
                string game = Marshal.PtrToStringAnsi(SteamAPI_ISteamApps_GetCurrentGameLanguage(apps));
                string supported = Marshal.PtrToStringAnsi(SteamAPI_ISteamApps_GetAvailableGameLanguages(apps));
                // A single-language depot setup forces the same game language for everyone.
                // Once the Steam language menu is available, respect its per-title override.
                if (!string.IsNullOrEmpty(ui) && !string.IsNullOrEmpty(supported) && !supported.Contains(",")) return ui;
                return string.IsNullOrEmpty(game) ? ui : game;
            }
            catch (Exception error) when (IsBindingError(error))
            {
                Debug.LogWarning("[Steam] Game language unavailable, using system language.");
                return null;
            }
        }

        internal static void Initialize()
        {
            if (IsInitialized || Application.isEditor || Application.platform != RuntimePlatform.WindowsPlayer) return;
            // No automatic Steam restart. Direct launches must still support offline single-player.
            try
            {
                int result = SteamAPI_InitFlat(IntPtr.Zero);
                if (result != 0)
                {
                    Debug.Log($"[Steam] Local mode (InitFlat={result}, expected AppID={AppId}).");
                    return;
                }

                IsInitialized = true;
                IntPtr utils = SteamAPI_SteamUtils_v011();
                uint actual = utils == IntPtr.Zero ? 0 : SteamAPI_ISteamUtils_GetAppID(utils);
                if (actual != AppId)
                {
                    Debug.LogWarning($"[Steam] Local mode (AppID={actual}, expected {AppId}).");
                    Shutdown();
                    return;
                }

                IntPtr user = SteamAPI_SteamUser_v023();
                UserId = user == IntPtr.Zero ? 0 : SteamAPI_ISteamUser_GetSteamID(user);
                if (UserId == 0)
                {
                    Debug.LogWarning("[Steam] Local mode (no Steam user).");
                    Shutdown();
                    return;
                }
                SteamAchievements.Start(UserId);
                Debug.Log($"[Steam] Ready AppID={actual}, validUser=true, online={SteamAPI_ISteamUser_BLoggedOn(user)}.");
            }
            catch (Exception error) when (IsBindingError(error))
            {
                Debug.LogWarning($"[Steam] Local mode ({error.GetType().Name}).");
                Shutdown();
            }
        }

        internal static void Tick()
        {
            if (!IsInitialized) return;
            try { SteamAchievements.Pump(); }
            catch (Exception error) when (IsBindingError(error))
            {
                Debug.LogWarning($"[Steam] Callbacks unavailable ({error.GetType().Name}).");
                Shutdown();
            }
        }

        internal static void Shutdown()
        {
            if (!IsInitialized) return;
            try { SteamAchievements.Flush(); }
            catch (Exception error) when (IsBindingError(error)) { Debug.LogWarning("[Steam] Achievement storage unavailable."); }
            SteamAchievements.Clear();
            IsInitialized = false;
            UserId = 0;
            try { SteamAPI_Shutdown(); }
            catch (Exception error) when (IsBindingError(error))
            {
                Debug.LogWarning($"[Steam] Shutdown unavailable ({error.GetType().Name}).");
            }
        }

        private static bool IsBindingError(Exception error) =>
            error is DllNotFoundException || error is EntryPointNotFoundException || error is BadImageFormatException;
    }
}
