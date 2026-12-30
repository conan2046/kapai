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
        private BattleReport origin;
        internal readonly List<HuntPreset> Presets=new List<HuntPreset>();
        internal BattleReport Reference => origin ?? recent.FirstOrDefault(x=>x.Party!=null && !x.Won)
            ?? recent.FirstOrDefault(x=>x.Party!=null);

        private sealed class Archive
        {
            public int Version;
            public uint Role;
            public List<BattleReport> Reports;
            public BattleReport Origin;
            public List<HuntPreset> Presets;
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
                origin = Original(archive.Origin);
                if (archive.Presets!=null) Presets.AddRange(archive.Presets.Where(x=>x!=null && x.Valid()));
                foreach (var report in archive.Reports.Where(Valid).Take(Limit))
                {
                    if (report.Party != null && !report.Party.Matches(report)) report.Party = null;
                    var saved = Original(report.BeforeHunt);
                    report.BeforeHunt = BattleComparison.Comparable(report, saved) ? saved : null;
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

        private static BattleReport Original(BattleReport report)
        {
            if (!Valid(report) || report.Party == null || !report.Party.Matches(report)) return null;
            var copy = report.Summary();
            copy.BeforeHunt = null;
            return copy;
        }

        internal void KeepOrigin(bool story, uint stage, int mapType)
        {
            if (stage == 0) return;
            bool Match(BattleReport r) => r?.Party != null && r.Story == story &&
                r.Stage == stage && (story || r.Party.MapType == mapType);
            // A second hunt before the rematch may have evicted the fight already.
            if (Match(origin)) return;
            origin = Original(recent.FirstOrDefault(Match));
            Save();
        }

        internal void Record(BattleReport report, bool farming = false)
        {
            if (!Valid(report) || report.Recorded) return;
            report.Recorded = true;
            if (!farming && BattleComparison.Comparable(report, origin))
            {
                report.BeforeHunt = origin;
                origin = null;
            }
            // Only keep display data and key events. Cues belong to live playback.
            recent.Insert(0, report.Summary());
            if (recent.Count > Limit) recent.RemoveRange(Limit, recent.Count - Limit);
            Save();
        }

        internal bool TogglePreset(HuntPreset preset)
        {
            if(preset==null || !preset.Valid())return false;
            int index=Presets.FindIndex(x=>x.Same(preset));
            if(index<0)Presets.Insert(0,preset);
            else Presets.RemoveAt(index);
            if(Save())return true;
            if(index<0)Presets.RemoveAt(0);
            else Presets.Insert(index,preset);
            return false;
        }

        private bool Save()
        {
            try
            {
                var content = new Archive { Version = 1, Role = role, Reports = recent, Origin = origin, Presets=Presets };
                string temporary = path + ".tmp";
                string json=JsonConvert.SerializeObject(content);
                if (Encoding.UTF8.GetByteCount(json)>4*1024*1024) throw new IOException("战报文件容量不足");
                File.WriteAllText(temporary, json, new UTF8Encoding(false));
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
                Debug.LogWarning("本次战报仅保留至退出游戏。" + ex.Message);
                return false;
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
