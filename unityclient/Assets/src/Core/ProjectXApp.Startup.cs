using System;
using System.IO;
using System.Linq;
using ProjectX.Data;
using ProjectX.Diagnostics;
using ProjectX.Foundation;
using ProjectX.Network;
using ProjectX.UI;
using UnityEngine;
using XLua;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public bool IsSnapshotContextReady => services != null && !services.IsDisposed;
        public string AppStateName => services?.AppStateName ?? string.Empty;
        public uint LocalUserId => services != null ? services.LocalUserId : 0;
        public uint PlayerRoleId => services != null ? services.PlayerRoleId : 0;
        public string PlayerName => services?.PlayerName ?? string.Empty;
        public bool IsNetworkDisconnectedOrFaulted => services != null && services.IsNetworkDisconnectedOrFaulted;

        public event Action<ProtocolPacketTrace> PacketObserved
        {
            add { if (services != null) services.PacketObserved += value; }
            remove { if (services != null) services.PacketObserved -= value; }
        }
#endif

        private RectTransform uiViewport;

        private Transform ResolveUiViewport(Canvas canvas)
        {
            if (uiViewport != null && uiViewport.parent == canvas.transform) return uiViewport;
            var scaler = canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
            if (scaler == null || scaler.uiScaleMode != UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize)
                return canvas.transform;

            // Imported screens use both bottom-left and stretch anchors. Give them
            // the same design rectangle, even when the window changes aspect.
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;
            // The centered UI doesn't cover the camera in the letterbox margins.
            var backdrop = new GameObject("ViewportBackdrop", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            var backdropRect = (RectTransform)backdrop.transform;
            backdropRect.SetParent(canvas.transform, false);
            backdropRect.SetAsFirstSibling();
            backdropRect.anchorMin = Vector2.zero;
            backdropRect.anchorMax = Vector2.one;
            backdropRect.sizeDelta = Vector2.zero;
            var fill = backdrop.GetComponent<UnityEngine.UI.Image>();
            fill.color = Color.black;
            fill.raycastTarget = false;
            var viewport = new GameObject("GameViewport", typeof(RectTransform), typeof(UnityEngine.UI.RectMask2D));
            uiViewport = viewport.GetComponent<RectTransform>();
            uiViewport.SetParent(canvas.transform, false);
            uiViewport.anchorMin = uiViewport.anchorMax = uiViewport.pivot = Vector2.one * .5f;
            uiViewport.sizeDelta = scaler.referenceResolution;
            uiViewport.anchoredPosition = Vector2.zero;
            return uiViewport;
        }

        private void InitializeApplication(AppLaunchOptions launchOptions)
        {
            Application.wantsToQuit += WaitForSinglePlayerShutdownBeforeQuit;
            try
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas == null) throw new InvalidOperationException("Startup Canvas was not found.");
                services = new GameServices(this, launchOptions, ResolveUiViewport(canvas));
                // Keep every shared FirstClassBg/GoldCheck consumer synchronized while it remains open.
                services.Currencies.Changed += RefreshSharedCurrencyHeaders;
                InitializePlayerRedDots();
                InitializeHeroRedDots();
                InitializeEquipmentRedDots();
                InitializeDrawRedDots();
                InitializeWorldRedDots();
                InitializeGameplayRedDots();
                InitializeDongFuRedDots();
                services.Network.StateChanged += HandleNetworkState;
                services.Network.Disconnected += HandleDisconnected;
                services.Protocols.Register(88, HandleGameNoticeResponse);
                services.Protocols.UnhandledPacket += DispatchToLua;
                services.ProtocolRegistry.RequestTimedOut += HandleRequestTimeout;
                services.Lua.ExecuteResource("Lua/Bootstrap", "Bootstrap.lua");
                onConnected = services.Lua.GetFunction("OnConnected");
                onDisconnected = services.Lua.GetFunction("OnDisconnected");
                onPacket = services.Lua.GetFunction("OnPacket");
                onLoginClicked = services.Lua.GetFunction("OnLoginClicked");
                onRoleCreateClicked = services.Lua.GetFunction("OnRoleCreateClicked");
                onRoleRandomClicked = services.Lua.GetFunction("OnRoleRandomClicked");
                onBagClicked = services.Lua.GetFunction("OnBagClicked");
                onBagRedDotRefresh = services.Lua.GetFunction("OnBagRedDotRefresh");
                onBagUseClicked = services.Lua.GetFunction("OnBagUseClicked");
                onSettingsClicked = services.Lua.GetFunction("OnSettingsClicked");
                onTaskClicked = services.Lua.GetFunction("OnTaskClicked");
                onTaskClaimClicked = services.Lua.GetFunction("OnTaskClaimClicked");
                onXunBaoTaskClicked = services.Lua.GetFunction("OnXunBaoTaskClicked");
                onHeroClicked = services.Lua.GetFunction("OnHeroClicked");
                onHeroSelected = services.Lua.GetFunction("OnHeroSelected");
                onHeroLevelUp = services.Lua.GetFunction("OnHeroLevelUp");
                onHeroAutoLevelUp = services.Lua.GetFunction("OnHeroAutoLevelUp");
                onHeroBreakUp = services.Lua.GetFunction("OnHeroBreakUp");
                onHeroCultivate = services.Lua.GetFunction("OnHeroCultivate");
                onHeroStarUp = services.Lua.GetFunction("OnHeroStarUp");
                onHeroCultivationActivate = services.Lua.GetFunction("OnHeroCultivationActivate");
                onHeroCompose = services.Lua.GetFunction("OnHeroCompose");
                onHeroRedDotRefresh = services.Lua.GetFunction("OnHeroRedDotRefresh");
                onHeroRebirthPreview = services.Lua.GetFunction("OnHeroRebirthPreview");
                onHeroRebirthConfirm = services.Lua.GetFunction("OnHeroRebirthConfirm");
                onHeroBookOpened = services.Lua.GetFunction("OnHeroBookOpened");
                onHeroBookRedDotRefresh = services.Lua.GetFunction("OnHeroBookRedDotRefresh");
                onHeroBookUpgrade = services.Lua.GetFunction("OnHeroBookUpgrade");
                onFormationMove = services.Lua.GetFunction("OnFormationMove");
                onFormationSwap = services.Lua.GetFunction("OnFormationSwap");
                onFormationUpgrade = services.Lua.GetFunction("OnFormationUpgrade");
                onFormationUse = services.Lua.GetFunction("OnFormationUse");
                onHeroEquipmentWear = services.Lua.GetFunction("OnHeroEquipmentWear");
                onEquipmentBagClicked = services.Lua.GetFunction("OnEquipmentBagClicked");
                onFaBaoBagClicked = services.Lua.GetFunction("OnFaBaoBagClicked");
                onHeroEquipmentTakeOff = services.Lua.GetFunction("OnHeroEquipmentTakeOff");
                onHeroEquipmentAffixLock = services.Lua.GetFunction("OnHeroEquipmentAffixLock");
                onHeroEquipmentAffixReroll = services.Lua.GetFunction("OnHeroEquipmentAffixReroll");
                onHeroBuildQuery = services.Lua.GetFunction("OnHeroBuildQuery");
                onTeamPlan = services.Lua.GetFunction("OnTeamPlan");
                onHeroBuildSave = services.Lua.GetFunction("OnHeroBuildSave");
                onHeroEquipmentStrength = services.Lua.GetFunction("OnHeroEquipmentStrength");
                onHeroEquipmentStrengthAll = services.Lua.GetFunction("OnHeroEquipmentStrengthAll");
                onHeroEquipmentRefine = services.Lua.GetFunction("OnHeroEquipmentRefine");
                onHeroEquipmentAutoRefine = services.Lua.GetFunction("OnHeroEquipmentAutoRefine");
                onHeroEquipmentAwaken = services.Lua.GetFunction("OnHeroEquipmentAwaken");
                onHeroEquipmentDivine = services.Lua.GetFunction("OnHeroEquipmentDivine");
                onHeroEquipmentCompose = services.Lua.GetFunction("OnHeroEquipmentCompose");
                onFaBaoWear = services.Lua.GetFunction("OnFaBaoWear");
                onFaBaoTakeOff = services.Lua.GetFunction("OnFaBaoTakeOff");
                onFaBaoStrength = services.Lua.GetFunction("OnFaBaoStrength");
                onFaBaoRefine = services.Lua.GetFunction("OnFaBaoRefine");
                onEnhanceMasterOpened = services.Lua.GetFunction("OnEnhanceMasterOpened");
                onMailClicked = services.Lua.GetFunction("OnMailClicked");
                onMailBackgroundRefresh = services.Lua.GetFunction("OnMailRedDotRefresh");
                onMailClaimClicked = services.Lua.GetFunction("OnMailClaimClicked");
                onMailReadClicked = services.Lua.GetFunction("OnMailReadClicked");
                onMailDeleteClicked = services.Lua.GetFunction("OnMailDeleteClicked");
                onMailClaimAllClicked = services.Lua.GetFunction("OnMailClaimAllClicked");
                onMailDeleteAllClicked = services.Lua.GetFunction("OnMailDeleteAllClicked");
                onMailValidationClaim = services.Lua.GetFunction("OnMailValidationClaim");
                onMailValidationClaimAll = services.Lua.GetFunction("OnMailValidationClaimAll");
                onMailValidationReadAll = services.Lua.GetFunction("OnMailValidationReadAll");
                onMailValidationRepeat = services.Lua.GetFunction("OnMailValidationRepeat");
                onShopClicked = services.Lua.GetFunction("OnShopClicked");
                onShopBuyConfirmed = services.Lua.GetFunction("OnShopBuyConfirmed");
                onShopRefreshRequested = services.Lua.GetFunction("OnShopRefreshRequested");
                onShopCountRequested = services.Lua.GetFunction("OnShopCountRequested");
                onShopRequestTimeout = services.Lua.GetFunction("OnShopRequestTimeout");
                onShopValidationRefresh = services.Lua.GetFunction("OnShopValidationRefresh");
                onShopValidationCount = services.Lua.GetFunction("OnShopValidationCount");
                onShopValidationFailure = services.Lua.GetFunction("OnShopValidationFailure");
                onShopValidationSuccess = services.Lua.GetFunction("OnShopValidationSuccess");
                onGameplayShopOpened = services.Lua.GetFunction("OnGameplayShopOpened");
                onGameplayShopTab = services.Lua.GetFunction("OnGameplayShopTab");
                onGameplayShopBuy = services.Lua.GetFunction("OnGameplayShopBuy");
                onGameplayShopRefresh = services.Lua.GetFunction("OnGameplayShopRefresh");
                onGameplayShopCount = services.Lua.GetFunction("OnGameplayShopCount");
                onGameplayShopRequestTimeout = services.Lua.GetFunction("OnGameplayShopRequestTimeout");
                onFriendClicked = services.Lua.GetFunction("OnFriendClicked");
                onFriendRequestList = services.Lua.GetFunction("OnFriendRequestList");
                onFriendRequestApplications = services.Lua.GetFunction("OnFriendRequestApplications");
                onFriendApply = services.Lua.GetFunction("OnFriendApply");
                onFriendDeal = services.Lua.GetFunction("OnFriendDeal");
                onFriendDelete = services.Lua.GetFunction("OnFriendDelete");
                onChatClicked = services.Lua.GetFunction("OnChatClicked");
                onChatSend = services.Lua.GetFunction("OnChatSend");
                onTeamClicked = services.Lua.GetFunction("OnTeamClicked");
                onTeamCreate = services.Lua.GetFunction("OnTeamCreate");
                onTeamInvite = services.Lua.GetFunction("OnTeamInvite");
                onTeamRespond = services.Lua.GetFunction("OnTeamRespond");
                onTeamLeave = services.Lua.GetFunction("OnTeamLeave");
                onGuildClicked = services.Lua.GetFunction("OnGuildClicked");
                onGuildCreate = services.Lua.GetFunction("OnGuildCreate");
                onGuildRequestMembers = services.Lua.GetFunction("OnGuildRequestMembers");
                onGuildLeave = services.Lua.GetFunction("OnGuildLeave");
                onWorldClicked = services.Lua.GetFunction("OnWorldClicked");
                onWorldRequestChapter = services.Lua.GetFunction("OnWorldRequestChapter");
                onWorldChallenge = services.Lua.GetFunction("OnWorldChallenge");
                onWorldClaimBox = services.Lua.GetFunction("OnWorldClaimBox");
                onWorldAchievementRequest = services.Lua.GetFunction("OnWorldAchievementRequest");
                onWorldAchievementClaim = services.Lua.GetFunction("OnWorldAchievementClaim");
                onWorldRefresh = services.Lua.GetFunction("OnWorldRefresh");
                onWorldValidateIsolation = services.Lua.GetFunction("OnWorldValidateIsolation");
                onWorldSetChainAuto = services.Lua.GetFunction("OnWorldSetChainAuto");
                onWorldSetChainAutoNext = services.Lua.GetFunction("OnWorldSetChainAutoNext");
                onWorldContinueChain = services.Lua.GetFunction("OnWorldContinueChain");
                onWorldCancelChain = services.Lua.GetFunction("OnWorldCancelChain");
                onWorldRestartChain = services.Lua.GetFunction("OnWorldRestartChain");
                onWelfareClicked = services.Lua.GetFunction("OnWelfareClicked");
                onWelfareClaimSign = services.Lua.GetFunction("OnWelfareClaimSign");
                onActivityClicked = services.Lua.GetFunction("OnActivityClicked");
                onActivitySelected = services.Lua.GetFunction("OnActivitySelected");
                onDrawClicked = services.Lua.GetFunction("OnDrawClicked");
                onDrawRequested = services.Lua.GetFunction("OnDrawRequested");
                onDrawClosureBagRefresh = services.Lua.GetFunction("OnDrawClosureBagRefresh");
                onDrawClosurePrepareMount = services.Lua.GetFunction("OnDrawClosurePrepareMount");
                onDrawClosurePrepareReconnect = services.Lua.GetFunction("OnDrawClosurePrepareReconnect");
                onDrawClosurePrepareAccountIsolation = services.Lua.GetFunction("OnDrawClosurePrepareAccountIsolation");
                onGameplayClicked = services.Lua.GetFunction("OnGameplayClicked");
                onGameplayEntered = services.Lua.GetFunction("OnGameplayEntered");
                onSharedGameplayHotPointRefresh = services.Lua.GetFunction("OnSharedGameplayHotPointRefresh");
                onYouLiClicked = services.Lua.GetFunction("OnYouLiClicked");
                onYouLiStart = services.Lua.GetFunction("OnYouLiStart");
                onYouLiStartBatch = services.Lua.GetFunction("OnYouLiStartBatch");
                onYouLiClaim = services.Lua.GetFunction("OnYouLiClaim");
                onFengShenStoryClicked = services.Lua.GetFunction("OnFengShenStoryClicked");
                onFengShenStoryChallengeClicked = services.Lua.GetFunction("OnFengShenStoryChallengeClicked");
                onArenaClicked = services.Lua.GetFunction("OnArenaClicked");
                onKunLunClicked = services.Lua.GetFunction("OnKunLunClicked");
                onBloodFightClicked = services.Lua.GetFunction("OnBloodFightClicked");
                onXunBaoClicked = services.Lua.GetFunction("OnXunBaoClicked");
                onXunBaoSearch = services.Lua.GetFunction("OnXunBaoSearch");
                onXunBaoSearchAll = services.Lua.GetFunction("OnXunBaoSearchAll");
                onXunBaoCompose = services.Lua.GetFunction("OnXunBaoCompose");
                onXunBaoComposeAll = services.Lua.GetFunction("OnXunBaoComposeAll");
                onXunBaoSearchTokenBagRequested = services.Lua.GetFunction("OnXunBaoSearchTokenBagRequested");
                onXunBaoHeaderRefresh = services.Lua.GetFunction("OnXunBaoHeaderRefresh");
                onSevenDayClicked = services.Lua.GetFunction("OnSevenDayClicked");
                onSevenDayClaim = services.Lua.GetFunction("OnSevenDayClaim");
                onMoneyTreeClicked = services.Lua.GetFunction("OnMoneyTreeClicked");
                onMoneyTreeShake = services.Lua.GetFunction("OnMoneyTreeShake");
                onFishClicked = services.Lua.GetFunction("OnFishClicked");
                onFishStart = services.Lua.GetFunction("OnFishStart");
                onFishStop = services.Lua.GetFunction("OnFishStop");
                onFishCollect = services.Lua.GetFunction("OnFishCollect");
                onFishExit = services.Lua.GetFunction("OnFishExit");
                onAnswerClicked = services.Lua.GetFunction("OnAnswerClicked");
                onAnswerSelected = services.Lua.GetFunction("OnAnswerSelected");
                onAnswerNextRequested = services.Lua.GetFunction("OnAnswerNextRequested");
                onJingJieClicked = services.Lua.GetFunction("OnJingJieClicked");
                onJingJieUpgrade = services.Lua.GetFunction("OnJingJieUpgrade");
                onMonopolyClicked = services.Lua.GetFunction("OnMonopolyClicked");
                onMonopolyRoll = services.Lua.GetFunction("OnMonopolyRoll");
                onMonopolyMoveEnd = services.Lua.GetFunction("OnMonopolyMoveEnd");
                onMonopolyReset = services.Lua.GetFunction("OnMonopolyReset");
                onMonopolyQueryBuy = services.Lua.GetFunction("OnMonopolyQueryBuy");
                onMonopolyBuyRoll = services.Lua.GetFunction("OnMonopolyBuyRoll");
                onMonopolyFightGuard = services.Lua.GetFunction("OnMonopolyFightGuard");
                onMonopolyPlayHand = services.Lua.GetFunction("OnMonopolyPlayHand");
                onMonopolyClose = services.Lua.GetFunction("OnMonopolyClose");
                onHappyWheelClicked = services.Lua.GetFunction("OnHappyWheelClicked");
                onHappyWheelSpin = services.Lua.GetFunction("OnHappyWheelSpin");
                onStaminaClaimClicked = services.Lua.GetFunction("OnStaminaClaimClicked");
                onStaminaClaimRequest = services.Lua.GetFunction("OnStaminaClaimRequest");
                onStaminaClaimRefresh = services.Lua.GetFunction("OnStaminaClaimRefresh");
                onResourceRecoveryClicked = services.Lua.GetFunction("OnResourceRecoveryClicked");
                onFundsClicked = services.Lua.GetFunction("OnFundsClicked");
                using (LuaFunction begin = services.Lua.GetFunction("Begin")) CallLua(begin, "Bootstrap.Begin");
            }
            catch (Exception exception)
            {
                Fail($"App bootstrap failed: {exception.Message}");
            }
        }

        private void OnDestroy()
        {
            ExitDesktop();
            applicationDestroyed = true;
            DisposeUiVisits();
            Application.wantsToQuit -= WaitForSinglePlayerShutdownBeforeQuit;
            if (services != null)
            {
                services.Network.StateChanged -= HandleNetworkState;
                services.Network.Disconnected -= HandleDisconnected;
            }
            try { DisposeApplicationUi(); }
            catch (Exception exception)
            {
                ClientLog.Error("Core", "UI cleanup failed; continuing runtime shutdown", exception.ToString());
            }
            finally
            {
                Exception[] errors = CleanupSequence.Run(
                    CloseGameplaySession,
                    () => services?.State.Change(AppState.ShuttingDown, "ProjectXApp destroyed"),
                    () => services?.Network.Dispose(),
                    () => services?.Dispose());
                if (Instance == this)
                {
                    GameLanguage.Shutdown();
                    SteamPlatform.Shutdown();
                    Instance = null;
                }
                foreach (Exception error in errors)
                    ClientLog.Error("Core", "Runtime shutdown step failed", error.ToString());
            }
        }

        private void DisposeApplicationUi()
        {
            if (powerChangedPopupObject != null) Destroy(powerChangedPopupObject);
            powerChangedPopupObject = null;
            powerChangedPopupView = null;
            ReleaseHeroAuxiliaryViews();
            DisposePlayerRedDots();
            DisposeHeroRedDots();
            DisposeEquipmentRedDots();
            DisposeWorldRedDots();
            DisposeGameplayRedDots();
            DisposeDongFuRedDots();
            DisposeJingJie();
            if (services != null)
                services.Currencies.Changed -= RefreshSharedCurrencyHeaders;
            if (heroEquipmentFragmentBagSubscribed && services != null)
            {
                services.Bag.Changed -= HandleHeroEquipmentFragmentBagChanged;
                heroEquipmentFragmentBagSubscribed = false;
            }
            heroEquipmentFragmentList?.Dispose();
            heroEquipmentFragmentList = null;
            onConnected?.Dispose();
            onDisconnected?.Dispose();
            onPacket?.Dispose();
            onLoginClicked?.Dispose();
            onRoleCreateClicked?.Dispose();
            onRoleRandomClicked?.Dispose();
            onBagClicked?.Dispose();
            onBagUseClicked?.Dispose();
            onSettingsClicked?.Dispose();
            onTaskClicked?.Dispose();
            onTaskClaimClicked?.Dispose();
            onXunBaoTaskClicked?.Dispose();
            onHeroClicked?.Dispose();
            onHeroSelected?.Dispose();
            onHeroLevelUp?.Dispose();
            onHeroAutoLevelUp?.Dispose();
            onHeroBreakUp?.Dispose();
            onHeroCultivate?.Dispose();
            onHeroStarUp?.Dispose();
            onHeroCultivationActivate?.Dispose();
            onHeroCompose?.Dispose();
            onHeroRebirthPreview?.Dispose();
            onHeroRebirthConfirm?.Dispose();
            onHeroBookOpened?.Dispose();
            onHeroBookUpgrade?.Dispose();
            onFormationMove?.Dispose();
            onFormationSwap?.Dispose();
            onFormationUpgrade?.Dispose();
            onFormationUse?.Dispose();
            onHeroEquipmentWear?.Dispose();
            onEquipmentBagClicked?.Dispose();
            onFaBaoBagClicked?.Dispose();
            onHeroEquipmentTakeOff?.Dispose();
            onHeroEquipmentAffixLock?.Dispose();
            onHeroEquipmentAffixReroll?.Dispose();
            onHeroBuildQuery?.Dispose();
            onTeamPlan?.Dispose();
            onHeroBuildSave?.Dispose();
            onHeroEquipmentStrength?.Dispose();
            onHeroEquipmentStrengthAll?.Dispose();
            onHeroEquipmentRefine?.Dispose();
            onHeroEquipmentAutoRefine?.Dispose();
            onHeroEquipmentAwaken?.Dispose();
            onHeroEquipmentDivine?.Dispose();
            onHeroEquipmentCompose?.Dispose();
            onFaBaoWear?.Dispose();
            onFaBaoTakeOff?.Dispose();
            onFaBaoStrength?.Dispose();
            onFaBaoRefine?.Dispose();
            onEnhanceMasterOpened?.Dispose();
            onMailClicked?.Dispose();
            onMailClaimClicked?.Dispose();
            onMailReadClicked?.Dispose();
            onMailDeleteClicked?.Dispose();
            onMailClaimAllClicked?.Dispose();
            onMailDeleteAllClicked?.Dispose();
            onMailValidationClaim?.Dispose();
            onMailValidationClaimAll?.Dispose();
            onMailValidationReadAll?.Dispose();
            onMailValidationRepeat?.Dispose();
            onShopClicked?.Dispose();
            onShopBuyConfirmed?.Dispose();
            onShopRefreshRequested?.Dispose();
            onShopCountRequested?.Dispose();
            onShopRequestTimeout?.Dispose();
            onShopValidationRefresh?.Dispose();
            onShopValidationCount?.Dispose();
            onShopValidationFailure?.Dispose();
            onShopValidationSuccess?.Dispose();
            onGameplayShopOpened?.Dispose();
            onGameplayShopTab?.Dispose();
            onGameplayShopBuy?.Dispose();
            onGameplayShopRefresh?.Dispose();
            onGameplayShopCount?.Dispose();
            onGameplayShopRequestTimeout?.Dispose();
            onFriendClicked?.Dispose();
            onFriendRequestList?.Dispose();
            onFriendRequestApplications?.Dispose();
            onFriendApply?.Dispose();
            onFriendDeal?.Dispose();
            onFriendDelete?.Dispose();
            onChatClicked?.Dispose();
            onChatSend?.Dispose();
            onTeamClicked?.Dispose();
            onTeamCreate?.Dispose();
            onTeamInvite?.Dispose();
            onTeamRespond?.Dispose();
            onTeamLeave?.Dispose();
            onGuildClicked?.Dispose();
            onGuildCreate?.Dispose();
            onGuildRequestMembers?.Dispose();
            onGuildLeave?.Dispose();
            onWorldClicked?.Dispose();
            onWorldRequestChapter?.Dispose();
            onWorldChallenge?.Dispose();
            onWorldClaimBox?.Dispose();
            onWorldAchievementRequest?.Dispose();
            onWorldAchievementClaim?.Dispose();
            onWorldRefresh?.Dispose();
            onWorldValidateIsolation?.Dispose();
            onWorldSetChainAuto?.Dispose();
            onWorldSetChainAutoNext?.Dispose();
            onWorldContinueChain?.Dispose();
            onWorldCancelChain?.Dispose();
            onWorldRestartChain?.Dispose();
            onWelfareClicked?.Dispose();
            onWelfareClaimSign?.Dispose();
            onActivityClicked?.Dispose();
            onActivitySelected?.Dispose();
            onDrawClicked?.Dispose();
            onDrawRequested?.Dispose();
            onDrawClosureBagRefresh?.Dispose();
            onDrawClosurePrepareMount?.Dispose();
            onDrawClosurePrepareReconnect?.Dispose();
            onDrawClosurePrepareAccountIsolation?.Dispose();
            onGameplayClicked?.Dispose();
            onGameplayEntered?.Dispose();
            onSharedGameplayHotPointRefresh?.Dispose();
            onYouLiClicked?.Dispose();
            onYouLiStart?.Dispose();
            onYouLiStartBatch?.Dispose();
            onYouLiClaim?.Dispose();
            onFengShenStoryClicked?.Dispose();
            onFengShenStoryChallengeClicked?.Dispose();
            onArenaClicked?.Dispose();
            onKunLunClicked?.Dispose();
            onBloodFightClicked?.Dispose();
            onXunBaoClicked?.Dispose();
            onXunBaoSearch?.Dispose();
            onXunBaoSearchAll?.Dispose();
            onXunBaoCompose?.Dispose();
            onXunBaoComposeAll?.Dispose();
            onXunBaoSearchTokenBagRequested?.Dispose();
            onXunBaoHeaderRefresh?.Dispose();
            onSevenDayClicked?.Dispose();
            onSevenDayClaim?.Dispose();
            onMoneyTreeClicked?.Dispose();
            onMoneyTreeShake?.Dispose();
            onFishClicked?.Dispose();
            onFishStart?.Dispose();
            onFishStop?.Dispose();
            onFishCollect?.Dispose();
            onFishExit?.Dispose();
            onAnswerClicked?.Dispose();
            onAnswerSelected?.Dispose();
            onAnswerNextRequested?.Dispose();
            onMonopolyClicked?.Dispose(); onMonopolyRoll?.Dispose(); onMonopolyMoveEnd?.Dispose(); onMonopolyReset?.Dispose();
            onMonopolyQueryBuy?.Dispose(); onMonopolyBuyRoll?.Dispose(); onMonopolyFightGuard?.Dispose(); onMonopolyClose?.Dispose();
            onMonopolyPlayHand?.Dispose();
            onHappyWheelClicked?.Dispose();
            onHappyWheelSpin?.Dispose();
            onStaminaClaimClicked?.Dispose();
            onStaminaClaimRequest?.Dispose();
            onStaminaClaimRefresh?.Dispose();
            onResourceRecoveryClicked?.Dispose();
            onFundsClicked?.Dispose();
            youLiPresenter?.Dispose();
            fengShenStoryPresenter?.Dispose();
            arenaPresenter?.Dispose();
            kunLunPresenter?.Dispose();
            bloodFightPresenter?.Dispose();
            xunBaoPresenter?.Dispose();
            xunBaoResultPresenter?.Dispose();
            xunBaoPopupPresenter?.Dispose();
            xunBaoComposeAllPresenter?.Dispose();
            sevenDayPresenter?.Dispose();
            moneyTreePresenter?.Dispose();
            fishPresenter?.Dispose();
            answerPresenter?.Dispose();
            monopolyPresenter?.Dispose();
            happyWheelPresenter?.Dispose();
            staminaClaimPresenter?.Dispose();
            resourceRecoveryPresenter?.Dispose();
            fundsPresenter?.Dispose();
            welfareActivityFramePresenter?.Dispose();
            gameplayShopsPresenter?.Dispose();
            bagPresenter?.Dispose();
            bagFlowPresenter?.Dispose();
            rewardPresenter?.Dispose();
            heroPresenter?.Dispose();
            heroReplacementList?.Dispose();
            heroReplacementList = null;
            DisposeHeroBuildSelection();
            heroCultivationPresenter?.Dispose();
            heroEquipmentPresenter?.Dispose();
            taskPresenter?.Dispose();
            mainTaskTracker?.Dispose();
            mainHudPresenter?.Dispose();
            loadingPresenter?.Dispose();
            toastPresenter?.Dispose();
            mailPresenter?.Dispose();
            shopPresenter?.Dispose();
            friendPresenter?.Dispose();
            chatPresenter?.Dispose();
            teamPresenter?.Dispose();
            guildPresenter?.Dispose();
            worldPresenter?.Dispose();
            worldOutcomePresenter?.Dispose();
            worldBattleWorldPresenter?.Dispose();
            fengShenBattlePlaybackPresenter?.Dispose();
            monopolyBattlePlaybackPresenter?.Dispose();
            services?.UiAssets?.Release(worldBattlePlaybackView);
            services?.UiAssets?.Release(fengShenBattlePlaybackView);
            services?.UiAssets?.Release(monopolyBattlePlaybackView);
            welfarePresenter?.Dispose();
            activityPresenter?.Dispose();
            drawPresenter?.Dispose();
            gameplayPresenter?.Dispose();
            youLiPresenter?.Dispose();
            startupPresenter?.Dispose();
            startupPreparationUiAssets?.Dispose();
            startupPreparationUiAssets = null;
            oldMemoryPresenter?.Dispose();
            loginPresenter?.Dispose();
            noticePresenter?.Dispose();
        }


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (OfflineCheckRoot() == null) SteamPlatform.Initialize();
#endif
            ResourceLoader.Configure(new UnityResourceLoader());
            GameLanguage.Initialize(SteamPlatform.Language);
            AppLaunchOptions launchOptions = AppLaunchOptions.Current();
            singlePlayerSaves = new SinglePlayerSaveService(ResolveSinglePlayerSaveRoot());
            InitializeApplication(launchOptions);
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (OfflineCheckRoot() != null) StartCoroutine(RunOfflineCheck());
#endif
        }

        private static string ResolveSinglePlayerSaveRoot()
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            string check = OfflineCheckRoot();
            if (check != null) return check;
#endif
#if UNITY_EDITOR
            // Only explicit, isolated editor checks can redirect saves. No arbitrary directory input.
            string run = UnityEditor.SessionState.GetString("ProjectX.IsolatedSlotRun", string.Empty);
            if (Guid.TryParseExact(run, "N", out var id))
                return Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName,
                    ".local", "offline-validation", id.ToString("N"));
#endif
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            string[] arguments = Environment.GetCommandLineArgs();
            bool validation = arguments.Any(argument => string.Equals(argument,
                SinglePlayerFlowValidationFlag, StringComparison.OrdinalIgnoreCase));
            if (!validation) return Application.persistentDataPath;

            string argument = arguments.FirstOrDefault(value => value != null
                && value.StartsWith(SinglePlayerSaveRootPrefix, StringComparison.OrdinalIgnoreCase));
            string candidate = argument == null
                ? string.Empty
                : argument.Substring(SinglePlayerSaveRootPrefix.Length).Trim().Trim('"');
            if (string.IsNullOrWhiteSpace(candidate) || !Path.IsPathRooted(candidate))
            {
                throw new InvalidOperationException(
                    "Single-player flow validation requires an absolute isolated save root.");
            }
            return Path.GetFullPath(candidate);
#else
            return Application.persistentDataPath;
#endif
        }

        private void Update()
        {
            string warning = activeGameplay?.TakeAchievementWarning();
            if (warning != null) UnityEngine.Debug.LogWarning(warning);
            SteamAchievements.Observe(activeGameplay?.TakeAchievementFacts());
            SteamPlatform.Tick();
            services?.Tick();
            TickUiVisits();
            TickStory();
            TickCultivationPresentation();
            loadingPresenter?.Tick();
            MaintainHeroEquipmentCultivationState();
            toastPresenter?.Tick(drawTenResultView?.GameObject != null && drawTenResultView.GameObject.activeInHierarchy);
            shopPresenter?.Tick();
            gameplayShopsPresenter?.Tick();
            welfarePresenter?.Tick();
            activityPresenter?.Tick();
            drawPresenter?.Tick();
            RefreshDrawHotPoint();
            RefreshDrawDay();
            TickGameplayRedDots();
            TickDongFuRedDots();
            happyWheelPresenter?.Tick(Time.unscaledDeltaTime);
            TickDesktop();
            if (!DesktopActive && Input.GetKeyDown(KeyCode.Escape)) HandleBack();
        }

        private void ShowSlotPreparation(Canvas canvas, bool startNew)
        {
            startupPresenter?.Dispose();
            startupPresenter = new StartupPresenter(
                services.UiAssets.GetUnityOrCreate("StartupLayer", ResolveUiViewport(canvas)));
            startupPresenter.ShowSlotPreparation(startNew ? "正在创建新的回忆…" : "正在读取旧的回忆…");
        }

        private void HandleGameplayFailure(string detail)
        {
            ClientLog.Error("SinglePlayer", "Local runtime stopped", detail ?? string.Empty);
            DisconnectForLoginTransition();
            CloseGameplaySession();
            ShowLoginUi();
            BindLoginClick(false);
            ShowLoginError("当前回忆已中断，请重新进入。");
        }

        private void OnGUI()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!HasCommandLineFlag("-projectXDebugOverlay")) return;
            GUI.depth = -1000;
            GUI.Box(new Rect(12f, 12f, 700f, 54f), $"ProjectX App\n{status}");
            if (!string.IsNullOrEmpty(disconnectReason)
                && GUI.Button(new Rect(12f, 72f, 180f, 36f), "Reconnect"))
                Reconnect();
#endif
        }
    }
}
