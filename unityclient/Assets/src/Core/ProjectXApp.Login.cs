using System;
using System.Collections;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ProjectX.Data;
using ProjectX.Diagnostics;
using ProjectX.Foundation;
using ProjectX.Network;
using ProjectX.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        private bool intentionalLoginTransitionDisconnect;
        private Task singlePlayerSaveTask = Task.CompletedTask;
        private Task singlePlayerStopTask = Task.CompletedTask;
        private bool applicationDestroyed;
        private bool exitRequested;
        private bool quitAfterShutdown;
        private int singlePlayerPreparationVersion;
        private Task slotPreparationTask;
        private bool roleSubmitRequested;

#if UNITY_EDITOR
        private const string DebugGameplayKey = "ProjectX.PlayWithDebugGameplay";
        public static bool UseDebugGameplay
        {
            get => Application.isBatchMode || UnityEditor.SessionState.GetBool(DebugGameplayKey, false);
            set => UnityEditor.SessionState.SetBool(DebugGameplayKey, value);
        }
#endif

        private void HandleRoleCreateClick()
        {
            if (roleSubmitRequested || !IsRoleCreateVisible) return;
            roleSubmitRequested = true;
            loginPresenter.SetRoleSubmissionPending(true);
            if (!openingSaveSlot) InvokeLuaOrFail(onRoleCreateClicked, "Login.OnRoleCreateClicked");
        }

        private void HandleRoleRandomClick()
        {
            if (!openingSaveSlot && !roleSubmitRequested)
                InvokeLuaOrFail(onRoleRandomClicked, "Login.OnRoleRandomClicked");
        }

        private void ReturnFromRoleCreate()
        {
            DisconnectForLoginTransition();
            CloseGameplaySession();
            ShowLoginUi();
            BindLoginClick(false);
        }

        private void DisconnectForLoginTransition()
        {
            ClearAlchemyCache();
            intentionalLoginTransitionDisconnect = true;
            try { services.Network.Disconnect(); }
            finally { intentionalLoginTransitionDisconnect = false; }
        }

        private void HandleNetworkState(NetworkState state)
        {
            if (applicationDestroyed || exitRequested) return;
            SetStatus($"Network: {state}");
        }

        private void HandleDisconnected(string reason)
        {
            if (applicationDestroyed) return;
            if (CurrentAppState == AppState.Disconnected) return;
            bool preserveBagForScenario = false;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            preserveBagForScenario = HasCommandLineFlag("-projectXBagG4Validation") && IsBagOpen;
#endif
            services.ProtocolRegistry.ClearPending();
            ResetBattlePlaybackStateAfterDisconnect();
            disconnectReason = reason;
            services.State.Change(AppState.Disconnected, reason);
            SetStatus($"Disconnected: {reason}");
            try { CallLua(onDisconnected, "Network.OnDisconnected", reason); }
            catch (Exception exception) { Fail(exception.Message); }
            deferredHeroSelection = 0;
            services.Heroes.Clear();
            services.Formation.Clear();
            if (!preserveBagForScenario)
            {
                services.Bag.Clear();
                bagFlowPresenter?.CloseAll();
            }
            services.Shop.Clear();
            shopPresenter?.ResetTransientState();
            services.GameplayShops.Clear();
            gameplayShopsPresenter?.ResetTransientState();
            services.World.Clear();
            services.FengShenStory.SetDisconnected();
            pendingFengShenRewards.Clear();
            deferredFengShenRewardPush = false;
            fengShenStoryPresenter?.CloseLevelPopup();
            fengShenStoryPresenter?.CloseModal();
            if (IsWorldOpen) services.UiStack.Pop();
            worldView?.SetVisible(false);
            worldStageView?.SetVisible(false);
            worldMapView?.SetVisible(false);
            worldBattleResultView?.SetVisible(false);
            worldBattleStatisticsView?.SetVisible(false);
            errorPresenter?.Hide();
            rewardPresenter?.Hide();
            if (IsShopOpen) services.UiStack.Pop();
            shopView?.SetVisible(false);
            soulShopView?.SetVisible(false);
            multiShopView?.SetVisible(false);
            if (!preserveBagForScenario)
            {
                SetOneLevelFrameVisible(false);
                bagView?.SetVisible(false);
            }
            services.HeroEquipment.Clear();
            services.FaBao.Clear();
            services.EnhanceMasters.Clear();
            activeHeroCultivationId = 0;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            heroG4ControlValidationRunning = false;
#endif
            pendingHeroEquipmentPosition = 0;
            heroEquipmentOpenedFromHeroDetails = false;
            heroReplacementOpenedFromHeroHub = false;
            heroReplacementOpenedFromFormationPopup = false;
            pendingFunctionCultivationMode = -1;
            formationPopupView?.SetVisible(false);
            heroReplacementView?.SetVisible(false);
            heroCultivationView?.SetVisible(false);
            heroAttributesView?.SetVisible(false);
            if (!intentionalLoginTransitionDisconnect && activeGameplay != null && !exitRequested)
                HandleGameplayFailure(reason);
        }

        public void ReturnToLogin()
        {
            ResetBattlePlaybackStateAfterDisconnect();
            DisconnectForLoginTransition();
            CloseGameplaySession();
            mainHudPresenter?.Dispose();
            mainHudPresenter = null;
            mainTaskTracker?.Dispose();
            mainTaskTracker = null;
            services.Tasks.Clear();
            services.Player.Clear();
            services.Currencies.Clear();
            services.Bag.Clear();
            bagFlowPresenter?.CloseAll();
            services.Rewards.Clear();
            services.Mails.Clear();
            services.Shop.Clear();
            shopPresenter?.ResetTransientState();
            RestoreShopFramePanel();
            errorPresenter?.Hide();
            services.Friends.Clear();
            services.Heroes.Clear();
            services.Formation.Clear();
            services.HeroEquipment.Clear();
            services.FaBao.Clear();
            services.EnhanceMasters.Clear();
            activeHeroCultivationId = 0;
            pendingHeroEquipmentPosition = 0;
            heroEquipmentOpenedFromHeroDetails = false;
            heroEquipmentOpenedFromEnhanceMaster = false;
            heroReplacementOpenedFromHeroHub = false;
            heroReplacementOpenedFromFormationPopup = false;
            pendingFunctionCultivationMode = -1;
            pendingHeroEquipment.Clear();
            pendingFaBao.Clear();
            pendingCultivation.Clear();
            services.World.Clear();
            pendingFengShenRewards.Clear();
            deferredFengShenRewardPush = false;
            fengShenStoryPresenter?.CloseModal();
            services.Welfare.Clear();
            services.Activity.Clear();
            services.Draw.Clear();
            services.ServerTime.Reset();
            loadingPresenter?.Clear();
            toastPresenter?.Clear();
            rewardPresenter?.Hide();
            ShowLoginUi();
            BindLoginClick(false);
        }

        public void InitializePlayer(uint roleId, string name, int sex, int model, int head, int level,
            double experience, double power, int money, int premium, int boundPremium,
            uint potential, uint soul, int packageCapacity, uint guildContribution, bool createdRole)
        {
            loginCreatedRole = createdRole;
            services.Player.Initialize(roleId, name, unchecked((byte)sex), unchecked((byte)model),
                unchecked((byte)head), unchecked((ushort)level), checked((ulong)experience),
                checked((ulong)power), potential, soul, unchecked((ushort)packageCapacity));
            if(services.JingJie.HasAuthoritativeState)
                services.Player.ApplyCultivation(checked((ushort)services.JingJie.CurrentId),services.JingJie.Experience,services.JingJie.Power);
            services.Currencies.Initialize(money, premium, boundPremium, soul, guildContribution);
            if (activeSaveSlotId > 0)
            {
                singlePlayerSaves.UpdatePlayer(activeSaveSlotId, roleId, name, model, services.Player.Level, services.Player.Power);
                if (singlePlayerSaves.ActiveSlotId != activeSaveSlotId)
                    singlePlayerSaves.BeginSession(activeSaveSlotId);
                singlePlayerSaves.BindBattleHistory(activeSaveSlotId, roleId);
            }
            services.Mails.ConfigureAccount(roleId, activeSaveSlotId > 0 ? singlePlayerSaves : null);
        }

        public void ShowLoginUi()
        {
            loginView = services.UiAssets.GetUnityOrCreate("loginLayer");
            loginBackgroundView = services.UiAssets.GetUnityOrCreate("LoginBgLayer");
            roleCreateView = services.UiAssets.GetUnityOrCreate("RoleCreateLayer");
            services.UiStack.Clear();
            loginBackgroundView?.SetVisible(true);
            loginView?.SetVisible(true);
            loginBackgroundView?.GameObject.transform.SetAsFirstSibling();
            loginView?.GameObject.transform.SetAsLastSibling();
            roleCreateView?.SetVisible(false);
            noticeView?.SetVisible(false);
            mainView?.SetVisible(false);
            mainCloudView?.SetVisible(false);
            bagView?.SetVisible(false);
            SetOneLevelFrameVisible(false);
            bagInputView?.SetVisible(false);
            bagFlowInputView?.SetVisible(false);
            bagPopupFrameView?.SetVisible(false);
            bagGiftView?.SetVisible(false);
            bagSourceView?.SetVisible(false);
            bagEquipmentInfoView?.SetVisible(false);
            settingsView?.SetVisible(false);
            taskBackgroundView?.SetVisible(false);
            taskView?.SetVisible(false);
            staminaClaimView?.SetVisible(false);
            resourceRecoveryView?.SetVisible(false);
            errorView?.SetVisible(false);
            loadingView?.SetVisible(false);
            SetOneLevelFrameVisible(false);
            heroListView?.SetVisible(false);
            heroDetailView?.SetVisible(false);
            heroBagView?.SetVisible(false);
            heroBookView?.SetVisible(false);
            heroRecycleView?.SetVisible(false);
            heroReplacementView?.SetVisible(false);
            heroCultivationView?.SetVisible(false);
            heroLevelUpView?.SetVisible(false);
            heroEnhanceMasterView?.SetVisible(false);
            heroAttributesView?.SetVisible(false);
            heroItemSourceView?.SetVisible(false);
            heroEquipmentListView?.SetVisible(false);
            heroEquipmentDetailView?.SetVisible(false);
            heroEquipmentChangeView?.SetVisible(false);
            heroEquipmentCultivateView?.SetVisible(false);
            heroEquipmentStrengthView?.SetVisible(false);
            heroEquipmentRefineView?.SetVisible(false);
            heroEquipmentAwakenView?.SetVisible(false);
            heroEquipmentDivineView?.SetVisible(false);
            heroEquipmentFragmentView?.SetVisible(false);
            heroEquipmentAutoRefineView?.SetVisible(false);
            heroEquipmentExchangeView?.SetVisible(false);
            heroEquipmentAutoStarView?.SetVisible(false);
            heroEquipmentAutoDivineView?.SetVisible(false);
            heroEquipmentDivineEffectView?.SetVisible(false);
            mailView?.SetVisible(false);
            shopView?.SetVisible(false);
            RestoreShopFramePanel();
            friendView?.SetVisible(false);
            chatMiniView?.SetVisible(false);
            chatView?.SetVisible(false);
            oldMemoryPresenter?.Hide();
            if (loginView == null) { Fail("Login UI catalog entry 'loginLayer' could not be loaded."); return; }
            if (loginBackgroundView == null) { Fail("Login UI catalog entry 'LoginBgLayer' could not be loaded."); return; }
            // Account switching must restore an actual stack root. Leaving the
            // stack empty only happened to work for the first launch, and let a
            // deferred module callback hide the login layer during Draw G4.
            services.UiStack.SetRoot(loginView);
            if (loginPresenter == null)
            {
                loginPresenter = new LoginPresenter(loginBackgroundView, loginView, roleCreateView);
                StartCoroutine(loginPresenter.WarmRolePreview());
            }
            loginPresenter.ShowSinglePlayerTitle();
            EnsureErrorPresenter();
            EnsureCommonPresenters();
            services.State.Change(AppState.Login, "Login UI shown");
            SetStatus("Single-player title ready.");
        }

        public void BindLoginClick(bool autoInvoke)
        {
            loginPresenter.BindSinglePlayerControls(StartNewSinglePlayerGame,
                () => ShowSinglePlayerSaves(SinglePlayerSaveMenuMode.Continue),
                ShowTitleSettings, ExitApplication);
        }

        private void StartNewSinglePlayerGame()
        {
            try
            {
                int slotId = singlePlayerSaves.FindEmptySlot();
                if (slotId > 0)
                    BeginSinglePlayerSlot(slotId, true);
                else
                    ShowTitleConfirmation("存档已满", "没有空余存档，是否选择一个已有存档重新开始？",
                        () => ShowSinglePlayerSaves(SinglePlayerSaveMenuMode.NewGame));
            }
            catch (Exception exception)
            {
                ShowLoginError("新游戏启动失败：" + exception.Message);
            }
        }

        private void ShowSinglePlayerSaves(SinglePlayerSaveMenuMode mode)
        {
            try
            {
                if (mode == SinglePlayerSaveMenuMode.SaveCurrent
                    && (activeSaveSlotId <= 0 || !services.Player.IsLoaded))
                    throw new InvalidOperationException("当前尚未进入可保存的单机游戏。");
                EnsureOldMemoryPresenter();
                oldMemoryPresenter.Show(mode);
                if (services.UiStack.Current != oldMemoryView)
                    services.UiStack.Push(oldMemoryView);
                if (mode == SinglePlayerSaveMenuMode.SaveCurrent)
                    SetOneLevelFrameVisible(false);
                SetStatus(mode == SinglePlayerSaveMenuMode.NewGame
                    ? "New single-player role slot selection active."
                    : mode == SinglePlayerSaveMenuMode.SaveCurrent
                        ? "In-game save slot selection active."
                        : "Existing single-player role slot selection active.");
            }
            catch (Exception exception) { ShowLoginError("存档列表打开失败：" + exception.Message); }
        }

        private void EnsureOldMemoryPresenter()
        {
            if (oldMemoryPresenter != null) return;
            oldMemoryView = services.UiAssets.GetUnityOrCreate("OldMemoryLayer");
            if (oldMemoryView == null)
                throw new InvalidOperationException("Generated/OldMemoryLayer was not registered.");
            oldMemoryPresenter = new OldMemoryPresenter(oldMemoryView, singlePlayerSaves, services.Resources,
                (id, startNew) => BeginSinglePlayerSlot(id, startNew, overwriteConfirmed: startNew),
                SaveCurrentSinglePlayerSlot, CloseOldMemoryMenu,
                ShowTitleConfirmation, ShowLoginError, SetStatus);
        }

        private void CloseOldMemoryMenu()
        {
            if (oldMemoryPresenter?.IsSaving == true) return;
            SinglePlayerSaveMenuMode mode = oldMemoryPresenter?.Mode ?? SinglePlayerSaveMenuMode.Continue;
            oldMemoryPresenter?.Hide();
            if (services?.UiStack.Current == oldMemoryView) services.UiStack.Pop();
            if (mode == SinglePlayerSaveMenuMode.SaveCurrent && settingsView != null
                && services?.UiStack.Current == settingsView)
                SetOneLevelFrameVisible(true);
            SetStatus(mode == SinglePlayerSaveMenuMode.SaveCurrent
                ? "System settings active."
                : "Single-player title ready.");
        }

        private Task SaveCurrentSinglePlayerSlot(int targetSlotId)
        {
            if (applicationDestroyed || exitRequested || !singlePlayerSaveTask.IsCompleted
                || !singlePlayerStopTask.IsCompleted)
                throw new InvalidOperationException("存档保存或关闭正在进行，请稍候。");
            singlePlayerSaveTask = SaveCurrentSinglePlayerSlotAsync(targetSlotId);
            return singlePlayerSaveTask;
        }

        private async Task SaveCurrentSinglePlayerSlotAsync(int targetSlotId)
        {
            if (activeSaveSlotId <= 0 || singlePlayerSaves?.ActiveSlotId != activeSaveSlotId
                || activeGameplay?.Ready.Status != TaskStatus.RanToCompletion || !services.Player.IsLoaded)
                throw new InvalidOperationException("当前游戏尚未进入可保存状态。");

            GameplaySession supervisor = activeGameplay;
            SinglePlayerSaveService saves = singlePlayerSaves;
            int sourceSlotId = activeSaveSlotId;
            uint roleId = services.Player.RoleId;
            string roleName = services.Player.Name;
            int model = services.Player.Model;
            int level = services.Player.Level;
            ulong power = services.Player.Power;
            string stagingPath = saves.CreateSnapshotStagingPath(targetSlotId);
            try
            {
                await supervisor.SaveAs(stagingPath);
                if (targetSlotId == sourceSlotId)
                {
                    saves.DiscardSnapshotStaging(stagingPath);
                    saves.UpdatePlayer(sourceSlotId, roleId, roleName, model, level, power);
                }
                else
                {
                    saves.CommitCurrentSnapshot(sourceSlotId, targetSlotId, stagingPath,
                        roleId, roleName, model, level, power);
                }
                if (this && !applicationDestroyed && !exitRequested && activeGameplay == supervisor)
                    SetStatus($"当前进度已保存到存档 {targetSlotId:00}。");
            }
            catch (Exception exception)
            {
                try { saves.DiscardSnapshotStaging(stagingPath); }
                catch { }
                ClientLog.Error("SinglePlayer", "Save current snapshot failed", exception.Message);
                throw new InvalidOperationException("保存当前进度失败，请重试。", exception);
            }
        }

        private void ShowTitleConfirmation(string heading, string detail, Action confirmed)
        {
            EnsureErrorPresenter();
            errorPresenter.ShowConfirmation(heading, detail, confirmed);
        }

        private void BeginSinglePlayerSlot(int slotId, bool startNew, bool overwriteConfirmed = false)
        {
            if (openingSaveSlot || applicationDestroyed || exitRequested || !singlePlayerSaveTask.IsCompleted
                || activeGameplay != null) return;
            openingSaveSlot = true;
            int version = ++singlePlayerPreparationVersion;
            try
            {
                oldMemoryPresenter?.Hide();
                if (startNew)
                    ShowRoleCreateUi();
                else
                {
                    Canvas canvas = FindObjectOfType<Canvas>();
                    if (canvas == null) throw new InvalidOperationException("启动界面不存在，无法读取存档。");
                    loginView.SetVisible(false);
                    ShowSlotPreparation(canvas);
                }
                StartCoroutine(PrepareSinglePlayerSlotThenLogin(slotId, startNew, overwriteConfirmed, version));
            }
            catch (Exception error) { FailSlotPreparation(error); }
        }

        private bool IsPreparingSlot(int version) => this && !applicationDestroyed && !exitRequested
            && version == singlePlayerPreparationVersion;

        private IEnumerator PrepareSinglePlayerSlotThenLogin(int slotId, bool startNew, bool overwriteConfirmed, int version)
        {
            // Present the interactive form (or load screen) before touching any slot data.
            yield return null;
            while (IsPreparingSlot(version) && !singlePlayerStopTask.IsCompleted) yield return null;
            if (!IsPreparingSlot(version)) yield break;

            SinglePlayerSaveService saves = singlePlayerSaves;
            var preparation = Task.Run(() => saves.PrepareForPlay(slotId, startNew, overwriteConfirmed));
            slotPreparationTask = preparation;
            yield return null;
            while (IsPreparingSlot(version) && !preparation.IsCompleted) yield return null;
            if (!IsPreparingSlot(version)) yield break;
            slotPreparationTask = null;
            try
            {
                SinglePlayerSaveSlot slot = preparation.GetAwaiter().GetResult();
                services.Config.LocalUserId = slot.Metadata.localUserId;
                activeSaveSlotId = slotId;
                string repo = Directory.GetParent(Application.dataPath).Parent.FullName;
                string root = Application.isEditor
                    ? Path.Combine(repo, "unityserver")
                    : Path.Combine(Application.streamingAssetsPath, "ProjectXGameplay");
#if UNITY_EDITOR
                string runtime = UseDebugGameplay
                    ? Path.Combine(repo, ".local", "gameplay-build", "Debug")
                    : Path.Combine(repo, ".local", "unity-steam-gameplay-build", "Release");
#else
                string runtime = root;
#endif
                string schema = Path.Combine(root, Application.isEditor ? "sql/sqlite" : "sqlite", "001_initial_schema.sql");
                activeGameplay = new GameplaySession(Path.Combine(runtime, "ProjectXGameplay.dll"),
                    Path.Combine(root, "config"), slot.DatabasePath, schema, services.Config.LocalUserId, slot.Metadata.roleId, startNew,
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
                    trackAchievements: OfflineCheckRoot() == null);
#else
                    trackAchievements: true);
#endif
            }
            catch (Exception error)
            {
                FailSlotPreparation(error);
                yield break;
            }

            GameplaySession opening = activeGameplay;
            StartCoroutine(WarmMainUi(version, startNew));
            while (IsPreparingSlot(version) && !opening.Ready.IsCompleted) yield return null;
            if (!IsPreparingSlot(version) || activeGameplay != opening) yield break;
            if (opening.Ready.IsFaulted || opening.Failure != null)
            {
                FailSlotPreparation(opening.Ready.Exception?.GetBaseException() ?? opening.Failure);
                yield break;
            }
            startupPresenter?.Dispose();
            startupPresenter = null;
            try
            {
                services.Network.Attach(opening);
                services.State.Change(AppState.LoadingRole, "读取本地角色");
                CallLua(onConnected, "Login.OpenSlot", opening.Ready.Result);
                openingSaveSlot = false;
                if (startNew && roleSubmitRequested)
                    CallLua(onRoleCreateClicked, "Login.OnRoleCreateClicked");
            }
            catch (Exception error) { HandleGameplayFailure(error.Message); }
        }

        private void FailSlotPreparation(Exception error)
        {
            ClientLog.Error("SinglePlayer", "Save preparation failed", error.Message);
            startupPresenter?.Dispose();
            startupPresenter = null;
            ReturnFromRoleCreate();
            ShowLoginError("存档准备失败，请重试。");
        }

        private void ShowTitleSettings()
        {
            try
            {
                EnsureSettingsPresenter();
                oldMemoryPresenter?.Hide();
                HideOneLevelChildPagesForSettings();
                SetOneLevelFrameVisible(true);
                settingsView.SetVisible(true);
                settingsView.GameObject.transform.SetAsLastSibling();
                settingsPresenter.RefreshForTitle();
                if (services.UiStack.Current != settingsView) services.UiStack.Push(settingsView);
                SetStatus("Title settings active.");
            }
            catch (Exception exception) { ShowLoginError("设置打开失败：" + exception.Message); }
        }

        private void CloseGameplaySession()
        {
            singlePlayerPreparationVersion++;
            openingSaveSlot = false;
            roleSubmitRequested = false;
            if (!singlePlayerStopTask.IsCompleted) return;
            GameplaySession supervisor = activeGameplay;
            SteamAchievements.Observe(supervisor?.TakeAchievementFacts());
            activeGameplay = null;
            activeSaveSlotId = 0;
            // A quick Back can precede completion of the draft write. Discard it only
            // after the writer has finished, before another attempt can own the slot.
            singlePlayerStopTask = CloseGameplaySessionAsync(supervisor, singlePlayerSaves,
                slotPreparationTask ?? singlePlayerSaveTask);
            slotPreparationTask = null;
        }

        private static async Task CloseGameplaySessionAsync(GameplaySession supervisor,
            SinglePlayerSaveService saves, Task pendingSave)
        {
            // Accepted saves finish their existing staging/commit transaction before shutdown.
            try { await pendingSave; }
            catch (Exception exception) { ClientLog.Error("SinglePlayer", "待完成的保存失败，继续关闭会话。", exception.ToString()); }
            Exception[] errors = CleanupSequence.Run(() => saves?.CompleteSession());
            try
            {
                if (supervisor != null) await supervisor.CloseAsync();
                saves?.DiscardPendingCreation();
            }
            catch (Exception exception) { ClientLog.Error("SinglePlayer", "存档关闭失败。", exception.ToString()); }
            foreach (Exception error in errors)
                ClientLog.Error("SinglePlayer", "结束存档会话时发生错误，已继续执行清理。", error.ToString());
        }

        private async void ExitApplication()
        {
            if (exitRequested) return;
            exitRequested = true;
            if (services != null) DisconnectForLoginTransition();
            CloseGameplaySession();
            await singlePlayerStopTask;
            // Even an already-finished shutdown must return from wantsToQuit before requesting quit again.
            await Task.Yield();
            if (!this || applicationDestroyed) return;
            quitAfterShutdown = true;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private bool WaitForSinglePlayerShutdownBeforeQuit()
        {
            if (quitAfterShutdown || applicationDestroyed) return true;
            ExitApplication();
            return false;
        }

        public void ShowRoleCreateUi()
        {
            loginPresenter?.ShowRoleCreate(HandleRoleCreateClick, HandleRoleRandomClick,
                ReturnFromRoleCreate, ShowLoginError, false);
            services.State.Change(AppState.Login, "Role creation UI shown");
            SetStatus("Role creation UI ready.");
        }

        public void BindRoleCreateClick(bool autoInvoke)
        {
            try
            {
                // Lua opens the now-ready slot. Never reset an already-edited form.
                if (!IsRoleCreateVisible) ShowRoleCreateUi();
                if (autoInvoke && loginPresenter != null)
                {
                    loginPresenter.SetRoleName($"T{GetLocalUserId() % 100000:D5}");
                    loginPresenter.InvokeRoleCreate();
                }
            }
            catch (Exception exception) { Fail(exception.Message); }
        }

        public void ApplyRoleNameCandidates(string first, string second, string third)
        {
            loginPresenter?.ApplyRandomNames(new[] { first, second, third });
        }

        public void ShowLoginError(string detail)
        {
            if (roleSubmitRequested && IsRoleCreateVisible)
            {
                roleSubmitRequested = false;
                loginPresenter.SetRoleSubmissionPending(false);
            }
            EnsureErrorPresenter();
            errorPresenter?.Show("提示", string.IsNullOrWhiteSpace(detail) ? "无法读取角色" : detail);
            SetStatus("Login error: " + (detail ?? string.Empty));
        }

    }
}
