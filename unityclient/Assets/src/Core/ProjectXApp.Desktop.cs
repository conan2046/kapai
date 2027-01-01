using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using ProjectX.UI;
using UnityEngine;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        DesktopSession desktop;
        bool desktopStartupPending;
        bool DesktopActive => desktop!=null && !desktop.PageActive;
        bool desktopPageOpened;
        float desktopPageDeadline;
        int desktopSlot, desktopSessionId, desktopWins, desktopBosses, desktopLosses;
        ulong desktopExperience;
        uint desktopStartStage, desktopFought, desktopBlockedStage;
        float desktopStarted, desktopRefresh;
        string desktopMessage;
        int desktopStalls;
        readonly Dictionary<(int,uint), (RewardRecord item,ulong amount)> desktopLoot =
            new Dictionary<(int,uint),(RewardRecord,ulong)>();
        bool DesktopBusy => WorldChainRunning || pendingAutoNextChapter!=0;
        bool DesktopReady => CurrentAppState==AppState.Main && activeSaveSlotId>0 && services?.Player.IsLoaded==true &&
            services.JingJie.HasAuthoritativeState && services.Network.IsConnected;
        bool CanDesktopFight => DesktopReady && !StoryBlocksAutoNext && !IsStoryDialogueOpen &&
            services.World.CurrentChapterId!=0 && services.World.Chapters.Any(c=>c.Id==services.World.CurrentChapterId)
            && !IsMonopolyOpen && !IsFengShenStoryOpen && !worldResultWaitingInCity;

        void EnterDesktop()
        {
            if(desktop!=null)
            {
                // The desktop button in the windowed settings page belongs to the existing session.
                if(desktop.PageActive && IsSettingsOpen && TryHandleJingJieBack() && services.UiStack.Current==mainView)
                {
                    desktop.EndPage();
                    desktopRefresh=0;
                    desktop.OpenControls();
                }
                return;
            }
            if(!DesktopReady || !IsSettingsOpen) {ShowToast("请先进入存档并等待同步");return;}
            if(!TryHandleJingJieBack() && IsSettingsOpen)HandleBack();
            if(IsSettingsOpen || services.UiStack.Current!=mainView)
            { ShowToast("请从主城设置进入桌面版");return; }
            StartDesktopSession();
            if(desktop!=null)TickDesktop();
        }

        void StartDesktopSession()
        {
            desktopStartupPending=false;
            try
            {
                // A returning player can load a slot without opening settings this time.
                settingsView=settingsView??services.UiAssets.GetUnityOrCreate("SystemLayer");
                var refs=settingsView.GameObject.GetComponent<SettingsPageReferences>();
                var layout=refs.DesktopStage;
                desktopFramePrefab=refs.DesktopTabbedWindow;
                if(!desktopFramePrefab)throw new InvalidOperationException("未绑定桌面页签窗口预制体");
                if(!layout)throw new InvalidOperationException("未找到桌面展示预制体");
                desktop=new DesktopSession(layout);
                desktop.Requested=HandleDesktopRequest;
                desktop.GetReport=DesktopReport;
                desktop.PrepareCampaign=PrepareDesktopCampaign;
                desktop.OpenTask=NavigateCampaign;
                BindDesktopEntries();
                desktopSlot=activeSaveSlotId;desktopSessionId=services.Network.SessionVersion;
                desktopStarted=Time.realtimeSinceStartup;desktopRefresh=0;
                desktopWins=desktopBosses=desktopLosses=desktopStalls=0;
                desktopBlockedStage=desktopFought=0;
                desktopMessage=null;
                desktopExperience=0;
                desktopStartStage=services.World.CurrentStageId;
                desktopLoot.Clear();
                Debug.Log("[Desktop] entered "+desktop.Diagnostics);
            }
            catch(Exception ex){DesktopFailure(ex);}
        }

        void BindDesktopEntries()
        {
            void Bind(string name,Action open,int functionId=0,string panelPath=null) =>
                desktop.BindEntry(name,()=>OpenDesktopPage(open,functionId),panelPath);

            Bind("Realm",HandleJingJieClick,22,"Home/Realm");
            Bind("Equipment",OpenHeroEquipmentFromWearEntry,1110);
            Bind("Shop",HandleShopClick);
            Bind("Gameplay",HandleGameplayClick,1170);
            Bind("Draw",HandleDrawClick);
            Bind("Hero",HandleFormationClick);
            Bind("Residence",ShowDongFu,panelPath:"Home/Residence");
            desktop.BindEntry("World",OpenDesktopWorld);
            Bind("Desktop",HandleSettingsClick);
        }

        bool DesktopChapterLesson => FirstChapterLesson || (SecondLesson && !AwaitingCompanion);

        void OpenDesktopWorld() => OpenDesktopCampaign(0);

        void OpenDesktopCampaign(uint chapter)
        {
            if(!LeaveDesktopPage(0))return;
            bool waiting=!DesktopBusy && !worldResultWaitingInCity;
            Action<bool> lesson=waiting && DesktopChapterLesson ? (Action<bool>)StartDesktopLesson : null;
            desktop.ShowBattlefield(waiting,lesson);
            desktopRefresh=0;
            // The world shortcut reveals the field. A quest additionally opens its native
            // campaign controls and previews the tracked chapter, even after replaying an old one.
            if(chapter==0 || !waiting)return;
            EnsureWorldPresenter();
            RequestRewardPreview(chapter);
            desktop.OpenCampaign();
        }

        WorldPresenter PrepareDesktopCampaign()
        {
            EnsureWorldPresenter();
            if(DesktopChapterLesson && !desktop.GuidingBattle && !DesktopBusy && !worldResultWaitingInCity)
                desktop.ShowBattlefield(true,StartDesktopLesson);
            if(FirstChapterLesson && desktop.GuidingBattle)desktop.OfferAutoChallengeHint();
            desktop.SpeedMultiplier=desktop.Playback?.SpeedDisplayMultiplier ??
                WorldBattlePlaybackPresenter.PlayerSpeedLabel(LoadWorldBattleSpeedStep());
            // Opening the panel is a preview, even before the first map visit.
            if(!DesktopBusy && !worldResultWaitingInCity && services.World.StageCount==0
                && services.World.CurrentChapterId!=0 && pendingRewardPreviewChapter==0)
                RequestRewardPreview(services.World.CurrentChapterId);
            return worldPresenter;
        }

        void StartDesktopLesson(bool automatic)
        {
            if(!DesktopActive || !desktop.GuidingBattle || !DesktopChapterLesson ||
               !DesktopReady || DesktopBusy || worldResultWaitingInCity || services.UiStack.Current!=mainView)return;
            uint chapter=storySteps[CurrentStoryStep].Value<uint>("action_id");
            if(chapter==0 || (services.World.CurrentChapterId!=0 && chapter>services.World.CurrentChapterId))return;
            if(SecondLesson)SendStoryClick(CurrentStoryStep);
            SetWorldChainAuto(automatic);
            desktop.HideBattleGuide();
            RequestDesktopBattle(chapter);
        }

        bool LeaveDesktopPage(int functionId)
        {
            if(desktop==null || !DesktopReady)return false;
            if(IsStoryDialogueOpen || desktop.BreakingThrough || services.JingJie.UpgradePending ||
                (desktop.PageActive && !desktop.PageVisible))
            {
                desktop.Note("请先完成当前操作");
                return false;
            }
            if(functionId!=0)
            {
                var unlock=FunctionUnlockCatalog.Resolve(functionId);
                if(services.Player.Level<unlock.OpenLevel)
                {
                    desktop.Note($"达到{CultivationDisplay.Name(unlock.OpenLevel)}后解锁");
                    return false;
                }
            }
            // Let each feature unwind its own state. Do not discard a dialogue or a nested flow.
            if(desktop.PageVisible && services.UiStack.Count==2 && services.UiStack.Current!=mainView)
                HandleBack();
            if(desktop==null)return false;
            if(services.UiStack.Current!=mainView)
            {
                desktop.Note("请先关闭当前子页面");
                return false;
            }
            ReleaseDesktopFrame();
            if(desktop.PageActive)desktop.EndPage();
            return true;
        }

        // Formation and archived reports are popups. They can sit directly over mainView.
        bool DesktopHasPage => services.UiStack.Current!=mainView || IsFormationPopupOpen ||
            worldOutcomePresenter?.IsArchiveVisible==true;

        void OpenDesktopReports(bool statistics)
        {
            if(singlePlayerSaves==null || activeSaveSlotId<=0)return;
            var snapshot=statistics ? services.WorldBattleReplay.Report ??
                singlePlayerSaves.RecentBattles(BattleFilter.All).FirstOrDefault(r=>!r.Story) : null;
            if(statistics && snapshot==null)
            {
                desktop.Note("暂无副本战斗统计");
                return;
            }
            OpenDesktopPage(()=>
            {
                EnsureWorldOutcomePresenter();
                worldOutcomePresenter.OpenHistory(singlePlayerSaves.RecentBattles,snapshot);
            });
        }

        void OpenDesktopPage(Action open,int functionId=0)
        {
            if(!LeaveDesktopPage(functionId))return;
            desktopPageDeadline=Time.unscaledTime+10;
            desktop.BeginPage();
            open();
            desktopPageOpened=DesktopHasPage;
        }

        void DesktopFailure(Exception ex)
        {
            ExitDesktop();
            Debug.LogError("[Desktop] "+ex);
            ShowToast("桌面版已安全退出，请检查窗口与显示设置",4);
        }

        void ExitDesktop()
        {
            desktopStartupPending=false;
            RestoreDesktopBackdrop();
            ReleaseDesktopFrame();
            desktopFramePrefab=null;
            var current=desktop;
            desktop=null;
            if(current==null)return;
            current.Dispose();
            desktopLoot.Clear();
            Debug.Log("[Desktop] restored");
        }

        DesktopTabbedFrame desktopFrame;
        GameObject desktopFramePrefab;

        void ReleaseDesktopFrame()
        {
            desktopFrame?.Dispose();
            desktopFrame = null;
        }

        void RefreshDesktopFrame()
        {
            // Draw owns two private OneLevelLayer instances. All the other hubs
            // share a single frame. Side menus on the left and full scenes keep
            // their own presentation.
            Transform owner = null;
            bool draw = desktop.PageActive && IsDrawOpen && drawPresenter != null;
            if (draw)
                owner = drawPresenter.DesktopPreviewFrame;
            else if (desktop.PageActive && oneLevelFrameCoordinator?.Mode == OneLevelFrameMode.Standard
                && oneLevelFrameView?.GameObject != null)
                owner = oneLevelFrameView.GameObject.transform;

            if (!DesktopTabbedFrame.CanShow(owner))
            {
                ReleaseDesktopFrame();
                return;
            }
            if (desktopFrame == null || !desktopFrame.Owns(owner))
            {
                ReleaseDesktopFrame();
                desktopFrame = new DesktopTabbedFrame(desktopFramePrefab, owner,
                    mainCloudView?.GameObject?.transform, draw);
            }
            if (draw)
                desktopFrame.Attach(drawPresenter.DesktopPreviewContent);
            else
            {
                void Attach(IUiStackView view, bool inventory = false)
                {
                    if (view?.GameObject != null) desktopFrame.Attach(view.GameObject.transform, inventory);
                }
                Attach(jingJieView);
                Attach(bagView);
                Attach(mailView);
                Attach(settingsView);
                Attach(heroDetailView);
                Attach(heroListView);
                Attach(heroBagView);
                desktopFrame.AlignHeroActions(heroBagView?.GameObject?.transform);
                Attach(heroRecycleView);
                Attach(heroEquipmentFragmentView);
                Attach(heroEquipmentListView, true);
                // These roots must keep their relative order. Equipment/treasure
                // cultivation already hosts its subpages under a common shell.
                Attach(heroCultivationView);
                Attach(heroLevelUpView);
                Attach(heroStarUpView);
                Attach(heroBreakView);
                Attach(heroCultivateView);
                Attach(heroInfoView);
                Attach(heroEquipmentCultivateView);
            }
            desktopFrame.Refresh();
        }

        readonly List<DesktopTabbedFrame.Mask> desktopBackdrop = new List<DesktopTabbedFrame.Mask>();

        void RestoreDesktopBackdrop()
        {
            foreach (var mask in desktopBackdrop) mask.Restore();
            desktopBackdrop.Clear();
        }

        void HideDesktopBackdrop()
        {
            // Suppress scenery under translucent shadows without changing the UI stack.
            if (desktopBackdrop.Count == 0)
            {
                void Hide(GameObject go)
                {
                    if (go) desktopBackdrop.Add(new DesktopTabbedFrame.Mask(go.transform));
                }
                Hide(mainView?.GameObject);
                Hide(mainCloudView?.GameObject);
                Hide(oneLevelFrameView?.FindNode("Layer/Bg"));
            }
            foreach (var mask in desktopBackdrop) mask.Apply();
        }

        // The shop and the gameplay hub share the same popup, including the pages
        // mounted beside it (e.g. Money Tree and Quiz). The wheel hides that popup.
        Transform DesktopPopupFrame()
        {
            if (!desktop.PageVisible) return null;

            Transform Visible(UnityUiView view, string path)
            {
                if (view?.GameObject == null || !view.GameObject.activeInHierarchy) return null;
                var node = view.FindNode(path);
                return node && node.activeInHierarchy ? node.transform : null;
            }

            var popup = Visible(happyWheelView, "Panel")
                ?? Visible(heroRebirthChooseFrameView, "shopBg")
                ?? Visible(bagPopupFrameView, "shopBg")
                ?? Visible(gameplayView, "shopBg")
                ?? Visible(worldBattleStatisticsView, "Report/Page");
            if (popup || desktopFrame != null) return popup;

            // Standalone formation and the book/recycle pages have no visible tab strip.
            return Visible(formationPopupView, "Bg")
                ?? (oneLevelFrameCoordinator?.Mode == OneLevelFrameMode.Standard
                    ? Visible(oneLevelFrameView, "Panel_12") : null);
        }

        // EventSystem and Escape can pop the final page after Update. Close its host before
        // rendering the next frame, including pages that pop UiStack directly.
        void LateUpdate()
        {
            if(desktop==null)return;
            try
            {
                if(desktop.PageVisible && !DesktopHasPage)
                {
                    desktop.EndPage();
                    desktopRefresh=0;
                }
                RefreshDesktopFrame();
                // Portraits and the cinematic bar extend beyond the page cutout.
                bool dialogue = IsStoryDialogueOpen;
                var popup = dialogue ? null : DesktopPopupFrame();
                if (popup && desktopFrame == null) HideDesktopBackdrop();
                else RestoreDesktopBackdrop();
                desktop.FitPage(dialogue || popup ? null : desktopFrame?.Outline, popup);
            }
            catch(Exception ex){DesktopFailure(ex);}
        }

        void TickDesktop()
        {
            // Role and realm data can arrive after the main view. Consume the preference once per login.
            if(desktopStartupPending && desktop==null && DesktopReady && services.UiStack.Current==mainView)
                StartDesktopSession();
            var d=desktop;
            if(d==null)return;
            try
            {
                if(!DesktopReady || activeSaveSlotId!=desktopSlot || services.Network.SessionVersion!=desktopSessionId)
                {ExitDesktop();return;}
                if(d.GuidingBattle && !DesktopChapterLesson)d.HideBattleGuide();
                var w=services.World;
                // Desktop startup can precede the first chapter snapshot.
                if(desktopStartStage==0 && w.CurrentStageId!=0)
                {
                    desktopStartStage=w.CurrentStageId;
                    d.RefreshReport();
                }
                var playback=worldBattlePlaybackCoroutine!=null && battlePlaybackContext==BattlePlaybackContext.World
                    ? worldBattleWorldPresenter:null;
                if(d.Playback!=playback)desktopRefresh=0;
                d.Playback=playback;
                if(playback!=null)d.SpeedMultiplier=playback.SpeedDisplayMultiplier;
                d.World=w;d.AutoNext=worldChainAutoNext;d.Retry=worldChainAuto;
                d.Selected=w.SelectedChapterId;
                d.Busy=DesktopBusy && !(d.PageActive && CanShowWorldBattleUi());
                d.CanResumeResult=worldResultWaitingInCity;
                d.State=services.JingJie;
                d.CanUpgrade=CanDesktopUpgrade;
                d.Sex=services.Player.Sex;
                if(Time.unscaledTime>=desktopRefresh || d.Realm==null || d.Realm.Id!=d.State.CurrentId)
                {
                    desktopRefresh=Time.unscaledTime+.25f;
                    d.CanStart=CanDesktopFight;
                    jingJieConfig=jingJieConfig??new JingJieConfigData();
                    d.Realm=jingJieConfig.Get(d.State.CurrentId);
                    d.RealmName=d.Realm.Name;
                    string stage=w.Stages.FirstOrDefault(s=>s.Id==(d.Playback!=null && desktopFought>0?desktopFought:w.SelectedStageId))?.Name;
                    d.BattleStatus=IsStoryDialogueOpen?string.Empty:
                        d.Busy?desktopStop?"本场后停战":d.Playback==null?"前往下一关…":(w.SelectedChapterName+"  "+stage).Trim():
                        d.CanResumeResult?"战斗结束，点击查看结算":desktopMessage??(StoryBlocksAutoNext?"完成引导后开启自动推图":"点击战场打开推图面板");
                }
                if(d.PageActive)
                {
#if UNITY_EDITOR_WIN
                    if(d.PageWindowClosed)
                    {
                        if(DesktopHasPage && !IsStoryDialogueOpen)HandleBack();
                        if(desktop!=d)return;
                        if(DesktopHasPage)d.ReopenPageWindow();
                    }
#endif
                    d.PollPageInput();
                    if(desktop!=d)return;
                    // Async requests can leave the city on top for several frames. Reveal only
                    // after the destination has had a frame to render in the hidden player.
                    bool onPage=DesktopHasPage;
                    if(onPage || (!desktopPageOpened && Time.unscaledTime<desktopPageDeadline))
                    {
                        d.TickPage(onPage && desktopPageOpened);
                        if(onPage)desktopPageOpened=true;
                        return;
                    }
                    d.EndPage();
                    if(!desktopPageOpened)d.Note("页面未打开，请重试");
                    desktopRefresh=0;
                }
                d.Tick();
            }
            catch(Exception ex){DesktopFailure(ex);}
        }

        bool CanDesktopUpgrade => jingJieConfig!=null && jingJieConfig.TryGet(services.JingJie.NextId,out var next)
            && JingJieUpgradeEligibility.Evaluate(services.JingJie,next)==JingJieUpgradeBlock.None;

        void HandleDesktopRequest(DesktopSession.Route action,uint chapter)
        {
            if(desktop==null)return;
            if(action==DesktopSession.Route.Upgrade)
            {
                if(DesktopReady && CanDesktopUpgrade && !desktop.BreakingThrough)RequestJingJieUpgrade();
                return;
            }
            if(action==DesktopSession.Route.Speed)
            {
                if(desktop.Playback!=null)
                {
                    desktop.Playback.CycleSpeed(chapter!=0);
                    desktop.SpeedMultiplier=desktop.Playback.SpeedDisplayMultiplier;
                }
                else
                {
                    int step=NextWorldBattleSpeedStep(LoadWorldBattleSpeedStep(),chapter!=0);
                    SaveWorldBattleSpeedStep(step);
                    desktop.SpeedMultiplier=WorldBattlePlaybackPresenter.PlayerSpeedLabel(step);
                }
                return;
            }
            if(action==DesktopSession.Route.Advance)
            {
                SetWorldChainAutoNext(chapter!=0);
                desktop.AutoNext=worldChainAutoNext;
                if(worldChainAutoNext)desktopStop=false;
                desktopRefresh=0;
                return;
            }
            if(action==DesktopSession.Route.Challenge || action==DesktopSession.Route.Fight)
            {
                if(action==DesktopSession.Route.Challenge && (chapter==0 || DesktopBusy))
                {
                    SetWorldChainAuto(chapter!=0);
                    desktop.Retry=worldChainAuto;
                    if(worldChainAuto)desktopStop=false;
                    desktopRefresh=0;
                    return;
                }
                if(DesktopBusy || !CanDesktopFight || services.UiStack.Current!=mainView)return;
                // Preserve the player's separate auto-advance choice.
                desktopStop=false;desktopStalls=0;desktopBlockedStage=0;
                desktopMessage=null;
                if(action==DesktopSession.Route.Challenge)SetWorldChainAuto(true);
                RequestDesktopBattle(pendingRewardPreviewChapter!=0 ? pendingRewardPreviewChapter :
                    services.World.SelectedChapterId!=0 ? services.World.SelectedChapterId : services.World.CurrentChapterId);
                return;
            }
            if(action==DesktopSession.Route.Pause)
            {
                desktopStop=true;SetWorldChainAuto(false);SetWorldChainAutoNext(false);
                desktop.Note("本场结束后停止推图");
                return;
            }
            if(action==DesktopSession.Route.Start || action==DesktopSession.Route.Loop || action==DesktopSession.Route.Chapter)
            {
                if(!CanDesktopFight){desktop.Note("请先返回游戏处理剧情或结算");return;}
                var w=services.World;
                bool next=action==DesktopSession.Route.Start;
                if(chapter==0)chapter=next||w.SelectedChapterId==0?w.CurrentChapterId:w.SelectedChapterId;
                if(chapter>w.CurrentChapterId || !w.Chapters.Any(c=>c.Id==chapter)) {desktop.Note("章节尚未解锁");return;}
                EnsureWorldPresenter();
                desktopStop=false;desktopStalls=0;desktopBlockedStage=0;
                desktopMessage=null;
                SetWorldChainAuto(true);SetWorldChainAutoNext(next);
                if(DesktopBusy){desktop.Note(next?"继续自动推图":"当前章节循环");return;}
                if(services.UiStack.Current!=mainView){desktop.Note("请先返回主城");return;}
                RequestDesktopBattle(chapter);
                return;
            }
            switch(action)
            {
                case DesktopSession.Route.History: OpenDesktopReports(false);break;
                case DesktopSession.Route.Statistics: OpenDesktopReports(true);break;
                case DesktopSession.Route.Formation: OpenDesktopPage(HandleWorldFormationPopupClick);break;
                case DesktopSession.Route.World: OpenDesktopPage(HandleWorldClick);break;
                case DesktopSession.Route.Gear: OpenDesktopPage(RequestBagFromEntry);break;
                case DesktopSession.Route.Return: ExitDesktop();break;
            }
        }

        // Both entry points use the real chapter request. The lesson never changes auto-next.
        void RequestDesktopBattle(uint chapter)
        {
            desktopStop=false;
            battlePlaybackContext=BattlePlaybackContext.World;
            worldBattleForegroundRequested=false;
            worldBattleBackgrounded=true;worldPresenter.Suspended=true;
            bool awaitingPreview=pendingRewardPreviewChapter==chapter;
            pendingRewardPreviewChapter=0;
            pendingAutoNextChapter=chapter;
            desktopRefresh=0;
            if(!awaitingPreview)InvokeLuaOrFail(onWorldRequestChapter,"World.RequestChapter",(double)chapter);
        }

        static string DesktopProgress(uint start,uint current)
        {
            if(!WorldVisualCatalog.TryGetMainStagePosition(current,out uint chapter,out int step))
                return "同步中";
            string now=$"第{chapter}章第{step}关";
            if(start==current || !WorldVisualCatalog.TryGetMainStagePosition(start,out uint fromChapter,out int fromStep))
                return now;
            return $"第{fromChapter}章第{fromStep}关 → {now}";
        }

        (string summary,WorldPresenter presenter,(RewardRecord item,ulong amount)[] rewards) DesktopReport()
        {
            var elapsed=TimeSpan.FromSeconds(Math.Max(0,Time.realtimeSinceStartup-desktopStarted));
            var lines=new[]{
                $"时长  {(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}",
                $"修炼经验  +{desktopExperience:N0}",
                $"推进  {DesktopProgress(desktopStartStage,services.World.CurrentStageId)}",
                $"胜  {desktopWins}        负  {desktopLosses}",
                $"章节通关  {desktopBosses} 次"};
            if(desktopLoot.Count>0 && worldPresenter==null)EnsureWorldPresenter();
            return (string.Join("\n",lines),worldPresenter,
                desktopLoot.Values.OrderByDescending(x=>x.item.Quality).ToArray());
        }

        void DesktopVictory(uint fought,int chainTotal)
        {
            if(desktop==null)return;
            desktopFought=fought;
            desktopWins++;
            if(worldChainNextStageId==0 && chainTotal>0)
            {
                desktopBosses++;
                activeGameplay?.RecordDesktopWin(fought);
            }
            if(fought==desktopBlockedStage){desktopStalls=0;desktopBlockedStage=0;}
            RewardRecord best=default;
            foreach(var item in pendingRewards)
            {
                if(item.Amount==0)continue;
                var k=(item.Type,item.Id);
                desktopLoot.TryGetValue(k,out var existing);
                desktopLoot[k]=(item,existing.amount+item.Amount);
                if(item.Quality>=desktop.Quality && (best.Amount==0||best.Quality<item.Quality))best=item;
            }
            // The battle transaction already credited each reward. Only update the receipt.
            desktop.RefreshReport();
            if(best.Amount>0)desktop.Note(best.Name+" × "+best.Amount,2);
        }

        void DesktopDefeat()
        {
            if(desktop==null)return;
            desktopLosses++;
            desktop.RefreshReport();
            desktopFought=services.World.SelectedStageId;
            if(desktopFought!=desktopBlockedStage){desktopStalls=0;desktopBlockedStage=desktopFought;}
            if(++desktopStalls>=desktop.FailureLimit && desktop.FailureLimit>0)
            {
                desktopStop=true;
                desktop.Note("已卡关，暂停重试",5);
            }
        }
#else
        bool DesktopActive => false;
        void EnterDesktop() => ShowToast("桌面版仅支持 Windows");
        void TickDesktop() {}
        void ExitDesktop() {}
        void DesktopDefeat() {}
        void DesktopVictory(uint fought,int chainTotal) {}
#endif
        bool PresentDesktopBreakthrough(JingJieTrial trial)
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            var session=desktop;
            if(!DesktopActive)return false;
            if(session.BreakingThrough)return true;
            if(!trial.Big)services.JingJie.ConsumeUpgradeEffect();
            session.PlayBreakthrough(trial.Damages?.Length??0,CultivationRules.LightningMilliseconds/1000f,()=>
            {
                if(trial.Big)FinishCultivationTrial(trial);
                session.Note(trial.Success?"突破至"+session.RealmName:"渡劫失败，继续修炼");
            });
            return true;
#else
            return false;
#endif
        }

        void RecordDesktopExperience(ulong amount)
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (desktop==null || amount==0)return;
            desktopExperience+=amount;
            desktop.RefreshReport();
            desktop.ShowExperience(amount);
#endif
        }
        bool desktopStop;
        bool FinishDesktopStop()
        {
            if(!desktopStop)return false;
            desktopStop=false;
            worldChainWalkFromStageId=0;
            worldBattleInFlight=false;
            worldBattleRuntime.PendingResult=false;
            worldBattleForegroundRequested=false;
            worldBattleWorldPresenter?.Hide();
            SetWorldChainAuto(false);SetWorldChainAutoNext(false);
            CancelWorldChain();
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            desktopMessage="推图已暂停";
            desktop?.Note(desktopMessage);
#endif
            return true;
        }
    }
}
