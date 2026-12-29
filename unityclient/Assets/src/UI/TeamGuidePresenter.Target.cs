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
        ChapterHunt draft;
        void NewHunt(AffixDropSource entry)
        {
            draft=new ChapterHunt { Hero=hero, Affix=sourceId, Chapter=entry.Chapter, Minimum=entry.Gear.Quality };
            Target();
        }
        void BackFromWish()
        {
            if(draft!=null) Target();
            else Sources();
        }
        void Target()
        {
            var d=draft;
            var route=AffixDropSource.Find(Catalog,d.Affix,world,player.Level)
                .Where(x=>x.Available && x.Chapter==d.Chapter).ToArray();
            if(route.Length==0){toast("该章暂时无法刷取此词条");Sources();return;}
            var t=OpenPage("Target","定向刷取");
            Affix(t,d.Affix);
            var slots=route.Select(x=>x.Gear.Part).Distinct().OrderBy(i=>i).ToArray();
            var choices=slots.Length==1 ? slots : new[]{0}.Concat(slots).ToArray();
            if(!choices.Contains(d.Part))d.Part=choices[0];
            var sources=route.Where(x=>d.Part==0 || x.Gear.Part==d.Part).ToArray();
            var qualities=sources.Select(x=>x.Gear.Quality).Distinct().OrderBy(i=>i).ToArray();
            if(!qualities.Contains(d.Minimum))d.Minimum=qualities[0];
            var eligible=sources.Where(x=>x.Gear.Quality>=d.Minimum).ToArray();
            var best=eligible[0];
            TextOf(t,"Heading",$"第{d.Chapter%1000}章    {best.ChapterName}");
            TextOf(t,"Rate",best.Rate+"   ·   "+best.Preference);
            TextOf(t,"Part/Label",d.Part==0?string.Join("、",slots.Select(x=>parts[x])):parts[d.Part]);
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
            bool safe=EquipmentWishes.Has(Bag.Wanted,d.Affix) && (Bag.Protection&8)!=0;
            bool risk=!safe && eligible.Any(x=>(Bag.LootFilter & (1<<(x.Gear.Quality-2)))!=0);
            TextOf(t,"Protect/Label",safe?"已保护":"加入保护");
            Click(t,"Protect",()=>{if(Bag.HasAuthoritativeState)Wishes(false);else toast("请等待装备信息加载");});
            TextOf(t,"Note",risk?"目标品质已开启自动分解，重复装备可能被分解。可先加入保护，或继续按原设置刷取。":
                "仅重复本章，满足任一勾选条件后停止。分解或溢出不算命中。",risk?Red:Muted);
            Click(t,"Back",Sources);
            Click(t,"Begin",()=>{
                if(!d.Enabled.Any(x=>x)){toast("请至少勾选一个停止条件");return;}
                if(!Bag.HasAuthoritativeState || Bag.Count>=1000){toast(Bag.Count>=1000?"背包已满，请先整理":"请等待装备信息加载");return;}
                BeginHunt?.Invoke(d);
            });
        }
    }
}
