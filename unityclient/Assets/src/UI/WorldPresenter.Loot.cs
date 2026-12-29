using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // Keep the icon, frame and title on the same catalog quality across all loot surfaces.
    internal static class LootView
    {
        public static void Picture(Transform frame, Sprite sprite, int quality, IUiResourceProvider resources)
        {
            ItemQualityVisual.ApplyFrame(frame.GetComponent<Image>(), quality, resources);
            Image image = frame.Find("Icon").GetComponent<Image>();
            image.sprite = sprite;
            image.enabled = sprite != null;
        }

        public static void Line(Transform row, HeroEquipmentAffix line, Transform panel, EquipmentCatalog catalog,
            IUiResourceProvider resources, bool ranked)
        {
            int quality = catalog.AffixQuality(line.Id);
            Picture(row.Find("Frame"), panel.GetComponent<EquipmentAffixIcons>().Get(line.Id), quality, resources);
            var label = row.Find("Name").GetComponent<Text>();
            label.text = line.Name + (ranked ? " · " + "一二三"[line.Tier - 1] + "阶" : "");
            label.color = ItemQualityVisual.NameColor(quality);
            row.Find("Summary").GetComponent<Text>().text = (ranked ? "" : "一阶  ") + catalog.GetAffixSummary(line);
        }
    }

    public sealed partial class WorldPresenter
    {
        private Transform lootPanel;
        private Button lootEntry;
        private Button reportEntry;
        private Button bossEntry;
        private Transform bossPanel;
        private EncounterGuide encounter;

        private void ShowBoss()
        {
            var data=encounter;
            if(data==null || chainStageActive || !store.Stages.Any(s=>s.Id==data.Stage))return;
            var chapter=store.SelectedChapterId;
            var title=WorldVisualCatalog.TryGetChapter(chapter,out var def)?def.Name:store.SelectedChapterName;
            void Write(string path,string value) => bossPanel.Find(path).GetComponent<Text>().text=value;
            Write("Heading",$"第{chapter-1000}章    {title}    第{store.Stages.TakeWhile(s=>s.Id!=data.Stage).Count()+1}关");
            LootView.Picture(bossPanel.Find("Frame"),resources.LoadHeroPortrait(data.Portrait),data.Quality,resources);
            Write("Name",data.Name);
            bossPanel.Find("Name").GetComponent<Text>().color=ItemQualityVisual.NameColor(data.Quality);
            Write("Skill",data.Skill);
            Write("Effect",data.Effect);
            Write("First",data.First);
            Write("Second",data.Second);
            Write("TipA",data.TipA);
            Write("TipB",data.TipB);
            SetActive(worldView,"ChapterNavigation",false);
            bossPanel.gameObject.SetActive(true);
        }
        public Action OpenReports { get; set; }
        private uint previewChapter;

        private void BindLoot()
        {
            lootPanel = mapView.GameObject.transform.Find("ChapterLoot");
            lootEntry = mapView.GameObject.transform.Find("OpenLoot").GetComponent<Button>();
            lootEntry.onClick.AddListener(PreviewLoot);
            reportEntry = mapView.GameObject.transform.Find("OpenReports").GetComponent<Button>();
            reportEntry.onClick.AddListener(() => OpenReports?.Invoke());
            bossPanel=mapView.GameObject.transform.Find("BossInfo");
            bossEntry=mapView.GameObject.transform.Find("OpenBoss").GetComponent<Button>();
            bossEntry.onClick.AddListener(ShowBoss);
            foreach(string name in new[]{"Close","Return"})
                bossPanel.Find(name).GetComponent<Button>().onClick.AddListener(()=>CloseChapterLoot());
            lootPanel.Find("Close").GetComponent<Button>().onClick.AddListener(() => CloseChapterLoot());
            lootPanel.Find("Challenge").GetComponent<Button>().onClick.AddListener(() =>
            {
                if (previewChapter == store.SelectedChapterId && !chainStageActive) StartChapter();
            });
        }

        private void StartChapter()
        {
            CloseChapterLoot();
            chainStageActive = true;
            showChapters = false;
            Render();
            challenge();
            Mark("WORLD-14-CHALLENGE");
        }

        public bool CloseChapterLoot()
        {
            if (bossPanel && bossPanel.gameObject.activeInHierarchy)
            {
                bossPanel.gameObject.SetActive(false);
                SetActive(worldView,"ChapterNavigation",showChapters);
                return true;
            }
            if (lootPanel == null || !lootPanel.gameObject.activeInHierarchy) return false;
            lootPanel.gameObject.SetActive(false);
            SetActive(worldView, "ChapterNavigation", showChapters);
            return true;
        }

        private void RenderLootEntry()
        {
            if (lootEntry == null) return;
            bool available = !chainStageActive && store.Stages.Any(stage =>
                WorldVisualCatalog.TryGetStage(stage.Id, out var visual) && visual.Drop != null);
            lootEntry.gameObject.SetActive(available);
            reportEntry.gameObject.SetActive(!chainStageActive && store.SelectedChapterId != 0);
            encounter=chainStageActive ? null : store.Stages.Select(s=>EncounterGuide.Find(s.Id))
                .FirstOrDefault(e=>e!=null && e.Stage/10==store.SelectedChapterId);
            bossEntry.gameObject.SetActive(encounter!=null);
            if (encounter==null) bossPanel.gameObject.SetActive(false);
            if (bossPanel.gameObject.activeSelf) SetActive(worldView,"ChapterNavigation",false);
            if (!available || previewChapter != store.SelectedChapterId) lootPanel.gameObject.SetActive(false);
            if (lootPanel.gameObject.activeSelf) SetActive(worldView, "ChapterNavigation", false);
        }

        private void PreviewLoot()
        {
            var drops = new List<ChapterGearDrop>();
            int ordinal = 0;
            foreach (var stage in store.Stages)
            {
                ++ordinal;
                if (!WorldVisualCatalog.TryGetStage(stage.Id, out var visual) || visual.Drop == null) continue;
                var cell = lootPanel.Find("Drop" + drops.Count);
                var gear = equipmentCatalog.GetEquipment(visual.Drop.Equipment);
                LootView.Picture(cell.Find("Frame"), resources.LoadEquipmentIcon(gear.Picture), gear.Quality, resources);
                cell.Find("Stage").GetComponent<Text>().text = $"第{ordinal}关";
                Text title = cell.Find("Name").GetComponent<Text>();
                title.text = gear.Name;
                title.color = ItemQualityVisual.NameColor(gear.Quality);
                drops.Add(visual.Drop);
            }
            if (drops.Count != 4) { feedback?.Invoke("本章掉落信息尚未加载完成"); return; }
            previewChapter = store.SelectedChapterId;
            var name = WorldVisualCatalog.TryGetChapter(previewChapter, out var current) ? current.Name : store.SelectedChapterName;
            lootPanel.Find("Chapter").GetComponent<Text>().text = $"第{previewChapter % 1000}章  {name}";
            var config = drops[0];
            string fallback = config.Pieces == 0 ? "" : $"，否则获得{config.Pieces}个对应碎片";
            lootPanel.Find("Chances").GetComponent<Text>().text = $"以上四关各有{config.Chance}%概率掉落成装{fallback}。";
            lootPanel.Find("Bonus").gameObject.SetActive(drops.Any(d => d.Bonus != 0));
            Transform focus = lootPanel.Find("Focus");
            focus.gameObject.SetActive(config.Weight > 0);
            lootPanel.Find("NoFocus").gameObject.SetActive(config.Weight == 0);
            if (config.Weight > 0)
            {
                focus.Find("Theme").GetComponent<Text>().text = config.Theme + "词条";
                string[] names = { "", "武器", "护肩", "衣服", "护腕" };
                string parts = string.Join("、", drops.Select(d => equipmentCatalog.GetEquipment(d.Equipment))
                    .Where(g => equipmentCatalog.CanReceive(g, config.First) || equipmentCatalog.CanReceive(g, config.Second))
                    .Select(g => names[g.Part]));
                focus.Find("Parts").GetComponent<Text>().text = $"本章{parts}更易出现以下适用词条，抽取权重为普通词条的{config.Weight}倍";
                int i = 0;
                foreach (int id in new[] { config.First, config.Second })
                {
                    var row = focus.Find("Line" + i++);
                    var line = equipmentCatalog.ResolveLine(id, 1, 0, 0);
                    LootView.Line(row, line, lootPanel, equipmentCatalog, resources, false);
                    var b = row.GetComponent<Button>();
                    b.onClick.RemoveAllListeners();
                    b.onClick.AddListener(() => feedback?.Invoke(line.Name + " · 一阶  " + equipmentCatalog.GetAffixDescription(line)));
                }
            }
            lootPanel.SetAsLastSibling();
            // ChapterNavigation is normally above the map, including the map's modal mask.
            SetActive(worldView, "ChapterNavigation", false);
            lootPanel.gameObject.SetActive(true);
        }
    }
}
