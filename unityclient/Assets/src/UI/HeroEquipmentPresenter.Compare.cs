using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed partial class HeroEquipmentPresenter
    {
        private Transform ComparePanel => changeView.GameObject.transform.Find("GearCompare");
        public Func<HeroEquipmentRecord,string> RecommendWearer;
        public Func<int,int,bool> BlockTutorialWear;

        public void InspectCandidate(int position,uint uid)
        {
            if(!equipment.TryGet(uid,out var item)||item.FormationPosition!=0||item.PendingSlot!=0)return;
            var current=equipment.Items.FirstOrDefault(x=>x.FormationPosition==position && x.Slot==item.Slot);
            formationPosition=position;
            activeKind=HeroEquipmentKind.Equipment;
            returnToListOnDetailClose=false;
            detailFromHeroSlot=true;
            ShowChange(new DisplayRecord(current.Uid==0?item:current),current.Uid!=0);
            ShowComparison(uid);
        }

        private void SetCompareVisible(bool open)
        {
            ComparePanel.gameObject.SetActive(open);
            changeView.GameObject.transform.Find("Popup").gameObject.SetActive(!open);
            changeView.GameObject.transform.Find("Mask").gameObject.SetActive(!open);
        }

        private void BindCompareButton(Transform cell, DisplayRecord item)
        {
            bool canCompare = changeHasCurrentEquipped && changeCurrent.Kind == HeroEquipmentKind.Equipment
                && item.Kind == HeroEquipmentKind.Equipment && changeCurrent.Uid != item.Uid;
            Visible(cell,"Compare",canCompare);
            Visible(cell,"WearOther",canCompare);
            Visible(cell,"CompareAttr",canCompare);
            Visible(cell,"Btn_yangcheng",!canCompare);
            Visible(cell,"Atrribute_1",!canCompare);
            if (!canCompare) return;
            Label(cell,"CompareAttr", cell.Find("Atrribute_1").GetComponent<Text>().text);
            Visible(cell,"WearOther/Remind",!dismantling &&
                Enumerable.Range(0,4).Any(mode => canCultivate?.Invoke(item.Uid,item.Kind,mode) == true));
            ActionButton(cell,"Compare",()=> ShowComparison(item.Uid));
            var quick=EquipmentPreview.Select(equipment,getHeroAtDisplayPosition,formationPosition,item.Uid);
            ActionButton(cell,"WearOther",()=> WearCandidate(quick),quick!=null);
        }

        private void StalePair()
        {
            SetCompareVisible(false);
            showFeedback?.Invoke("装备或阵容已变化，请重新选择");
            RenderChange();
        }

        private void WearCandidate(EquipmentPreview choice)
        {
            if (choice==null || !choice.CanWear(equipment,getHeroAtDisplayPosition)) { StalePair();return; }
            if (BlockTutorialWear?.Invoke(choice.Position,choice.Candidate.Slot)==true) return;
            wearEquipment?.Invoke(choice.Candidate.Uid,choice.Position);
            SetCompareVisible(false);
            changeView.SetVisible(false);
        }

        private void ShowComparison(uint uid,int position=0)
        {
            if(position==0)position=formationPosition;
            var choice=EquipmentPreview.Select(equipment,getHeroAtDisplayPosition,position,uid);
            if(choice==null || choice.Candidate.Slot!=changeCurrent.Slot) { StalePair();return; }
            var current=choice.Current;
            var candidate=choice.Candidate;
            var panel=ComparePanel;
            Label(panel,"Advice",RecommendWearer?.Invoke(candidate)??"");
            for(int i=0;i<5;++i)
            {
                int pos=i+1,id=getHeroAtDisplayPosition(pos);
                var pick=panel.Find("Pick"+i);
                bool present=id>0 && HeroCatalog.TryGet(id,out _);
                pick.gameObject.SetActive(present);
                if (!present || !HeroCatalog.TryGet(id,out var hero)) continue;
                Visible(pick,"Selected",pos==position);
                LootView.Picture(pick.Find("Frame"),resources.LoadHeroPortrait(hero.Picture),hero.Quality,resources);
                Label(pick,"Name",hero.Name,ItemQualityVisual.NameColor(hero.Quality));
                ActionButton(panel,pick.name,()=>{
                    if(getHeroAtDisplayPosition(pos)!=id){StalePair();return;}
                    ShowComparison(uid,pos);
                });
            }
            bool same=current.Uid==candidate.Uid;
            string notice="仅预览所选神将，确认后才更换装备。";
            if(same)notice="这位神将已经穿戴此装备。";
            else if(current.PendingSlot!=0)notice="请先选择当前装备的重铸结果。";
            else if(choice.PreviousOwner>0 && HeroCatalog.TryGet(choice.PreviousOwner,out var from))
                notice=current.Uid==0?$"确认后将从{from.Name}身上卸下此装备。":$"确认后将与{from.Name}交换该部位装备。";
            Label(panel,"Notice",notice);
            BindCompareCard(panel.Find("Current"),current);
            BindCompareCard(panel.Find("Candidate"),candidate);
            long difference=(long)candidate.BaseAttributeValue-current.BaseAttributeValue;
            bool comparable=current.Uid==0 || current.BaseAttributeType==candidate.BaseAttributeType;
            Label(panel,"Candidate/Delta",!comparable?"属性不同":difference==0 ? "相同" : SignedStat(candidate.BaseAttributeType,difference),
                !comparable?Dim:difference>0 ? Green : difference<0 ? Red : Dim);
            var scroll=panel.Find("View").GetComponent<ScrollRect>();
            var body=scroll.content;
            BindCompareStats(body.Find("Stats"),current,candidate);
            int prior=current.Lines?.Length??0;
            int length=Math.Max(prior,candidate.Lines.Length);
            Visible(body,"Lines",length>0);
            for(int i=0;i<3;++i)
            {
                Transform pair=body.Find("Pair"+i);
                pair.gameObject.SetActive(i<length);
                if(i>=length) continue;
                BindCompareLine(pair,"Left",current,i);
                BindCompareLine(pair,"Right",candidate,i);
                Visible(pair,"Less",i>=candidate.Lines.Length);
                Visible(pair,"More",i>=prior);
            }
            ActionButton(panel,"Close",()=> SetCompareVisible(false));
            ActionButton(panel,"Back",()=> SetCompareVisible(false));
            ActionButton(panel,"Confirm",()=> WearCandidate(choice),!same && current.PendingSlot==0);
            SetCompareVisible(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(body);
            scroll.StopMovement();
            scroll.verticalNormalizedPosition=1f;
        }

        private void BindCompareCard(Transform card, HeroEquipmentRecord gear)
        {
            Visible(card,"Gear",gear.Uid!=0);
            if(gear.Uid==0)
            {
                Label(card,"Name","未穿戴",Dim);
                Label(card,"Base","");
                return;
            }
            LootView.Picture(card.Find("Gear"),resources.LoadEquipmentIcon(gear.Definition.Picture),
                gear.Definition.Quality,resources);
            Label(card,"Name",gear.Definition.Name,ItemQualityVisual.NameColor(gear.Definition.Quality));
            Label(card,"Base","基础"+AttributeName(gear.BaseAttributeType)+"   +"+gear.BaseAttributeValue);
        }

        private void BindCompareLine(Transform pair,string path,HeroEquipmentRecord gear,int index)
        {
            Visible(pair,path,index<(gear.Lines?.Length??0));
            if(gear.Lines==null || index>=gear.Lines.Length) return;
            var affix=gear.Lines[index];
            LootView.Line(pair.Find(path),affix,ComparePanel,catalog,resources,true);
            ActionButton(pair,path,()=>showFeedback?.Invoke(LineTitle(affix)+"  "+catalog.GetAffixDescription(affix)));
        }

        private static string SignedStat(int type,long n) =>
            (n>0?"+":"")+(type>=10 ? (n/100d).ToString("0.##",System.Globalization.CultureInfo.InvariantCulture)+"%" : n.ToString());

        private SortedDictionary<int,long> StageStats(HeroEquipmentRecord item,int mode)
        {
            if(item.Uid==0)return new SortedDictionary<int,long>();
            int level=item.GetLevel(mode);
            if(mode==1) return new SortedDictionary<int,long> {
                [item.StrengthAttributeType>0 ? item.StrengthAttributeType : item.BaseAttributeType]=item.StrengthAttributeValue };
            if(mode==2) return CultivationTotals(item.Definition.RefineAttributes, level);
            if(mode==3) return CultivationTotals(item.Definition.AwakenAttributes,level,catalog.GetAwakenAdditionalAttributes(item.Slot,level));
            return CultivationTotals(item.Definition.DivineAttributes,level);
        }

        private void BindCompareStats(Transform stats, HeroEquipmentRecord current,HeroEquipmentRecord candidate)
        {
            var captions=new[]{"","强化","精炼","觉醒","神铸"};
            var left=new List<string>();
            var right=new List<string>();
            var changes=new List<string>();
            for(int i=1;i<=4;i++)
            {
                var a=StageStats(current,i);
                var b=StageStats(candidate,i);
                foreach(int type in a.Keys.Union(b.Keys))
                {
                    a.TryGetValue(type,out long from);
                    b.TryGetValue(type,out long to);
                    if(from==0 && to==0) continue;
                    string title=captions[i]+AttributeName(type)+"  ";
                    left.Add(title+SignedStat(type,from));
                    right.Add(title+SignedStat(type,to));
                    changes.Add(to==from ? "相同" : $"<color={(to>from?"#36754F":"#AB351B")}>{SignedStat(type,to-from)}</color>");
                }
            }
            stats.gameObject.SetActive(left.Count>0);
            Label(stats,"Col0",string.Join("\n",left));
            Label(stats,"Col1",string.Join("\n",right));
            Label(stats,"Col2",string.Join("\n",changes));
        }
    }
}
