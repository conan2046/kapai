using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using ProjectX.Core;
using ProjectX.Data;
using ProjectX.Foundation;
using UnityEngine;

namespace ProjectX.Editor
{
    // Real configuration readers; no account, save or network changes.
    public static class GlobalEventCatalogTests
    {
        public static string Run()
        {
            ResourceLoader.Configure(new UnityResourceLoader());
            var events = new GlobalEventCatalog();
            var store = new TaskStore(new ConfigService(), new EquipmentCatalog(), events);
            var asset = Resources.Load<TextAsset>("ProjectXData/Configs/daily");
            if (asset == null) throw new InvalidOperationException("Missing real daily config.");
            var rows = JArray.Parse(asset.text);
            var eventAsset = Resources.Load<TextAsset>("ProjectXData/Configs/event");
            var uiAsset = Resources.Load<TextAsset>("ProjectXData/Configs/ui_registry");
            if (eventAsset == null || uiAsset == null) throw new InvalidOperationException("Missing event or UI registry config.");
            var eventRows = JArray.Parse(eventAsset.text).Cast<JObject>().ToArray();
            var pageRows = JArray.Parse(uiAsset.text).Cast<JObject>().Where(row => row.Value<int>("track_first") == 1).ToArray();
            if (rows.Count != 148 || events.Count != eventRows.Length)
                throw new InvalidOperationException("Unexpected formal task/event count.");
            foreach (var page in pageRows)
                if (eventRows.Count(row => row.Value<int>("type") == 1011 && row.Value<int>("param1") == page.Value<int>("ui_id")) != 1)
                    throw new InvalidOperationException("Page must have exactly one first-entry event: " + page.Value<string>("key"));
            foreach (JObject row in rows)
            {
                int id = row.Value<int>("id");
                var record = store.CreateRecord(id, 0, 0);
                if (row["condition"] != null || record.Definition == null ||
                    !ReferenceEquals(events.Get(row.Value<int>("event_id")), record.Definition.Event) ||
                    record.Target != record.Definition.Event.Target)
                    throw new InvalidOperationException("Task does not resolve shared event: " + id);
            }
            if (events.Get(1001).Type != 7)
                throw new InvalidOperationException("Strengthen event type changed.");
            bool rejected = false;
            try { events.Get(1015); } catch (InvalidOperationException) { rejected = true; }
            if (!rejected) throw new InvalidOperationException("Disabled task example was published.");
            return $"PASS: {rows.Count} tasks, {events.Count} enabled events, {pageRows.Length} page events; disabled task example absent.";
        }
    }
}
