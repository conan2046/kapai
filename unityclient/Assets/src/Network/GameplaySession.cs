using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectX.Network
{
    // The slot owns its native module. No role cache or SQLite handle crosses a slot boundary.
    public sealed class GameplaySession
    {
        // Unity Mono's first incremental collection after starting a 64 MiB thread
        // stalls even with an empty worker. Keep native login and combat on the
        // same bounded stack so the combat fixtures also exercise this budget.
        private const int WorkerStackBytes = 4 * 1024 * 1024;

        private readonly BlockingCollection<Action> work = new BlockingCollection<Action>();
        private readonly ConcurrentQueue<byte[]> events = new ConcurrentQueue<byte[]>();
        private readonly TaskCompletionSource<uint> ready = new TaskCompletionSource<uint>(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource<bool> closed = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly string library, config, database, schema;
        private readonly uint player, expected;
        private readonly bool create;
        private volatile Exception failure;
        private byte[] buffer = new byte[8192];
        private static int activeWorker;
        private IntPtr module;
        private ExecuteCommand execute;
        private ReadEvent read;
        private GetError error;
        private SaveSnapshot save;
        private readonly bool trackAchievements;
        private ReadFacts readFacts;
        private int[] currentFacts;
        private int[] sentFacts, pendingFacts;
        private int desktopStage;
        private bool factsUnavailable;
        private string achievementWarning;
        public string TakeAchievementWarning() => Interlocked.Exchange(ref achievementWarning, null);

        public int[] TakeAchievementFacts() => Interlocked.Exchange(ref pendingFacts, null);
        public void RecordDesktopWin(uint stage) => Interlocked.Exchange(ref desktopStage, (int)stage);

        // The game thread sees only complete, immutable snapshots. The slot owns the raw data.
        private void CaptureAchievements()
        {
            if (readFacts == null) return;
            int stage = Interlocked.Exchange(ref desktopStage, 0);
            if (readFacts(currentFacts, currentFacts.Length, (uint)stage) != 1)
            {
                if (stage != 0) Interlocked.CompareExchange(ref desktopStage, stage, 0);
                if (!factsUnavailable) Interlocked.Exchange(ref achievementWarning, "[Steam] Slot achievement history unavailable. Will retry.");
                factsUnavailable = true;
                return;
            }
            factsUnavailable = false;
            if (sentFacts != null && SnapshotUnchanged()) return;
            sentFacts = (int[])currentFacts.Clone();
            Interlocked.Exchange(ref pendingFacts, sentFacts);
        }

        private bool SnapshotUnchanged()
        {
            for (int i=0; i<currentFacts.Length; ++i)
                if (currentFacts[i] != sentFacts[i]) return false;
            return true;
        }

        public Task<uint> Ready => ready.Task;
        public Exception Failure => failure;

        public GameplaySession(string library, string config, string database, string schema,
            uint player, uint expected, bool create, bool trackAchievements = false)
        {
            this.library = Path.GetFullPath(library);
            this.config = Path.GetFullPath(config);
            this.database = Path.GetFullPath(database);
            this.schema = Path.GetFullPath(schema);
            this.player = player;
            this.expected = expected;
            this.create = create;
            this.trackAchievements = trackAchievements;
            new Thread(Run, WorkerStackBytes) { IsBackground = true, Name = "ProjectX Gameplay" }.Start();
        }

        public bool Read(out byte[] data) => events.TryDequeue(out data);

        public void Execute(byte[] command)
        {
            if (command == null || command.Length < 2) throw new ArgumentException(nameof(command));
            Enqueue(() => { if (failure == null) { Check(execute(command, command.Length)); CaptureAchievements(); } });
        }

        public Task SaveAs(string destination)
        {
            var result = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            byte[] path = Utf8(Path.GetFullPath(destination));
            Enqueue(() => {
                try
                {
                    if (failure != null) throw failure;
                    CaptureAchievements();
                    Check(save(path));
                    result.TrySetResult(true);
                }
                catch (Exception ex) { result.TrySetException(ex); }
            });
            return result.Task;
        }

        private void Enqueue(Action command)
        {
            if (failure != null) throw new InvalidOperationException("本地游戏逻辑异常", failure);
            if (ready.Task.Status != TaskStatus.RanToCompletion || work.IsAddingCompleted)
                throw new InvalidOperationException("存档尚未打开或已经关闭。");
            work.Add(command);
        }

        public Task CloseAsync()
        {
            work.CompleteAdding();
            return closed.Task;
        }

        private void Run()
        {
            if (Interlocked.CompareExchange(ref activeWorker, 1, 0) != 0)
            {
                failure = new InvalidOperationException("上个存档仍在使用。");
                ready.TrySetException(failure);
                closed.TrySetResult(true);
                return;
            }
            Step close = null;
            Exception closeError = null;
            try
            {
                if (!File.Exists(library)) throw new FileNotFoundException("缺少单机逻辑库", library);
                // Dependency search is limited to this library's directory and system locations.
                module = LoadLibraryExW(library, IntPtr.Zero, 0x100 | 0x800);
                if (module == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                var open = Bind<OpenSlot>("PX_Open");
                var role = Bind<GetRole>("PX_Role");
                var tick = Bind<Step>("PX_Tick");
                execute = Bind<ExecuteCommand>("PX_Execute");
                read = Bind<ReadEvent>("PX_ReadEvent");
                save = Bind<SaveSnapshot>("PX_SaveAs");
                error = Bind<GetError>("PX_Error");
                close = Bind<Step>("PX_Close");
                Check(open(Utf8(config), Utf8(database), Utf8(schema), player, expected, create ? 1 : 0));
                if (trackAchievements)
                {
                    var ptr = GetProcAddress(module, "PX_AchievementFactsV2");
                    currentFacts = new int[ptr == IntPtr.Zero ? 102 : 108];
                    if (ptr == IntPtr.Zero) ptr = GetProcAddress(module, "PX_AchievementFactsV1");
                    if (ptr != IntPtr.Zero) readFacts = Marshal.GetDelegateForFunctionPointer<ReadFacts>(ptr);
                    else Interlocked.Exchange(ref achievementWarning, "[Steam] Gameplay module has no achievement export.");
                    CaptureAchievements();
                }
                var clock = System.Diagnostics.Stopwatch.StartNew();
                ready.TrySetResult(role());
                while (!work.IsCompleted)
                {
                    if (work.TryTake(out var job, 25)) job();
                    if (!work.IsAddingCompleted) Check(tick());
                    if (readFacts != null && (clock.ElapsedMilliseconds >= 1000 || Volatile.Read(ref desktopStage) != 0))
                    {
                        CaptureAchievements();
                        clock.Restart();
                    }
                    DrainEvents();
                }
            }
            catch (Exception ex)
            {
                failure = ex;
                ready.TrySetException(ex);
                work.CompleteAdding();
                while (work.TryTake(out var remaining))
                {
                    // Only snapshot continuations need a failure result. Never execute
                    // additional gameplay after an error.
                    try { remaining(); } catch (Exception) { }
                }
            }
            finally
            {
                try { if (close != null) Check(close()); }
                catch (Exception ex) { closeError = ex; }
                if (module != IntPtr.Zero && !FreeLibrary(module))
                    closeError = closeError ?? new Win32Exception(Marshal.GetLastWin32Error());
                Interlocked.Exchange(ref activeWorker, 0);
                if (closeError == null) closed.TrySetResult(true);
                else closed.TrySetException(closeError);
            }
        }

        private void DrainEvents()
        {
            for (int countThisTick = 0; countThisTick < 1024; countThisTick++)
            {
                int count = read(buffer, buffer.Length);
                if (count == 0) return;
                if (count < 0 && count >= -16777216 && -count > buffer.Length)
                {
                    buffer = new byte[-count];
                    continue;
                }
                if (count < 2 || count > buffer.Length) throw new InvalidDataException("本地事件长度错误。");
                if (events.Count >= 16384) throw new InvalidOperationException("积压的本地事件超过安全上限。");
                var data = new byte[count];
                Buffer.BlockCopy(buffer, 0, data, 0, count);
                events.Enqueue(data);
            }
        }

#if UNITY_EDITOR_WIN
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int CheckRules(byte[] root);

        // Run the native deterministic fixtures with the same stack and DLL lifetime as a slot.
        public static Task<string> CheckCombatRulesAsync(string repository)
        {
            string root = Path.GetFullPath(repository);
            var completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            new Thread(() =>
            {
                if (Interlocked.CompareExchange(ref activeWorker, 1, 0) != 0)
                {
                    completion.SetException(new InvalidOperationException("请先关闭当前存档。"));
                    return;
                }
                IntPtr handle = IntPtr.Zero;
                string report = null;
                Exception failure = null;
                try
                {
                    var dll = Path.Combine(root, ".local", "gameplay-build", "Debug", "ProjectXGameplay.dll");
                    handle = LoadLibraryExW(dll, IntPtr.Zero, 0x100 | 0x800);
                    if (handle == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
                    var run = Marshal.GetDelegateForFunctionPointer<CheckRules>(GetProcAddress(handle, "PX_CheckCombatRules"));
                    var output = Marshal.GetDelegateForFunctionPointer<GetError>(GetProcAddress(handle, "PX_Error"));
                    int ok = run(Utf8(Path.Combine(root, "unityserver", "config")));
                    report = Marshal.PtrToStringAnsi(output());
                    if (ok != 1) throw new InvalidOperationException("Combat regression failed. " + report);
                }
                catch (Exception ex) { failure = ex; }
                finally
                {
                    if (handle != IntPtr.Zero && !FreeLibrary(handle))
                        failure = new Win32Exception(Marshal.GetLastWin32Error());
                    Interlocked.Exchange(ref activeWorker, 0);
                }
                if (failure != null) completion.SetException(failure);
                else completion.SetResult(report);
            }, WorkerStackBytes) { IsBackground = true, Name = "ProjectX Combat Rules" }.Start();
            return completion.Task;
        }
#endif

        private T Bind<T>(string symbol) where T : Delegate
        {
            IntPtr address = GetProcAddress(module, symbol);
            if (address == IntPtr.Zero) throw new EntryPointNotFoundException(symbol);
            return Marshal.GetDelegateForFunctionPointer<T>(address);
        }

        private void Check(int result)
        {
            if (result == 1) return;
            throw new InvalidOperationException(Marshal.PtrToStringAnsi(error()) ?? "本地游戏逻辑异常");
        }

        private static byte[] Utf8(string value) => Encoding.UTF8.GetBytes(value + "\0");
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int ReadFacts([Out] int[] facts, int count, uint desktopStage);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int OpenSlot(byte[] configPath, byte[] slotPath, byte[] schemaPath, uint userId, uint expectedRole, int create);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate uint GetRole();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Step();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int ExecuteCommand(byte[] command, int size);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int ReadEvent([Out] byte[] data, int capacity);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate IntPtr GetError();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int SaveSnapshot(byte[] path);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr LoadLibraryExW(string path, IntPtr file, uint flags);
        [DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr GetProcAddress(IntPtr library, string name);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool FreeLibrary(IntPtr library);
    }
}
