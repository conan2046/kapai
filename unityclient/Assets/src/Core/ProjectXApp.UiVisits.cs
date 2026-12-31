using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using ProjectX.Foundation;
using ProjectX.Network;
using ProjectX.UI;
using UnityEngine;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        private Dictionary<string, int> uiVisitIds;
        private readonly HashSet<int> uiVisitsSent = new HashSet<int>();
        private readonly Dictionary<int, float> uiVisitsInFlight = new Dictionary<int, float>();
        private readonly Dictionary<UiVisitMarker, float> pendingUiVisits = new Dictionary<UiVisitMarker, float>();
        private uint uiVisitRole;
        private uint uiVisitInFlightRole;
        private int uiVisitSession;
        private bool uiVisitSubscribed;

        private void QueueUiVisit(UiVisitMarker marker)
        {
            if (marker == null || !marker.ExplicitlyShown || services?.Player.IsLoaded != true || services.Network.IsConnected != true) return;
            if (uiVisitIds == null || !uiVisitIds.TryGetValue(marker.Key ?? string.Empty, out int id) ||
                uiVisitsSent.Contains(id) || uiVisitsInFlight.ContainsKey(id) || pendingUiVisits.ContainsKey(marker)) return;
            pendingUiVisits.Add(marker, Time.realtimeSinceStartup + 0.25f);
        }

        private void EnsureUiVisitCatalog()
        {
            if (uiVisitIds == null)
            {
                TextAsset asset = ResourceLoader.Load<TextAsset>("ProjectXData/Configs/ui_registry");
                if (asset == null) throw new InvalidOperationException("界面 ID 配置缺失");
                uiVisitIds = JArray.Parse(asset.text).Cast<JObject>().Where(row => row.Value<int>("track_first") == 1).ToDictionary(
                    row => row.Value<string>("key"), row => row.Value<int>("ui_id"), StringComparer.OrdinalIgnoreCase);
            }
        }

        private void TickUiVisits()
        {
            if (services?.Player.IsLoaded != true || services.Network.IsConnected != true)
            {
                uiVisitRole = 0;
                pendingUiVisits.Clear();
                return;
            }
            EnsureUiVisitCatalog();
            if (!uiVisitSubscribed) { UiVisitMarker.Activated += QueueUiVisit; uiVisitSubscribed = true; }
            if (uiVisitRole != services.Player.RoleId || uiVisitSession != services.Network.SessionVersion)
            {
                uiVisitRole = services.Player.RoleId;
                uiVisitSession = services.Network.SessionVersion;
                uiVisitsSent.Clear();
                if (uiVisitInFlightRole != uiVisitRole) { uiVisitsInFlight.Clear(); uiVisitInFlightRole = uiVisitRole; }
                pendingUiVisits.Clear();
                foreach (var key in Resources.FindObjectsOfTypeAll<UiPrefabKey>())
                {
                    if (key == null || !key.gameObject.scene.IsValid()) continue;
                    var marker = key.GetComponent<UiVisitMarker>() ?? key.gameObject.AddComponent<UiVisitMarker>();
                    if (string.IsNullOrEmpty(marker.Key)) marker.Initialize(key.Key);
                }
                foreach (var marker in Resources.FindObjectsOfTypeAll<UiVisitMarker>())
                    if (marker != null && marker.ExplicitlyShown && marker.gameObject.scene.IsValid() && marker.gameObject.activeInHierarchy) QueueUiVisit(marker);
            }
            int sent = 0;
            foreach (var visit in uiVisitsInFlight.ToArray())
            {
                if (visit.Value > Time.realtimeSinceStartup) continue;
                SendUiVisit(visit.Key);
                if (++sent >= 12) return;
            }
            foreach (var item in pendingUiVisits.ToArray())
            {
                if (item.Value > Time.realtimeSinceStartup) continue;
                pendingUiVisits.Remove(item.Key);
                if (item.Key == null || !item.Key.ExplicitlyShown || !item.Key.gameObject.activeInHierarchy ||
                    !uiVisitIds.TryGetValue(item.Key.Key ?? string.Empty, out int id) || uiVisitsSent.Contains(id) || uiVisitsInFlight.ContainsKey(id)) continue;
                // The chapter selector now shares the visible map and its challenge button.
                // Count the visit once the selected chapter is ready, before the first battle.
                if (worldPresenter != null &&
                    ((item.Key.Key == "WorldMapNewLayer" && !worldPresenter.ShowingChapterSelection) ||
                     (item.Key.Key == "DadituuiLayer" && (!IsWorldOpen || services.World.StageCount == 0)))) continue;
                SendUiVisit(id);
                if (++sent >= 12) break;
            }
        }

        private void SendUiVisit(int id)
        {
            uiVisitsInFlight[id] = Time.realtimeSinceStartup + 3f;
            var packet = LegacyTcpMessage.New();
            packet.WriteWord(328); packet.WriteByte(3);
            packet.WriteString(new JObject { ["ui_id"] = id }.ToString(Newtonsoft.Json.Formatting.None));
            try { services.Network.Send(packet); }
            catch (Exception exception) { Debug.LogWarning("界面首次进入上报失败: " + exception.Message); }
        }

        private void ApplyUiVisitAck(JObject response)
        {
            int id = response.Value<int>("ui_id");
            if (!uiVisitsInFlight.ContainsKey(id)) return;
            if (response.Value<bool>("ok")) { uiVisitsInFlight.Remove(id); uiVisitsSent.Add(id); }
            else uiVisitsInFlight[id] = Time.realtimeSinceStartup + 3f;
        }

        private void DisposeUiVisits()
        {
            if (uiVisitSubscribed) UiVisitMarker.Activated -= QueueUiVisit;
            uiVisitSubscribed = false;
            pendingUiVisits.Clear();
            uiVisitsInFlight.Clear();
            uiVisitInFlightRole = 0;
        }
    }
}
