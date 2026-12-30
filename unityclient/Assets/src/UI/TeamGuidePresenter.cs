using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // All fixed layout and repeatable cells are authored in yingxiongInfoLayer.
    public sealed partial class TeamGuidePresenter
    {
        readonly FormationStore formation;
        readonly PlayerStore player;
        readonly WorldStore world;
        readonly HeroStore heroes;
        readonly GameObject host;
        readonly Transform overlay, page;
        readonly EquipmentAffixIcons icons;
        readonly Func<int> selected;
        readonly Action<int,uint> compare;
        readonly Action<uint> visit;
        readonly Action<int,uint[]> protect;
        readonly Action<string> toast;
        readonly Action<int,int,uint> plans;
        readonly UnityUiView roster;
        bool restoreRoster;
        readonly string[] parts={"","武器","护肩","衣服","护腕"};
        readonly EquipmentCatalog Catalog;
        readonly HeroEquipmentStore Bag;
        readonly IUiResourceProvider Art;
        int hero, tab, target, candidate, sourceIndex, replace;
        bool fromBag;
        string screen;
        BuildCandidate[] options;
        AffixDropSource[][] routes;
        uint[] original;
        int originalFlags;
        static readonly Color Muted=new Color32(134,103,76,255),Jade=new Color32(54,117,79,255),
            Red=new Color32(173,64,34,255),Cream=new Color32(255,243,214,255);
        static Color Quality(int level) => ItemQualityVisual.NameColor(level);
        public bool IsFor(GameObject root) => root==host;

        public TeamGuidePresenter(GameObject root, UnityUiView list, FormationStore formation, PlayerStore player, WorldStore world,
            HeroStore heroes, EquipmentCatalog catalog, HeroEquipmentStore bag, IUiResourceProvider art,
            Func<int> selectedHero,
            Action<int,uint> viewItem, Action<uint> showWorld, Action<int,uint[]> write,
            Action<string> feedback, Action<int,int,uint> planRequest)
        {
            this.formation=formation; this.player=player; this.world=world; this.heroes=heroes;
            Catalog=catalog; Bag=bag; Art=art;
            host=root;
            roster=list;
            overlay=root.transform.Find("TeamGuide");
            page=overlay.Find("Page");
            icons=page.GetComponent<EquipmentAffixIcons>();
            selected=selectedHero;
            compare=viewItem;
            visit=showWorld;
            protect=write;
            toast=feedback;
            plans=planRequest;
            Click(root.transform,"OpenGuide",()=>Open(false));
            Click(root.transform,"OpenPlans",()=>Open(true));
            Click(page,"Close",Close);
            Close();
        }

        static void Click(Transform p,string path,Action run)
        {
            var b=(path.Length==0?p:p.Find(path)).GetComponent<Button>();
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(()=>run());
        }
        static void Show(Transform t,string path,bool on)=>t.Find(path).gameObject.SetActive(on);
        static void TextOf(Transform t,string path,string value,Color? color=null)
        {
            var label=t.Find(path).GetComponent<Text>();
            label.text=value;
            if(color.HasValue)label.color=color.Value;
        }
        static Transform Rows(Transform t,string path,int n)
        {
            var view=t.Find(path).GetComponent<ScrollRect>();
            var rows=view.content;
            while(rows.childCount<n) UnityEngine.Object.Instantiate(rows.GetChild(0),rows,false);
            for(int i=0;i<rows.childCount;i++)rows.GetChild(i).gameObject.SetActive(i<n);
            LayoutRebuilder.ForceRebuildLayoutImmediate(rows);
            view.StopMovement();
            view.verticalNormalizedPosition=1;
            return rows;
        }

        void Face(Transform cell,string frame,string name,int unit)
        {
            bool has=HeroCatalog.TryGet(unit,out var data);
            Show(cell,frame,has);
            if(has) LootView.Picture(cell.Find(frame),Art.LoadHeroPortrait(data.Picture),data.Quality,Art);
            if(name!=null) TextOf(cell,name,has?data.Name:"空位",has?Quality(data.Quality):Muted);
        }
        void Gear(Transform t,EquipmentDefinition data,bool artifact=false)
        {
            var sprite=artifact ? Art.LoadFaBaoIcon(data.Picture,out _) : Art.LoadEquipmentIcon(data.Picture);
            LootView.Picture(t.Find("Frame"),sprite,data.Quality,Art);
            TextOf(t,"Name",data.Name,Quality(data.Quality));
        }
        void Affix(Transform t,int id,int tier=0)
        {
            int quality=Catalog.AffixQuality(id);
            var name=Catalog.ResolveLine(id,Math.Max(1,tier),0,0).Name;
            LootView.Picture(t.Find(tier==0?"Frame":"Line"),icons.Get(id),quality,Art);
            TextOf(t,tier==0?"Name":"LineName",tier==0?name:name+" · "+new[]{"","一阶","二阶","三阶"}[tier],Quality(quality));
        }

        Transform OpenPage(string key,string title)
        {
            screen=key;
            if(!overlay.gameObject.activeSelf)restoreRoster=roster.GameObject.activeSelf;
            roster.SetVisible(false);
            overlay.SetAsLastSibling();
            overlay.gameObject.SetActive(true);
            foreach(string s in new[]{"Guide","Candidates","Sources","Wish","Plans","Preview","Target"}) Show(page,s,key==s);
            TextOf(page,"Title",title);
            return page.Find(key);
        }

        void Open(bool plan)
        {
            hero=selected();
            if(hero<=0 || formation.GetDisplayPosition(hero)<=0){toast("请先选择上阵神将");return;}
            if(plan){plans(0,0,0);return;}
            tab=0;
            Guide();
        }
        public bool Back()
        {
            if(!overlay || !overlay.gameObject.activeInHierarchy) return false;
            switch(screen)
            {
                case "Wish": BackFromWish(); break;
                case "Target": Sources(); break;
                case "Sources": if(fromBag) Candidates(); else Guide(); break;
                case "Candidates": Guide(); break;
                case "Preview": Plans(); break;
                default: Close(); break;
            }
            return true;
        }
        public void Close()
        {
            if(overlay)overlay.gameObject.SetActive(false);
            if(restoreRoster && host && host.activeInHierarchy)roster.SetVisible(true);
            restoreRoster=false;
            screen=null;
        }
        BuildCandidate[] Find(params int[] ids)=>BuildCandidate.Find(Catalog,formation,heroes,Bag,hero,ids);

        void Guide()
        {
            var t=OpenPage("Guide","搭配参考");
            Face(t,"Portrait","Hero",hero);
            var group=BattleBuildGuide.All[tab];
            TextOf(t,"Advice",group.Guidance(hero,AffixSkillSources.Team(formation,heroes)));
            TextOf(t,"Note",group.Note);
            for(int i=0;i<BattleBuildGuide.All.Count;i++)
            {
                int at=i;
                t.Find("Tab"+i+"/Selected").GetComponent<Image>().enabled=i==tab;
                TextOf(t,"Tab"+i+"/Label",BattleBuildGuide.All[i].Name,i==tab?Cream:Muted);
                Click(t,"Tab"+i,()=>{tab=at;Guide();});
            }
            for(int i=0;i<group.Lines.Length;i++)
            {
                int id=group.Lines[i];
                var row=t.Find("Line"+i);
                Affix(row,id);
                TextOf(row,"Need",group.Condition(i));
                TextOf(row,"Description",Catalog.GetAffixSummary(Catalog.ResolveLine(id,1,0,0))+"（一阶）");
                int count=Find(id).Length;
                TextOf(row,"Action/Label",count>0?$"背包 {count} 件":"查看来源");
                Click(row,"Action",()=>{ if(count>0) OpenBag(id); else OpenSources(id,false); });
            }
            Click(t,"Back",Close);
            Click(t,"Bag",()=>OpenBag(0));
        }

        void OpenBag(int id)
        {
            target=id;
            candidate=0;
            Candidates();
        }
        void Candidates()
        {
            var t=OpenPage("Candidates","背包装备");
            var ids=BattleBuildGuide.All[tab].Lines;
            options=target==0?Find(ids):Find(target);
            bool any=options.Length>0;
            Show(t,"Empty",!any);
            Show(t,"Option",any);
            Show(t,"Worn",any);
            Show(t,"Next",options.Length>1);
            Click(t,"Back",Guide);
            if(!any)
            {
                TextOf(t,"Title/Label",BattleBuildGuide.All[tab].Name);
                TextOf(t,"Empty",!Bag.HasAuthoritativeState?"尚未取得背包数据，请稍后查看":"暂无符合条件的闲置装备\n已穿戴和重铸待选的装备不参与筛选");
                TextOf(t,"Loss","");
                Click(t,"Source",()=>OpenSources(target==0?ids[0]:target,true));
                return;
            }
            candidate%=options.Length;
            var pick=options[candidate];
            var item=pick.Gear;
            HeroCatalog.TryGet(hero,out var unit);
            TextOf(t,"Title/Label",unit.Name+" · "+parts[item.Slot]);
            void Stat(Transform cell,HeroEquipmentRecord gear)
            {
                Gear(cell,gear.Definition);
                TextOf(cell,"Stat",HeroEquipmentPresenter.AttributeName(gear.BaseAttributeType)+"  +"+gear.BaseAttributeValue);
            }
            var worn=t.Find("Worn");
            Show(worn,"Frame",pick.Worn.Uid!=0);
            if(pick.Worn.Uid!=0) Stat(worn,pick.Worn);
            else { TextOf(worn,"Name","未穿戴",Muted); TextOf(worn,"Stat",""); }
            var cell=t.Find("Option");
            Stat(cell,item);
            long d=pick.Delta??0;
            TextOf(cell,"Delta",!pick.Delta.HasValue?"属性类型不同":d>0?$"提高 {d}":d<0?$"降低 {-d}":"相同",d>0?Jade:d<0?Red:Muted);
            Affix(cell,pick.Line.Id,pick.Line.Tier);
            TextOf(cell,"Condition",pick.Fit.Requirement+"，"+pick.Fit.Reason);
            TextOf(t,"Loss",pick.Lost.Length>0?"更换后失去或减弱  "+string.Join("、",pick.Lost):"更换后不会失去现有特殊词条。",pick.Lost.Length>0?Red:Muted);
            TextOf(cell,"Compare/Label","装备对比");
            Click(cell,"Compare",()=>{
                if(selected()!=hero||!Find(pick.Line.Id).Any(x=>x.Gear.Uid==item.Uid && x.Worn.Uid==pick.Worn.Uid))
                {toast("阵容或装备已变化，请重新选择");Close();return;}
                Close();
                compare(hero,item.Uid);
            });
            Click(t,"Source",()=>OpenSources(pick.Line.Id,true));
            TextOf(t,"Next/Label",$"下一件 {candidate+1}/{options.Length}");
            Click(t,"Next",()=>{candidate++;Candidates();});
        }
        int sourceId;
        int filterPart, filterQuality;
        bool onlyOpen, qualityFirst;
        void OpenSources(int id,bool fromCandidates)
        {
            sourceId=id;
            sourceIndex=0;
            filterPart=filterQuality=0;
            onlyOpen=qualityFirst=false;
            fromBag=fromCandidates;
            Sources();
        }
        static string ColorName(int q) => q is >=4 and <=7 ? "紫橙红金"[q-4]+"色" : $"品质{q}";
        void Sources()
        {
            draft=null;
            var t=OpenPage("Sources","词条来源");
            Click(t,"Saved",CycleSaved);
            Affix(t,sourceId);
            var quality=Catalog.AffixQuality(sourceId);
            var allowed=Enumerable.Range(1,4).Where(i=>Catalog.SelectableAffixes(i).Contains(sourceId)).Select(i=>parts[i]);
            TextOf(t,"Rule",string.Join("、",allowed)+"   ·   "+ColorName(quality)+"及以上");
            var found=AffixDropSource.Find(Catalog,sourceId,world,player.Level).ToArray();
            routes=AffixDropSource.Chapters(found,onlyOpen,qualityFirst,filterPart,filterQuality);
            int Next(IEnumerable<int> values,int current)
            {
                var entries=values.Distinct().OrderBy(x=>x).ToArray();
                return entries.FirstOrDefault(x=>x>current);
            }
            void Filter(string key,string title,Action change)
            {
                TextOf(t,key+"/Label",title);
                Click(t,key,()=>{change();sourceIndex=0;Sources();});
            }
            Filter("Progress",onlyOpen?"仅看可刷":"可刷优先",()=>onlyOpen=!onlyOpen);
            Filter("Sort",qualityFirst?"品质优先":"权重优先",()=>qualityFirst=!qualityFirst);
            Filter("Part",filterPart==0?"全部部位":parts[filterPart],()=>
                filterPart=Next(found.Select(x=>x.Gear.Part),filterPart));
            Filter("Quality",filterQuality==0?"全部品质":ColorName(filterQuality),()=>
                filterQuality=Next(found.Select(x=>x.Gear.Quality),filterQuality));
            TextOf(t,"Empty",found.Length==0?"无可用来源":"没有符合筛选条件的章节，请调整筛选。");
            int total=Math.Max(1,(routes.Length+1)/2);
            sourceIndex=Mathf.Clamp(sourceIndex,0,total-1);
            for(int i=0;i<2;i++)
            {
                var row=t.Find("Route"+i);
                int index=2*sourceIndex+i;
                row.gameObject.SetActive(index<routes.Length);
                if(index>=routes.Length)continue;
                var route=routes[index];
                var head=route[0];
                TextOf(row,"Chapter",$"第{head.Chapter%1000}章   {head.ChapterName}");
                TextOf(row,"Status",head.Status,head.Available?Jade:Muted);
                TextOf(row,"Weight",head.Preference);
                var pieces=route.GroupBy(x=>x.Gear.Part).Select(x=>x.First()).Take(2).ToArray();
                TextOf(row,"Rate",head.Rate);
                for(int j=0;j<2;j++)
                {
                    var c=row.Find("Piece"+j);
                    c.gameObject.SetActive(j<pieces.Length);
                    if(j>=pieces.Length)continue;
                    var piece=pieces[j];
                    Gear(c,piece.Gear);
                    string source=piece.Bonus?"通章随机":$"第{piece.Ordinal}关";
                    if(!piece.Available && head.Available)source+=" 未解锁";
                    else if(!piece.Bonus && piece.Chance!=head.Chance)source+=" "+piece.Chance+"%";
                    TextOf(c,"Stage",source);
                }
                row.Find("Visit").GetComponent<Button>().interactable=head.Available;
                Click(row,"Visit",()=>visit(head.Chapter));
                row.Find("Target").GetComponent<Button>().interactable=head.Available;
                Click(row,"Target",()=>NewHunt(head));
            }
            Show(t,"Empty",routes.Length==0);
            bool protectedNow=EquipmentWishes.Has(Bag.Wanted,sourceId)&&(Bag.Protection&8)!=0;
            TextOf(t,"Protect/Label",protectedNow?"已保护":"加入保护");
            Click(t,"Protect",()=>{if(!Bag.HasAuthoritativeState){toast("请等待装备信息加载");return;} Wishes(false);});
            Click(t,"Back",()=>Back());
            TextOf(t,"Number",$"{sourceIndex+1} / {total}");
            TextOf(t,"Previous/Label",sourceIndex>0?"上一页":"选择词条");
            Click(t,"Previous",()=>{if(sourceIndex==0)Wishes(true);else{sourceIndex--; Sources();}});
            Show(t,"Next",sourceIndex+1<total);
            Click(t,"Next",()=>{sourceIndex++; Sources();});
        }

        void Wishes(bool browse,int overrideId=0)
        {
            int sourceId=overrideId==0?this.sourceId:overrideId;
            original=(uint[])Bag.Wanted.Clone();
            originalFlags=Bag.Protection;
            replace=0;
            var t=OpenPage("Wish",browse?"选择词条":"指定词条保护");
            Show(t,"HuntTitle",false);
            Show(t,"Heading",true);
            Affix(t,sourceId);
            bool exists=EquipmentWishes.Has(original,sourceId);
            var selectedIds=EquipmentWishes.Selected(Catalog,original);
            // Surface matches using the actual unworn item references, including drops
            // outside the three examples. An item still needs explicit wear confirmation.
            var owned=Bag.Items.Where(x=>x.FormationPosition==0 && x.PendingSlot==0)
                .SelectMany(x=>x.Lines.Where(line=>line.IsValid).Select(line=>line.Id)).ToHashSet();
            var ids=browse?Catalog.SelectableAffixes(0)
                .OrderByDescending(id=>owned.Contains(id)&&EquipmentWishes.Has(original,id))
                .ThenByDescending(id=>owned.Contains(id)).ThenByDescending(id=>EquipmentWishes.Has(original,id))
                .ThenBy(id=>id).ToArray():selectedIds;
            TextOf(t,"Heading/Label",browse?"当前词条":exists?"指定保护":"加入保护");
            TextOf(t,"Hint",browse?"优先显示背包已有词条，点选查看装备或来源。":"免于自动分解，满包仍按原规则转为碎片或金币。");
            TextOf(t,"Selected/Label",browse?"全部词条":$"已选 {ids.Length} 条");
            var rows=Rows(t,"Choices",(ids.Length+5)/6);
            Show(t,"Empty",ids.Length==0);
            Show(t,"Note",!browse);
            Show(t,"Add",!browse&&(!exists||(originalFlags&8)==0));
            Show(t,"Replace",!browse&&!exists&&ids.Length>0);
            TextOf(t,"Add/Label",exists?"启用保护":"直接追加");
            TextOf(t,"Cancel/Label",browse||exists?"返回":"取消");
            Click(t,"Cancel",BackFromWish);
            bool enabling=(originalFlags&8)==0&&selectedIds.Length>0;
            void Refresh()
            {
                for(int i=0;i<rows.childCount*6;i++)
                {
                    var tile=rows.GetChild(i/6).Find("Item"+i%6);
                    tile.gameObject.SetActive(i<ids.Length);
                    if(i>=ids.Length)continue;
                    int id=ids[i];
                    Affix(tile,id);
                    Show(tile,"Selected",id==(browse||exists?sourceId:replace));
                    Click(tile,"",()=>{
                        if(browse){if(owned.Contains(id))OpenBag(id);else OpenSources(id,false);return;}
                        if(!exists){replace=replace==id?0:id;Refresh();}
                    });
                }
                TextOf(t,"Message",browse?"上下滑动查看更多词条":exists?enabling?"启用后会同时保护原来已选的词条。":"当前词条已保护，无需重复添加。":
                    replace!=0?"替换将取消「"+Catalog.ResolveLine(replace,1,0,0).Name+"」的指定保护。":
                    ids.Length==0?"确认追加后启用指定词条保护。":"可直接追加，也可点选已有词条后替换。"+(ids.Length>6?"可上下滑动。":""));
                TextOf(t,"Note",enabling?"确认后将同时启用已选词条，其余保护条件和分解品质保持原样。":"其他保护条件和自动分解品质保持原样。");
                t.Find("Replace").GetComponent<Button>().interactable=replace!=0;
            }
            Refresh();
            void Save(int remove)
            {
                if(!Bag.HasAuthoritativeState||originalFlags!=Bag.Protection||!original.SequenceEqual(Bag.Wanted))
                {toast("保护设置已变化，请重新确认");Sources();return;}
                if(!EquipmentWishes.TryAppend(Catalog,original,sourceId,remove,out var next))
                {toast("请重新选择词条");return;}
                protect(originalFlags|8,next);
            }
            Click(t,"Add",()=>Save(0));
            Click(t,"Replace",()=>{if(replace!=0)Save(replace);});
        }

        public void ProtectionChanged()
        {
            if(screen=="Wish"&&overlay&&overlay.gameObject.activeInHierarchy&&!page.Find("Wish/HuntTitle").gameObject.activeSelf&&
                (Bag.Protection!=originalFlags||!Bag.Wanted.SequenceEqual(original))) BackFromWish();
        }
    }
}
