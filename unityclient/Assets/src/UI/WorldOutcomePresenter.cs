using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // Owns only the imported Cocos result Prefabs.  Data remains in RewardStore,
    // which is populated exclusively after a successful /320 response.
    public sealed class WorldOutcomePresenter : IDisposable
    {
        private readonly UnityUiView battleView;
        private readonly UnityUiView statisticsView;
        private readonly GameObject statisticsFrameTemplate;
        private readonly RewardStore rewards;
        private readonly IUiResourceProvider resources;
        private readonly PlayerStore player;
        private readonly HeroStore heroes;
        private readonly EquipmentCatalog equipment;
        private readonly List<Transform> chapterRewardCells = new List<Transform>();
        private WorldBattleReplayStore replay;
        private readonly Action requestContinue;
        private readonly Action requestReplay;
        private readonly Action showStatisticsUnavailable;
        private readonly Action showReviveUnavailable;
        private readonly Action<string> validationControl;
        private Button replayInteractionButton;
        private Button continueInteractionButton;
        private Button statisticsInteractionButton;
        private Button statisticsCloseInteractionButton;
        private Image replayInteractionGraphic;
        private Animator victoryTitleAnimator;
        private BattleResultNativeOneShot victoryTitleEffect;
        private int renderedRewardCount;
        private int renderedMoneyRewardCount;
        private int renderedItemRewardCount;
        private int renderedPetExperienceCount;
        private int renderedFriendlyStatisticsCount;
        private int renderedEnemyStatisticsCount;
        private bool returnBattleAfterStatistics;
        private readonly BattleReportPresenter reports;
        public Action<BattleAdjustment,int,int> ReportCommand { get; set; }
        public Func<BattleFilter,IReadOnlyList<BattleReport>> RecentBattles { set => reports.Recent=value; }

        public void SetAdjustingReport(bool adjusting)
        {
            if (adjusting)
            {
                HideStatistics();
                HideBattle();
            }
            else if (returnBattleAfterStatistics)
            {
                battleView.GameObject.SetActive(true);
                battleView.GameObject.transform.SetAsLastSibling();
                RefreshBattleInteractionGraphic();
                ShowReportLayer(true);
            }
        }

        public WorldOutcomePresenter(UnityUiView worldView, UnityUiView battleView,
            UnityUiView statisticsView, GameObject statisticsFrameTemplate,
            RewardStore rewards, IUiResourceProvider resources, PlayerStore player, HeroStore heroes,
            EquipmentCatalog equipment, WorldBattleReplayStore replay,
            Action requestContinue,
            Action requestReplay, Action showStatisticsUnavailable, Action showReviveUnavailable,
            Action<string> validationControl = null)
        {
            if (worldView == null) throw new ArgumentNullException(nameof(worldView));
            this.battleView = battleView ?? throw new ArgumentNullException(nameof(battleView));
            this.statisticsView = statisticsView ?? throw new ArgumentNullException(nameof(statisticsView));
            this.statisticsFrameTemplate = statisticsFrameTemplate
                ?? throw new ArgumentNullException(nameof(statisticsFrameTemplate));
            this.rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            this.player = player ?? throw new ArgumentNullException(nameof(player));
            this.equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
            this.heroes = heroes ?? throw new ArgumentNullException(nameof(heroes));
            this.replay = replay ?? throw new ArgumentNullException(nameof(replay));
            this.requestContinue = requestContinue ?? throw new ArgumentNullException(nameof(requestContinue));
            this.requestReplay = requestReplay ?? throw new ArgumentNullException(nameof(requestReplay));
            this.showStatisticsUnavailable = showStatisticsUnavailable ?? throw new ArgumentNullException(nameof(showStatisticsUnavailable));
            this.showReviveUnavailable = showReviveUnavailable ?? throw new ArgumentNullException(nameof(showReviveUnavailable));
            this.validationControl = validationControl;

            Transform overlayParent = worldView.GameObject.transform.parent ?? worldView.GameObject.transform;
            Reparent(battleView, overlayParent);
            Reparent(statisticsView, overlayParent);
            reports = new BattleReportPresenter(statisticsView.GameObject.transform, equipment, resources,
                CloseStatistics, (action,hero,slot) => ReportCommand?.Invoke(action,hero,slot));
            continueInteractionButton = Bind(battleView, "Layer/Panel", () => { Continue(); Mark("WORLD-21-BATTLE-RESULT-CONTINUE"); });
            replayInteractionButton = Bind(battleView, "Layer/Panel/victorypanel/Button_Replay", () => { Replay(); Mark("WORLD-22-BATTLE-RESULT-REPLAY"); });
            statisticsInteractionButton = Bind(battleView, "Layer/Panel/victorypanel/Button_tongji", () => { ShowStatistics(); Mark("WORLD-23-BATTLE-STATISTICS"); });
            Bind(battleView, "Layer/Panel/firPanel/tontguanxinxilayer/Button_reborn", () => { Revive(); Mark("WORLD-24-BATTLE-REVIVE"); });
            rewards.Changed += Render;
            HideAll();
        }

        public void SetReplayStore(WorldBattleReplayStore value)
        {
            replay = value ?? throw new ArgumentNullException(nameof(value));
        }

        public bool IsBattleVisible => battleView.GameObject.activeSelf;
        public bool IsStatisticsVisible => statisticsView.GameObject.activeSelf;
        public int RenderedRewardCount => renderedRewardCount;
        public int RenderedMoneyRewardCount => renderedMoneyRewardCount;
        public int RenderedItemRewardCount => renderedItemRewardCount;
        public int RenderedPetExperienceCount => renderedPetExperienceCount;
        public int VictoryTitleVariant { get; private set; }
        public int RenderedFriendlyStatisticsCount => renderedFriendlyStatisticsCount;
        public int RenderedEnemyStatisticsCount => renderedEnemyStatisticsCount;
        public bool IsBattleResultSummaryVisible => battleView.GameObject.transform
            .Find("WorldBattleBackdrop/ResultSummary")?.gameObject.activeSelf == true;
        public Button ReplayInteractionButton => replayInteractionButton;
        public Button ContinueInteractionButton => continueInteractionButton;
        public Button StatisticsInteractionButton => statisticsInteractionButton;
        public Button StatisticsCloseInteractionButton => statisticsCloseInteractionButton;
        public bool IsVictoryTitleEffectVisible => victoryTitleEffect?.IsEffectVisible == true;
        public bool IsVictoryTitleEffectPlaying => victoryTitleEffect?.IsPlaying == true;

        public void ShowBattle(int stars, bool showStars, bool allowReplay)
        {
            returnBattleAfterStatistics = false;
            bool won = replay.Won;
            showStars &= won;
            SetActive(battleView, "Layer/Panel/victorypanel/Button_Replay", false);
            SetActive(battleView, "Layer/Panel/victorypanel/Defeat_bg", false);
            HideStatistics();
            SetActive(battleView, "Layer/Panel/victorypanel", true);
            SetActive(battleView, "Layer/Panel/firPanel", true);
            SetActive(battleView, "Layer/Panel/victorypanel/win_bg", false);
            for (int index = 1; index <= 3; index++)
                SetActive(battleView, $"Layer/Panel/victorypanel/win_bg/starlayer/Star{index}", showStars && index <= stars);
            battleView.GameObject.SetActive(true);
            EnsureBattleBackdrop();
            // 龙崖不提供回放。列传复用本面板，首次创建和再次打开都要同步文字和命中区。
            Transform backdrop = battleView.GameObject.transform.Find("WorldBattleBackdrop");
            bool canReplay = allowReplay && replayInteractionGraphic != null;
            if (replayInteractionGraphic != null) replayInteractionGraphic.gameObject.SetActive(canReplay);
            backdrop.Find("ReplayLabel").gameObject.SetActive(canReplay);
            ApplyOutcomeTitle(backdrop, won, stars, showStars);
            SetText(battleView, "Layer/Panel/firPanel/TitleBg/Text", won ? "通关奖励" : "挑战失败");
            for (int index = 0; index < 3; index++)
            {
                Transform star = battleView.GameObject.transform.Find($"WorldBattleBackdrop/VictoryStar{index}");
                if (star != null) star.gameObject.SetActive(showStars && index < stars);
            }
            Transform resultSummary = battleView.GameObject.transform.Find("WorldBattleBackdrop/ResultSummary");
            if (resultSummary != null) resultSummary.gameObject.SetActive(showStars);
            battleView.GameObject.transform.SetAsLastSibling();
            RefreshBattleInteractionGraphic();
            Render();
        }

        public bool InvokeContinue()
        {
            if (!IsBattleVisible) return false;
            Continue();
            return true;
        }

        public void Dispose()
        {
            rewards.Changed -= Render;
        }

        private void Continue()
        {
            returnBattleAfterStatistics = false;
            HideStatistics();
            HideBattle();
            requestContinue();
        }

        private void Replay()
        {
            HideBattle();
            requestReplay();
        }

        private void ShowStatistics()
        {
            returnBattleAfterStatistics = IsBattleVisible;
            bool detailed = replay.Report != null;
            ShowReportLayer(detailed);
            if (detailed)
            {
                renderedFriendlyStatisticsCount = replay.Report.Units.Count(u => !u.Enemy);
                renderedEnemyStatisticsCount = replay.Report.Units.Count(u => u.Enemy);
                reports.Show(replay.Report);
                Canvas.ForceUpdateCanvases();
                return;
            }
            RenderStatistics();
            Canvas.ForceUpdateCanvases();
        }

        public bool IsArchiveVisible => IsStatisticsVisible && reports.InHistory;

        public void OpenHistory(Func<BattleFilter, IReadOnlyList<BattleReport>> query, BattleReport snapshot = null)
        {
            if (IsBattleVisible || IsStatisticsVisible) return;
            returnBattleAfterStatistics = false;
            ShowReportLayer(true);
            reports.ShowHistory(query,snapshot);
        }

        private void ShowReportLayer(bool useReport)
        {
            Transform root = statisticsView.GameObject.transform;
            root.Find("Panel").gameObject.SetActive(!useReport);
            root.Find("Report").gameObject.SetActive(useReport);
            if (useReport) statisticsCloseInteractionButton = reports.CloseButton;
            statisticsView.GameObject.SetActive(true);
            statisticsView.GameObject.transform.SetAsLastSibling();
            Canvas.ForceUpdateCanvases();
        }

        public bool BackFromStatistics()
        {
            if (!IsStatisticsVisible) return false;
            if (reports.Visible) reports.Back();
            else CloseStatistics();
            return true;
        }

        private void RenderStatistics()
        {
            Transform host = Find(statisticsView, "Layer/Panel/Panel_zhandoutongji")?.transform;
            if (host == null) return;
            Transform list = host.Find("ListView");
            Transform template = list?.Find("ActivityList");
            if (list == null || template == null) return;
            ClearRuntimeChildren(list, "RuntimeBattleStatistics_");
            template.gameObject.SetActive(false);
            EnsureStatisticsChrome(host);
            SetText(statisticsView, "Layer/Panel/Panel_zhandoutongji/Panel_title_2/Panel_1/name", NormalizeCocosFightName(replay.FriendlyName));
            SetText(statisticsView, "Layer/Panel/Panel_zhandoutongji/Panel_title_2/Panel_2/name", NormalizeCocosFightName(replay.EnemyName));
            SetActive(statisticsView, "Layer/Panel/Panel_zhandoutongji/Panel_title_2/Panel_1/Panel_win", replay.Won);
            SetActive(statisticsView, "Layer/Panel/Panel_zhandoutongji/Panel_title_2/Panel_1/Panel_lose", !replay.Won);
            SetActive(statisticsView, "Layer/Panel/Panel_zhandoutongji/Panel_title_2/Panel_2/Panel_win", !replay.Won);
            SetActive(statisticsView, "Layer/Panel/Panel_zhandoutongji/Panel_title_2/Panel_2/Panel_lose", replay.Won);

            WorldBattleUnitRecord[] friendly = replay.Units.Where(value => !value.IsEnemy)
                .OrderBy(value => value.Position).Take(5).ToArray();
            WorldBattleUnitRecord[] enemy = replay.Units.Where(value => value.IsEnemy)
                .OrderBy(value => value.Position).Take(5).ToArray();
            renderedFriendlyStatisticsCount = friendly.Length;
            renderedEnemyStatisticsCount = enemy.Length;
            ulong[] maxima =
            {
                Math.Max(1ul, replay.Units.Max(value => value.DamageDealt)),
                Math.Max(1ul, replay.Units.Max(value => value.DamageTaken)),
                Math.Max(1ul, replay.Units.Max(value => value.Healing))
            };
            int rowCount = Math.Max(friendly.Length, enemy.Length);
            for (int index = 0; index < rowCount; index++)
            {
                GameObject row = UnityEngine.Object.Instantiate(template.gameObject, list, false);
                row.name = $"RuntimeBattleStatistics_Row{index}";
                if (row.transform is RectTransform rowRect)
                    rowRect.anchoredPosition = new Vector2(0f, 405f - index * 90f);
                row.SetActive(true);
                PopulateStatisticsSide(row.transform.Find("Panel_1"), index < friendly.Length ? friendly[index] : null,
                    maxima);
                PopulateStatisticsSide(row.transform.Find("Panel_2"), index < enemy.Length ? enemy[index] : null,
                    maxima);
            }
        }

        private void PopulateStatisticsSide(Transform side, WorldBattleUnitRecord unit,
            IReadOnlyList<ulong> maxima)
        {
            if (side == null) return;
            side.gameObject.SetActive(unit != null);
            if (unit == null) return;
            Image portrait = side.Find("IconBg_1/Bg/Icon")?.GetComponent<Image>();
            if (portrait != null)
            {
                int portraitPicture = (int)unit.Picture;
                if (unit.Type == 2 && HeroCatalog.TryGet((int)unit.Picture, out HeroDefinition definition))
                    portraitPicture = definition.Picture;
                portrait.sprite = resources.LoadHeroPortrait(portraitPicture);
                portrait.preserveAspect = true;
                portrait.color = Color.white;
            }
            Image frame = side.Find("IconBg_1/Bg")?.GetComponent<Image>();
            Sprite frameSprite = resources.LoadFirst($"Art/Hero/common_quality_{Mathf.Clamp(unit.Quality, 1, 7):00}");
            if (frame != null && frameSprite != null) frame.sprite = frameSprite;
            Text name = side.Find("IconBg_1/Bg/Name")?.GetComponent<Text>();
            if (name != null)
            {
                name.text = unit.Name ?? string.Empty;
                name.color = StatisticsQualityColor(unit.Quality);
            }
            ulong[] values =
            {
                unit.DamageDealt,
                unit.DamageTaken,
                unit.Healing
            };
            for (int metric = 0; metric < values.Length; metric++)
            {
                Transform metricRoot = side.Find($"Image{metric + 1}");
                Text value = metricRoot?.Find("txt2")?.GetComponent<Text>();
                if (value != null) value.text = values[metric].ToString();
                Image progress = metricRoot?.Find("EXPBar")?.GetComponent<Image>();
                if (progress == null) continue;
                progress.type = Image.Type.Filled;
                progress.fillMethod = Image.FillMethod.Horizontal;
                progress.fillOrigin = 0;
                progress.fillAmount = Mathf.Clamp01((float)values[metric] / maxima[metric]);
            }
        }

        private void EnsureStatisticsChrome(Transform host)
        {
            // The source CSB places these two 485px washes on opposite halves.
            // Its first image is left-pivoted from the split point; the imported
            // RectTransform otherwise stacks both washes on the enemy half.
            RectTransform friendlyWash = host.Find("Panel_title_1/Image_1") as RectTransform;
            if (friendlyWash != null)
                friendlyWash.anchoredPosition = new Vector2(0f, friendlyWash.anchoredPosition.y);
            RectTransform enemyWash = host.Find("Panel_title_1/Image_2") as RectTransform;
            if (enemyWash != null)
                enemyWash.anchoredPosition = new Vector2(485f, enemyWash.anchoredPosition.y);
            Transform layer = Find(statisticsView, "Layer")?.transform;
            if (layer == null)
                throw new InvalidOperationException("Imported battle statistics Layer binding is missing.");
            if (layer.Find("RuntimeBattleStatistics_Dimmer") == null)
            {
                GameObject dimmer = new GameObject("RuntimeBattleStatistics_Dimmer", typeof(RectTransform),
                    typeof(CanvasRenderer), typeof(Image));
                RectTransform rect = dimmer.GetComponent<RectTransform>();
                rect.SetParent(layer, false);
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
                Image image = dimmer.GetComponent<Image>();
                image.color = new Color(0f, 0f, 0f, 0.92f);
                image.raycastTarget = false;
                dimmer.transform.SetAsFirstSibling();
            }
            Transform existing = layer.Find("RuntimeBattleStatistics_Frame");
            GameObject frame;
            if (existing == null)
            {
                frame = UnityEngine.Object.Instantiate(statisticsFrameTemplate, layer, false);
                frame.name = "RuntimeBattleStatistics_Frame";
                RectTransform rect = frame.transform as RectTransform;
                if (rect != null)
                {
                    rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                    rect.anchoredPosition = Vector2.zero;
                    rect.localScale = Vector3.one;
                }
                frame.transform.SetSiblingIndex(Math.Min(1, layer.childCount - 1));
            }
            else frame = existing.gameObject;
            frame.SetActive(true);
            Transform mask = frame.transform.Find("Mask");
            if (mask != null) mask.gameObject.SetActive(false);
            Transform tabs = frame.transform.Find("Btn_ListView");
            if (tabs != null) tabs.gameObject.SetActive(false);
            Transform decoration = frame.transform.Find("Image");
            if (decoration != null) decoration.gameObject.SetActive(false);
            Transform sourceTitle = frame.transform.Find("Popup/Title");
            Transform sourceClose = frame.transform.Find("Popup/Btn_close");
            if (sourceTitle == null || sourceClose == null)
                throw new InvalidOperationException("Current Cocos PopFirstClass title or close control is missing from statistics frame.");

            Canvas.ForceUpdateCanvases();
            Transform runtimeTitle = layer.Find("RuntimeBattleStatistics_Title");
            if (runtimeTitle == null)
            {
                GameObject titleClone = UnityEngine.Object.Instantiate(sourceTitle.gameObject, layer, true);
                titleClone.name = "RuntimeBattleStatistics_Title";
                runtimeTitle = titleClone.transform;
            }
            Transform runtimeClose = layer.Find("RuntimeBattleStatistics_Close");
            if (runtimeClose == null)
            {
                GameObject closeClone = UnityEngine.Object.Instantiate(sourceClose.gameObject, layer, true);
                closeClone.name = "RuntimeBattleStatistics_Close";
                runtimeClose = closeClone.transform;
            }
            sourceTitle.gameObject.SetActive(false);
            sourceClose.gameObject.SetActive(false);
            runtimeTitle.gameObject.SetActive(true);
            runtimeClose.gameObject.SetActive(true);
            runtimeTitle.SetAsLastSibling();
            runtimeClose.SetAsLastSibling();

            Text title = runtimeTitle.Find("Title")?.GetComponent<Text>();
            if (title != null) title.text = "战斗统计";
            Transform help = runtimeTitle.Find("Title/Button_1");
            if (help != null) help.gameObject.SetActive(false);
            statisticsCloseInteractionButton = runtimeClose.GetComponent<Button>();
            if (statisticsCloseInteractionButton == null)
                throw new InvalidOperationException("Current Cocos PopFirstClass close control is missing from statistics frame.");
            statisticsCloseInteractionButton.enabled = true;
            statisticsCloseInteractionButton.interactable = true;
            Graphic closeGraphic = statisticsCloseInteractionButton.targetGraphic;
            if (closeGraphic != null) closeGraphic.raycastTarget = true;
            statisticsCloseInteractionButton.onClick.RemoveAllListeners();
            statisticsCloseInteractionButton.onClick.AddListener(CloseStatistics);
        }

        private static Color StatisticsQualityColor(int quality)
        {
            switch (Mathf.Clamp(quality, 1, 7))
            {
                case 2: return new Color(0.25f, 0.85f, 0.35f, 1f);
                case 3: return new Color(0.25f, 0.65f, 1f, 1f);
                case 4: return new Color(0.75f, 0.35f, 1f, 1f);
                case 5: return new Color(1f, 0.64f, 0.16f, 1f);
                case 6: return new Color(1f, 0.24f, 0.24f, 1f);
                default: return Color.white;
            }
        }

        private void Revive()
        {
            showReviveUnavailable();
        }

        public void DismissDefeat() => HideAll();

        private void HideAll()
        {
            returnBattleAfterStatistics = false;
            HideBattle();
            HideStatistics();
        }

        private void CloseStatistics()
        {
            HideStatistics();
            if (!returnBattleAfterStatistics) return;
            returnBattleAfterStatistics = false;
            battleView.GameObject.SetActive(true);
            battleView.GameObject.transform.SetAsLastSibling();
            RefreshBattleInteractionGraphic();
        }

        private void RefreshBattleInteractionGraphic()
        {
            if (replayInteractionGraphic == null || !replayInteractionGraphic.gameObject.activeSelf) return;
            // The statistics flow deactivates the whole imported result view. Restore
            // the runtime-created visible replay Graphic whenever that view returns,
            // so Canvas assigns a valid depth before EventSystem raycasting.
            replayInteractionGraphic.enabled = false;
            replayInteractionGraphic.enabled = true;
            replayInteractionGraphic.SetAllDirty();
            Canvas.ForceUpdateCanvases();
        }

        private void HideBattle()
        {
            battleView.GameObject.SetActive(false);
        }
        private void HideStatistics() => statisticsView.GameObject.SetActive(false);

        private void Render()
        {
            renderedRewardCount = AggregateRewards(rewards.Items).Count;
            RenderBattleRewards();
        }

        private static bool IsCocosMoneyReward(RewardRecord value)
        {
            // Star essence (60025) replaces auto-salvaged loot and belongs in the chapter reward list.
            switch (value.Type)
            {
                case 60000: case 60001: case 60003: case 60014:
                case 60021: case 60026: case 60030:
                case 60050: case 60051: case 60054: case 60056:
                    return true;
                default:
                    return false;
            }
        }

        private void RenderBattleRewards()
        {
            IReadOnlyList<RewardRecord> values = AggregateRewards(rewards.Items);
            RewardRecord petExperience = values.FirstOrDefault(value => value.Type == 60006);
            renderedMoneyRewardCount = 0;
            SetActive(battleView, "Layer/Panel/firPanel/huobilayer", false);
            SetActive(battleView, "Layer/Panel/firPanel/zhujueayer", false);
            SetActive(battleView, "ChapterRewardList", false);
            SetActive(battleView, "baseItem", false);
            RewardRecord[] items = values.Where(value => value.Type != 60052 && value.Type != 60006
                && !IsCocosMoneyReward(value)).ToArray();
            renderedItemRewardCount = items.Length;
            RenderNativeItemRewards(items);
            renderedPetExperienceCount = RenderNativeHeroExperience(petExperience);
            RefreshDefeatSummary(!replay.Won && items.Length == 0 && renderedPetExperienceCount == 0);
        }

        private void RefreshDefeatSummary(bool visible)
        {
            const string panel = "Layer/Panel/firPanel/DefeatSummary";
            SetActive(battleView, panel, visible);
            if (!visible) return;
            var friendly = replay.Units.Where(unit => !unit.IsEnemy && unit.HasStatistics).ToArray();
            string opponent = NormalizeCocosFightName(replay.EnemyName);
            SetText(battleView, panel + "/Opponent", string.IsNullOrWhiteSpace(opponent)
                ? "本场战况" : $"对手　{opponent}");
            SetText(battleView, panel + "/Value0", friendly.Length == 0 ? "—" :
                friendly.Sum(unit => (decimal)unit.DamageDealt).ToString("N0"));
            SetText(battleView, panel + "/Value1", friendly.Length == 0 ? "—" :
                friendly.Sum(unit => (decimal)unit.DamageTaken).ToString("N0"));
            SetText(battleView, panel + "/Value2", friendly.Length == 0 ? "—" :
                friendly.Sum(unit => (decimal)unit.Healing).ToString("N0"));
        }

        private void RenderNativeItemRewards(RewardRecord[] items)
        {
            Transform layer = Find(battleView, "Layer/Panel/firPanel/itemlayer")?.transform;
            if (layer == null) throw new InvalidOperationException("itemlayer prefab binding is missing.");
            layer.gameObject.SetActive(items.Length > 0);
            ScrollRect scroll = layer.Find("itemList").GetComponent<ScrollRect>();
            Transform content = scroll.content;
            Transform template = Find(battleView, "baseItem").transform;
            while (chapterRewardCells.Count < items.Length)
            {
                Transform cell = UnityEngine.Object.Instantiate(template.gameObject, content, false).transform;
                cell.name = "Reward_" + chapterRewardCells.Count;
                chapterRewardCells.Add(cell);
            }
            for (int index = 0; index < chapterRewardCells.Count; index++)
            {
                Transform cell = chapterRewardCells[index];
                cell.gameObject.SetActive(index < items.Length);
                if (index >= items.Length) continue;
                RewardRecord reward = items[index];
                cell.Find("name").GetComponent<Text>().text = reward.Name;
                cell.Find("Amount").GetComponent<Text>().text = reward.Amount.ToString();
                Image icon = cell.Find("IconBg").GetComponent<Image>();
                icon.sprite = LoadRewardSprite(reward);
                icon.enabled = icon.sprite != null;
                Image frame = cell.GetComponent<Image>();
                frame.sprite = reward.Quality > 0
                    ? resources.LoadFirst($"Art/Hero/common_quality_{Mathf.Clamp(reward.Quality, 1, 7):00}") : null;
                frame.enabled = frame.sprite != null;
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
            scroll.StopMovement();
            scroll.horizontalNormalizedPosition = 0f;
        }

        private int RenderNativeHeroExperience(RewardRecord reward)
        {
            Transform layer = Find(battleView, "Layer/Panel/firPanel/shenjianglayer")?.transform;
            if (layer == null) throw new InvalidOperationException("shenjianglayer prefab binding is missing.");
            HeroRecord[] formationHeroes = heroes.Items.Where(value => value.FightPosition > 0)
                .OrderBy(value => value.FightPosition).Take(5).ToArray();
            layer.gameObject.SetActive(reward.Amount > 0 && formationHeroes.Length > 0);
            for (int index = 0; index < 5; index++)
            {
                Transform slot = layer.Find("IconColor" + (index + 1));
                bool active = reward.Amount > 0 && index < formationHeroes.Length;
                slot.gameObject.SetActive(active);
                if (!active) continue;
                HeroRecord hero = formationHeroes[index];
                bool hasDefinition = HeroCatalog.TryGet(hero.Id, out HeroDefinition definition);
                int quality = Mathf.Clamp(hasDefinition ? definition.Quality : 1, 1, 7);
                Image frame = slot.GetComponent<Image>();
                frame.sprite = resources.LoadFirst($"Art/Hero/common_quality_{quality:00}");
                frame.enabled = frame.sprite != null;
                Image portrait = slot.Find("Icon").GetComponent<Image>();
                portrait.sprite = resources.LoadHeroPortrait(hasDefinition ? definition.Picture : 0);
                portrait.enabled = portrait.sprite != null;
                Image rating = slot.Find("Quality").GetComponent<Image>();
                WorldOutcomeBindings bindings = battleView.GameObject.GetComponent<WorldOutcomeBindings>();
                rating.sprite = bindings != null
                    ? bindings.GetHeroQualityRating(hasDefinition ? definition.Quality : 1) : null;
                rating.enabled = rating.sprite != null;
                slot.Find("Text").GetComponent<Text>().text = hero.Level.ToString();
                slot.Find("Text_jiang" + (index + 1)).GetComponent<Text>().text = $"经验值+{reward.Amount}";
                slot.Find("LoadingBar_2").GetComponent<Image>().fillAmount =
                    Mathf.Clamp01((float)hero.Experience / Math.Max(1u, hero.MaxExperience));
                WorldBattleUnitRecord previous = replay?.Units.FirstOrDefault(unit =>
                    !unit.IsEnemy && hasDefinition && unit.Picture == definition.Picture);
                slot.Find("Image_27_0").gameObject.SetActive(previous != null && hero.Level > previous.Level);
                Transform stars = slot.Find("StarsList");
                Transform starTemplate = stars.Find("Star");
                while (stars.childCount < hero.Star)
                {
                    Transform star = UnityEngine.Object.Instantiate(starTemplate.gameObject, stars, false).transform;
                    star.name = "Star" + stars.childCount;
                }
                for (int starIndex = 0; starIndex < stars.childCount; starIndex++)
                    stars.GetChild(starIndex).gameObject.SetActive(starIndex < hero.Star);
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)stars);
            }
            return reward.Amount > 0 ? formationHeroes.Length : 0;
        }

        private void CreateBattleText(Transform parent, string name, string value, Vector2 position,
            Vector2 size, int fontSize, Color color, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LocalizedLabel));
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = textObject.GetComponent<Text>();
            text.font = FindRuntimeFont();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = color;
            text.text = value;
            text.raycastTarget = false;
        }

        private static IReadOnlyList<RewardRecord> AggregateRewards(IReadOnlyList<RewardRecord> values)
        {
            return values.GroupBy(value => new { value.Type, value.Id })
                .Select(group =>
                {
                    RewardRecord metadata = group.FirstOrDefault(value =>
                        !string.IsNullOrEmpty(value.Name) || value.Picture > 0 || value.Quality > 0);
                    return new RewardRecord(group.Key.Type, group.Key.Id,
                        checked((uint)group.Sum(value => (long)value.Amount)), metadata.Name,
                        metadata.Picture, metadata.Quality);
                })
                .ToArray();
        }

        private void CreateRewardEntry(Transform parent, string name, RewardRecord reward,
            Vector2 position, Vector2 size, int fontSize, Color color, string prefix)
        {
            GameObject entry = new GameObject(name, typeof(RectTransform));
            RectTransform rect = entry.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Sprite sprite = LoadRewardSprite(reward);
            float textInset = 0f;
            if (sprite != null)
            {
                float iconSize = size.y - 4f;
                GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                RectTransform iconRect = iconObject.GetComponent<RectTransform>();
                iconRect.SetParent(rect, false);
                iconRect.anchorMin = iconRect.anchorMax = new Vector2(0f, 0.5f);
                iconRect.pivot = new Vector2(0f, 0.5f);
                iconRect.anchoredPosition = new Vector2(6f, 0f);
                iconRect.sizeDelta = new Vector2(iconSize, iconSize);
                Image image = iconObject.GetComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;

                if (!IsCocosSpecialReward(reward.Type) && reward.Quality > 0)
                {
                    Sprite frameSprite = resources.LoadFirst(
                        $"Art/Hero/common_quality_{Mathf.Clamp(reward.Quality, 1, 7):00}");
                    if (frameSprite != null)
                    {
                        GameObject frameObject = new GameObject("QualityFrame", typeof(RectTransform),
                            typeof(CanvasRenderer), typeof(Image));
                        RectTransform frameRect = frameObject.GetComponent<RectTransform>();
                        frameRect.SetParent(rect, false);
                        frameRect.anchorMin = frameRect.anchorMax = new Vector2(0f, 0.5f);
                        frameRect.pivot = new Vector2(0f, 0.5f);
                        frameRect.anchoredPosition = new Vector2(6f, 0f);
                        frameRect.sizeDelta = new Vector2(iconSize, iconSize);
                        Image frame = frameObject.GetComponent<Image>();
                        frame.sprite = frameSprite;
                        frame.raycastTarget = false;
                        iconRect.SetParent(frameRect, false);
                        iconRect.anchorMin = new Vector2(0.12f, 0.12f);
                        iconRect.anchorMax = new Vector2(0.88f, 0.88f);
                        iconRect.pivot = new Vector2(0.5f, 0.5f);
                        iconRect.anchoredPosition = Vector2.zero;
                        iconRect.sizeDelta = Vector2.zero;
                    }
                }
                textInset = size.y + 8f;
            }

            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LocalizedLabel), typeof(Shadow));
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.SetParent(rect, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(textInset, 0f);
            textRect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.font = FindRuntimeFont();
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleLeft;
            text.color = color;
            text.raycastTarget = false;
            text.text = $"{prefix}{reward.Name}×{reward.Amount}";
            Shadow shadow = textObject.GetComponent<Shadow>();
            shadow.effectColor = new Color(0.2f, 0.12f, 0.08f, 0.85f);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
        }

        private static bool IsCocosSpecialReward(int type)
        {
            switch (type)
            {
                case 60000: case 60001: case 60003: case 60006: case 60007: case 60008:
                case 60009: case 60010: case 60011: case 60014: case 60015: case 60021:
                case 60025: case 60026: case 60027: case 60029: case 60030: case 60050:
                case 60051: case 60052: case 60053:
                    return true;
                default:
                    return false;
            }
        }

        private Sprite LoadRewardSprite(RewardRecord reward)
        {
            if (reward.Type == 60005 && reward.Id > 0)
                return resources.LoadEquipmentIcon(equipment.GetEquipment(checked((int)reward.Id)).Picture);
            if (reward.Type == 60002) return resources.LoadHeroPortrait(reward.Picture);
            if (reward.Picture > 0) return resources.LoadItemIcon(reward.Picture);
            switch (reward.Type)
            {
                case 4601: return resources.LoadEquipmentIcon("petequip_2101");
                case 4602: return resources.LoadEquipmentIcon("petequip_2102");
                case 4603: return resources.LoadEquipmentIcon("petequip_2103");
                case 4604: return resources.LoadEquipmentIcon("petequip_2104");
                default: return null;
            }
        }

        private Font FindRuntimeFont()
        {
            return battleView.GameObject.GetComponentInChildren<Text>(true)?.font;
        }

        private static void ClearRuntimeChildren(Transform parent, string prefix)
        {
            foreach (Transform child in parent)
            {
                if (!child.name.StartsWith(prefix, StringComparison.Ordinal)) continue;
                child.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(child.gameObject);
            }
        }

        private static void Reparent(UnityUiView view, Transform parent)
        {
            RectTransform rect = view.GameObject.transform as RectTransform;
            view.GameObject.transform.SetParent(parent, false);
            // Match the legacy doLayout result when a standalone outcome layer is
            // attached below WorldMapNewLayer.
            if (rect != null)
            {
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.localScale = Vector3.one;
            }
            view.GameObject.SetActive(false);
        }

        private void EnsureBattleBackdrop()
        {
            Transform root = battleView.GameObject.transform;
            EnsureBattleResultDimmer();
            if (root.Find("WorldBattleBackdrop") != null) return;
            Sprite background = LoadWorldSprite("Art/World/battle_victory_bg");
            Sprite title = Find(battleView, "Layer/Panel/victorypanel/win_bg/win3")
                ?.GetComponent<Image>()?.sprite ?? LoadWorldSprite("Art/World/battle_victory");
            if (background == null && title == null) return;
            // The imported zhandoujiesuanLayer already owns the exact Cocos
            // 1334x550 alpha panel, separator lines and light wash. Keep this
            // runtime layer transparent so the still-live battle and imported
            // result background remain visible instead of replacing both with
            // a clean scene plus duplicate tint approximation.
            GameObject layer = new GameObject("WorldBattleBackdrop", typeof(RectTransform));
            layer.transform.SetParent(root, false);
            RectTransform rect = layer.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            // Keep the authored reward row above the settlement wash, like the
            // hero experience entries created inside this backdrop after it.
            Transform chapterRewards = root.Find("ChapterRewardList");
            if (chapterRewards != null)
                layer.transform.SetSiblingIndex(chapterRewards.GetSiblingIndex());
            else
                layer.transform.SetAsLastSibling();
            GameObject wash = new GameObject("SettlementWash", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            RectTransform washRect = wash.GetComponent<RectTransform>();
            Transform nativePanel = Find(battleView, "Layer/Panel").transform;
            washRect.SetParent(nativePanel, false);
            wash.transform.SetSiblingIndex(nativePanel.Find("firPanel").GetSiblingIndex());
            washRect.anchorMin = new Vector2(0f, 0.196f);
            washRect.anchorMax = new Vector2(1f, 0.897f);
            washRect.offsetMin = washRect.offsetMax = Vector2.zero;
            Image washImage = wash.GetComponent<Image>();
            washImage.color = new Color(0f, 0f, 0f, 0.58f);
            washImage.raycastTarget = false;
            if (background != null)
                CreateBattleImage(layer.transform, "VictoryCrest", background,
                    new Vector2(0.025f, 0.22f), new Vector2(0.41f, 0.89f));
            if (title != null)
                CreateBattleImage(layer.transform, "VictoryTitle", title,
                    new Vector2(0.025f, 0.315f), new Vector2(0.39f, 0.725f));
            GameObject titleEffectPrefab = ProjectX.UI.UnityAssetReference.LoadAsset<GameObject>(
                "Animations/World/BattleOutcome/Effects/WorldVictoryTitleEffect");
            if (titleEffectPrefab == null)
                throw new InvalidOperationException("Unity-native World victory title effect Prefab is missing.");
            GameObject titleEffect = UnityEngine.Object.Instantiate(titleEffectPrefab, layer.transform, false);
            titleEffect.name = "VictoryTitleNative";
            RectTransform titleRect = titleEffect.GetComponent<RectTransform>();
            titleRect.SetParent(layer.transform, false);
            titleRect.anchorMin = titleRect.anchorMax = Vector2.zero;
            titleRect.pivot = Vector2.zero;
            // Preserve the former result-title effect attachment point.
            titleRect.anchoredPosition = new Vector2(201.2585f, 283.952f);
            titleRect.sizeDelta = Vector2.zero;
            victoryTitleAnimator = titleEffect.GetComponent<Animator>();
            victoryTitleEffect = titleEffect.GetComponent<BattleResultNativeOneShot>()
                ?? titleEffect.AddComponent<BattleResultNativeOneShot>();
            victoryTitleEffect.Configure(victoryTitleAnimator,
                titleEffect.transform.Find("Visual")?.GetComponent<Image>());
            titleEffect.transform.SetAsLastSibling();
            Sprite star = Find(battleView, "Layer/Panel/victorypanel/win_bg/starlayer/Star1")?.GetComponent<Image>()?.sprite;
            if (star != null)
            {
                CreateBattleImage(layer.transform, "VictoryStar0", star,
                    new Vector2(0.07f, 0.252f), new Vector2(0.155f, 0.432f));
                CreateBattleImage(layer.transform, "VictoryStar1", star,
                    new Vector2(0.16f, 0.19f), new Vector2(0.245f, 0.37f));
                CreateBattleImage(layer.transform, "VictoryStar2", star,
                    new Vector2(0.255f, 0.252f), new Vector2(0.34f, 0.432f));
            }

            CreateBattleFooter(layer.transform);
        }

        private void EnsureBattleResultDimmer()
        {
            Transform layer = Find(battleView, "Layer")?.transform;
            if (layer == null)
                throw new InvalidOperationException("Imported battle result Layer binding is missing.");
            if (layer.Find("RuntimeBattleResult_Dimmer") != null) return;
            GameObject dimmer = new GameObject("RuntimeBattleResult_Dimmer", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = dimmer.GetComponent<RectTransform>();
            rect.SetParent(layer, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Image image = dimmer.GetComponent<Image>();
            // The popup framework dims the live battle below the imported
            // zhandoujiesuanLayer; the source 550px panel and light wash then
            // render above this full-screen background dimmer.
            image.color = new Color(0f, 0f, 0f, 0.92f);
            image.raycastTarget = false;
            dimmer.transform.SetAsFirstSibling();
        }

        private void ApplyOutcomeTitle(Transform backdrop, bool won, int stars, bool showStars)
        {
            const string panel = "Layer/Panel/victorypanel/";
            VictoryTitleVariant = won ? (showStars ? Mathf.Clamp(stars, 1, 3) : 2) : 0;
            string titlePath = won ? $"win_bg/win{VictoryTitleVariant}" : "Defeat_bg/defeat";
            backdrop.Find("VictoryTitle").GetComponent<Image>().sprite =
                Require(battleView, panel + titlePath).GetComponent<Image>().sprite;
            backdrop.Find("VictoryCrest").GetComponent<Image>().sprite = won
                ? LoadWorldSprite("Art/World/battle_victory_bg")
                : Require(battleView, panel + "Defeat_bg").GetComponent<Image>().sprite;
            victoryTitleAnimator.gameObject.SetActive(won);
            if (won) victoryTitleEffect.Restart(35f / 60f);
        }

        private static string NormalizeCocosFightName(string value) =>
            (value ?? string.Empty).Replace('·', ' ');

        private void CreateBattleFooter(Transform parent)
        {
            GameObject value = new GameObject("ResultSummary", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LocalizedLabel));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0.12f, 0.10f);
            rect.anchorMax = new Vector2(0.40f, 0.17f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Text text = value.GetComponent<Text>();
            text.font = FindRuntimeFont();
            text.fontSize = 24;
            text.alignment = TextAnchor.MiddleLeft;
            text.color = Color.white;
            text.text = "3星（无神将阵亡）";
            text.raycastTarget = false;

            Sprite statistics = Find(battleView, "Layer/Panel/victorypanel/Button_tongji")?.GetComponent<Image>()?.sprite;
            if (statistics != null)
                CreateBattleImage(parent, "StatisticsVisual", statistics,
                    new Vector2(0.055f, 0.035f), new Vector2(0.105f, 0.115f));
            Sprite replay = Find(battleView, "Layer/Panel/victorypanel/Button_Replay")?.GetComponent<Image>()?.sprite;
            if (replay != null)
            {
                Image replayVisual = CreateBattleImage(parent, "ReplayVisual", replay,
                    new Vector2(0.145f, 0.035f), new Vector2(0.267f, 0.115f));
                replayVisual.raycastTarget = true;
                replayInteractionGraphic = replayVisual;
                replayInteractionButton = replayVisual.gameObject.AddComponent<Button>();
                replayInteractionButton.targetGraphic = replayVisual;
                replayInteractionButton.onClick.AddListener(() =>
                {
                    Replay();
                    Mark("WORLD-22-BATTLE-RESULT-REPLAY");
                });
            }
            Text statisticsText = Find(battleView, "Layer/Panel/victorypanel/Button_tongji")?.GetComponentInChildren<Text>(true);
            CreateAnchoredBattleText(parent, "StatisticsLabel", "统计",
                new Vector2(0.055f, 0.035f), new Vector2(0.105f, 0.115f), 19, statisticsText);
            CreateAnchoredBattleText(parent, "ReplayLabel", "回 放",
                new Vector2(0.145f, 0.035f), new Vector2(0.267f, 0.115f), 28);
            CreateAnchoredBattleText(parent, "ContinueLabel", "点击屏幕继续",
                new Vector2(0.39f, 0.015f), new Vector2(0.61f, 0.085f), 24);
        }

        private sealed class BattleResultNativeOneShot : MonoBehaviour
        {
            private Animator animator;
            private Image visual;
            private Coroutine pending;
            private float duration;
            private bool playing;

            public bool IsEffectVisible => visual != null && visual.enabled;
            public bool IsPlaying => playing;

            public void Configure(Animator value, Image image)
            {
                if (animator == value && visual == image) return;
                animator = value;
                visual = image;
                AnimationClip clip = animator != null && animator.runtimeAnimatorController != null
                    ? animator.runtimeAnimatorController.animationClips.FirstOrDefault()
                    : null;
                if (visual == null || clip == null || clip.length <= 0f)
                    throw new InvalidOperationException("Native World victory title animation is not configured.");
                duration = clip.length;
                animator.enabled = false;
                SetVisible(false);
            }

            public void Restart(float delaySeconds)
            {
                if (animator == null || visual == null || duration <= 0f)
                    throw new InvalidOperationException("Battle result native one-shot is not configured.");
                if (pending != null) StopCoroutine(pending);
                animator.enabled = false;
                animator.Rebind();
                playing = false;
                SetVisible(false);
                pending = StartCoroutine(PlayAfterDelay(Mathf.Max(0f, delaySeconds)));
            }

            private IEnumerator PlayAfterDelay(float delaySeconds)
            {
                if (delaySeconds > 0f) yield return new WaitForSecondsRealtime(delaySeconds);
                SetVisible(true);
                animator.enabled = true;
                animator.Play(0, 0, 0f);
                animator.Update(0f);
                playing = true;
                yield return new WaitForSecondsRealtime(duration);
                playing = false;
                SetVisible(false);
                animator.enabled = false;
                pending = null;
            }

            private void SetVisible(bool value)
            {
                if (visual != null) visual.enabled = value;
            }

            private void OnDisable()
            {
                if (pending != null)
                {
                    StopCoroutine(pending);
                    pending = null;
                }
                playing = false;
                if (animator != null) animator.enabled = false;
                SetVisible(false);
            }
        }

        private static Button CreateBattleHitTarget(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Action action)
        {
            GameObject target = new GameObject(name, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image), typeof(Button));
            RectTransform rect = target.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Image image = target.GetComponent<Image>();
            // A fully transparent Image may be culled before GraphicRaycaster
            // sees it in batch-mode canvases. Keep an imperceptible alpha so
            // the player-facing replay surface owns real raycast geometry.
            image.color = new Color(0f, 0f, 0f, 0.001f);
            image.raycastTarget = true;
            image.canvasRenderer.cullTransparentMesh = false;
            Button button = target.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => action());
            return button;
        }

        private static void CreateBattlePanelShade(Transform parent)
        {
            GameObject shade = new GameObject("ResultShade", typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = shade.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 0.20f);
            rect.anchorMax = new Vector2(1f, 0.90f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Image image = shade.GetComponent<Image>();
            image.color = new Color(0.34f, 0.18f, 0.10f, 0.58f);
            image.raycastTarget = false;
            CreateBattleLine(parent, "ResultShadeTop", 0.90f);
            CreateBattleLine(parent, "ResultShadeBottom", 0.20f);
        }

        private static void CreateBattleLine(Transform parent, string name, float anchorY)
        {
            GameObject line = new GameObject(name, typeof(RectTransform),
                typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = line.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, anchorY);
            rect.anchorMax = new Vector2(1f, anchorY);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, 2f);
            Image image = line.GetComponent<Image>();
            image.color = new Color(0.85f, 0.69f, 0.50f, 0.45f);
            image.raycastTarget = false;
        }

        private void CreateAnchoredBattleText(Transform parent, string name, string value,
            Vector2 anchorMin, Vector2 anchorMax, int fontSize, Text style = null)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LocalizedLabel));
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.font = FindRuntimeFont();
            text.fontSize = style != null ? style.fontSize : fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = style != null ? style.color : Color.white;
            text.text = value;
            text.raycastTarget = false;
        }

        private static Image CreateBattleImage(Transform parent, string name, Sprite sprite,
            Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject value = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            Image image = value.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private void CreateBattleHeader(Transform parent)
        {
            GameObject value = new GameObject("Header", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(LocalizedLabel));
            RectTransform rect = value.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, 0f);
            rect.sizeDelta = new Vector2(0f, 48f);
            Text text = value.GetComponent<Text>();
            text.font = FindRuntimeFont();
            text.fontSize = 28;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(1f, 0.92f, 0.65f, 1f);
            text.text = "◇ 通关奖励 ◇";
            text.raycastTarget = false;
        }

        private static Sprite LoadWorldSprite(string path)
        {
            Sprite sprite = ProjectX.Foundation.ResourceLoader.Load<Sprite>(path);
            if (sprite != null) return sprite;
            Texture2D texture = ProjectX.Foundation.ResourceLoader.Load<Texture2D>(path);
            return texture == null ? null : Sprite.Create(texture,
                new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Button Bind(UnityUiView view, string path, Action action)
        {
            GameObject target = Require(view, path);
            Button button = target.GetComponent<Button>() ?? target.AddComponent<Button>();
            Graphic graphic = target.GetComponent<Graphic>();
            if (graphic == null && path == "Layer/Panel")
            {
                Image hitTarget = target.AddComponent<Image>();
                hitTarget.color = new Color(0f, 0f, 0f, 0f);
                hitTarget.raycastTarget = true;
                graphic = hitTarget;
            }
            button.targetGraphic = graphic ?? target.GetComponentInChildren<Graphic>(true);
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => action());
            return button;
        }

        private void Mark(string controlId) => validationControl?.Invoke(controlId);

        private static void SetText(UnityUiView view, string path, string value)
        {
            Text text = Find(view, path)?.GetComponent<Text>();
            if (text != null) text.text = value ?? string.Empty;
        }

        private static void SetActive(UnityUiView view, string path, bool active)
        {
            GameObject target = Find(view, path);
            if (target != null) target.SetActive(active);
        }

        private static GameObject Require(UnityUiView view, string path) => Find(view, path)
            ?? throw new InvalidOperationException($"World result UI node was not found: {path}");

        private static GameObject Find(UnityUiView view, string path)
        {
            if (view == null) return null;
            if (string.Equals(path, "Layer", StringComparison.Ordinal)) return view.GameObject;
            if (path.StartsWith("Layer/", StringComparison.Ordinal)) path = path.Substring("Layer/".Length);
            return view.FindNode(path);
        }
    }
}
