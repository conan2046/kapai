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
        bool DesktopActive => desktop!=null;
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
            if(desktop!=null)return;
            if(!DesktopReady || !IsSettingsOpen) {ShowToast("请先进入存档并等待同步");return;}
            try
            {
                var layout=settingsView.GameObject.GetComponent<SettingsPageReferences>().DesktopStage;
                if(!layout)throw new InvalidOperationException("未找到桌面展示预制体");
                if(!TryHandleJingJieBack() && IsSettingsOpen)HandleBack();
                if(IsSettingsOpen || services.UiStack.Current!=mainView)
                { ShowToast("请从主城设置进入桌面版");return; }
                desktop=new DesktopSession(layout);
                desktop.Requested=HandleDesktopRequest;
                desktop.GetReport=DesktopReport;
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

        void DesktopFailure(Exception ex)
        {
            ExitDesktop();
            Debug.LogError("[Desktop] "+ex);
            ShowToast("桌面版已安全退出，请检查窗口与显示设置",4);
        }

        void ExitDesktop()
        {
            var current=desktop;
            desktop=null;
            if(current==null)return;
            current.Dispose();
            desktopLoot.Clear();
            Debug.Log("[Desktop] restored");
        }

        void TickDesktop()
        {
            var d=desktop;
            if(d==null)return;
            try
            {
                if(!DesktopReady || activeSaveSlotId!=desktopSlot || services.Network.SessionVersion!=desktopSessionId)
                {ExitDesktop();return;}
                var w=services.World;
                d.Playback=worldBattlePlaybackCoroutine!=null && battlePlaybackContext==BattlePlaybackContext.World
                    ? worldBattleWorldPresenter:null;
                d.World=w;d.AutoNext=worldChainAutoNext;d.Retry=worldChainAuto;
                d.Selected=w.SelectedChapterId;
                d.Busy=DesktopBusy;
                d.CanResumeResult=worldResultWaitingInCity;
                d.State=services.JingJie;
                d.Sex=services.Player.Sex;
                d.Heroes=services.Heroes;
                if(Time.unscaledTime>=desktopRefresh || d.Realm==null)
                {
                    desktopRefresh=Time.unscaledTime+.25f;
                    d.CanStart=CanDesktopFight;
                    jingJieConfig=jingJieConfig??new JingJieConfigData();
                    d.Realm=jingJieConfig.Get(d.State.CurrentId);
                    d.RealmName=d.Realm.Name;
                    d.Garden=dongFuDotGarden;d.Alchemy=dongFuDotAlchemy;
                    d.AlertHerbs=redDots.IsVisible(DongFuDot+".0");
                    d.AlertPills=redDots.IsVisible(DongFuDot+".2");
                    d.AlertBooks=redDots.IsVisible(DongFuDot+".4");
                    string stage=w.Stages.FirstOrDefault(s=>s.Id==(d.Playback!=null && desktopFought>0?desktopFought:w.SelectedStageId))?.Name;
                    d.BattleStatus=IsStoryDialogueOpen?"剧情待处理，请返回游戏":
                        d.Busy?desktopStop?"本场后停战":d.Playback==null?"前往下一关…":(w.SelectedChapterName+"  "+stage).Trim():
                        d.CanResumeResult?"战斗结束，点击查看结算":desktopMessage??(StoryBlocksAutoNext?"完成引导后开启自动推图":"右键开始推图");
                }
                d.Tick();
            }
            catch(Exception ex){DesktopFailure(ex);}
        }

        void HandleDesktopRequest(DesktopSession.Route action,uint chapter)
        {
            if(desktop==null)return;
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
            ExitDesktop();
            if(IsStoryDialogueOpen || !DesktopReady || services.UiStack.Current!=mainView)return;
            switch(action)
            {
                case DesktopSession.Route.World: HandleWorldClick();break;
                case DesktopSession.Route.Realm: HandleJingJieClick();break;
                case DesktopSession.Route.Home: ShowDongFu();break;
                case DesktopSession.Route.Gear: HandleBagClick();break;
                case DesktopSession.Route.Garden: ShowDongFu();ShowDongFuBuilding(0);break;
                case DesktopSession.Route.Spirit: ShowDongFu();ShowDongFuBuilding(1);break;
                case DesktopSession.Route.Alchemy: ShowDongFu();ShowDongFuBuilding(2);break;
                case DesktopSession.Route.Library: ShowDongFu();ShowDongFuBuilding(4);break;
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
            if(worldChainNextStageId==0 && chainTotal>0)desktopBosses++;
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
        void RecordDesktopExperience(ulong amount)
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (desktop != null) desktopExperience += amount;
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
