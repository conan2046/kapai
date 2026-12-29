using UnityEngine;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        public bool HandleBack()
        {
            if(teamGuide?.Back()==true) return true;
            if(IsStoryDialogueOpen){if(storyLines[storyLineIndex].Value<int>("showskip")==1)FinishStoryDialogue();else NextStoryLine();return true;}
            if (heroEquipmentPresenter?.CloseAffixDialog() == true) return true;
            if (worldOutcomePresenter?.BackFromStatistics() == true) return true;
            if (!heroHubOpen && (worldPresenter?.CloseHunt() == true || worldPresenter?.CloseChapterLoot() == true)) return true;
            if (heroBuildSelectionView?.TryHandleBack() == true) return true;
            if(IsAlchemyShopOpen){if(IsErrorVisible)errorPresenter.Hide();else CloseAlchemyShop();return true;}
            if(IsAlchemyOpen){if(IsErrorVisible)errorPresenter.Hide();else alchemyScreen.Back();return true;}
            if (IsLibraryOpen)
            {
                if (IsErrorVisible) errorPresenter.Hide();
                else libraryScreen.Back();
                return true;
            }
            if (IsSpiritOpen)
            {
                if (IsErrorVisible) errorPresenter.Hide();
                else spiritScreen.Back();
                return true;
            }
            if (IsGardenOpen) { gardenScreen.Back(); return true; }
            if (IsDongFuOpen)
            {
                dongFuScreen.Back();
                return true;
            }
            if (cultivationPresenter?.IsRunning == true) return true;
            if (oldMemoryPresenter?.IsVisible == true)
            {
                CloseOldMemoryMenu();
                return true;
            }
            // FengShenStory is mounted inside the shared OneLevelLayer, but its
            // close button belongs to the FengShen content view. Handle it
            // before the JingJie/Bag compatibility branch, otherwise that
            // branch can consume the close click while leaving the shared
            // frame visible and blocking the main UI.
            if (IsFengShenStoryOpen)
            {
                fengShenStoryPresenter?.CloseLevelPopup();
                fengShenStoryPresenter?.CloseModal();
                fengShenStoryView?.SetVisible(false);
                SetOneLevelFrameVisible(false);
                bool closedStory = PopUiStackWithHudRefresh();
                if (closedStory)
                {
                    ResumeWorldAfterOverlay(BattlePlaybackContext.FengShenStory);
                    if(!WorldChainRunning && services.FengShenStory.HasAuthoritativeResponse)
                        storyOriginSession=services.Network.SessionVersion;
                }
                return closedStory;
            }
            if (heroReplacementView?.GameObject.activeSelf == true)
            {
                // The replacement surface can coexist with the formation
                // popup it was opened from. It is the topmost modal and must
                // consume Back before the underlying popup gets a chance to
                // close, otherwise the replacement remains active while the
                // shared frame is hidden and the whole UI appears blank.
                RestoreHeroAfterReplacement();
                return true;
            }
            if (TryHandleJingJieBack()) return true;
            if (heroHubOpen && formationPopupView?.GameObject.activeSelf == true)
            {
                CloseHeroHub();
                return true;
            }
            if (formationPopupView?.GameObject.activeSelf == true)
            {
                formationPopupView.SetVisible(false);
                return true;
            }
            if (heroItemSourceView?.GameObject.activeSelf == true)
            {
                heroItemSourceView.SetVisible(false);
                return true;
            }
            if (heroAttributesView?.GameObject.activeSelf == true)
            {
                heroAttributesView.SetVisible(false);
                return true;
            }
            if (heroEnhanceMasterView?.GameObject.activeSelf == true)
            {
                heroEnhanceMasterView.SetVisible(false);
                gameplayView?.SetVisible(false);
                RestoreOneLevelChildrenAfterEnhanceMaster();
                if (TryRestoreHeroHubAfterNestedSurface()) return true;
                heroListView?.SetVisible(true);
                heroDetailView?.SetVisible(true);
                SetOneLevelFrameVisible(true);
                ConfigureHeroFrame(false);
                return true;
            }
            if (heroCultivationView?.GameObject.activeSelf == true)
            {
                RestoreHeroFormationView();
                return true;
            }
            if (heroFragmentBagActive && heroEquipmentFragmentView?.GameObject.activeSelf == true)
            {
                CloseHeroBagToMain();
                return true;
            }
            if (IsHeroEquipmentOpen)
            {
                if (heroEquipmentOpenedFromEnhanceMaster)
                {
                    RestoreHeroEnhanceMasterView();
                    return true;
                }
                if (IsHeroEquipmentSubpageVisible)
                {
                    RestoreHeroEquipmentBagView();
                    return true;
                }
                heroEquipmentPresenter?.HideDetails();
                heroEquipmentListView?.SetVisible(false);
                heroEquipmentFragmentView?.SetVisible(false);
                if (heroEquipmentOpenedFromHeroDetails)
                {
                    RestoreHeroAfterEquipmentSlot();
                    return true;
                }
                SetOneLevelFrameVisible(false);
                return PopUiStackWithHudRefresh();
            }
            // World remains active underneath the Hero overlay, so this return
            // case must precede the generic IsWorldOpen branch. Otherwise the
            // Hero close click hides World itself before popping the overlay.
            if (worldFormationReturnPending && IsHeroOpen)
            {
                bool worldFormationPopped = PopUiStackWithHudRefresh();
                if (worldFormationPopped)
                {
                    RestoreWorldAfterHeroFormation();
                }
                return worldFormationPopped;
            }
            // DadituuiLayer stays structurally active underneath the YouLi
            // overlay. Handle this route before IsWorldOpen, otherwise the
            // generic World branch hides the map children while popping YouLi.
            if (worldYouLiReturnPending && IsYouLiOpen)
            {
                bool worldYouLiPopped = PopUiStackWithHudRefresh();
                if (worldYouLiPopped)
                {
                    worldYouLiReturnPending = false;
                    worldPresenter?.ShowStages();
                    StartCoroutine(RefreshWorldInteractionsAfterVisibilityChange());
                }
                return worldYouLiPopped;
            }
            // Monopoly can keep the World map objects active underneath its own
            // board during the return transition. Resolve the topmost Monopoly
            // owner before the generic World branch, otherwise Back hides World
            // presentation and leaves the Monopoly UiStack entry unpopped.
            if (TryHandleMonopolyBack()) return true;
            if (IsWorldOpen)
            {
                if (battlePlaybackContext == BattlePlaybackContext.World && WorldChainRunning)
                {
                    BackgroundWorldBattle();
                    if (worldPresenter != null) worldPresenter.Suspended = true;
                }
                HideWorldBoxAward();
                worldAchievementView?.SetVisible(false);
                worldBattlePlaybackPresenter?.Hide();
                worldBattleResultView?.SetVisible(false);
                worldBattleStatisticsView?.SetVisible(false);
                worldStageView?.SetVisible(false);
                worldMapView?.SetVisible(false);
                worldView?.SetVisible(false);
                return PopUiStackWithHudRefresh();
            }
            if (IsShopOpen)
            {
                shopPresenter?.ResetTransientState();
                errorPresenter?.Hide();
                rewardPresenter?.Hide();
                RestoreShopFramePanel();
                SetOneLevelFrameVisible(false);
            }
            if (IsGameplayShopOpen)
            {
                CloseGameplayShops();
                return true;
            }
            if (TryHandleMoneyTreeBack()) return true;
            if (TryHandleFishBack()) return true;
            if (TryHandleHappyWheelBack()) return true;
            if (IsGameplayOpen)
            {
                // shop_bg and ActivityLayer are root-level siblings. Popping
                // only the frame leaves DynamicUi_ActivityLayer active and
                // blocks the main UI behind the closed gameplay screen.
                gameplayContentView?.SetVisible(false);
                gameplayView?.SetVisible(false);
                bool popped = PopUiStackWithHudRefresh();
                SetMainHudSurfaceVisible(true);
                return popped;
            }
            if (IsBagOpen)
            {
                bagFlowPresenter?.CloseAll();
                SetOneLevelFrameVisible(false);
            }
            if (IsSettingsOpen) SetOneLevelFrameVisible(false);
            if (heroHubOpen && oneLevelFrameView?.GameObject.activeInHierarchy == true
                && services?.UiStack.Current == oneLevelFrameView)
            {
                CloseHeroHub();
                return true;
            }
            bool restoreWorldFormation = worldFormationReturnPending && IsHeroOpen;
            bool stackPopped = PopUiStackWithHudRefresh();
            if (stackPopped && restoreWorldFormation)
            {
                RestoreWorldAfterHeroFormation();
            }
            return stackPopped;
        }

        private void HideOneLevelChildrenForEnhanceMaster()
        {
            Transform frame = oneLevelFrameView?.GameObject?.transform;
            if (frame == null) return;

            if (!heroEnhanceMasterOneLevelVisibilityCaptured)
            {
                heroEnhanceMasterOneLevelChildVisibility.Clear();
                foreach (Transform child in frame)
                    heroEnhanceMasterOneLevelChildVisibility[child.gameObject] = child.gameObject.activeSelf;
                heroEnhanceMasterOneLevelVisibilityCaptured = true;
            }

            foreach (Transform child in frame)
                child.gameObject.SetActive(string.Equals(child.name, "Bg", System.StringComparison.Ordinal));
        }

        private void RestoreOneLevelChildrenAfterEnhanceMaster()
        {
            if (!heroEnhanceMasterOneLevelVisibilityCaptured) return;

            foreach (var entry in heroEnhanceMasterOneLevelChildVisibility)
            {
                if (entry.Key != null)
                    entry.Key.SetActive(entry.Value);
            }

            heroEnhanceMasterOneLevelChildVisibility.Clear();
            heroEnhanceMasterOneLevelVisibilityCaptured = false;
        }

        private bool PopUiStackWithHudRefresh()
        {
            bool popped = services?.UiStack.Pop() ?? false;
            if (popped && services.UiStack.Current == mainView)
            {
                SetMainHudSurfaceVisible(true);
                mainHudPresenter?.RefreshAfterVisibilityRestore();
                // Activity content is a separate root from its shared frame.
                // A restored HUD must not retain that page over its entries.
                gameplayContentView?.SetVisible(false);
                Canvas.ForceUpdateCanvases();
            }
            else if (popped && services.UiStack.Current == gameplayView)
            {
                gameplayPresenter?.RestoreHubFrame();
                gameplayContentView?.SetVisible(true);
                Canvas.ForceUpdateCanvases();
            }
            else if (popped && services.UiStack.Current == spiritView)
            {
                RestoreSpiritFrame();
            }
            else if (popped && services.UiStack.Current == libraryView)
            {
                RestoreLibraryFrame();
            }
            else if (popped && services.UiStack.Current == gardenView)
            {
                RestoreGardenFrame();
            }
            else if (popped && services.UiStack.Current == dongFuView)
            {
                RestoreDongFuFrame();
            }
            else if(popped&&services.UiStack.Current==dongFuSubView)
            {
                RestoreDongFuSubFrame();
            }
            return popped;
        }
    }
}
