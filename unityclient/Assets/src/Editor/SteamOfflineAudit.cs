#if UNITY_EDITOR_WIN
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEditor;

namespace ProjectX.Editor
{
    // Read Windows endpoint ownership tables only. No listener, connection or system-wide settings.
    public sealed class SteamOfflineAudit
    {
        [DllImport("iphlpapi.dll")] static extern uint GetExtendedTcpTable(IntPtr table, ref int size, bool sort, int family, int kind, uint zero);
        [DllImport("iphlpapi.dll")] static extern uint GetExtendedUdpTable(IntPtr table, ref int size, bool sort, int family, int kind, uint zero);
        [DllImport("kernel32.dll")] static extern IntPtr CreateToolhelp32Snapshot(uint flags, uint pid);
        [DllImport("kernel32.dll")] static extern bool Process32FirstW(IntPtr handle, IntPtr entry);
        [DllImport("kernel32.dll")] static extern bool Process32NextW(IntPtr handle, IntPtr entry);
        [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);

        readonly HashSet<int> pids = new HashSet<int>();
        readonly Dictionary<string,int> events = new Dictionary<string,int>();
        readonly List<string> children = new List<string>();
        IntPtr table, entry;
        Thread thread;
        Process game;
        string file, runPath;
        int own, polls, errors, exit;
        bool closed;
        volatile bool cancel, done;
        static SteamOfflineAudit current;
        readonly Stopwatch elapsed = new Stopwatch();
        long firstSample, maxGap, lastSample;

        void Children()
        {
            var snapshot = CreateToolhelp32Snapshot(2, 0);
            if (snapshot == new IntPtr(-1)) { errors++; return; }
            try
            {
                Marshal.WriteInt32(entry,568);
                if (!Process32FirstW(snapshot, entry)) { errors++; return; }
                do
                {
                    if (!pids.Contains(Marshal.ReadInt32(entry,32))) continue;
                    int id = Marshal.ReadInt32(entry,8);
                    if (pids.Add(id)) children.Add(id + " " + Marshal.PtrToStringUni(entry+44));
                } while (Process32NextW(snapshot, entry));
            }
            finally { CloseHandle(snapshot); }
        }
        void Count(string key)
        {
            events.TryGetValue(key, out int n);
            events[key] = n+1;
        }

        void Poll(bool tcp, int af)
        {
            int size = 1024*1024;
            uint result = tcp ? GetExtendedTcpTable(table,ref size,false,af,5,0)
                              : GetExtendedUdpTable(table,ref size,false,af,1,0);
            if (result != 0) { errors++; return; }
            int stride = tcp ? (af == 2 ? 24 : 56) : (af == 2 ? 12 : 28);
            lock (pids)
            {
                for (int i=1; i<=Marshal.ReadInt32(table); i++)
                {
                    int pid = Marshal.ReadInt32(table, stride*i);
                    if (pids.Contains(pid)) Count((tcp ? "TCP" : "UDP") + (af==2?"4":"6") + " PID=" + pid);
                }
            }
        }


        public static void Arm(string exe)
        {
            if (current != null || !File.Exists(exe) || IntPtr.Size != 8)
                throw new InvalidOperationException("Missing x64 build or busy");
            string[] parts = Environment.GetEnvironmentVariable("PROJECTX_OFFLINE_CHECK").Split('|');
            var audit = new SteamOfflineAudit
            {
                file = Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(exe)),parts[0]+"-"+parts[1]),
                runPath = Path.GetFullPath(exe)
            };
            if (File.Exists(audit.file+".audit")) throw new IOException("Duplicate check");
            current = audit;
            audit.elapsed.Start();
            audit.thread = new Thread(audit.Sample) { IsBackground = true };
            audit.thread.Start();
            EditorApplication.update += audit.Tick;
            AssemblyReloadEvents.beforeAssemblyReload += audit.Stop;
            EditorApplication.quitting += audit.Stop;
        }

        void Sample()
        {
            try
            {
                table = Marshal.AllocHGlobal(1024*1024);
                entry = Marshal.AllocHGlobal(568);
                while (!cancel && elapsed.Elapsed.TotalSeconds < 400)
                {
                    if (game == null)
                    {
                        foreach (var p in Process.GetProcessesByName("ProjectX"))
                        {
                            if (string.Equals(p.MainModule.FileName,runPath,StringComparison.OrdinalIgnoreCase))
                            {
                                game=p;
                                own=p.Id;
                                pids.Add(own);
                                break;
                            }
                            p.Dispose();
                        }
                        if (game == null)
                        {
                            if (elapsed.Elapsed.TotalSeconds > 60) break;
                            Thread.Sleep(10);
                            continue;
                        }
                    }
                    Children();
                    Poll(true,2); Poll(true,23); Poll(false,2); Poll(false,23);
                    long ms = elapsed.ElapsedMilliseconds;
                    if (polls++ == 0) firstSample = ms;
                    else maxGap = Math.Max(maxGap, ms-lastSample);
                    lastSample = ms;
                    if (game.HasExited)
                    {
                        exit = game.ExitCode;
                        closed = true;
                        break;
                    }
                    Thread.Sleep(15);
                }
            }
            catch (Exception e) { errors++; children.Add(e.ToString()); }
            finally
            {
                game?.Dispose();
                Marshal.FreeHGlobal(entry);
                Marshal.FreeHGlobal(table);
                done=true;
            }
        }

        void Tick() { if (done) Stop(); }

        void Stop()
        {
            if (current != this) return;
            EditorApplication.update -= Tick;
            AssemblyReloadEvents.beforeAssemblyReload -= Stop;
            EditorApplication.quitting -= Stop;
            current = null;
            cancel=true;
            thread.Join();
            File.WriteAllLines(file + ".audit", new[]{
                $"pid={own} exited={closed} exit={exit} tree={string.Join(",",pids)}",
                $"polls={polls} errors={errors} events={events.Values.Sum()} firstMs={firstSample} lastMs={lastSample} maxGapMs={maxGap}",
                "TCP/UDP IPv4/IPv6 endpoints including listeners. Sampling only."
            }.Concat(children).Concat(events.Select(p => p.Key + " count=" + p.Value)));
        }
    }
}
#endif
