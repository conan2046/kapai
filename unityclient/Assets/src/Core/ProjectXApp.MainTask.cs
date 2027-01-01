using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using ProjectX.Data;
using ProjectX.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        MainTaskGoal[] campaign;
        MainTaskGoal objective, requestedFeature;
        readonly HashSet<int> experienced = new HashSet<int>();
        readonly List<MainTaskGoal> visibleGoals = new List<MainTaskGoal>();
        readonly MainTaskGoal[] battleGoal = new MainTaskGoal[1];
        bool campaignLoaded, campaignDirty;
        int campaignSlot, mainExperienceId;
        uint mainExperienceChapter;
        bool campaignHistoryReady;
        bool AwaitingCompanion => SecondLesson && DeployedCount < 2 &&
            (!services.Heroes.HasAuthoritativeState || !services.Draw.HasAuthoritativeState ||
             HasCompanion || CanRecruitCompanion || services.Draw.PendingKind != 0);
        float nextCampaignCheck, nextCampaignSave, featureDeadline;
        Button recruitCandidate;
        int recruitCandidateId, featureHero;
        uint campaignStage;
        string campaignProgress;
        uint progressChapter;
        bool CampaignInCity => worldResultWaitingInCity || (worldBattleBackgrounded && WorldChainRunning
            && battlePlaybackContext == BattlePlaybackContext.World);

        // Keep the saved step and the /328 click + actual challenge contract, including old saves at step 11.
        bool SecondLesson => CurrentStoryStep > 0 && storyState.Value<bool>("started") && storySteps != null
            && storySteps.TryGetValue(CurrentStoryStep, out var step) && step.Value<int>("action_type") == 2
            && step.Value<int>("action_id") == 1002;

        void ResetCampaign()
        {
            mainTaskTracker?.Hide();
            campaignLoaded = campaignDirty = false;
            experienced.Clear();
            mainExperienceId = 0;
            mainExperienceChapter = 0;
            campaignHistoryReady = false;
            ClearCampaignEvents();
            visibleGoals.Clear();
            battleGoal[0] = null;
            campaignStage = 0;
            campaignProgress = null;
            objective = requestedFeature = null;
            recruitCandidate = null;
            recruitCandidateId = featureHero = campaignSlot = 0;
            nextCampaignSave = nextCampaignCheck = 0;
        }

        void SyncCampaignSave()
        {
            if (activeSaveSlotId <= 0 || singlePlayerSaves?.ActiveSlotId != activeSaveSlotId ||
                Time.unscaledTime < nextCampaignSave) return;
            try
            {
                if (!campaignLoaded || campaignSlot != activeSaveSlotId)
                {
                    experienced.UnionWith(singlePlayerSaves.ReadMainTasks(activeSaveSlotId, storyRole, out mainExperienceChapter, out mainExperienceId));
                    campaignLoaded = true;
                    campaignSlot = activeSaveSlotId;
                }
                if (!campaignDirty) return;
                singlePlayerSaves.WriteMainTasks(campaignSlot, storyRole, experienced.OrderBy(id => id).ToArray(), mainExperienceChapter, mainExperienceId);
                campaignDirty = false;
            }
            catch (Exception ex)
            {
                nextCampaignSave = Time.unscaledTime + 5;
                Debug.LogWarning("[MainTask] " + ex.Message);
            }
        }

        int DeployedCount => services.Formation.CombatHeroes.Count(id => id > 0);
        bool CanRecruitCompanion => services.Draw.HasFreeDrawAt(services.ServerTime.UnixSeconds);
        bool HasCompanion => services.Heroes.Items.Any(h => !IsDeployedHero(h.Id));
        int NextFreeSlot(int count)
        {
            for (int i = 1; i <= count; ++i)
                if (FormationCatalog.CanFillPosition(services.Formation, services.Heroes, services.Player, i)) return i;
            return 0;
        }

        HeroRecord EligibleHero(string kind)
        {
            return services.Heroes.Items.FirstOrDefault(hero => services.Formation.GetCombatPosition(hero.Id) > 0
                && (kind == "level" ? CanLevelUpHero(hero) : kind == "break" ? CanBreakUpHero(hero) : CanStarUpHero(hero)));
        }

        readonly HashSet<int> campaignEvents = new HashSet<int>();
        readonly HashSet<int> beatenChapters = new HashSet<int>();
        System.Threading.Tasks.Task<SinglePlayerSaveService.MainTaskEvents> pendingEvents;
        long eventCursor;
        float nextEventRead;
        bool wasInCity, eventWarning;
        MainTaskGoal[] features, realmGoals;
        readonly Dictionary<int, MainTaskGoal> mainGoals = new Dictionary<int, MainTaskGoal>();
        readonly Dictionary<uint, MainTaskGoal> chapterGoals = new Dictionary<uint, MainTaskGoal>();

        void ClearCampaignEvents()
        {
            // Dropping the read prevents a response from another role/session being applied.
            pendingEvents = null;
            eventCursor = 0;
            nextEventRead = 0;
            wasInCity = eventWarning = false;
            campaignEvents.Clear();
            beatenChapters.Clear();
        }

        void RefreshCampaignEvents(bool inCity)
        {
            if (!campaignLoaded || activeSaveSlotId != campaignSlot || singlePlayerSaves?.ActiveSlotId != campaignSlot) return;
            if (inCity && !wasInCity) nextEventRead = 0;
            wasInCity = inCity;
            if (pendingEvents != null)
            {
                if (!pendingEvents.IsCompleted) return;
                // Even a failed read must leave the campaign playable. The existing retry recovers history.
                campaignHistoryReady = true;
                var batch = pendingEvents.IsFaulted ? null : pendingEvents.Result;
                if (batch == null)
                {
                    if (!eventWarning) Debug.LogWarning("[MainTask] 读取存档事件暂不可用，稍后重试。" + pendingEvents.Exception?.GetBaseException().Message);
                    eventWarning = true;
                    nextEventRead = Time.unscaledTime + 5f;
                }
                else
                {
                    eventWarning = false;
                    eventCursor = batch.Cursor;
                    foreach (var fact in batch.Facts)
                    {
                        if (fact.type == 1132) beatenChapters.Add(fact.parameter);
                        foreach (var goal in features)
                        {
                            var e = goal.Event;
                            if (e == null || e.Type != fact.type) continue;
                            // First-experience goals use a single successful action, even when a daily
                            // task shares its event type. Match UI ids and quality filters as configured.
                            if (e.Type == 34 ? fact.parameter < e.Parameter1 :
                                (e.Parameter1 != 0 || e.Type == 7 || e.Type == 8 || e.Type == 11) && e.Parameter1 != fact.parameter) continue;
                            campaignEvents.Add(e.Id);
                        }
                    }
                }
                pendingEvents = null;
            }
            if (!inCity || Time.unscaledTime < nextEventRead) return;
            // All actions that can commit an event leave the city. Read once on entry,
            // and a second time after asynchronous responses settle. Never poll an idle slot.
            nextEventRead = eventWarning ? Time.unscaledTime + 5f :
                nextEventRead == 0 ? Time.unscaledTime + 2f : float.PositiveInfinity;
            pendingEvents = singlePlayerSaves.ReadMainTaskEvents(campaignSlot, storyRole, eventCursor);
        }

        int CampaignLevel => services.JingJie.HasAuthoritativeState && JingJieCurrentId > 0
            ? JingJieCurrentId : services.Player.Level;

        bool FeatureUnlocked(MainTaskGoal row, uint chapter)
        {
            if (row.chapter > chapter || CampaignLevel < row.min_level ||
                (row.pre_id > 0 && !experienced.Contains(row.pre_id))) return false;
            if (row.kind == "play" || row.kind == "search" || row.kind == "compose")
                return IsGameplayReminderOpen(row.function_id);
            return row.function_id == 0 || row.function_id == 1010 ||
                services.Player.Level >= FunctionUnlockCatalog.Resolve(row.function_id).OpenLevel;
        }

        static int CultivationMode(MainTaskGoal row) => row.kind == "equip"
            ? (row.function_id - 1120) / 10 : row.event_id == 0 ? 1 : 0;

        uint AvailableFaBao => services.FaBao.Items.FirstOrDefault(item => item.CanEquip && item.FormationPosition == 0).Uid;

        uint EligibleEquipment(MainTaskGoal row)
        {
            int mode = CultivationMode(row);
            if (row.kind == "relic")
                return services.FaBao.Items.FirstOrDefault(item =>
                    CanCultivateEquipment(item.Uid, HeroEquipmentKind.FaBao, mode)).Uid;
            return services.HeroEquipment.Items.FirstOrDefault(item =>
                CanCultivateEquipment(item.Uid, HeroEquipmentKind.Equipment, mode)).Uid;
        }

        bool FeatureFinished(MainTaskGoal row)
        {
            if (row.Event != null && (campaignEvents.Contains(row.event_id) ||
                row.Event.Type == 1011 && uiVisitsSent.Contains((int)row.Event.Parameter1))) return true;
            switch (row.kind)
            {
                case "preview": return IsDrawOpen && drawPresenter?.CampaignPreviewVisible == true &&
                    services.Draw.Pools.Any(p => p.Weight[5] > 0);
                case "wish": return services.Draw.Pools.Any(p => p.Wish.Any(id => id > 0));
                case "reinforce": return DeployedCount >= row.Slots;
                case "break": return services.Heroes.Items.Any(h => h.BreakLevel > 0);
                case "star": return services.Heroes.Items.Any(h => h.Star > 1);
                case "equip": return services.HeroEquipment.Items.Any(x => x.GetLevel(1 + CultivationMode(row)) > 0);
                case "relic": return services.FaBao.Items.Any(x => x.GetLevel(5 + CultivationMode(row)) > 0);
                case "wear": return services.FaBao.Items.Any(x => x.FormationPosition > 0);
                default: return false;
            }
        }

        void CompleteFeature(MainTaskGoal row)
        {
            if (experienced.Add(row.id)) campaignDirty = true;
            if (requestedFeature == row) requestedFeature = null;
        }

        // Search does not use the persisted event journal. Only the confirmed /319 op 28/29
        // response is a success, never the request, opening the page or dismissing a popup.
        void CampaignSearchSucceeded()
        {
            if (features == null || storyRole == 0 || campaignSlot != activeSaveSlotId) return;
            foreach (var row in features)
                if (row.kind == "search" && FeatureUnlocked(row, services.World.CurrentChapterId)) CompleteFeature(row);
            if (campaignDirty) SyncCampaignSave();
        }

        bool FeatureReady(MainTaskGoal row)
        {
            switch (row.kind)
            {
                case "reinforce": return NextFreeSlot(row.Slots) > 0;
                case "level":
                case "break":
                case "star": return EligibleHero(row.kind).Id > 0;
                case "preview": return services.Draw.HasAuthoritativeState &&
                    services.Draw.Pools.Any(p => p.Chapter >= 2 && p.Weight[5] > 0);
                case "wish": return services.Draw.HasAuthoritativeState && services.Draw.Pools.Any(p => p.Chapter >= 5);
                case "equip":
                case "relic": return EligibleEquipment(row) > 0;
                case "wear": return DeployedCount > 0 && AvailableFaBao != 0;
                case "compose": return services.EquipmentCatalog.GetFaBaoSearches().Any(x =>
                    services.XunBao.CanCompose(x, services.Bag, services.Player.Level));
                case "search": return !services.XunBao.HasAuthoritativeResponse ||
                    services.EquipmentCatalog.GetFaBaoSearches().Any(x =>
                        services.XunBao.CanSearch(x, services.EquipmentCatalog, services.Bag));
                case "play":
                    switch (row.function_id)
                    {
                        case 1: return !services.YouLi.HasAuthoritativeResponse || services.YouLi.Items.Any(x =>
                            !x.IsActive && services.Player.Level >= x.Definition.UnlockLevel);
                        case 21: return !monopolyReminderAuthority || monopolyReminderEntries > 0 &&
                            (!monopolyReminderHasBoard || monopolyReminderRolls == 0 && monopolyReminderEvent == 0);
                        case 10: return services.Tasks.HasDailyClaimable || services.Tasks.HasActivityClaimable;
                        case 23: return services.MoneyTree.HasFreeShake;
                        case 27: return !answerReminderAuthority || answerReminderRounds > 0 || answerReminderQuestion;
                        case 29: return services.HappyWheel.CanSpin(0, services.Bag, services.ServerTime.UnixSeconds)
                            || services.HappyWheel.CanSpin(1, services.Bag, services.ServerTime.UnixSeconds);
                        case 3: return services.FengShenStory.CanChallenge(services.Player.Level);
                        default: return true;
                    }
                case "garden":
                    if (row.event_id != 30100 && row.event_id != 30103) return true;
                    if (row.event_id == 30100)
                        return dongFuDotGarden?.Plots?.Any(p => p.Unlocked && p.CropId == 0) == true &&
                            dongFuDotGarden.Stock?.Any(seed => seed.Count > 0) == true;
                    return dongFuDotGarden?.Plots?.Any(DongFuReminderRules.Harvest) == true;
                case "spirit":
                    if (row.event_id == 30105)
                        return dongFuDotSpirit?.Configured == true && dongFuDotSpirit.Unlocked && dongFuDotSpirit.NextId != 0 &&
                            (dongFuDotSpirit.Costs ?? Array.Empty<long[]>()).All(p => p.Length == 3 && p[2] >= p[1]);
                    return dongFuDotSpirit?.Roots?.Any(r => DongFuReminderRules.RootUpgrade(dongFuDotSpirit, r)) == true;
                case "alchemy":
                    if (row.event_id != 30107 && row.event_id != 30108) return true;
                    var state = dongFuDotAlchemy;
                    if (state == null) return false;
                    alchemyCatalog = alchemyCatalog ?? new AlchemyCatalog();
                    return alchemyCatalog.Recipes.Values.Any(recipe => recipe.Level <= CampaignLevel &&
                        (row.event_id == 30107
                            ? !state.Learned.Contains(recipe.Id) && services.Bag.GetTotalQuantityByItemId(recipe.LearnItem) > 0
                            : state.Recipe == 0 && state.Learned.Contains(recipe.Id) &&
                              recipe.Costs.All(cost => state.Quantity(cost[0]) >= cost[1])));
                case "visit": case "library": case "forge": return true;
                default: return false;
            }
        }

        // The world snapshot certifies completion of earlier chapters, including on old saves.
        // Resolve the fixed sequence before considering any newly unlocked experience.
        MainTaskGoal ChapterObjective(uint chapter)
        {
            if (!chapterGoals.TryGetValue(chapter, out var current) || beatenChapters.Contains((int)chapter))
                return null;
            if (!SecondLesson || DeployedCount >= 2 ||
                services.Player.Level < FunctionUnlockCatalog.Resolve(1032).OpenLevel) return current;
            if (!services.Heroes.HasAuthoritativeState || !services.Formation.HasAuthoritativeState ||
                !services.Draw.HasAuthoritativeState || services.Draw.PendingKind != 0) return null;

            var deploy = mainGoals[current.pre_id];
            if (HasCompanion) return deploy;
            // Saves without a bench or free draw can still progress without spending anything.
            return CanRecruitCompanion ? mainGoals[deploy.pre_id] : current;
        }

        void ResolveCampaign(uint chapter, bool inCity)
        {
            visibleGoals.Clear();
            objective = ChapterObjective(chapter);
            if (FirstChapterLesson || SecondLesson)
            {
                if (objective != null) visibleGoals.Add(objective);
                return;
            }

            // A first experience temporarily takes the chapter's one main slot. The choice
            // is saved by slot and chapter, so relogging or a new unlock cannot reorder it.
            MainTaskGoal chosen = null;
            if (mainGoals.TryGetValue(mainExperienceId, out var saved) && saved.IsFeature &&
                (experienced.Contains(saved.id) ? mainExperienceChapter == chapter && objective != null
                    : FeatureUnlocked(saved, chapter)))
                chosen = saved;
            MainTaskGoal candidate = null;
            foreach (var row in features)
            {
                if (experienced.Contains(row.id) || !FeatureUnlocked(row, chapter)) continue;
                if (FeatureFinished(row)) { CompleteFeature(row); continue; }
                if (row.IsMain)
                {
                    if ((chosen == null || chosen == row) && candidate == null &&
                        (chosen == row && !inCity || FeatureReady(row))) candidate = row;
                }
                else if (FeatureReady(row)) visibleGoals.Add(row);
            }
            // Only schedule on the city screen. Opening and closing a page does not complete
            // the experience. Wait for the first journal read before choosing an old save's task.
            if (!campaignHistoryReady && pendingEvents != null) objective = null;
            else if (candidate != null && (inCity || candidate == chosen))
            {
                if (inCity && (chosen == null || mainExperienceChapter != chapter))
                {
                    mainExperienceChapter = chapter;
                    mainExperienceId = candidate.id;
                    campaignDirty = true;
                }
                objective = candidate;
            }
            if (objective != null) visibleGoals.Insert(0, objective);
            // One next milestone. Never make a player repeat an earlier realm after loading a save.
            int level = CampaignLevel;
            foreach (var realm in realmGoals)
            {
                if (realm.target <= level) continue;
                if (realm.chapter <= chapter && realm.min_level <= level)
                    visibleGoals.Insert(Math.Min(visibleGoals.Count, objective == null ? 1 : 2), realm);
                break;
            }
        }

        string CampaignProgress(MainTaskGoal row)
        {
            if (row.kind == "realm")
            {
                var first = row.realmStart;
                return $"{Math.Max(0, CampaignLevel - first + 1)}/{row.target - first + 1}";
            }
            if (row.kind == "deploy" || row.kind == "reinforce") return $"{DeployedCount}/{row.Slots}";
            if (row.kind != "chapter") return "0/1";
            var world = services.World;
            if (campaignStage != world.CurrentStageId || progressChapter != row.chapter || campaignProgress == null)
            {
                campaignStage = world.CurrentStageId;
                progressChapter = row.chapter;
                campaignProgress = "";
                if (row.chapter < world.CurrentChapterId)
                {
                    int count = WorldVisualCatalog.MainStageCount(row.chapter);
                    if (count > 0) campaignProgress = $"{count}/{count}";
                }
                else if (WorldVisualCatalog.TryGetMainStagePosition(campaignStage, out uint chapter, out int index)
                    && chapter + 1000 == row.chapter)
                {
                    int total = WorldVisualCatalog.MainStageCount(row.chapter);
                    if (total > 0) campaignProgress = $"{Math.Max(0,index - 1)}/{total}";
                }
            }
            return campaignProgress;
        }

        void EnsureCampaignTracker()
        {
            if (!mainTaskTracker.Mounted)
                ConfigureStoryOverlay(mainTaskTracker.Mount(GetDynamicUiRoot(), NavigateCampaign, FromRecruitToTeam));
            if (campaign != null) return;
            campaign = MainTaskGoal.Load();
            foreach (var goal in campaign)
            {
                if (goal.event_id > 0) goal.Event = services.GlobalEvents.Get(goal.event_id);
                if (goal.IsMain) mainGoals.Add(goal.id, goal);
                if (goal.kind == "chapter") chapterGoals.Add(goal.chapter, goal);
            }
            features = campaign.Where(r => r.IsFeature).ToArray();
            realmGoals = campaign.Where(r => r.kind == "realm").OrderBy(r => r.target).ToArray();
            var realms = JArray.Parse(ProjectX.Foundation.ResourceLoader.Load<TextAsset>("ProjectXData/Configs/jingjie_realm").text)
                .ToDictionary(x => x.Value<int>("last_jingjie_id"), x => x.Value<int>("first_jingjie_id"));
            foreach (var goal in realmGoals) goal.realmStart = realms[goal.target];
        }

        void TickMainTask()
        {
            var current = RefreshTaskTracker();
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (desktop != null)
                desktop.ShowTask(current, current == null ? null : CampaignProgress(current));
#endif
        }

        MainTaskGoal RefreshTaskTracker()
        {
            if (mainTaskTracker == null || services == null) return null;
            if (CurrentStoryStep > 0 && storySteps != null && storySteps.TryGetValue(CurrentStoryStep, out var equipmentStep)
                && equipmentStep.Value<int>("action_type") == 6 && heroEquipmentChangeView?.GameObject.activeInHierarchy == true
                && !IsErrorVisible && storyState.Value<bool>("started"))
            {
                EnsureCampaignTracker();
                uint uid = storyState.Value<uint>("equip_uid");
                var change = heroEquipmentChangeView.GameObject.transform;
                var item = change.GetComponentsInChildren<Button>(false)
                    .FirstOrDefault(b => b.name == "Btn_yangcheng" && b.transform.parent.name == "ChangeCandidate_" + uid);
                mainTaskTracker.Point(item ? item.gameObject : null, "穿戴刚获得的绿武器", false);
                return null;
            }
            bool main = services.UiStack.Current == mainView && mainView?.GameObject.activeInHierarchy == true && !shopHubOpen;
            // Modal gameplay screens and battles return before ResolveCampaign runs.
            if (!main || IsGameplayOpen || CampaignInCity || IsBattlePresentationActive) wasInCity = false;
            if (main && CampaignInCity && services.Network.IsConnected && !IsErrorVisible && !IsGameplayOpen)
            {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
                if (DesktopActive) { mainTaskTracker.Hide(); return null; }
#endif
                EnsureCampaignTracker();
                var world = services.World;
                uint id = world.SelectedChapterId != 0 ? world.SelectedChapterId : world.CurrentChapterId;
                if (battleGoal[0] == null || battleGoal[0].chapter != id)
                    battleGoal[0] = campaign.FirstOrDefault(r => r.kind == "chapter" && r.chapter == id);
                if (battleGoal[0] == null) { mainTaskTracker.Hide(); return null; }
                mainTaskTracker.Point(null, null, false, true);
                mainTaskTracker.ShowList(battleGoal, CampaignProgress, worldResultWaitingInCity ? "查看战斗结算" : "返回战斗");
                return null;
            }
            bool eligible = storyState != null && storyRole != 0 && (CurrentStoryStep == 0 || FirstChapterLesson || SecondLesson)
                && services.Player.IsLoaded && services.Network.IsConnected && mainView != null;
            if (!eligible || IsStoryDialogueOpen || IsErrorVisible || IsGameplayOpen || worldBattleInFlight ||
                IsBattlePresentationActive || WorldChainRunning || worldResultWaitingInCity ||
                worldChapterUnlockNoticeView?.GameObject.activeInHierarchy == true)
            {
                mainTaskTracker.Hide();
                return null;
            }
            EnsureCampaignTracker();
            uint chapter = FirstChapterLesson ? 1001u : SecondLesson ? 1002u : services.World.CurrentChapterId;
            if (chapter == 0 || (!FirstChapterLesson && !SecondLesson && services.World.MapType != 1))
            {
                mainTaskTracker.Hide();
                return null;
            }
            if (Time.unscaledTime >= nextCampaignCheck)
            {
                nextCampaignCheck = Time.unscaledTime + .15f;
                SyncCampaignSave();
                RefreshCampaignEvents(main);
                ResolveCampaign(chapter, main);
                if (campaignDirty) SyncCampaignSave();
                AdvanceFeatureVisit();
            }
            var row = objective;
            if (visibleGoals.Count == 0)
            {
                mainTaskTracker.Hide();
                return null;
            }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (DesktopActive)
            {
                mainTaskTracker.Hide();
                if (main && !DesktopBusy) return row;
                return null;
            }
#endif
            GameObject target = null;
            string tip = null;
            bool result = false;
            if (row != null && SecondLesson)
                PointToSecondLesson(row, main, ref target, ref tip, ref result);
            else if (requestedFeature != null)
                PointToFeature(requestedFeature, ref target, ref tip);
            mainTaskTracker.Point(target, tip, result, main);
            if (main) mainTaskTracker.ShowList(visibleGoals, CampaignProgress);
            return null;
        }

        void PointToSecondLesson(MainTaskGoal row, bool main, ref GameObject target, ref string tip, ref bool result)
        {
            if (main)
            {
                if (row.kind == "recruit") { target = mainView.FindNode(DrawPath); tip = "前往封神台，免费招募一名神将"; }
                else if (row.kind == "deploy") { target = mainView.FindNode(FormationPath); tip = "打开神将，让新伙伴上阵"; }
                else
                {
                    target = mainView.FindNode(WorldPath);
                    tip = "前往第二章·潜入朝歌";
                    if (target) BindStoryRequiredButton(target, CurrentStoryStep);
                }
                return;
            }
            if (IsDrawOpen && drawPresenter != null)
            {
                if (drawPresenter.IsResultVisible)
                {
                    result = drawPresenter.CampaignResultReady && DeployedCount < 2 &&
                        services.Draw.LastResult?.Rewards.Any(r => r.Type == 60002 && r.TransformItemId == 0) == true;
                    return;
                }
                if (drawPresenter.PreviewOpen) return;
                if (row.kind == "recruit" && CanRecruitCompanion)
                {
                    target = drawPresenter.FreeSingleButton;
                    tip = "点击免费单抽，招募一名伙伴";
                }
                else { target = drawPresenter.CampaignClose; tip = "返回主界面，继续主线"; }
                return;
            }
            if (IsWorldOpen && services.UiStack.Current == worldView)
            {
                if (row.kind != "chapter")
                {
                    target = FindStoryRequiredTarget("WorldMapNewLayer/ChapterNavigation/CloseBtn|DadituuiLayer/Title/CloseBtn");
                    tip = "先返回主界面，准备第二名神将";
                }
                else if (worldPresenter?.ShowingChallengeControls == true && services.World.SelectedChapterId == row.chapter)
                {
                    target = worldMapView.FindNode("bg/Button_1");
                    tip = "点击挑战，开始第二章";
                    if (target && target.activeInHierarchy) BindStoryRequiredButton(target, CurrentStoryStep);
                }
                else if (worldPresenter?.ShowingChapters == true)
                {
                    target = worldView.FindNode("Layer/chapterPage/btn_2");
                    tip = "选择第二章·潜入朝歌";
                }
                return;
            }
            if (!IsHeroOpen || heroPresenter == null) return;
            if (row.kind == "deploy" && !IsHeroEquipmentSurfaceVisible)
            {
                GuideDeployment(row, ref target, ref tip);
                return;
            }
            if (row.kind == "recruit" && !IsHeroEquipmentSurfaceVisible && heroPresenter.SelectedPosition != 2 &&
                heroDetailView?.GameObject.activeInHierarchy == true)
            {
                target = heroPresenter.FormationButton(2)?.gameObject;
                tip = "第二个阵位已开启，点击空位";
                return;
            }
            target = FindStoryRequiredTarget("OneLevelLayer/Panel_12/Title/CloseBtn");
            tip = row.kind == "recruit" ? "返回主界面，前往封神台招募" : "返回主界面，准备挑战第二章";
        }

        void GuideDeployment(MainTaskGoal row, ref GameObject target, ref string tip)
        {
            if (heroReplacementView?.GameObject.activeInHierarchy == true)
            {
                if (recruitCandidate && recruitCandidate.interactable && services.Heroes.TryGet(recruitCandidateId, out var h))
                {
                    target = recruitCandidate.gameObject;
                    tip = $"点击上阵，让{h.Name}加入队伍";
                }
                return;
            }
            int slot = NextFreeSlot(row.Slots);
            if (slot == 0 || heroDetailView?.GameObject.activeInHierarchy != true) return;
            if (heroPresenter.SelectedPosition == slot)
            {
                target = heroDetailView.FindNode("Layer/EquipUI/Bg/Panel_new/addnew");
                tip = "点击加号，选择上阵神将";
            }
            else
            {
                target = heroPresenter.FormationButton(slot)?.gameObject;
                tip = $"选择第{slot}个阵位";
            }
        }

        void FromRecruitToTeam()
        {
            if (!SecondLesson || !IsDrawOpen || drawPresenter?.CampaignResultReady != true) return;
            drawPresenter.CloseCampaignResult();
            if (HandleBack() && services.UiStack.Current == mainView) HandleFormationClick();
            nextCampaignCheck = 0;
        }

        void NavigateCampaign(MainTaskGoal row)
        {
            if (row == null || services.UiStack.Current != mainView || IsErrorVisible) return;
            if (CampaignInCity) { ResumeWorldBattleFromCity(); return; }
            if (BusyForGuide || !visibleGoals.Contains(row)) return;
            if (row.IsMain && (row != objective || !row.IsFeature && row != ChapterObjective(row.chapter)))
            { nextCampaignCheck = 0; return; }
            if (row.kind == "chapter" && services.World.CurrentChapterId > 0 && row.chapter > services.World.CurrentChapterId) return;
            if (row.IsFeature)
            {
                if (experienced.Contains(row.id) || !FeatureUnlocked(row, services.World.CurrentChapterId) ||
                    FeatureFinished(row) || !FeatureReady(row))
                { nextCampaignCheck = 0; return; }
                requestedFeature = row;
                featureDeadline = Time.unscaledTime + 8;
                featureHero = row.kind == "level" || row.kind == "star" || row.kind == "break" ? EligibleHero(row.kind).Id : 0;
            }
            Action action;
            if (row.kind == "chapter")
            {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
                if (DesktopActive)
                {
                    OpenDesktopCampaign(row.chapter);
                    return;
                }
#endif
                guideChapter = row.chapter;
                action = () =>
                {
                    if (SecondLesson) SendStoryClick(CurrentStoryStep);
                    HandleWorldClick();
                };
            }
            else if (row.kind == "recruit" || row.kind == "preview" || row.kind == "wish") action = HandleDrawClick;
            else if (row.kind == "realm") action = HandleJingJieClick;
            else if (row.kind == "level" || row.kind == "star" || row.kind == "break" ||
                     row.kind == "deploy" || row.kind == "reinforce" || row.kind == "wear") action = HandleFormationClick;
            else
            {
                requestedFeature = null;
                action = () => OpenCampaignFeature(row);
            }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (DesktopActive) { OpenDesktopPage(action); return; }
#endif
            action();
        }

        void OpenCampaignFeature(MainTaskGoal row)
        {
            switch (row.kind)
            {
                case "play": case "search": case "compose":
                    // Enter through the same hub as a manual selection. Answer and MoneyTree
                    // bind their panels to its shared frame, and Back must restore that frame.
                    HandleGameplayClick();
                    if (gameplayView != null && services.UiStack.Current == gameplayView)
                        HandleConfiguredFunctionRoute(row.function_id, "MainTask");
                    break;
                case "equip": case "relic":
                    uint candidate = EligibleEquipment(row);
                    if (candidate != 0)
                        BeginConfiguredCultivationRoute(row.kind == "equip" ? HeroEquipmentKind.Equipment : HeroEquipmentKind.FaBao,
                            CultivationMode(row), candidate);
                    break;
                case "visit":
                    switch (row.function_id)
                    {
                        case 15: HandleConfiguredFunctionRoute(15, "MainTask"); break;
                        case 1221: HandleMailClick(); break;
                        case 1110: InvokeLuaOrFail(onEquipmentBagClicked, "MainTask.Equipment"); break;
                        case 1050: RequestBagFromEntry(); break;
                        case 1090: ShowHeroBook(); break;
                        case 1170: HandleGameplayClick(); break;
                    }
                    break;
                case "alchemy" when row.event_id == 30107:
                    RequestBagFromEntry();
                    break;
                case "garden": case "spirit": case "alchemy": case "forge": case "library":
                    ShowDongFu();
                    ShowDongFuBuilding(row.kind == "garden" ? 0 : row.kind == "spirit" ? 1 :
                        row.kind == "alchemy" ? 2 : row.kind == "forge" ? 3 : 4);
                    break;
            }
        }

        void AdvanceFeatureVisit()
        {
            if (requestedFeature == null) return;
            if (featureDeadline == 0)
            {
                if (services.UiStack.Current == mainView) requestedFeature = null;
                return;
            }
            if (Time.unscaledTime > featureDeadline) { requestedFeature = null; return; }
            if (requestedFeature.kind == "preview" || requestedFeature.kind == "wish")
            {
                if (!IsDrawOpen || drawPresenter == null) return;
                int required = requestedFeature.kind == "wish" ? 5 : 2;
                if (!services.Draw.Pools.Any(p => p.Chapter >= required)) return;
                drawPresenter.OpenCampaignPreview(required == 5);
            }
            else
            {
                if (!IsHeroOpen || heroDetailView?.GameObject.activeInHierarchy != true || heroEntryRequestPending) return;
                if (requestedFeature.kind == "wear")
                {
                    var team = services.Formation.CombatHeroes;
                    int position = heroPresenter.SelectedPosition;
                    if (position <= 0 || position > team.Count || team[position - 1] <= 0)
                    {
                        position = 1;
                        while (position <= team.Count && team[position - 1] <= 0) position++;
                    }
                    uint candidate = AvailableFaBao;
                    if (position <= team.Count && candidate != 0 && !FeatureFinished(requestedFeature))
                        OpenHeroEquipmentSlot(position, 5, candidate);
                }
                else if (featureHero > 0)
                {
                    if (EligibleHero(requestedFeature.kind).Id != featureHero) { requestedFeature = null; return; }
                    ShowHeroCultivation(featureHero);
                    if (requestedFeature.kind != "level") heroCultivationPresenter.OpenCampaignPage(requestedFeature.kind == "star");
                }
            }
            featureDeadline = 0;
        }

        void PointToFeature(MainTaskGoal row, ref GameObject target, ref string tip)
        {
            if (featureDeadline != 0 || !IsHeroOpen) return;
            switch (row.kind)
            {
                case "reinforce": GuideDeployment(row, ref target, ref tip); return;
                case "wear":
                    if (heroEquipmentChangeView?.GameObject.activeInHierarchy == true)
                    {
                        var button = heroEquipmentPresenter.GetChangeCandidateAction(AvailableFaBao);
                        if (button && button.isActiveAndEnabled && button.interactable) target = button.gameObject;
                        tip = "点击穿戴，为上阵神将装备法宝";
                    }
                    return;
                case "break": target = heroBreakView?.FindNode("Layer/shenjiangInfoUI/Info/tupo/btn_shengji"); break;
                case "star": target = heroStarUpView?.FindNode("Layer/yingxiongshengxingUI/Info/cailiao/Btn_shengxing"); break;
            }
            tip = row.goal;
        }
    }
}
