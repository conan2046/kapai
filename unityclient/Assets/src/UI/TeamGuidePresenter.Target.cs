using System;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed partial class TeamGuidePresenter
    {
        public Action<ChapterHunt> BeginHunt;
        public SinglePlayerSaveService Saves;
        ChapterHunt draft;
        int goalIndex;
        void CycleSaved()
        {
            var list=Saves?.HuntPresets;
            if(list==null || list.Count==0){toast("请先在定向刷取中保存目标");return;}
            var selectedPlan=draft==null?null:HuntPreset.Capture(draft);
            int start=Array.FindIndex(list.ToArray(),x=>x.Same(selectedPlan));
            for(int i=1;i<=list.Count;i++)
            {
                int at=(start+i)%list.Count;
                var plan=list[at].Use(hero);
                if(plan==null || !plan.ValidFor(Catalog,world,player.Level))continue;
                draft=plan;
                goalIndex=0;
                Target();
                toast($"常用目标 {at+1}/{list.Count}，再次点击可切换");
                return;
            }
            toast("常用目标所需的章节或装备暂不可用");
        }
        void BindSaved(Transform t,ChapterHunt d)
        {
            Click(t,"Saved",CycleSaved);
            var plan=HuntPreset.Capture(d);
            bool saved=Saves?.HuntPresets.Any(x=>x.Same(plan))==true;
            TextOf(t,"Save/Label",saved?"移除常用":"保存目标");
            Click(t,"Save",()=>{
                if(!d.Enabled.Any(x=>x)){toast("请至少勾选一个停止条件");return;}
                if(!d.ValidFor(Catalog,world,player.Level)){toast("目标或进度已变化，请重新选择");return;}
                if(Saves?.ToggleHuntPreset(plan)!=true){toast("目标保存失败，请检查存档");return;}
                toast(saved?"已移除常用目标":"已保存常用目标");
                Target();
            });
        }
        void NewHunt(AffixDropSource entry)
        {
            goalIndex=0;
            draft=new ChapterHunt { Hero=hero, Affix=sourceId, Chapter=entry.Chapter, Part=filterPart, Minimum=entry.Gear.Quality };
            Target();
        }
        void BackFromWish()
        {
            if(draft!=null) Target();
            else Sources();
        }
        void ChooseTargets(string heading)
        {
            var d=draft;
            var ids=d.AvailableTargets(Catalog,world,player.Level);
            if(!d.Ids.All(ids.Contains)){toast("可刷取的词条已变化，请重新选择");Sources();return;}
            var selected=d.Ids.ToList();
            var t=OpenPage("Wish","选择刷取词条");
            Show(t,"Heading",false);
            Show(t,"HuntTitle",true);
            TextOf(t,"HuntTitle/Label",heading);
            Affix(t,d.Affix);
            TextOf(t,"Hint","保留首选词条，下方可多选本章能刷到的词条。");
            Show(t,"Empty",false);
            Show(t,"Replace",false);
            Show(t,"Note",true);
            TextOf(t,"Note","选择刷取目标不会自动修改指定保护。");
            Show(t,"Add",true);
            TextOf(t,"Add/Label","确认选择");
            TextOf(t,"Cancel/Label","取消");
            Click(t,"Cancel",Target);
            var rows=Rows(t,"Choices",(ids.Length+5)/6);
            void Count()
            {
                TextOf(t,"Selected/Label",$"已选 {selected.Count} 条");
                TextOf(t,"Message","已选 "+string.Join(" ",selected.Take(4).Select(id=>"「"+Catalog.ResolveLine(id,1,0,0).Name+"」"))+
                    (selected.Count>4?$" 等 {selected.Count} 条":""));
            }
            for(int i=0;i<rows.childCount*6;i++)
            {
                var tile=rows.GetChild(i/6).Find("Item"+i%6);
                tile.gameObject.SetActive(i<ids.Length);
                if(i>=ids.Length)continue;
                int id=ids[i];
                Affix(tile,id);
                Show(tile,"Selected",selected.Contains(id));
                Click(tile,"",()=>{
                    if(id==d.Affix){toast("首选词条已保留");return;}
                    if(!selected.Remove(id))selected.Add(id);
                    Show(tile,"Selected",selected.Contains(id));
                    Count();
                });
            }
            Count();
            Click(t,"Add",()=>{
                d.Others.Clear();
                d.Others.AddRange(selected.Skip(1));
                if(d.Others.Count==0)d.RequireAll=false;
                goalIndex=0;
                Target();
            });
        }
        void Target()
        {
            var d=draft;
            var route=AffixDropSource.Find(Catalog,0,world,player.Level,0,d.Chapter)
                .Where(x=>x.Available && d.Ids.Any(id=>Catalog.CanReceive(x.Gear,id))).ToArray();
            if(route.Length==0){toast("该章暂时无法刷取此词条");Sources();return;}
            var t=OpenPage("Target","定向刷取");
            var slots=route.Select(x=>x.Gear.Part).Distinct().OrderBy(i=>i).ToArray();
            var choices=new[]{0}.Concat(slots.Where(part=>d.Ids.All(id=>route.Any(x=>x.Gear.Part==part && Catalog.CanReceive(x.Gear,id))))).ToArray();
            if(!choices.Contains(d.Part))d.Part=choices[0];
            var sources=route.Where(x=>d.Part==0 || x.Gear.Part==d.Part).ToArray();
            var qualities=sources.Select(x=>x.Gear.Quality).Distinct().Where(q=>
                d.Ids.All(id=>sources.Any(x=>x.Gear.Quality>=q && Catalog.CanReceive(x.Gear,id)))).OrderBy(i=>i).ToArray();
            if(qualities.Length==0){toast("该章可刷取的词条已变化");Sources();return;}
            if(!qualities.Contains(d.Minimum))d.Minimum=qualities[0];
            var eligible=sources.Where(x=>x.Gear.Quality>=d.Minimum).ToArray();
            var best=eligible[0];
            BindSaved(t,d);
            string heading=$"第{d.Chapter%1000}章    {best.ChapterName}";
            TextOf(t,"Heading",heading);
            TextOf(t,"Part/Label",d.Part!=0?parts[d.Part]:slots.Length==1?"不限部位":string.Join("、",slots.Select(x=>parts[x])));
            TextOf(t,"Quality/Label",ColorName(d.Minimum),Quality(d.Minimum));
            void Cycle(string key,int[] pool,int value,Action<int> pick)
            {
                Click(t,key,()=>{pick(pool[(Array.IndexOf(pool,value)+1)%pool.Length]);Target();});
                t.Find(key).GetComponent<Button>().interactable=pool.Length>1;
            }
            Cycle("Part",choices,d.Part,x=>d.Part=x);
            Cycle("Quality",qualities,d.Minimum,x=>d.Minimum=x);
            for(int i=0;i<4;i++)
            {
                int n=i;
                Show(t,"Check"+n+"/Tick",d.Enabled[n]);
                Click(t,"Check"+n,()=>{d.Enabled[n]=!d.Enabled[n];Target();});
                if(i<2)continue;
                TextOf(t,"Count"+n,(i==2?d.LossLimit:d.RouteLimit)+" 次");
                void Change(int delta)
                {
                    if(n==2)d.LossLimit=Mathf.Clamp(d.LossLimit+delta,1,99);
                    else d.RouteLimit=Mathf.Clamp(d.RouteLimit+delta,1,99);
                    d.Enabled[n]=true;
                    Target();
                }
                Click(t,"Less"+n,()=>Change(-1));
                Click(t,"More"+n,()=>Change(1));
            }
            bool Safe(int id)=>EquipmentWishes.Has(Bag.Wanted,id) && (Bag.Protection&8)!=0;
            void Goal(string path,int id)
            {
                var tile=t.Find(path);
                Affix(tile,id);
                TextOf(tile,"Label",Safe(id)?"已保护":"加入保护",Safe(id)?Jade:Red);
                Click(tile,"",()=>{if(Bag.HasAuthoritativeState)Wishes(false,id);else toast("请等待装备信息加载");});
            }
            Goal("Goal0",d.Affix);
            Show(t,"Goal1",d.Others.Count>0);
            if(d.Others.Count>0)Goal("Goal1",d.Others[goalIndex]);
            Show(t,"MoreGoals",d.Others.Count>1);
            Click(t,"MoreGoals",()=>{goalIndex=(goalIndex+1)%d.Others.Count;Target();});
            TextOf(t,"Edit/Label","选词条  "+(1+d.Others.Count));
            Click(t,"Edit",()=>ChooseTargets(heading));
            TextOf(t,"Mode/Label",d.RequireAll?"全部命中":"任意命中");
            Click(t,"Mode",()=>{
                if(d.Others.Count==0){toast("请选择至少两个目标");ChooseTargets(heading);return;}
                d.RequireAll=!d.RequireAll;
                d.Enabled[0]=true;
                Target();
            });
            bool risk=d.Ids.Any(id=>!Safe(id) && eligible.Any(x=>Catalog.CanReceive(x.Gear,id) && (Bag.LootFilter & (1<<(x.Gear.Quality-2)))!=0));
            string rule=!d.Enabled[0]?"目标入包不会停止。":d.RequireAll?"本次累计获得全部目标后停止，可分属不同装备。":"本次获得任一目标后停止。";
            TextOf(t,"Note",rule+(risk?"重复装备可能自动分解，可先加入保护。":"分解或溢出不算命中。"),risk?Red:Muted);
            Click(t,"Back",Sources);
            Click(t,"Begin",()=>{
                if(!d.Enabled.Any(x=>x)){toast("请至少勾选一个停止条件");return;}
                if(!Bag.HasAuthoritativeState || Bag.Count>=1000){toast(Bag.Count>=1000?"背包已满，请先整理":"请等待装备信息加载");return;}
                BeginHunt?.Invoke(d);
            });
        }
    }
}
