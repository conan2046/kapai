using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ProjectX.Core
{
    // Values are lifetime records within one save. Never combine partial rosters or
    // add totals across slots. Reopening a save or restoring a backup is idempotent.
    internal static class SteamProgress
    {
        private const string Library = "steam_api64";
        private static readonly string[] Names = {
            "FS_REALM", "FS_CHAPTER", "FS_HEROES", "FS_SEVEN",
            "FS_WINS", "FS_FISH", "FS_PILLS", "FS_CROPS"
        };
        private static readonly string[] Boards = { "FS_REALM_TOP", "FS_POWER_TOP", "FS_ROSTER_TOP" };
        private const int FindResult = 1104, UploadResult = 1106, KeepBest = 1;
        private static readonly int[] best = new int[Names.Length];
        private static readonly int[] saved = new int[Names.Length];
        private static readonly int[] staged = new int[Names.Length];
        private static readonly int[] scores = new int[Boards.Length];
        private static readonly int[] uploaded = new int[Boards.Length];
        private static readonly ulong[] handles = new ulong[Boards.Length];
        private static readonly float[] available = new float[Boards.Length];
        private static float nextSave, nextOnlineCheck, expires;
        private static bool missing, observed;
        private static int board, nextBoard, submitted, expected;
        private static ulong pending;

        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUserStats_GetStatInt32(IntPtr self, string name, out int value);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ISteamUserStats_SetStatInt32(IntPtr self, string name, int value);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SteamAPI_ISteamUserStats_FindLeaderboard(IntPtr self, string name);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        private static extern ulong SteamAPI_ISteamUserStats_UploadLeaderboardScore(IntPtr self,
            ulong handle, int method, int score, IntPtr details, int count);
        [DllImport(Library, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool SteamAPI_ManualDispatch_GetAPICallResult(int pipe, ulong call,
            [Out] byte[] result, int bytes, int callback, [MarshalAs(UnmanagedType.I1)] out bool failed);

        internal static void Clear()
        {
            foreach (Array a in new Array[] { best, saved, staged, scores, uploaded, handles, available })
                Array.Clear(a, 0, a.Length);
            nextSave = nextOnlineCheck = expires = 0;
            observed = missing = false;
            board = nextBoard = submitted = expected = 0;
            pending = 0;
        }

        internal static void Observe(int[] facts)
        {
            if (!SteamAchievementRules.CollectProgress(facts, best, scores)) return;
            if (!observed) nextSave = Time.realtimeSinceStartup + 2f;
            observed = true;
        }

        internal static bool Due(float now)
        {
            if (!observed || now < nextSave) return false;
            for (int i = 0; i < best.Length; i++)
                if (best[i] > saved[i]) return true;
            return false;
        }

        // Use the same StoreStats call and UserStatsStored_t result as achievements.
        internal static bool Stage(IntPtr self, float now)
        {
            nextSave = now + 120f;
            bool any = false, unavailable = false;
            for (int i = 0; i < best.Length; i++)
            {
                if (best[i] <= saved[i]) continue;
                if (!SteamAPI_ISteamUserStats_GetStatInt32(self, Names[i], out int remote))
                {
                    unavailable = true;
                    continue;
                }
                if (remote >= best[i] && staged[i] == 0)
                {
                    saved[i] = remote;
                    continue;
                }
                if (remote < best[i] && !SteamAPI_ISteamUserStats_SetStatInt32(self, Names[i], best[i]))
                {
                    unavailable = true;
                    continue;
                }
                staged[i] = Math.Max(remote, best[i]);
                any = true;
            }
            if (unavailable && !missing) Debug.LogWarning("[Steam] Stats not ready. Will retry.");
            missing = unavailable;
            return any;
        }

        internal static void Stored(bool success)
        {
            if (!success) return;
            for (int i = 0; i < staged.Length; i++)
            {
                saved[i] = Math.Max(saved[i], staged[i]);
                staged[i] = 0;
            }
        }

        // Only look up configured boards. An unpublished schema must never create new boards.
        // At most three submissions per board per ten minutes. Serialize API calls.
        internal static void Tick(ulong owner, float now)
        {
            if (!observed || owner == 0 || now < nextOnlineCheck) return;
            if (pending != 0)
            {
                if (now < expires) return;
                available[board] = Math.Max(available[board], now + 60f);
                pending = 0;
            }
            nextOnlineCheck = now + 1f;
            for (int offset = 0; offset < Boards.Length; offset++)
            {
                int i = (nextBoard + offset) % Boards.Length;
                if (scores[i] <= uploaded[i] || now < available[i]) continue;
                if (!SteamPlatform.SameOnlineUser(owner)) { nextOnlineCheck = now + 15f; return; }
                var self = SteamAchievements.StatsInterface();
                if (self == IntPtr.Zero) { nextOnlineCheck = now + 15f; return; }
                board = i;
                nextBoard = (i + 1) % Boards.Length;
                expires = now + 60f;
                if (handles[i] == 0)
                {
                    expected = FindResult;
                    pending = SteamAPI_ISteamUserStats_FindLeaderboard(self, Boards[i]);
                    available[i] = now + 120f;
                }
                else
                {
                    expected = UploadResult;
                    submitted = scores[i];
                    available[i] = now + 205f;
                    pending = SteamAPI_ISteamUserStats_UploadLeaderboardScore(self, handles[i],
                        KeepBest, submitted, IntPtr.Zero, 0);
                }
                if (pending == 0) Debug.LogWarning("[Steam] Leaderboard request deferred: " + Boards[i]);
                return;
            }
        }

        // SDK 1.65 Windows x64, SteamAPICallCompleted_t followed by the requested result.
        internal static void Completed(int pipe, IntPtr data, int size, float now)
        {
            if (pending == 0 || size < 16 || data == IntPtr.Zero ||
                unchecked((ulong)Marshal.ReadInt64(data)) != pending) return;
            ulong call = pending;
            pending = 0;
            int bytes = Marshal.ReadInt32(data, 12);
            if (Marshal.ReadInt32(data, 8) != expected || bytes != (expected == FindResult ? 16 : 32))
            {
                Debug.LogWarning("[Steam] Unexpected leaderboard callback layout.");
                return;
            }
            var payload = new byte[bytes];
            if (!SteamAPI_ManualDispatch_GetAPICallResult(pipe, call, payload, bytes, expected,
                out bool failed) || failed) return;
            if (expected == FindResult)
            {
                if (payload[8] == 0 || BitConverter.ToUInt64(payload, 0) == 0) return;
                handles[board] = BitConverter.ToUInt64(payload, 0);
                available[board] = now;
                nextBoard = board;
            }
            else if (payload[0] != 0 && BitConverter.ToUInt64(payload, 8) == handles[board])
            {
                // KeepBest can succeed without changing the user's previous high score.
                uploaded[board] = Math.Max(uploaded[board], submitted);
            }
            else handles[board] = 0;
        }
    }
}
