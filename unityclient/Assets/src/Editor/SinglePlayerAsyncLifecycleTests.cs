using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ProjectX.Data;
using ProjectX.Network;
using UnityEngine;

namespace ProjectX.Editor
{
    /// <summary>Exercise the real slot worker and save queue in a fresh temporary directory.</summary>
    public static class SinglePlayerAsyncLifecycleTests
    {
        private static Task running;
        private static readonly List<string> passed = new List<string>();
        private static string failure;

        public static string Begin() => StartCheck(false);
        public static string BeginPackaged() => StartCheck(true);

        private static string StartCheck(bool packaged)
        {
            if (running != null && !running.IsCompleted) throw new InvalidOperationException("Test already running.");
            passed.Clear();
            failure = null;
            running = RunAsync(packaged);
            return Status();
        }

        public static string Status() => JsonUtility.ToJson(new Result
        {
            complete = running?.IsCompleted == true,
            passed = passed.ToArray(),
            error = failure ?? (running?.IsFaulted == true ? running.Exception.ToString() : null)
        }, true);

        private static void Check(string name, bool condition)
        {
            if (!condition) throw new InvalidOperationException("Async lifecycle regression: " + name);
            passed.Add(name);
        }

        private static async Task RunAsync(bool packaged)
        {
            string root = Path.Combine(Path.GetTempPath(), "ProjectX-AsyncLifecycle-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            try
            {
                int mainThread = Thread.CurrentThread.ManagedThreadId;
                if (UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
                    throw new InvalidOperationException("Run this check outside Play mode.");
                string repo = Directory.GetParent(Application.dataPath).Parent.FullName;
                string data = packaged ? Path.Combine(root, "ProjectXGameplay") : Path.Combine(repo, "unityserver");
                if (packaged)
                {
                    await Task.Run(() => SteamWindowsBuild.PrepareGameplayCheck(repo, data));
                    Check("packaged-runtime", File.Exists(Path.Combine(data, "ProjectXGameplay.dll")));
                }
                string db = Path.Combine(root, "slot.db");
                string copy = Path.Combine(root, "copy.db");
                var slot = new GameplaySession(
                    Path.Combine(packaged ? data : Path.Combine(repo, ".local/gameplay-build/Debug"), "ProjectXGameplay.dll"),
                    Path.Combine(data, "config"), db, Path.Combine(data, packaged ? "sqlite" : "sql/sqlite", "001_initial_schema.sql"),
                    9100001, 0, true);
                try
                {
                    Check("empty-slot-ready", await slot.Ready == 0);
                    // A draft has no playable role yet and cannot be published as a save.
                    var create = new LegacyTcpMessage();
                    create.WriteUShort(1003);
                    create.WriteString("PX1");
                    create.WriteByte(0);
                    create.WriteByte(5);
                    create.WriteByte(5);
                    create.WriteUShort(1);
                    byte[] created = await Exchange(slot, create);
                    var select = new LegacyTcpMessage();
                    select.WriteUShort(1004);
                    select.WriteUInt(BitConverter.ToUInt32(created, 3));
                    await Exchange(slot, select);
                    Check("role-selected", true);
                    Task snapshot = slot.SaveAs(copy);
                    Task shutdown = slot.CloseAsync();
                    await shutdown;
                    if (snapshot.IsFaulted) await snapshot;
                    Check("save-before-close", snapshot.Status == TaskStatus.RanToCompletion);
                    Check("snapshot-created", File.Exists(copy) && new FileInfo(copy).Length > 0);
                    bool rejected = false;
                    try { await slot.SaveAs(copy); }
                    catch (InvalidOperationException) { rejected = true; }
                    Check("closed-slot-rejects-saves", rejected);
                }
                finally { await slot.CloseAsync(); }
                Check("all-continuations-retain-main-thread", Thread.CurrentThread.ManagedThreadId == mainThread);
                CheckInterruptedSave(root, copy);
            }
            catch (Exception exception) { failure = exception.ToString(); }
            finally { Directory.Delete(root, true); }
        }

        private static void CheckInterruptedSave(string root, string snapshot)
        {
            var saves = new SinglePlayerSaveService(root);
            string source = Path.Combine(saves.RootPath, "Slot01");
            Directory.CreateDirectory(source);
            File.Copy(snapshot, Path.Combine(source, "projectx.db"));
            SinglePlayerSaveSlot slot = saves.ReadSlot(1);
            Check("snapshot-recovers-missing-metadata", slot.Exists && !slot.IsCorrupt
                && slot.Metadata.localUserId == 9100001 && slot.Metadata.roleId != 0);
            var prepared = saves.PrepareForPlay(1, false);
            Check("open-preserves-recovered-identity", prepared.Metadata.localUserId == slot.Metadata.localUserId
                && prepared.Metadata.roleId == slot.Metadata.roleId && prepared.DatabasePath == slot.DatabasePath);
            saves.BeginSession(1);
            SinglePlayerSaveMetadata role = slot.Metadata;
            var mail = new MailStore();
            mail.ConfigureAccount(role.roleId, saves);
            mail.Replace(new[] { new MailRecord(1, 0, "fixture", 0, "history", null) });
            Check("mail-to-history", mail.MoveToHistory(1));
            void Install(string path) => saves.CommitCurrentSnapshot(1, 2, path, role.roleId,
                role.roleName, role.heroPicture, role.level, role.combatPower);
            string staged = saves.CreateSnapshotStagingPath(2);
            File.Copy(snapshot, staged);
            Install(staged);
            saves.BeginSession(2);
            mail.ConfigureAccount(role.roleId, saves);
            Check("mail-save-as", mail.HasHistory && mail.TryGet(1, out var copied) && copied.IsRead);
            mail.DeleteAllHistory();
            saves.BeginSession(1);
            mail.ConfigureAccount(role.roleId, saves);
            Check("mail-source-isolated", mail.HasHistory && mail.Count == 1);
            mail.Replace(new[] { new MailRecord(1, 0, "fixture", 0, "new", new[] { default(RewardRecord) }) });
            Check("mail-live-takes-priority", mail.HasClaimable && !mail.HasHistory);
            mail.Clear();
            mail.ConfigureAccount(role.roleId, saves);
            Check("mail-collision-cleared", mail.Count == 0);
            string target = Path.Combine(saves.RootPath, "Slot02");
            string database = Path.Combine(target, "projectx.db");
            string metadata = Path.Combine(target, "metadata.json");
            byte[] original = File.ReadAllBytes(database);
            byte[] summary = File.ReadAllBytes(metadata);
            staged = saves.CreateSnapshotStagingPath(2);
            File.Copy(snapshot, staged);
            using (var stream = File.OpenWrite(staged)) stream.SetLength(4096);
            bool rejected = false;
            try { Install(staged); }
            catch (InvalidOperationException) { rejected = true; }
            finally { saves.DiscardSnapshotStaging(staged); }
            string pending = Path.Combine(saves.RootPath, "Pending");
            Check("invalid-snapshot-keeps-target", rejected && original.SequenceEqual(File.ReadAllBytes(database))
                && summary.SequenceEqual(File.ReadAllBytes(metadata)) && !Directory.EnumerateFileSystemEntries(pending).Any());
            saves.CompleteSession();

            string suffix = "Slot02-" + Guid.NewGuid().ToString("N");
            string install = Path.Combine(pending, "Install-" + suffix);
            Directory.CreateDirectory(install);
            File.Copy(database, Path.Combine(install, "projectx.db"));
            File.Copy(metadata, Path.Combine(install, "metadata.json"));
            Directory.Move(target, Path.Combine(pending, "Replaced-" + suffix));
            var restarted = new SinglePlayerSaveService(root);
            SinglePlayerSaveSlot restored = restarted.ReadSlot(2);
            Check("restart-restores-interrupted-swap", restored.Exists && !restored.IsCorrupt
                && original.SequenceEqual(File.ReadAllBytes(database)) && summary.SequenceEqual(File.ReadAllBytes(metadata))
                && !Directory.EnumerateFileSystemEntries(pending).Any());
            restored.Metadata.localUserId++;
            File.WriteAllText(metadata, JsonUtility.ToJson(restored.Metadata));
            Check("wrong-save-identity-blocked", restarted.ReadSlot(2).IsCorrupt);
            File.WriteAllBytes(metadata, summary);
            using (var stream = File.OpenWrite(database)) stream.SetLength(4096);
            Check("truncated-slot-blocked", restarted.ReadSlot(2).IsCorrupt && !restarted.ReadSlot(1).IsCorrupt);
        }

        private static async Task<byte[]> Exchange(GameplaySession slot, LegacyTcpMessage command)
        {
            slot.Execute(command.SnapshotPayload());
            var deadline = DateTime.UtcNow.AddSeconds(15);
            do
            {
                while (slot.Read(out byte[] data))
                {
                    if (BitConverter.ToUInt16(data, 0) != command.OutgoingCommand) continue;
                    if (data.Length < 3 || data[2] != 1)
                        throw new InvalidOperationException("Rejected local command " + command.OutgoingCommand);
                    return data;
                }
                if (slot.Failure != null) throw slot.Failure;
                await Task.Delay(10);
            } while (DateTime.UtcNow < deadline);
            throw new TimeoutException("Missing local result " + command.OutgoingCommand);
        }

        [Serializable]
        private sealed class Result { public bool complete; public string[] passed; public string error; }
    }
}
