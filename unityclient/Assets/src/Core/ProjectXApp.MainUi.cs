using System.Collections;
using ProjectX.Data;
using ProjectX.UI;
using UnityEngine;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        // Both catalog entries default to inactive. Only the real /1004 response
        // may publish the HUD or issue game requests.
        private IEnumerator WarmMainUi(int version, bool startNew)
        {
            foreach (string key in new[] { UiPrefabKey.MainHud, "UImain_cloudLayer" })
            {
                if (!IsPreparingSlot(version) || !openingSaveSlot) yield break;
                if (services.UiAssets.FindExisting(key) != null) continue;
                yield return services.UiAssets.PreloadPrefab(key);
                if (!IsPreparingSlot(version) || !openingSaveSlot) yield break;
                services.UiAssets.GetUnityOrCreate(key);
                yield return null;
            }
            if (!IsPreparingSlot(version) || !openingSaveSlot) yield break;
            WorldVisualCatalog.PreloadPlayerExperience();
            yield return null;
            if (!IsPreparingSlot(version) || !openingSaveSlot) yield break;
            EnsureUiVisitCatalog();
            yield return null;
            if (!IsPreparingSlot(version) || !openingSaveSlot) yield break;
            mainView = services.UiAssets.GetUnityOrCreate(UiPrefabKey.MainHud);
            EnsureMainHudPresenter();
            EnsureMainTaskTracker();
            yield return null;
            if (!IsPreparingSlot(version) || !openingSaveSlot) yield break;
            ApplySteamFeatureExclusions();
            if (startNew) mainHudPresenter.PrepareCreationPortrait((byte)(GetRoleSex() - 1));
            yield return WorldVisualCatalog.Preload(() => IsPreparingSlot(version));
        }

        public void ShowMainUi()
        {
            mainView = services.UiAssets.GetUnityOrCreate(UiPrefabKey.MainHud);
            if (mainView == null) { Fail("Unity Main HUD Prefab key was not found."); return; }
            mainCloudView = mainCloudView ?? services.UiAssets.GetUnityOrCreate("UImain_cloudLayer");
            Animator cloudAnimator = mainCloudView?.GameObject?.GetComponent<Animator>();
            if (cloudAnimator == null || cloudAnimator.runtimeAnimatorController == null)
            {
                Fail("Unity-native Main cloud Animator is missing.");
                return;
            }
            DestroyLoginEntryViews();
            DestroySinglePlayerChatViews();
            services.UiStack.SetRoot(mainView);
            if (mainCloudView != null)
            {
                mainCloudView.SetVisible(true);
                cloudAnimator.Play("CloudLoop", 0, 0f);
                cloudAnimator.Update(0f);
                NormalizeMainUiSiblingOrder();
            }
            HideHudSubmenus();
            chatView?.SetVisible(false);
            chatMiniView?.SetVisible(true);
            errorPresenter?.Hide();
            EnsureMainHudPresenter();
            if (services.Player.IsLoaded)
                using (var request = services.Lua.GetFunction("OnRoleVisualSnapshotRequested"))
                    InvokeLuaOrFail(request, "MainHud.RoleVisualSnapshot");
            // ApplySteamHudFunctionUnlocks already binds the HUD before applying locks.
            ApplySteamFeatureExclusions();
            ApplySteamHudFunctionUnlocks();
            RefreshPlayerRedDots();
            RefreshHeroRedDots();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (HasCommandLineFlag("-projectXSteamHudExclusionAcceptance"))
                StartCoroutine(CaptureSteamHudExclusionAcceptance());
#endif
            EnsureMainTaskTracker();
            services.State.Change(AppState.Main, "Main UI shown");
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            desktopStartupPending = SettingsPresenter.StartInDesktopMode;
#endif
            if (!IsSteamExcludedModule("KunLun"))
                InvokeLuaOrFail(onSharedGameplayHotPointRefresh, "Shared.GameplayHotPointRefresh");
            SetStatus("Main UI active.");
            RequestGameNotice();
            InvokeLuaOrFail(onMailBackgroundRefresh, "Mail.RedDotSnapshot");
            InvokeLuaOrFail(onBagRedDotRefresh, "Bag.RedDotSnapshot");
            InvokeLuaOrFail(onHeroRedDotRefresh, "Hero.RedDotSnapshot");
            InvokeLuaOrFail(onHeroBookRedDotRefresh, "HeroBook.RedDotSnapshot");
        }

        private void DestroyLoginEntryViews()
        {
            loginPresenter?.Dispose();
            loginPresenter = null;
            DestroyLoginEntryView(ref roleCreateView);
            DestroyLoginEntryView(ref loginView);
            DestroyLoginEntryView(ref loginBackgroundView);
        }

        private static void DestroyLoginEntryView(ref UnityUiView view)
        {
            GameObject target = view?.GameObject;
            view = null;
            if (target != null) UnityEngine.Object.Destroy(target);
        }

        private void NormalizeMainUiSiblingOrder()
        {
            Transform mainTransform = mainView?.GameObject?.transform;
            Transform cloudTransform = mainCloudView?.GameObject?.transform;
            Transform canvasRoot = mainTransform?.parent;
            if (mainTransform == null || cloudTransform == null || canvasRoot == null) return;

            if (cloudTransform.parent != canvasRoot)
                cloudTransform.SetParent(canvasRoot, false);
            mainTransform.SetSiblingIndex(0);
            cloudTransform.SetSiblingIndex(Mathf.Min(1, canvasRoot.childCount - 1));
        }

        private void DestroySinglePlayerChatViews()
        {
            chatPresenter?.Dispose();
            chatPresenter = null;
            DestroyLoginEntryView(ref chatView);
            DestroyLoginEntryView(ref chatMiniView);
        }

    }
}
