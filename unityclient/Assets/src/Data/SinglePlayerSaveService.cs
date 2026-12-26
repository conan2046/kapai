using System;
using System.Collections.Generic;
using System.IO;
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
        private int pendingCreationSlotId;

        public SinglePlayerSaveService(string persistentDataPath)
        {
            if (string.IsNullOrWhiteSpace(persistentDataPath))
                throw new ArgumentException("Persistent data path is required.", nameof(persistentDataPath));
            root = Path.Combine(Path.GetFullPath(persistentDataPath), "Saves");
        }

        public string RootPath => root;
        public int ActiveSlotId => sessionSlotId;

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
            SinglePlayerSaveMetadata metadata = ReadMetadata(metadataPath, slotId, out string metadataError);
            // Only this session's unfinished creation may be treated as a blank slot.
            // A missing sidecar must never allow New Game to overwrite an existing DB.
            bool pending = pendingCreationSlotId == slotId && metadata.roleId == 0;
            bool exists = !pending && (File.Exists(databasePath) || metadata.roleId != 0
                || !string.IsNullOrEmpty(metadataError));
            bool corrupt = exists && !HasSqliteHeader(databasePath);
            if (corrupt) metadataError = "存档数据库缺失或文件头无效";
            else if (exists && (metadata.roleId == 0 || metadata.localUserId == 0))
            {
                corrupt = !TryRecoverIdentity(databasePath, metadata);
                metadataError = corrupt ? "无法确认存档角色，请保留原档并从备份恢复。" : string.Empty;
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

        public string PrepareForPlay(int slotId, bool startNew)
        {
            ValidateSlotId(slotId);
            SinglePlayerSaveSlot slot = ReadSlot(slotId);
            string slotDirectory = GetSlotDirectory(slotId);
            if (startNew)
            {
                if (Directory.Exists(slotDirectory)) Directory.Delete(slotDirectory, true);
                Directory.CreateDirectory(slotDirectory);
                WriteMetadata(Path.Combine(slotDirectory, MetadataName), NewMetadata(slotId));
                pendingCreationSlotId = slotId;
                return Path.Combine(slotDirectory, DatabaseName);
            }
            if (!slot.Exists) throw new InvalidOperationException($"存档 {slotId:00} 尚未创建。");
            if (slot.IsCorrupt) throw new InvalidOperationException($"存档 {slotId:00} 已损坏，请删除后重新创建。");
            Directory.CreateDirectory(slotDirectory);
            return slot.DatabasePath;
        }

        public uint ResolveLocalUserId(int slotId, bool startNew, uint legacyFallback)
        {
            ValidateSlotId(slotId);
            string metadataPath = Path.Combine(GetSlotDirectory(slotId), MetadataName);
            var slot = ReadSlot(slotId);
            if (!startNew && (!slot.Exists || slot.IsCorrupt))
                throw new InvalidOperationException($"存档 {slotId:00} 无法读取。");
            SinglePlayerSaveMetadata metadata = slot.Metadata;
            if (startNew) metadata.localUserId = 9100000u + (uint)slotId;
            metadata.updatedUtc = DateTime.UtcNow.ToString("o");
            WriteMetadata(metadataPath, metadata);
            return metadata.localUserId;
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
            metadata.roleId = roleId;
            metadata.roleName = roleName ?? string.Empty;
            metadata.heroPicture = heroPicture;
            metadata.level = Math.Max(0, level);
            metadata.combatPower = combatPower;
            metadata.updatedUtc = DateTime.UtcNow.ToString("o");
            WriteMetadata(metadataPath, metadata);
            if (pendingCreationSlotId == slotId) pendingCreationSlotId = 0;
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
            if (!HasSqliteHeader(verifiedStaging))
                throw new InvalidOperationException("存档快照无效。");

            SinglePlayerSaveMetadata source = ReadSlot(sourceSlotId).Metadata ?? NewMetadata(sourceSlotId);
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
                createdUtc = string.IsNullOrWhiteSpace(source.createdUtc) ? now : source.createdUtc,
                updatedUtc = now
            };

            string pendingDirectory = Path.Combine(root, "Pending");
            string installDirectory = Path.Combine(pendingDirectory,
                $"Install-Slot{targetSlotId:00}-{Guid.NewGuid():N}");
            Directory.CreateDirectory(installDirectory);
            File.Move(verifiedStaging, Path.Combine(installDirectory, DatabaseName));
            WriteMetadata(Path.Combine(installDirectory, MetadataName), targetMetadata);

            string targetDirectory = GetSlotDirectory(targetSlotId);
            string replacedDirectory = null;
            try
            {
                if (Directory.Exists(targetDirectory))
                {
                    replacedDirectory = Path.Combine(pendingDirectory,
                        $"Replaced-Slot{targetSlotId:00}-{Guid.NewGuid():N}");
                    Directory.Move(targetDirectory, replacedDirectory);
                }
                Directory.Move(installDirectory, targetDirectory);
                if (!string.IsNullOrEmpty(replacedDirectory) && Directory.Exists(replacedDirectory))
                    Directory.Delete(replacedDirectory, true);
            }
            catch
            {
                if (!Directory.Exists(targetDirectory) && !string.IsNullOrEmpty(replacedDirectory)
                    && Directory.Exists(replacedDirectory))
                    Directory.Move(replacedDirectory, targetDirectory);
                throw;
            }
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

        // Recovery runs only for incomplete metadata. Use the Windows read-only SQLite
        // API so opening the slot list never creates a gameplay session or a new DB.
        private static bool TryRecoverIdentity(string path, SinglePlayerSaveMetadata metadata)
        {
            IntPtr db = IntPtr.Zero;
            IntPtr statement = IntPtr.Zero;
            try
            {
                const int readOnly = 1, row = 100, done = 101;
                if (sqlite3_open_v2(System.Text.Encoding.UTF8.GetBytes(path + "\0"), out db, readOnly, IntPtr.Zero) != 0)
                    return false;
                // A saved copy may keep its original slot's user ID. Older databases
                // also contain test accounts, so never default to the first row.
                const string query =
                    "SELECT u.id,r.id,r.name,r.head,r.level,r.zhanDouLi FROM user_info1 u " +
                    "JOIN role_info r ON r.id=u.role0 WHERE u.id BETWEEN 9100001 AND 9100010 AND r.id>0 LIMIT 2";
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
