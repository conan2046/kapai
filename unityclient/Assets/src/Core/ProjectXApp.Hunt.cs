using System.Collections;
using System.Linq;
using ProjectX.Data;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        ChapterHunt hunt;
        int huntStars;
        uint returningToStage;
        int storyOriginSession=-1;
        bool ActiveHunt=>hunt!=null && hunt.Running && hunt.Session==services.Network.SessionVersion;
        bool HuntStopped=>ActiveHunt && hunt.Stopped;

        void PrepareHunt(ChapterHunt plan)
        {
            if(BusyForGuide || ActiveHunt){ShowToast("请先完成当前战斗",2f);return;}
            if(!CanHunt(plan)){ShowToast("请检查章节进度和背包空间",2f);return;}
            var world=services.World;
            plan.Session=services.Network.SessionVersion;
            plan.Origin=worldFormationReturnPending?world.SelectedChapterId:world.CurrentChapterId;
            plan.OriginStage=worldFormationReturnPending?world.SelectedStageId:world.CurrentStageId;
            plan.Story=!worldFormationReturnPending && storyOriginSession==plan.Session;
            hunt=plan;
            VisitGuideChapter(plan.Chapter);
            ShowToast("点击挑战开始定向刷取，取消自动挑战可在本场后停止",3f);
        }

        bool CanHunt(ChapterHunt plan)=>services.HeroEquipment.HasAuthoritativeState && services.HeroEquipment.Count<1000 &&
            plan.ValidFor(services.EquipmentCatalog,services.World,services.Player.Level);

        bool StartHuntIfPrepared()
        {
            if(hunt==null || ActiveHunt)return true;
            var world=services.World;
            if(hunt.Session!=services.Network.SessionVersion || world.SelectedChapterId!=hunt.Chapter)
            {hunt=null;return true;}
            if(!CanHunt(hunt) || world.Stages.Count==0 || !world.Stages[0].IsUnlocked)
            {
                worldPresenter.EndChainStage();
                worldPresenter.ShowChapterPage();
                ShowToast("请检查章节进度和背包空间",2f);
                return false;
            }
            hunt.PreviousAuto=worldChainAuto;
            hunt.PreviousNext=worldChainAutoNext;
            singlePlayerSaves?.KeepHuntOrigin(hunt.Story,
                hunt.Story ? services.FengShenStory.LevelId : hunt.OriginStage, world.MapType);
            hunt.Begin(services.HeroEquipment,world.Stages.Select(node=>node.Id));
            world.SelectStage(world.Stages[0].Id);
            SetWorldChainAutoNext(false);
            SetWorldChainAuto(true);
            return true;
        }

        public bool TrackTargetWin(double node,int complete,int salvaged,int converted,double first,double extra,int count)
        {
            var bag=services.HeroEquipment;
            if(ActiveHunt)return hunt.Win(bag,(uint)node,complete,salvaged,converted,(uint)first,(uint)extra,count);
            if(complete<0 || (first==0 && extra==0))return false;
            var wanted=EquipmentWishes.Selected(services.EquipmentCatalog,bag.Wanted);
            string Notice(uint uid,int bits)
            {
                if(uid==0 || !bag.TryGet(uid,out var item))return "";
                var tag=ChapterHunt.Highlight(item,bits&7,wanted,out int found);
                if(tag.Length==0)return "";
                string name=found>0?services.EquipmentCatalog.ResolveLine(found,1,0,0).Name:item.Definition.Name;
                return name+" · "+tag;
            }
            var message=string.Join("　",new[]{Notice((uint)first,complete>>1),Notice((uint)extra,complete>>4)}.Where(x=>x.Length>0));
            if(message.Length>0)ShowToast(message,2f);
            return false;
        }

        public bool TrackTargetDefeat(double node)
        {
            if(!ActiveHunt)return false;
            if(desktopStop){desktopStop=false;hunt.Stop("桌面模式已暂停");}
            return hunt.Defeat((uint)node);
        }

        bool StopHuntBetweenStages()
        {
            if(!ActiveHunt)return false;
            if(desktopStop){desktopStop=false;hunt.Stop("桌面模式已暂停");}
            if(!hunt.Stopped)return false;
            worldChainNextStageId=0;
            worldResultRewards=chainLoot.ToArray();
            chainLoot.Clear();
            worldBattleRuntime.PendingStars=huntStars;
            ShowWorldBattleResultNow(worldBattleRuntime.PendingStars,BattlePlaybackContext.World);
            return true;
        }

        void RestoreHuntSettings()
        {
            var plan=hunt;
            hunt=null;
            if(plan==null || !plan.Running)return;
            plan.Running=false;
            SetWorldChainAuto(plan.PreviousAuto);
            SetWorldChainAutoNext(plan.PreviousNext);
        }

        void FinishHunt()
        {
            var completed=hunt;
            RestoreHuntSettings();
            worldChainNextStageId=0;
            worldChainWalkFromStageId=0;
            worldBattleInFlight=false;
            CancelWorldChain();
            worldPresenter.ShowChapterPage();
            worldPresenter.ShowHunt(completed,services.HeroEquipment,uid=>StartCoroutine(CompareDrop(completed,uid)),back=>{
                if(!back)return;
                if(completed.Story)
                {
                    if(IsWorldOpen && !HandleBack())return;
                    InvokeLuaOrFail(onFengShenStoryClicked,"FengShenStory.Continue");
                    return;
                }
                uint destination=completed.Origin;
                if(destination==0 || !services.World.Chapters.Any(x=>x.Id==destination && x.OpenLevel<=services.Player.Level))
                    destination=services.World.CurrentChapterId;
                returningToStage=completed.OriginStage;
                worldPresenter.ShowWorld(destination);
                InvokeLuaOrFail(onWorldRequestChapter,"World.RequestChapter",(double)destination);
            });
        }

        IEnumerator CompareDrop(ChapterHunt plan,uint uid)
        {
            if(services.Formation.GetDisplayPosition(plan.Hero)==0 ||
                !services.HeroEquipment.TryGet(uid,out var gear) || gear.FormationPosition!=0 ||
                !plan.Matches(gear) || !plan.Found.Any(x=>x.Uid==uid))
            {ShowToast("装备或阵容已变化，请查看背包",2f);yield break;}
            worldFormationReturnPending=true;
            worldFormationReturnToChapters=true;
            HandleFormationClick();
            for(int i=0;i<180 && !heroHubOpen;i++)yield return null;
            if(!heroHubOpen || plan.Session!=services.Network.SessionVersion)yield break;
            yield return null;
            if(!heroHubOpen)yield break;
            InvokeLuaOrFail(onHeroSelected,"Hero.Select",plan.Hero);
            heroPresenter.SelectFromAuthority(plan.Hero);
            InspectGuideEquipment(plan.Hero,uid);
        }
    }
}
