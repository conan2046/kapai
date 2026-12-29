using ProjectX.UI;
using ProjectX.Data;
using System.Linq;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        private TeamGuidePresenter teamGuide;
        private uint guideChapter;
        private bool adjustingBattle;
        private bool reviewingPlans;
        // Leaving an idle chapter also hides the battle UI. Only a live chain or pending result blocks edits.
        private bool BusyForGuide => adjustingBattle || IsBattlePresentationActive || WorldChainRunning ||
            pendingAutoNextChapter != 0 || worldResultWaitingInCity || worldChainAutoSettlementCoroutine != null;

        private void BindTeamGuide()
        {
            var host=heroDetailView.GameObject;
            if(teamGuide?.IsFor(host)==true) return;
            teamGuide=new TeamGuidePresenter(host,heroListView,services.Formation,services.Player,services.World,
                services.Heroes,services.EquipmentCatalog,services.HeroEquipment,services.Resources,()=>heroPresenter.SelectedId,
                InspectGuideEquipment,VisitGuideChapter,SaveGuideProtection,msg=>ShowToast(msg,2f),RequestTeamPlan);
            teamGuide.BeginHunt=PrepareHunt;
        }

        private void InspectGuideEquipment(int hero,uint uid)
        {
            int pos=services.Formation.GetDisplayPosition(hero);
            if(pos<1 || !services.HeroEquipment.TryGet(uid,out var item) || item.FormationPosition!=0 || item.PendingSlot!=0)
            {ShowToast("该装备已发生变化",2f);return;}
            if(BlockWrongTutorialSlot(pos,item.Slot))return;
            if(!services.HeroEquipment.Items.Any(x=>x.FormationPosition==pos && x.Slot==item.Slot))
            {
                OpenHeroEquipmentSlot(pos,item.Slot,uid);
                return;
            }
            EnsureHeroEquipmentPresenter();
            heroEquipmentOpenedFromHeroDetails=true;
            heroEquipmentChangeView.BindClick("Layer/Popup/Btn_close", RestoreHeroAfterEquipmentSlot, true);
            heroEquipmentPresenter.InspectCandidate(pos,uid);
        }
        private void SaveGuideProtection(int flags,uint[] words)
        {
            InvokeLuaOrFail(onHeroEquipmentAffixReroll,"HeroEquipment.AffixReroll",
                (double)words[0],64d,(double)words[1],(double)EquipmentWishes.Pack(flags,words));
        }

        private void VisitGuideChapter(uint id)
        {
            if(BusyForGuide){ShowToast("请先结束当前战斗或退出结算",2f);return;}
            if(!services.World.HasChapterState || services.World.MapType!=1 || id>services.World.CurrentChapterId ||
                !services.World.Chapters.Any(c=>c.Id==id && c.OpenLevel<=services.Player.Level))
            {ShowToast("该章节尚未开放",2f);return;}
            teamGuide.Close();
            CloseHeroHub();
            guideChapter=id;
            HandleWorldClick();
        }

        private XLua.LuaFunction onTeamPlan;
        private float planDeadline;
        private int planSession;
        private void RequestTeamPlan(int action,int slot,uint version)
        {
            bool settled=reviewingPlans && adjustingBattle && !WorldChainRunning &&
                !worldResultWaitingInCity && pendingAutoNextChapter==0 && worldChainAutoSettlementCoroutine==null;
            if(BusyForGuide && !settled){ShowToast("请先结束当前战斗或退出结算",2f);return;}
            if(planSession==services.Network.SessionVersion && UnityEngine.Time.unscaledTime<planDeadline)return;
            planSession=services.Network.SessionVersion;
            planDeadline=UnityEngine.Time.unscaledTime+10;
            InvokeLuaOrFail(onTeamPlan,"HeroBuild.Team",action,slot,(double)version);
            StartCoroutine(WaitTeamReply(planSession));
        }
        private System.Collections.IEnumerator WaitTeamReply(int session)
        {
            using(var read=services.Lua.GetFunction("TakeTeamPlan"))
            {
                while(session==services.Network.SessionVersion && UnityEngine.Time.unscaledTime<planDeadline)
                {
                    yield return null;
                    if(session!=services.Network.SessionVersion)yield break;
                    var data=read.Call();
                    if(data==null || data.Length==0)continue;
                    if(data.Length!=10)break;
                    ApplyTeamPlan((bool)data[0],System.Convert.ToInt32(data[1]),System.Convert.ToInt32(data[2]),
                        System.Convert.ToDouble(data[3]),(string)data[4],(string)data[5],(string)data[6],
                        (string)data[7],(string)data[8],(string)data[9]);
                    yield break;
                }
            }
            if(session==services.Network.SessionVersion)ShowToast("阵容数据同步超时，请重新打开",2f);
        }
        private void ApplyTeamPlan(bool ok,int action,int slot,double version,string error,string current,
            string first,string second,string a,string b)
        {
            if(planSession!=services.Network.SessionVersion)return;
            planDeadline=0;
            if(!ok)
            {
                ShowToast(error,2.5f);
                teamGuide?.Close();
                return;
            }
            if(action==2)
            {
                teamGuide?.Close();
                services.HeroBuildSelections.Clear();
                pendingHeroEntry=HeroEntry.Formation;
                InvokeLuaOrFail(onHeroClicked,"Hero.OnClicked");
                ShowToast(slot==0?"已切换到方案一":"已切换到方案二",2f);
                return;
            }
            if(action==1)ShowToast(slot==0?"方案一已保存":"方案二已保存",2f);
            if(heroHubOpen)teamGuide?.ReceivePlans(checked((uint)version),current,first,second,a,b);
        }
    }
}
