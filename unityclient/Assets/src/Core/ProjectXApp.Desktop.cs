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
            try
            {
                var refs=settingsView.GameObject.GetComponent<SettingsPageReferences>();
                var layout=refs.DesktopStage;
                desktopFramePrefab=refs.DesktopTabbedWindow;
                if(!desktopFramePrefab)throw new InvalidOperationException("未绑定桌面页签窗口预制体");
                if(!layout)throw new InvalidOperationException("未找到桌面展示预制体");
                if(!TryHandleJingJieBack() && IsSettingsOpen)HandleBack();
                if(IsSettingsOpen || services.UiStack.Current!=mainView)
                { ShowToast("请从主城设置进入桌面版");return; }
                desktop=new DesktopSession(layout);
                desktop.Requested=HandleDesktopRequest;
                desktop.GetReport=DesktopReport;
                BindDesktopEntries();
                desktopSlot=activeSaveSlotId;desktopSessionId=services.Network.SessionVersion;
                desktopStarted=Time.realtimeSinceStartup;desktopRefresh=0;
                desktopWins=desktopBosses=desktopLosses=desktopStalls=0;
                desktopBlockedStage=desktopFought=0;
                desktopMessage=null;
                desktopExperience=0;
                desktopStartStage=services.World.CurrentStageId;
                desktopLoot.Clear();
                TickDesktop();
                if(desktop!=null)Debug.Log("[Desktop] entered "+desktop.Diagnostics);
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
            Bind("World",HandleWorldClick);
            Bind("Desktop",HandleSettingsClick);
        }

        void OpenDesktopPage(Action open,int functionId=0)
        {
            if(desktop==null || !DesktopReady)return;
            if(IsStoryDialogueOpen || desktop.BreakingThrough || services.JingJie.UpgradePending ||
                (desktop.PageActive && !desktop.PageVisible))
            {
                desktop.Note("请先完成当前操作");
                return;
            }
            if(functionId!=0)
            {
                var unlock=FunctionUnlockCatalog.Resolve(functionId);
                if(services.Player.Level<unlock.OpenLevel)
                {
                    desktop.Note($"达到{CultivationDisplay.Name(unlock.OpenLevel)}后解锁");
                    return;
                }
            }
            // Let each feature unwind its own state. Do not discard a dialogue or a nested flow.
            if(desktop.PageVisible && services.UiStack.Count==2 && services.UiStack.Current!=mainView)
                HandleBack();
            if(desktop==null)return;
            if(services.UiStack.Current!=mainView)
            {
                desktop.Note("请先关闭当前子页面");
                return;
            }
            ReleaseDesktopFrame();
            if(desktop.PageActive)desktop.EndPage();
            desktopPageDeadline=Time.unscaledTime+10;
            desktop.BeginPage();
            open();
            desktopPageOpened=services.UiStack.Current!=mainView;
        }

        void DesktopFailure(Exception ex)
        {
            ExitDesktop();
            Debug.LogError("[Desktop] "+ex);
            ShowToast("桌面版已安全退出，请检查窗口与显示设置",4);
        }

        void ExitDesktop()
        {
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

        // EventSystem and Escape can pop the final page after Update. Close its host before
        // rendering the next frame, including pages that pop UiStack directly.
        void LateUpdate()
        {
            if(desktop==null)return;
            try
            {
                if(desktop.PageVisible && services?.UiStack.Current==mainView && !IsStoryDialogueOpen)
                {
                    desktop.EndPage();
                    desktopRefresh=0;
                }
                RefreshDesktopFrame();
                desktop.FitPage(desktopFrame?.Outline);
            }
            catch(Exception ex){DesktopFailure(ex);}
        }

        void TickDesktop()
        {
            var d=desktop;
            if(d==null)return;
            try
            {
                if(!DesktopReady || activeSaveSlotId!=desktopSlot || services.Network.SessionVersion!=desktopSessionId)
                {ExitDesktop();return;}
                if(d.PageActive)
                {
#if UNITY_EDITOR_WIN
                    if(d.PageWindowClosed)
                    {
                        if(services.UiStack.Current!=mainView && !IsStoryDialogueOpen)HandleBack();
                        if(desktop!=d)return;
                        if(services.UiStack.Current!=mainView)d.ReopenPageWindow();
                    }
#endif
                    d.PollPageInput();
                    if(desktop!=d)return;
                    // Async requests can leave the city on top for several frames. Reveal only
                    // after the destination has had a frame to render in the hidden player.
                    bool onPage=services.UiStack.Current!=mainView;
                    if(onPage || IsStoryDialogueOpen || (!desktopPageOpened && Time.unscaledTime<desktopPageDeadline))
                    {
                        d.TickPage(onPage && desktopPageOpened);
                        if(onPage)desktopPageOpened=true;
                        return;
                    }
                    d.EndPage();
                    if(!desktopPageOpened)d.Note("页面未打开，请重试");
                    desktopRefresh=0;
                }
                var w=services.World;
                d.Playback=worldBattlePlaybackCoroutine!=null && battlePlaybackContext==BattlePlaybackContext.World
                    ? worldBattleWorldPresenter:null;
                d.World=w;d.AutoNext=worldChainAutoNext;d.Retry=worldChainAuto;
                d.Selected=w.SelectedChapterId;
                d.Busy=DesktopBusy;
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
                    d.BattleStatus=IsStoryDialogueOpen?"剧情待处理，请返回游戏":
                        d.Busy?desktopStop?"本场后停战":d.Playback==null?"前往下一关…":(w.SelectedChapterName+"  "+stage).Trim():
                        d.CanResumeResult?"战斗结束，点击查看结算":desktopMessage??(StoryBlocksAutoNext?"完成引导后开启自动推图":"点击战场打开推图面板");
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
                // Same authoritative chapter request and continuation as a background boss victory.
                battlePlaybackContext=BattlePlaybackContext.World;
                worldBattleForegroundRequested=false;
                worldBattleBackgrounded=true;worldPresenter.Suspended=true;
                pendingRewardPreviewChapter=0;
                pendingAutoNextChapter=chapter;
                desktopRefresh=0;
                InvokeLuaOrFail(onWorldRequestChapter,"World.RequestChapter",(double)chapter);
                return;
            }
            switch(action)
            {
                case DesktopSession.Route.World: OpenDesktopPage(HandleWorldClick);break;
                case DesktopSession.Route.Gear: OpenDesktopPage(RequestBagFromEntry);break;
                case DesktopSession.Route.Return: ExitDesktop();break;
            }
        }

        string DesktopReport()
        {
            var elapsed=TimeSpan.FromSeconds(Math.Max(0,Time.realtimeSinceStartup-desktopStarted));
            var lines=new List<string>{
                $"时长  {(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}    修炼经验 +{desktopExperience:N0}",
                $"推进  {desktopStartStage} → {services.World.CurrentStageId}",
                $"胜 {desktopWins}    首领 {desktopBosses}    败 {desktopLosses}"};
            int shown=0;
            foreach(var v in desktopLoot.Values.OrderByDescending(x=>x.item.Quality))
            {
                if(shown++==10)break;
                lines.Add(v.item.Name+"   × "+v.amount.ToString("N0"));
            }
            if(desktopLoot.Count>10)lines.Add("共 "+desktopLoot.Count+" 种收获，可到背包查看");
            return string.Join("\n",lines);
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
            if(best.Amount>0)
            {
                desktop.Treasure();
                desktop.Note(best.Name+" × "+best.Amount,2);
            }
        }

        void DesktopDefeat()
        {
            if(desktop==null)return;
            desktopLosses++;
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
