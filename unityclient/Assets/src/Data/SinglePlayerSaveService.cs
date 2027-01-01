using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;

namespace ProjectX.Data
{
    [Serializable]
    public sealed class SinglePlayerSaveMetadata
    {
        public int version = 1;
        public int slotId;
        public uint localUserId;
        public uint roleId;
        public string roleName = string.Empty;
        public int heroPicture;
        public int level;
        public ulong combatPower;
        public long totalPlaySeconds;
        public ReadMail[] mailHistory;
        public int[] completedMainTasks;
        public uint mainExperienceChapter;
        public int mainExperienceId;
        public string createdUtc = string.Empty;
        public string updatedUtc = string.Empty;
    }

    public sealed class SinglePlayerSaveSlot
    {
        public int SlotId { get; set; }
        public string DatabasePath { get; set; }
        public string MetadataPath { get; set; }
        public bool Exists { get; set; }
        public bool IsCorrupt { get; set; }
        public string Error { get; set; }
        public SinglePlayerSaveMetadata Metadata { get; set; }
    }

    /// <summary>
    /// Owns the ten local Steam save slots and their character summaries.
    /// </summary>
    public sealed class SinglePlayerSaveService
    {
        public const int SlotCount = 10;
        private const string DatabaseName = "projectx.db";
        private const string MetadataName = "metadata.json";
        private readonly string root;
        private DateTime sessionStartedUtc;
        private int sessionSlotId;
        private volatile int pendingCreationSlotId;

        public SinglePlayerSaveService(string persistentDataPath)
        {
            if (string.IsNullOrWhiteSpace(persistentDataPath))
                throw new ArgumentException("Persistent data path is required.", nameof(persistentDataPath));
            root = Path.Combine(Path.GetFullPath(persistentDataPath), "Saves");
        }

        public string RootPath => root;
        public int ActiveSlotId => sessionSlotId;
        public string SlotCreatedUtc { get; private set; }
        private BattleHistory battleHistory;
        private uint battleRole;

        public void BindBattleHistory(int slotId, uint roleId)
        {
            if (slotId <= 0 || sessionSlotId != slotId || roleId == 0) return;
            if (battleRole == roleId && battleHistory != null) return;
            battleHistory = new BattleHistory(GetSlotDirectory(slotId), roleId);
            battleRole = roleId;
        }

        public void KeepHuntOrigin(bool story, uint stage, int mapType)
            => battleHistory?.KeepOrigin(story, stage, mapType);

        public void RecordBattle(int slotId, uint roleId, BattleReport report, bool farming = false)
        {
            if (slotId > 0 && slotId == sessionSlotId && roleId == battleRole)
                battleHistory?.Record(report, farming);
        }

        public IReadOnlyList<BattleReport> RecentBattles(BattleFilter filter) =>
            battleHistory?.Query(filter) ?? Array.Empty<BattleReport>();

        public BattleReport EquipmentReference => battleHistory?.Reference;
        public IReadOnlyList<HuntPreset> HuntPresets => battleHistory==null ? Array.Empty<HuntPreset>() : battleHistory.Presets;
        public bool ToggleHuntPreset(HuntPreset value) => battleHistory?.TogglePreset(value)==true;

        public IReadOnlyList<SinglePlayerSaveSlot> GetSlots()
        {
            var result = new List<SinglePlayerSaveSlot>(SlotCount);
            for (int slotId = 1; slotId <= SlotCount; slotId++) result.Add(ReadSlot(slotId));
            return result;
        }

        public SinglePlayerSaveSlot ReadSlot(int slotId)
        {
            ValidateSlotId(slotId);
            string slotDirectory = GetSlotDirectory(slotId);
            string databasePath = Path.Combine(slotDirectory, DatabaseName);
            string metadataPath = Path.Combine(slotDirectory, MetadataName);
            try { RecoverInterruptedSwap(slotId, slotDirectory); }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                // Keep other slots usable and prevent automatic New Game from picking this one.
                return new SinglePlayerSaveSlot
                {
                    SlotId = slotId, DatabasePath = databasePath, MetadataPath = metadataPath,
                    Exists = true, IsCorrupt = true, Metadata = NewMetadata(slotId),
                    Error = $"存档 {slotId:00} 有未完成的保存，请保留原档。"
                };
            }
            SinglePlayerSaveMetadata metadata = ReadMetadata(metadataPath, slotId, out string metadataError);
            // Only this session's unfinished creation may be treated as a blank slot.
            // A missing sidecar must never allow New Game to overwrite an existing DB.
            bool pending = pendingCreationSlotId == slotId && metadata.roleId == 0;
            bool exists = !pending && (File.Exists(databasePath) || metadata.roleId != 0
                || !string.IsNullOrEmpty(metadataError));
            bool corrupt = exists && !HasSqliteHeader(databasePath);
            if (corrupt) metadataError = "存档数据库缺失或文件头无效";
            else if (exists && (sessionSlotId != slotId || metadata.roleId == 0 || metadata.localUserId == 0))
            {
                corrupt = !ValidateDatabase(databasePath, metadata);
                metadataError = corrupt ? "无法验证存档数据或角色，请保留原档。" : string.Empty;
            }
            return new SinglePlayerSaveSlot
            {
                SlotId = slotId,
                DatabasePath = databasePath,
                MetadataPath = metadataPath,
                Exists = exists,
                IsCorrupt = corrupt,
                Error = metadataError,
                Metadata = metadata
            };
        }

        // The title only needs vacancy. Do not parse metadata, open SQLite or recover
        // a different player's interrupted save while looking for a free slot.
        public int FindEmptySlot()
        {
            for (int id = 1; id <= SlotCount; id++)
                if (id == pendingCreationSlotId || IsVacant(id)) return id;
            return 0;
        }

        private bool IsVacant(int slotId)
        {
            string directory = GetSlotDirectory(slotId);
            if (Directory.Exists(directory))
                return (File.GetAttributes(directory) & FileAttributes.ReparsePoint) == 0
                    && !Directory.EnumerateFileSystemEntries(directory).Any();
            // A missing target between the two snapshot renames is still occupied.
            string pending = Path.Combine(root, "Pending");
            return !File.Exists(directory) && !(Directory.Exists(pending)
                && Directory.EnumerateDirectories(pending, $"Replaced-Slot{slotId:00}-*").Any()
                && Directory.EnumerateDirectories(pending, $"Install-Slot{slotId:00}-*").Any());
        }

        public SinglePlayerSaveSlot PrepareForPlay(int slotId, bool startNew, bool overwriteConfirmed = false)
        {
            ValidateSlotId(slotId);
            SinglePlayerSaveSlot slot;
            if (startNew)
            {
                string directory = GetSlotDirectory(slotId);
                if (overwriteConfirmed)
                {
                    RecoverInterruptedSwap(slotId, directory);
                    if (Directory.Exists(directory)) Directory.Delete(directory, true);
                }
                else if (!IsVacant(slotId))
                    throw new IOException($"存档 {slotId:00} 已被占用，请重新选择。");

                slot = new SinglePlayerSaveSlot
                {
                    SlotId = slotId, DatabasePath = Path.Combine(directory, DatabaseName),
                    MetadataPath = Path.Combine(directory, MetadataName), Metadata = NewMetadata(slotId)
                };
                slot.Metadata.localUserId = 9100000u + (uint)slotId;
            }
            else
            {
                slot = ReadSlot(slotId);
                if (!slot.Exists) throw new InvalidOperationException($"存档 {slotId:00} 尚未创建。");
                if (slot.IsCorrupt) throw new InvalidOperationException($"存档 {slotId:00} 已损坏，请删除后重新创建。");
                slot.Metadata.updatedUtc = DateTime.UtcNow.ToString("o");
            }
            WriteMetadata(slot.MetadataPath, slot.Metadata);
            if (startNew) pendingCreationSlotId = slotId;
            SlotCreatedUtc = slot.Metadata.createdUtc;
            return slot;
        }

        public void DeleteSlot(int slotId)
        {
            ValidateSlotId(slotId);
            if (sessionSlotId == slotId)
                throw new InvalidOperationException($"存档 {slotId:00} 正在游戏中，请先返回标题界面。");

            SinglePlayerSaveSlot slot = ReadSlot(slotId);
            if (!slot.Exists) return;

            string slotDirectory = GetSlotDirectory(slotId);
            if (Directory.Exists(slotDirectory)) Directory.Delete(slotDirectory, true);
        }

        public void BeginSession(int slotId)
        {
            ValidateSlotId(slotId);
            CompleteSession();
            sessionSlotId = slotId;
            sessionStartedUtc = DateTime.UtcNow;
            TouchMetadata(slotId);
        }

        public void UpdatePlayer(int slotId, uint roleId, string roleName, int heroPicture, int level, ulong combatPower)
        {
            ValidateSlotId(slotId);
            if (roleId == 0) throw new ArgumentOutOfRangeException(nameof(roleId));
            string metadataPath = Path.Combine(GetSlotDirectory(slotId), MetadataName);
            SinglePlayerSaveMetadata metadata = ReadMetadata(metadataPath, slotId, out _) ?? NewMetadata(slotId);
            if (metadata.roleId != roleId) { metadata.mailHistory = null; metadata.completedMainTasks = null; metadata.mainExperienceChapter = 0; metadata.mainExperienceId = 0; }
            metadata.roleId = roleId;
            metadata.roleName = roleName ?? string.Empty;
            metadata.heroPicture = heroPicture;
            metadata.level = Math.Max(0, level);
            metadata.combatPower = combatPower;
            metadata.updatedUtc = DateTime.UtcNow.ToString("o");
            WriteMetadata(metadataPath, metadata);
            if (pendingCreationSlotId == slotId) pendingCreationSlotId = 0;
        }

        // Same committed SQLite journal as the story, daily tasks and Steam achievements.
        // No acknowledgement or write here. A new slot/session starts replay at zero.
        public sealed class MainTaskEvents
        {
            public long Cursor;
            public readonly HashSet<(int type, int parameter)> Facts = new HashSet<(int, int)>();
        }

        public System.Threading.Tasks.Task<MainTaskEvents> ReadMainTaskEvents(int slotId, uint roleId, long after)
        {
            ValidateSlotId(slotId);
            if (slotId != sessionSlotId || roleId == 0) throw new InvalidOperationException("主线任务存档已切换");
            string file = Path.Combine(GetSlotDirectory(slotId), DatabaseName);
            return System.Threading.Tasks.Task.Run(() =>
            {
                IntPtr db = IntPtr.Zero, statement = IntPtr.Zero;
                try
                {
                    const int readOnly = 1, row = 100, done = 101;
                    if (sqlite3_open_v2(System.Text.Encoding.UTF8.GetBytes(file + "\0"), out db,
                        readOnly, IntPtr.Zero) != 0) return null;
                    string query = $"SELECT id,type,parameter FROM unity_global_event_journal WHERE role_id={roleId} " +
                        $"AND id>{after} AND value>0 AND source<>'hero_battle_level' ORDER BY id";
                    if (sqlite3_prepare16_v2(db, query, -1, out statement, IntPtr.Zero) != 0) return null;
                    var result = new MainTaskEvents { Cursor = after };
                    int rc;
                    while ((rc = sqlite3_step(statement)) == row)
                    {
                        result.Cursor = sqlite3_column_int64(statement, 0);
                        int type = sqlite3_column_int(statement, 1);
                        int parameter = sqlite3_column_int(statement, 2);
                        result.Facts.Add((type, parameter));
                    }
                    return rc == done ? result : null;
                }
                finally
                {
                    if (statement != IntPtr.Zero) sqlite3_finalize(statement);
                    if (db != IntPtr.Zero) sqlite3_close(db);
                }
            });
        }

        public int[] ReadMainTasks(int slotId, uint roleId, out uint chapter, out int experience)
        {
            var metadata = ActiveRoleMetadata(slotId, roleId, out _);
            chapter = metadata.mainExperienceChapter;
            experience = metadata.mainExperienceId;
            return metadata.completedMainTasks ?? Array.Empty<int>();
        }

        public void WriteMainTasks(int slotId, uint roleId, int[] ids, uint chapter, int experience)
        {
            var metadata = ActiveRoleMetadata(slotId, roleId, out string path);
            metadata.completedMainTasks = ids;
            metadata.mainExperienceChapter = chapter;
            metadata.mainExperienceId = experience;
            WriteMetadata(path, metadata);
        }

        private SinglePlayerSaveMetadata ActiveRoleMetadata(int slotId, uint roleId, out string path)
        {
            ValidateSlotId(slotId);
            path = Path.Combine(GetSlotDirectory(slotId), MetadataName);
            var metadata = ReadMetadata(path, slotId, out string error);
            if (slotId != sessionSlotId || roleId == 0 || metadata.roleId != roleId || !string.IsNullOrEmpty(error))
                throw new InvalidOperationException("角色所属存档已变更或不可读。");
            return metadata;
        }

        internal ReadMail[] ReadMailHistory(int slotId, uint roleId) =>
            ActiveRoleMetadata(slotId, roleId, out _).mailHistory ?? Array.Empty<ReadMail>();

        internal void WriteMailHistory(int slotId, uint roleId, ReadMail[] history)
        {
            var metadata = ActiveRoleMetadata(slotId, roleId, out string path);
            metadata.mailHistory = history;
            WriteMetadata(path, metadata);
        }

        // Called after the server releases SQLite. Never remove an existing role save.
        public void DiscardPendingCreation()
        {
            int slotId = pendingCreationSlotId;
            if (slotId <= 0) return;
            string directory = GetSlotDirectory(slotId);
            SinglePlayerSaveMetadata metadata = ReadMetadata(Path.Combine(directory, MetadataName), slotId, out string error);
            if (!string.IsNullOrEmpty(error)) throw new IOException(error);
            if (metadata.roleId == 0 && Directory.Exists(directory)) Directory.Delete(directory, true);
            pendingCreationSlotId = 0;
        }

        public string CreateSnapshotStagingPath(int targetSlotId)
        {
            ValidateSlotId(targetSlotId);
            string pendingDirectory = Path.Combine(root, "Pending");
            Directory.CreateDirectory(pendingDirectory);
            return Path.Combine(pendingDirectory,
                $"Slot{targetSlotId:00}-{Guid.NewGuid():N}.db");
        }

        public void CommitCurrentSnapshot(int sourceSlotId, int targetSlotId, string stagingPath,
            uint roleId, string roleName, int heroPicture, int level, ulong combatPower)
        {
            ValidateSlotId(sourceSlotId);
            ValidateSlotId(targetSlotId);
            if (sourceSlotId == targetSlotId)
                throw new InvalidOperationException("当前档位无需复制快照。");
            if (sessionSlotId != sourceSlotId)
                throw new InvalidOperationException("当前游戏档位与存档会话不一致。");

            string verifiedStaging = ValidateStagingPath(stagingPath);
            SinglePlayerSaveMetadata source = ReadSlot(sourceSlotId).Metadata ?? NewMetadata(sourceSlotId);
            if (source.localUserId == 0 || source.roleId != roleId || roleId == 0)
                throw new InvalidOperationException("存档快照与当前角色不匹配。");
            long elapsed = Math.Max(0L, (long)(DateTime.UtcNow - sessionStartedUtc).TotalSeconds);
            string now = DateTime.UtcNow.ToString("o");
            var targetMetadata = new SinglePlayerSaveMetadata
            {
                version = Math.Max(1, source.version),
                slotId = targetSlotId,
                localUserId = source.localUserId,
                roleId = roleId,
                roleName = roleName ?? string.Empty,
                heroPicture = heroPicture,
                level = Math.Max(0, level),
                combatPower = combatPower,
                totalPlaySeconds = Math.Max(0L, source.totalPlaySeconds + elapsed),
                mailHistory = source.roleId == roleId ? source.mailHistory : null,
                completedMainTasks = source.roleId == roleId ? source.completedMainTasks : null,
                mainExperienceChapter = source.roleId == roleId ? source.mainExperienceChapter : 0,
                mainExperienceId = source.roleId == roleId ? source.mainExperienceId : 0,
                createdUtc = string.IsNullOrWhiteSpace(source.createdUtc) ? now : source.createdUtc,
                updatedUtc = now
            };

            string pendingDirectory = Path.Combine(root, "Pending");
            string transaction = $"Slot{targetSlotId:00}-{Guid.NewGuid():N}";
            string installDirectory = Path.Combine(pendingDirectory, "Install-" + transaction);
            string targetDirectory = GetSlotDirectory(targetSlotId);
            RecoverInterruptedSwap(targetSlotId, targetDirectory);
            string replacedDirectory = null;
            Directory.CreateDirectory(installDirectory);
            try
            {
                // Validate the exact standalone file being installed, before touching the old slot.
                string candidate = Path.Combine(installDirectory, DatabaseName);
                File.Move(verifiedStaging, candidate);
                if (!HasSqliteHeader(candidate) || !ValidateDatabase(candidate, targetMetadata))
                    throw new InvalidOperationException("存档快照无效，原档已保留。");
                WriteMetadata(Path.Combine(installDirectory, MetadataName), targetMetadata);
                if (source.roleId == roleId) BattleHistory.CopyToSnapshot(GetSlotDirectory(sourceSlotId), installDirectory);
                if (Directory.Exists(targetDirectory))
                {
                    replacedDirectory = Path.Combine(pendingDirectory, "Replaced-" + transaction);
                    Directory.Move(targetDirectory, replacedDirectory);
                }
                Directory.Move(installDirectory, targetDirectory);
            }
            catch
            {
                if (!Directory.Exists(targetDirectory) && !string.IsNullOrEmpty(replacedDirectory)
                    && Directory.Exists(replacedDirectory))
                    Directory.Move(replacedDirectory, targetDirectory);
                if (Directory.Exists(installDirectory)) Directory.Delete(installDirectory, true);
                throw;
            }
            // The new directory is already live. A locked old file must not report a failed save.
            if (replacedDirectory != null) TryRemovePending(replacedDirectory);
        }

        private static void TryRemovePending(string directory)
        {
            try { Directory.Delete(directory, true); }
            catch (IOException error) { Debug.LogWarning(error.Message); }
            catch (UnauthorizedAccessException error) { Debug.LogWarning(error.Message); }
        }

        // A process exit between the two renames bypasses the catch above. Only roll
        // back an unfinished swap into a missing slot. Never replace an existing save.
        private void RecoverInterruptedSwap(int slotId, string target)
        {
            string pending = Path.Combine(root, "Pending");
            if (Directory.Exists(target) || !Directory.Exists(pending)) return;
            string FindSingle(string kind)
            {
                string prefix = $"{kind}-Slot{slotId:00}-";
                string found = null;
                foreach (string path in Directory.EnumerateDirectories(pending, prefix + "*"))
                {
                    if (!Guid.TryParseExact(Path.GetFileName(path).Substring(prefix.Length), "N", out _)) continue;
                    if (found != null || (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                        throw new IOException($"存档 {slotId:00} 有未完成的保存，请保留原档。");
                    found = path;
                }
                return found;
            }
            string previous = FindSingle("Replaced");
            if (previous == null) return;
            string next = FindSingle("Install");
            if (next == null) return;
            Directory.Move(previous, target);
            // Older builds used unrelated GUIDs. Leave unpaired data intact.
            if (Path.GetFileName(previous).Substring("Replaced-".Length) == Path.GetFileName(next).Substring("Install-".Length))
                TryRemovePending(next);
        }

        public void DiscardSnapshotStaging(string stagingPath)
        {
            string verifiedStaging = ValidateStagingPath(stagingPath, requireExisting: false);
            if (File.Exists(verifiedStaging)) File.Delete(verifiedStaging);
        }

        public void CompleteSession()
        {
            if (sessionSlotId <= 0) return;
            try
            {
                int seconds = Math.Max(0, (int)(DateTime.UtcNow - sessionStartedUtc).TotalSeconds);
                string metadataPath = Path.Combine(GetSlotDirectory(sessionSlotId), MetadataName);
                SinglePlayerSaveMetadata metadata = ReadMetadata(metadataPath, sessionSlotId, out _) ?? NewMetadata(sessionSlotId);
                metadata.totalPlaySeconds = Math.Max(0L, metadata.totalPlaySeconds + seconds);
                metadata.updatedUtc = DateTime.UtcNow.ToString("o");
                WriteMetadata(metadataPath, metadata);
            }
            finally
            {
                // A failed metadata write must not keep an ended session active or
                // charge its elapsed time again during the subsequent OnDestroy.
                sessionSlotId = 0;
                battleHistory = null;
                battleRole = 0;
            }
        }

        private void TouchMetadata(int slotId)
        {
            string metadataPath = Path.Combine(GetSlotDirectory(slotId), MetadataName);
            SinglePlayerSaveMetadata metadata = ReadMetadata(metadataPath, slotId, out _) ?? NewMetadata(slotId);
            metadata.updatedUtc = DateTime.UtcNow.ToString("o");
            WriteMetadata(metadataPath, metadata);
        }

        private SinglePlayerSaveMetadata ReadMetadata(string path, int slotId, out string error)
        {
            error = string.Empty;
            if (!File.Exists(path)) return NewMetadata(slotId);
            try
            {
                SinglePlayerSaveMetadata value = JsonUtility.FromJson<SinglePlayerSaveMetadata>(File.ReadAllText(path));
                if (value == null) throw new InvalidDataException("metadata.json 内容为空。");
                value.slotId = slotId;
                return value;
            }
            catch (Exception exception)
            {
                error = "元数据读取失败：" + exception.Message;
                return NewMetadata(slotId);
            }
        }

        private static SinglePlayerSaveMetadata NewMetadata(int slotId)
        {
            string now = DateTime.UtcNow.ToString("o");
            return new SinglePlayerSaveMetadata { slotId = slotId, createdUtc = now, updatedUtc = now };
        }

        private static void WriteMetadata(string path, SinglePlayerSaveMetadata metadata)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporaryPath = path + ".tmp";
            File.WriteAllText(temporaryPath, JsonUtility.ToJson(metadata, true));
            if (File.Exists(path)) File.Replace(temporaryPath, path, null);
            else File.Move(temporaryPath, path);
        }

        private string ValidateStagingPath(string stagingPath, bool requireExisting = true)
        {
            if (string.IsNullOrWhiteSpace(stagingPath))
                throw new ArgumentException("SQLite 快照暂存路径不能为空。", nameof(stagingPath));
            string pendingDirectory = Path.GetFullPath(Path.Combine(root, "Pending"))
                .TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string candidate = Path.GetFullPath(stagingPath);
            if (!candidate.StartsWith(pendingDirectory, StringComparison.OrdinalIgnoreCase)
                || (requireExisting && !File.Exists(candidate)))
                throw new InvalidOperationException("SQLite 快照不在受控暂存目录内。");
            return candidate;
        }

        private string GetSlotDirectory(int slotId) => Path.Combine(root, $"Slot{slotId:00}");

        // Validate without starting gameplay or applying schema migrations. A valid
        // header alone does not detect missing pages or a different role's database.
        private static bool ValidateDatabase(string path, SinglePlayerSaveMetadata metadata)
        {
            IntPtr db = IntPtr.Zero;
            IntPtr statement = IntPtr.Zero;
            try
            {
                const int readOnly = 1, uri = 0x40, row = 100, done = 101;
                // A closed snapshot needs no new WAL/SHM files. An unclean exit
                // must use the normal reader so committed WAL frames are included.
                bool standalone = !File.Exists(path + "-wal") && !File.Exists(path + "-journal");
                string file = standalone ? new Uri(path).AbsoluteUri + "?immutable=1" : path;
                if (sqlite3_open_v2(System.Text.Encoding.UTF8.GetBytes(file + "\0"), out db,
                        standalone ? readOnly | uri : readOnly, IntPtr.Zero) != 0)
                    return false;
                if (sqlite3_prepare16_v2(db, "PRAGMA quick_check(1)", -1, out statement, IntPtr.Zero) != 0
                    || sqlite3_step(statement) != row
                    || Marshal.PtrToStringUni(sqlite3_column_text16(statement, 0)) != "ok"
                    || sqlite3_step(statement) != done) return false;
                sqlite3_finalize(statement);
                statement = IntPtr.Zero;
                // A saved copy may keep its original slot's user ID. Older databases
                // also contain test accounts, so never default to the first row.
                bool complete = metadata.localUserId != 0 && metadata.roleId != 0;
                string query =
                    "SELECT u.id,r.id,r.name,r.head,r.level,r.zhanDouLi FROM user_info1 u " +
                    "JOIN role_info r ON r.id=u.role0 WHERE r.id>0 AND " +
                    (complete ? $"u.id={metadata.localUserId} AND r.id={metadata.roleId}"
                              : "u.id BETWEEN 9100001 AND 9100010") + " LIMIT 2";
                if (sqlite3_prepare16_v2(db, query, -1, out statement, IntPtr.Zero) != 0
                    || sqlite3_step(statement) != row) return false;

                long user = sqlite3_column_int64(statement, 0);
                long role = sqlite3_column_int64(statement, 1);
                if (role > uint.MaxValue || (metadata.localUserId != 0 && user != metadata.localUserId)
                    || (metadata.roleId != 0 && role != metadata.roleId)) return false;
                string name = Marshal.PtrToStringUni(sqlite3_column_text16(statement, 2));
                int head = sqlite3_column_int(statement, 3);
                int level = sqlite3_column_int(statement, 4);
                long power = sqlite3_column_int64(statement, 5);
                if (sqlite3_step(statement) != done) return false;
                if (complete) return true;

                metadata.localUserId = (uint)user;
                metadata.roleId = (uint)role;
                metadata.roleName = name ?? string.Empty;
                metadata.heroPicture = head;
                metadata.level = Math.Max(0, level);
                metadata.combatPower = (ulong)Math.Max(0L, power);
                metadata.updatedUtc = File.GetLastWriteTimeUtc(path).ToString("o");
                return true;
            }
            catch (DllNotFoundException) { return false; }
            catch (EntryPointNotFoundException) { return false; }
            finally
            {
                if (statement != IntPtr.Zero) sqlite3_finalize(statement);
                if (db != IntPtr.Zero) sqlite3_close(db);
            }
        }

        private const string SqliteLibrary = "winsqlite3";
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_open_v2(byte[] path, out IntPtr db, int flags, IntPtr vfs);
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode, ExactSpelling = true)]
        private static extern int sqlite3_prepare16_v2(IntPtr db, string query, int length, out IntPtr stmt, IntPtr tail);
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_step(IntPtr stmt);
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl)]
        private static extern long sqlite3_column_int64(IntPtr stmt, int index);
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_column_int(IntPtr stmt, int index);
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr sqlite3_column_text16(IntPtr stmt, int index);
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_finalize(IntPtr stmt);
        [DllImport(SqliteLibrary, CallingConvention = CallingConvention.Cdecl)]
        private static extern int sqlite3_close(IntPtr db);

        private static bool HasSqliteHeader(string path)
        {
            try
            {
                byte[] expected = { 0x53, 0x51, 0x4c, 0x69, 0x74, 0x65, 0x20, 0x66, 0x6f, 0x72, 0x6d, 0x61, 0x74, 0x20, 0x33, 0x00 };
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    if (stream.Length < 100) return false; // SQLite database header
                    for (int index = 0; index < expected.Length; index++)
                        if (stream.ReadByte() != expected[index]) return false;
                }
                return true;
            }
            catch { return false; }
        }

        private static void ValidateSlotId(int slotId)
        {
            if (slotId < 1 || slotId > SlotCount)
                throw new ArgumentOutOfRangeException(nameof(slotId), "Save slot must be 1-10.");
        }

    }
}
