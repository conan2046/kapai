using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ProjectX.Core
{
    // One dispatcher owns the Steam pipe. SDK 1.65 v013 loads current stats
    // automatically. A draft schema may not be visible to the client yet.
    internal static class SteamAchievements
    {
        private const string Library = "steam_api64";
        private const int StatsStored = 1102;
        private const int ApiCallCompleted = 703;
        internal static IntPtr StatsInterface() => SteamAPI_SteamUserStats_v013();
        private static readonly HashSet<string> earned = new HashSet<string>();
        private static readonly HashSet<string> confirmed = new HashSet<string>();
        private static readonly HashSet<string> staged = new HashSet<string>();
        private static int pipe;
        private static float nextAttempt, deadline;
        private static bool waiting, unavailable;
        private static ulong owner;

        [StructLayout(LayoutKind.Sequential)]
        private struct Message
        {
            internal int User, Id;
            internal IntPtr Data;
            internal int Size;
        }

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr SteamAPI_SteamUserStats_v013();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern int SteamAPI_GetHSteamPipe();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_ManualDispatch_Init();
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_ManualDispatch_RunFrame(int h);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ManualDispatch_GetNextCallback(int h, out Message message);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern void SteamAPI_ManualDispatch_FreeLastCallback(int h);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUserStats_GetAchievement(IntPtr stats, string name,
            [MarshalAs(UnmanagedType.I1)] out bool achieved);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUserStats_SetAchievement(IntPtr stats, string name);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUserStats_StoreStats(IntPtr stats);

        internal static void Start(ulong user)
        {
            Clear();
            owner = user;
            SteamAPI_ManualDispatch_Init();
            pipe = SteamAPI_GetHSteamPipe();
        }

        internal static void Clear()
        {
            SteamProgress.Clear();
            earned.Clear();
            confirmed.Clear();
            staged.Clear();
            nextAttempt = deadline = 0;
            waiting = unavailable = false;
            pipe = 0;
            owner = 0;
        }

        internal static void Observe(int[] slot)
        {
            if (slot == null || owner == 0 || owner != SteamPlatform.UserId) return;
            SteamProgress.Observe(slot);
            int before = earned.Count;
            SteamAchievementRules.Evaluate(slot, earned);
            if (before != earned.Count && !waiting && !unavailable)
                nextAttempt = Time.realtimeSinceStartup + 0.5f;
        }

        internal static void Pump()
        {
            if (pipe == 0) return;
            SteamAPI_ManualDispatch_RunFrame(pipe);
            while (SteamAPI_ManualDispatch_GetNextCallback(pipe, out var message))
            {
                try
                {
                    if (message.Id == ApiCallCompleted)
                    {
                        SteamProgress.Completed(pipe, message.Data, message.Size, Time.realtimeSinceStartup);
                        continue;
                    }
                    if (message.Id != StatsStored || message.Size < 12 || message.Data == IntPtr.Zero ||
                        Marshal.ReadInt64(message.Data) != SteamPlatform.AppId || !waiting) continue;
                    waiting = false;
                    int result = Marshal.ReadInt32(message.Data, 8);
                    SteamProgress.Stored(result == 1);
                    if (result == 1)
                    {
                        confirmed.UnionWith(staged);
                        staged.Clear();
                        nextAttempt = Time.realtimeSinceStartup + 1;
                    }
                    else
                    {
                        // A rejected batch can cause Steam to revert its local cache.
                        staged.Clear();
                        nextAttempt = Time.realtimeSinceStartup + 60;
                        Debug.LogWarning("[Steam] Achievement storage deferred, result=" + result);
                    }
                }
                finally { SteamAPI_ManualDispatch_FreeLastCallback(pipe); }
            }
            float now = Time.realtimeSinceStartup;
            if (waiting && now >= deadline) waiting = false;
            if (!waiting && now >= nextAttempt && (earned.Count > confirmed.Count || SteamProgress.Due(now))) Flush();
            SteamProgress.Tick(owner, now);
        }

        internal static void Flush()
        {
            if (waiting || owner == 0) return;
            nextAttempt = Time.realtimeSinceStartup + 45;
            if (!SteamPlatform.SameOnlineUser(owner)) return;
            var stats = SteamAPI_SteamUserStats_v013();
            if (stats == IntPtr.Zero) return;
            bool missing = false;
            foreach (string name in earned)
            {
                if (confirmed.Contains(name)) continue;
                if (!SteamAPI_ISteamUserStats_GetAchievement(stats, name, out bool unlocked))
                {
                    missing = true;
                    continue;
                }
                if (unlocked)
                {
                    // A previous StoreStats attempt may have failed after SetAchievement.
                    if (!staged.Contains(name)) confirmed.Add(name);
                    continue;
                }
                if (SteamAPI_ISteamUserStats_SetAchievement(stats, name)) staged.Add(name);
                else { staged.Remove(name); missing = true; }
            }
            if (missing && !unavailable) Debug.LogWarning("[Steam] Achievement definitions not ready. Will retry.");
            unavailable = missing;
            bool statsChanged = SteamProgress.Stage(stats, Time.realtimeSinceStartup);
            if (!statsChanged && staged.Count == 0) return;
            waiting = SteamAPI_ISteamUserStats_StoreStats(stats);
            deadline = Time.realtimeSinceStartup + 45;
        }
    }
}
