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

        public void InspectCandidate(int position,uint uid)
        {
            if(!equipment.TryGet(uid,out var item)||item.FormationPosition!=0||item.PendingSlot!=0)return;
            var current=equipment.Items.FirstOrDefault(x=>x.FormationPosition==position && x.Slot==item.Slot);
            if(current.Uid==0)return;
            formationPosition=position;
            activeKind=HeroEquipmentKind.Equipment;
            returnToListOnDetailClose=false;
            detailFromHeroSlot=true;
            ShowChange(new DisplayRecord(current));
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
            ActionButton(cell,"WearOther",()=> WearCandidate(item.Uid));
        }

        private bool ResolvePair(uint uid, out HeroEquipmentRecord current, out HeroEquipmentRecord candidate)
        {
            current = candidate = default;
            if (equipment.TryGet(changeCurrent.Uid,out current) && equipment.TryGet(uid,out candidate)
                && current.FormationPosition == formationPosition && current.Slot == candidate.Slot
                && uid != current.Uid) return true;
            SetCompareVisible(false);
            showFeedback?.Invoke("装备已变化，请重新选择");
            RenderChange();
            return false;
        }

        private void WearCandidate(uint uid)
        {
            if (!ResolvePair(uid,out _,out _)) return;
            wearEquipment?.Invoke(uid,formationPosition);
            SetCompareVisible(false);
            changeView.SetVisible(false);
        }

        private void ShowComparison(uint uid)
        {
            if (!ResolvePair(uid,out var current,out var candidate)) return;
            var panel=ComparePanel;
            var parts=new[]{"","武器","护肩","衣服","护腕"};
            string name=HeroCatalog.TryGet(getHeroAtDisplayPosition(formationPosition),out var hero)
                ? hero.Name : $"阵位{formationPosition}";
            Label(panel,"Owner",name+" · "+parts[current.Slot]);
            BindCompareCard(panel.Find("Current"),current);
            BindCompareCard(panel.Find("Candidate"),candidate);
            long difference=(long)candidate.BaseAttributeValue-current.BaseAttributeValue;
            Label(panel,"Candidate/Delta",difference==0 ? "相同" : SignedStat(candidate.BaseAttributeType,difference),
                difference>0 ? Green : difference<0 ? Red : Dim);
            var scroll=panel.Find("View").GetComponent<ScrollRect>();
            var body=scroll.content;
            BindCompareStats(body.Find("Stats"),current,candidate);
            int length=Math.Max(current.Lines.Length,candidate.Lines.Length);
            Visible(body,"Lines",length>0);
            for(int i=0;i<3;++i)
            {
                Transform pair=body.Find("Pair"+i);
                pair.gameObject.SetActive(i<length);
                if(i>=length) continue;
                BindCompareLine(pair,"Left",current,i);
                BindCompareLine(pair,"Right",candidate,i);
                Visible(pair,"Less",i>=candidate.Lines.Length);
                Visible(pair,"More",i>=current.Lines.Length);
            }
            ActionButton(panel,"Close",()=> SetCompareVisible(false));
            ActionButton(panel,"Back",()=> SetCompareVisible(false));
            ActionButton(panel,"Confirm",()=> WearCandidate(uid));
            SetCompareVisible(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(body);
            scroll.StopMovement();
            scroll.verticalNormalizedPosition=1f;
        }

        private void BindCompareCard(Transform card, HeroEquipmentRecord gear)
        {
            LootView.Picture(card.Find("Gear"),resources.LoadEquipmentIcon(gear.Definition.Picture),
                gear.Definition.Quality,resources);
            Label(card,"Name",gear.Definition.Name,ItemQualityVisual.NameColor(gear.Definition.Quality));
            Label(card,"Base","基础"+AttributeName(gear.BaseAttributeType)+"   +"+gear.BaseAttributeValue);
        }

        private void BindCompareLine(Transform pair,string path,HeroEquipmentRecord gear,int index)
        {
            Visible(pair,path,index<gear.Lines.Length);
            if(index>=gear.Lines.Length) return;
            var affix=gear.Lines[index];
            LootView.Line(pair.Find(path),affix,ComparePanel,catalog,resources,true);
            ActionButton(pair,path,()=>showFeedback?.Invoke(LineTitle(affix)+"  "+catalog.GetAffixDescription(affix)));
        }

        private static string SignedStat(int type,long n) =>
            (n>0?"+":"")+(type>=10 ? (n/100d).ToString("0.##",System.Globalization.CultureInfo.InvariantCulture)+"%" : n.ToString());

        private SortedDictionary<int,long> StageStats(HeroEquipmentRecord item,int mode)
        {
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
