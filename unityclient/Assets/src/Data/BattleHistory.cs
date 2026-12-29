using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace ProjectX.Data
{
    // The slot owns the history. This optional sidecar cannot change the role,
    // block a settlement or become a prerequisite for loading an old slot.
    internal sealed class BattleHistory
    {
        internal const int Limit = 20;
        private const string Filename = "battle-history.json";
        private readonly string path;
        private readonly uint role;
        private readonly List<BattleReport> recent = new List<BattleReport>();

        private sealed class Archive
        {
            public int Version;
            public uint Role;
            public List<BattleReport> Reports;
        }

        internal BattleHistory(string directory, uint roleId)
        {
            path = Path.Combine(directory, Filename);
            role = roleId;
            if (!File.Exists(path)) return;
            try
            {
                var file = new FileInfo(path);
                if (file.Length > 4 * 1024 * 1024) throw new InvalidDataException("战报文件过大");
                var archive = JsonConvert.DeserializeObject<Archive>(File.ReadAllText(path, Encoding.UTF8));
                if (archive?.Version != 1 || archive.Role != role || archive.Reports == null) return;
                foreach (var report in archive.Reports.Where(Valid).Take(Limit))
                {
                    if (report.Party != null && !report.Party.Matches(report)) report.Party = null;
                    recent.Add(report);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
                Debug.LogWarning("读取本地战报失败，保留游戏存档。" + ex.Message);
            }
        }

        private static bool Valid(BattleReport r) =>
            r != null && r.FightId != 0 && (r.FightType == 16 || r.FightType == 19) &&
            r.UtcTicks > 0 && r.UtcTicks <= DateTime.MaxValue.Ticks && r.RoundCount > 0 &&
            r.Units != null && r.Units.Count > 0 && r.Units.Count <= 18 &&
            r.Units.All(u => u != null && u.Position > 0 && u.Position <= 18) &&
            r.Lines != null && r.Lines.Count <= 255 && r.Lines.All(l => l != null && l.Tier > 0) &&
            r.Events != null && r.Events.All(e => e != null);

        internal IReadOnlyList<BattleReport> Query(BattleFilter filter) =>
            recent.Where(r => filter switch
            {
                BattleFilter.Victory => r.Won,
                BattleFilter.Defeat => !r.Won,
                BattleFilter.Boss => r.Boss,
                _ => true
            }).ToArray();

        internal void Record(BattleReport report)
        {
            if (!Valid(report) || report.Recorded) return;
            report.Recorded = true;
            // Only keep display data and key events. Cues belong to live playback.
            recent.Insert(0, report.Summary());
            if (recent.Count > Limit) recent.RemoveRange(Limit, recent.Count - Limit);
            try
            {
                var content = new Archive { Version = 1, Role = role, Reports = recent };
                string temporary = path + ".tmp";
                File.WriteAllText(temporary, JsonConvert.SerializeObject(content), new UTF8Encoding(false));
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
                Debug.LogWarning("本次战报仅保留至退出游戏。" + ex.Message);
            }
        }

        internal static void CopyToSnapshot(string source, string destination)
        {
            try
            {
                string original = Path.Combine(source, Filename);
                if (File.Exists(original)) File.Copy(original, Path.Combine(destination, Filename));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Debug.LogWarning("未能复制最近战报，继续保存游戏。" + ex.Message);
            }
        }
    }
}
