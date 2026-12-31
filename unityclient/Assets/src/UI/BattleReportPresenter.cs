using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectX.UI
{
    // Only the live settlement can drive gameplay. Archive rows read their own
    // captured data and never reuse a mutable replay or the current inventory.
    internal sealed partial class BattleReportPresenter
    {
        readonly Transform page;
        readonly EquipmentCatalog equipment;
        readonly EquipmentAffixIcons icons;
        readonly IUiResourceProvider resources;
        readonly Action close;
        readonly Action<BattleAdjustment,int,int> navigate;
        Func<BattleFilter, IReadOnlyList<BattleReport>> query;
        readonly BattleReport[] entries = new BattleReport[5];
        BattleReport report;
        BattleFilter filter;
        int pageIndex;
        int selectedHero;
        bool more;
        static readonly Color Main = new Color32(100,76,55,255);
        static readonly Color Muted = new Color32(134,103,76,255);
        static readonly Color Accent = new Color32(147,49,20,255);
        static readonly Color Jade = new Color32(54,117,79,255);
        static readonly Color Cream = new Color32(255,243,214,255);
        static readonly Func<BattleUnitTotals,ulong>[] Metrics = { u=>u.Damage, u=>u.Taken, u=>u.Healing };
        public Button CloseButton { get; }
        public bool InHistory => query != null;
        public bool Visible => page.parent.gameObject.activeInHierarchy;

        public BattleReportPresenter(Transform host, EquipmentCatalog equipment,
            IUiResourceProvider resources, Action close, Action<BattleAdjustment,int,int> navigate)
        {
            this.equipment = equipment;
            this.resources = resources;
            this.close = close;
            this.navigate = navigate;
            page = host.Find("Report/Page");
            icons = page.GetComponent<EquipmentAffixIcons>();
            CloseButton = Bind("Close", Back);
            Bind("Overview/More", () => { more = !more; Overview(); });
            for (int i=0; i<3; ++i)
            {
                int id=i;
                Bind("Tabs/Tab"+i, () => Tab(id));
            }
            BindReview();
            Bind("Analysis/Back", Back);
            for (int i=0; i<5; ++i)
            {
                int index=i;
                Bind("Affixes/Pick"+i, () => { selectedHero=index; Affixes(); });
                Bind("History/Entry"+i+"/Show", () => { if (entries[index]!=null) Open(entries[index]); });
            }
            for (int i=0; i<4; ++i)
            {
                var value=(BattleFilter)i;
                Bind("History/Tab"+i, () => { filter=value; pageIndex=0; History(); });
            }
            Bind("History/Prev", () => { --pageIndex; History(); });
            Bind("History/Next", () => { ++pageIndex; History(); });
        }

        Button Bind(string path, Action click)
        {
            var button = page.Find(path).GetComponent<Button>();
            button.onClick.AddListener(() => click());
            return button;
        }

        public void Back()
        {
            if (page.Find("Mechanisms").gameObject.activeSelf) { ToggleMechanisms(false); return; }
            if (InRoster) { LeaveRoster(); return; }
            if (InHistory && report != null) History();
            else close();
        }

        public void ShowHistory(Func<BattleFilter,IReadOnlyList<BattleReport>> records, BattleReport snapshot = null)
        {
            query = records;
            filter = BattleFilter.All;
            pageIndex = 0;
            if(snapshot!=null) Open(snapshot);
            else History();
        }

        public void Show(BattleReport snapshot)
        {
            query=null;
            Open(snapshot);
        }

        void Open(BattleReport snapshot)
        {
            report=snapshot;
            Set(page,"Mechanisms",false);
            Set(page,"Roster",false);
            Set(page,"Sep",true);
            hint=0;
            selectedHero=0;
            more=false;
            Set(page,"History",false);
            Set(page,"Tabs",true);
            Label(page,"Title","战斗统计");
            Tab(0);
        }

        static void Set(Transform root, string path, bool active) => root.Find(path).gameObject.SetActive(active);
        static void Label(Transform root, string path, string text, Color? color=null)
        {
            var label=root.Find(path).GetComponent<Text>();
            label.text=text;
            if (color.HasValue) label.color=color.Value;
        }

        static void Select(Transform parent, int selected, int count)
        {
            for (int i=0; i<count; ++i)
            {
                Transform tab=parent.Find("Tab"+i);
                tab.Find("Selected").GetComponent<Image>().enabled=i==selected;
                tab.Find("Label").GetComponent<Text>().color=i==selected ? Cream : Muted;
            }
        }

        void Tab(int index)
        {
            Select(page.Find("Tabs"),index,4);
            Set(page,"Overview",index==0);
            Set(page,"Affixes",index==1);
            Set(page,"Analysis",index==2);
            Set(page,"Comparison",index==3);
            if (index==0) Overview();
            else if (index==1) Affixes();
            else if (index==3) Compare();
            else Analysis();
        }

        static void Badge(Transform root,bool win)
        {
            Set(root,"Badge/Win",win);
            Set(root,"Badge/Loss",!win);
        }

        static string Stage(BattleReport r,bool full)
        {
            if (r.Chapter==0) return r.Story ? "封神列传" : "主线";
            uint chapter=r.Story ? r.Chapter : r.Chapter%1000;
            string name=full && !r.Story && WorldVisualCatalog.TryGetChapter(r.Chapter,out var chapterInfo)
                ? "  "+chapterInfo.Name : "";
            return (r.Story ? "列传 " : "")+"第"+chapter+"章"+name+(r.StageIndex>0 ? "  第"+r.StageIndex+"关" : "");
        }

        // Keep one authored template, reuse children on repeated opens.
        static Transform Rows(Transform root, string path, int count)
        {
            var scroll=root.Find(path).GetComponent<ScrollRect>();
            var content=scroll.content;
            scroll.StopMovement();
            content.anchoredPosition=Vector2.zero;
            while (content.childCount<count)
            {
                Transform row=Object.Instantiate(content.GetChild(0),content,false);
                row.name="Row"+(content.childCount-1);
            }
            for(int i=0;i<content.childCount;i++) content.GetChild(i).gameObject.SetActive(i<count);
            return content;
        }

        void Portrait(Transform parent, BattleUnitTotals unit)
        {
            int id=(int)unit.Picture;
            if ((unit.Type==2 || (unit.Type==0 && !unit.Enemy)) && HeroCatalog.TryGet(id,out var hero)) id=hero.Picture;
            LootView.Picture(parent.Find("Frame"),resources.LoadHeroPortrait(id),unit.Quality,resources);
            Label(parent,"Name",unit.Name,ItemQualityVisual.NameColor(unit.Quality));
        }

        static string Number(ulong n) => n.ToString("N0",CultureInfo.InvariantCulture);
        static string Percent(decimal n) => (100m*n).ToString("0.#",CultureInfo.InvariantCulture)+"%";

        void Overview()
        {
            var view=page.Find("Overview");
            for (int side=0;side<2;++side)
            {
                bool ally=side==0;
                Transform col=view.Find("Team"+side);
                Badge(col,ally==report.Won);
                Label(col,"Name",((ally?report.FriendlyName:report.EnemyName)??"").Replace('·',' '));
                Set(col,"Basic",!more);
                Set(col,"Extra",more);
                var units=report.Units.Where(x=>x.Enemy!=ally).OrderBy(x=>x.Position).ToArray();
                var list=Rows(col,"List",units.Length);
                for (int i=0;i<units.Length;++i)
                {
                    Transform row=list.GetChild(i);
                    row.GetComponent<Image>().enabled=(i%2)==0;
                    var u=units[i];
                    Portrait(row,u);
                    Set(row,"Basic",!more);
                    Set(row,"Extra",more);
                    if(more)
                    {
                        string death=u.FirstDown==0?"—":u.FirstDown+"回合";
                        if(u.Revivals>0) death+="\n复活"+u.Revivals+"次";
                        string[] values={ Number(u.Absorbed), u.Kills.ToString(), death, u.Tactics.ToString() };
                        for(int j=0;j<4;++j)
                            Label(row,"Extra/Value"+j,values[j],values[j]=="0"||values[j]=="—"? Muted : j==2?Accent:Main);
                        continue;
                    }
                    for(int j=0;j<3;++j)
                    {
                        var cell=row.Find("Basic/Metric"+j);
                        var metric=Metrics[j];
                        ulong n=metric(u);
                        Set(cell,"Value",n>0);Set(cell,"Ratio",n>0);Set(cell,"Bar",n>0);Set(cell,"Zero",n==0);
                        if(n==0) continue;
                        decimal ratio=report.Share(u,metric);
                        Label(cell,"Value",Number(n),report.Leads(u,metric)?Accent:Main);
                        Label(cell,"Ratio",Percent(ratio));
                        cell.Find("Bar/Fill").localScale=new Vector3((float)ratio,1,1);
                    }
                }
            }
            Label(view,"Stage",Stage(report,true)+"  ·  "+report.RoundCount+"回合");
            Set(view,"More",report.Detailed);
            Label(view,"More/Label",more?"基础数据":"更多数据");
            Label(view,"Hint",more?"护盾吸收已计入承伤":"占比按本方合计计算");
        }

        void Affixes()
        {
            Transform view=page.Find("Affixes");
            var allies=report.Units.Where(u=>!u.Enemy).OrderBy(u=>u.Position).Take(5).ToArray();
            for(int i=0;i<5;++i)
            {
                var pick=view.Find("Pick"+i);
                pick.gameObject.SetActive(i<allies.Length);
                if(i>=allies.Length)continue;
                Set(pick,"Selected",selectedHero==i);
                Portrait(pick,allies[i]);
            }
            var rows=report.Lines.Where(l=>selectedHero<allies.Length && l.Owner==allies[selectedHero].Position).ToArray();
            var list=Rows(view,"List",rows.Length);
            for(int i=0;i<rows.Length;++i)
            {
                var row=list.GetChild(i);
                row.GetComponent<Image>().enabled=i%2==0;
                var data=rows[i];
                var line=equipment.ResolveLine(data.Affix,data.Tier,0,0);
                int quality=equipment.AffixQuality(line.Id);
                var gear=equipment.GetEquipment((int)data.Equipment);
                LootView.Picture(row.Find("Frame"),icons.Get(line.Id),quality,resources);
                Label(row,"Name",line.Name+" · "+(data.Tier<=3?"一二三"[data.Tier-1].ToString():data.Tier.ToString())+"阶",ItemQualityVisual.NameColor(quality));
                LootView.Picture(row.Find("Item"),resources.LoadEquipmentIcon(gear.Picture),gear.Quality,resources);
                Label(row,"Source",gear.Name,ItemQualityVisual.NameColor(gear.Quality));
                Label(row,"Count",!data.Active?"未生效":data.Count==0?"未触发":data.Count+" 次",data.Count>0?Main:Muted);
                Label(row,"Result",BattleContribution.Diagnose(report,data,equipment),data.Count>0?Jade:Muted);
            }
            int used=rows.Count(x=>x.Count>0);
            Set(view,"Empty",rows.Length==0);
            Label(view,"Empty",report.Detailed?"本场未装备特殊词条":"这份战报未记录词条明细");
            Label(view,"Footer",rows.Length==0?"":$"共 {rows.Length} 条词条    ·    {used} 条生效    ·    {rows.Length-used} 条未生效");
        }

        void Analysis()
        {
            var view=page.Find("Analysis");
            bool won=report.Won;
            bool detailed=report.Detailed;
            var data=new BattleAnalysis(report);
            var friends=report.Units.Where(u=>!u.Enemy).ToArray();
            var live=friends.Count(u=>u.FinalHp>0);
            Badge(view,won);
            Label(view,"Stage",Stage(report,false));
            Label(view,"Summary",$"{report.RoundCount} 回合   我方上阵 {friends.Length} 人"+
                (detailed ? data.EnemySurvivors==0?"   敌方全灭":$"   敌方存活 {data.EnemySurvivors} 人" : ""));
            var bar=view.Find("Fill").GetComponent<Image>();
            float fraction=won?(float)live/Math.Max(1,friends.Length):(float)data.EnemyHealthRemaining.GetValueOrDefault();
            bar.rectTransform.localScale=new Vector3(fraction,1,1);
            bar.color=won ? Jade : Accent;
            Label(view,"BarTitle",won?"我方存活":"敌方剩余生命");
            Label(view,"Rate",!detailed?"—":won?$"{live} / {friends.Length}":
                data.EnemyHealthRemaining.HasValue?Percent(data.EnemyHealthRemaining.Value):"—",bar.color);
            Label(view,"TitleA/Label",won?"战斗表现":"主要威胁");
            var dealer=won?friends.OrderByDescending(u=>u.Damage).FirstOrDefault():data.MainThreat;
            var other=won ? friends.OrderByDescending(u=>u.Taken).FirstOrDefault():
                report.Units.FirstOrDefault(u=>u.Position==data.FirstLoss?.Subject);
            var killer=report.Units.FirstOrDefault(u=>u.Position==data.FirstLoss?.Source);
            void Profile(int slot,BattleUnitTotals person,string text)
            {
                var t=view.Find("Profile"+slot);
                t.gameObject.SetActive(person!=null);
                if(person==null)return;
                Portrait(t,person);
                Label(t,"Detail",text);
            }
            Profile(0,dealer,dealer==null?"":won?$"输出 {Number(dealer.Damage)}，占我方伤害 {Percent(report.Share(dealer,Metrics[0]))}":
                $"造成 {Number(dealer.Damage)} 伤害，占敌方输出 {Percent(data.ThreatShare)}");
            Profile(1,other,other==null?"":won?$"承伤 {Number(other.Taken)}，占我方承伤 {Percent(report.Share(other,Metrics[1]))}":
                $"第 {data.FirstLoss.Round} 回合"+(killer==null?"阵亡":"被"+killer.Name+"击败"));
            var events=Rows(view,"Events",data.Timeline.Count);
            Set(view,"NoEvents",data.Timeline.Count==0);
            for(int i=0;i<data.Timeline.Count;++i)
            {
                var e=data.Timeline[i];
                var row=events.GetChild(i);
                string subject=report.Units.FirstOrDefault(u=>u.Position==e.Subject)?.Name??"未知单位";
                string source=report.Units.FirstOrDefault(u=>u.Position==e.Source)?.Name;
                bool loss=e.Kind==BattleLifeKind.Down;
                bool friendly=e.Subject<=9;
                bool first=ReferenceEquals(e,data.FirstLoss);
                Label(row,"Round",$"第 {e.Round} 回合",first?Accent:Muted);
                string text=loss ? string.IsNullOrEmpty(source)||e.Source==e.Subject ? subject+"阵亡" : source+"击败"+subject :
                    e.Kind==BattleLifeKind.SelfRevived?subject+"自行复活":string.IsNullOrEmpty(source)?subject+"复活":source+"复活"+subject;
                Label(row,"Event",text,first?Accent:Main);
                row.Find("Dot").GetComponent<Image>().color=loss==friendly?Accent:Jade;
            }
            Label(view,"TitleC/Label",won?"战斗小结":"调整建议");
            hints=BattleAdvice.Explain(report,data,equipment);
            RenderHint();
            if (!detailed) Label(view,"Advice","此战报仅保留基础统计。");
            else if (won) Label(view,"Advice",dealer==null||other==null?"":$"{dealer.Name}输出最高，{other.Name}承伤最多。");
            Set(view,"Roster",friends.Length>0);
            Label(view,"Back/Label",InHistory?"返回战报":"返回结算");
        }

        void History()
        {
            report=null;
            Set(page,"Mechanisms",false);
            Set(page,"Comparison",false); Set(page,"Roster",false); Set(page,"Sep",true);
            Set(page,"Tabs",false);Set(page,"Overview",false);Set(page,"Affixes",false);Set(page,"Analysis",false);
            Set(page,"History",true);
            Label(page,"Title","最近战报");
            var view=page.Find("History");
            Select(view,(int)filter,4);
            var list=query(filter);
            int pages=Math.Max(1,(list.Count+entries.Length-1)/entries.Length);
            pageIndex=Mathf.Clamp(pageIndex,0,pages-1);
            for(int i=0;i<entries.Length;++i)
            {
                int k=pageIndex*entries.Length+i;
                var r=entries[i]=k<list.Count?list[k]:null;
                var row=view.Find("Entry"+i);
                row.gameObject.SetActive(r!=null);
                if(r==null)continue;
                Badge(row,r.Won);
                Label(row,"Stage",Stage(r,false));
                Label(row,"Kind",r.Story?"封神列传":!r.Detailed?"主线":r.Boss?"主线 · 首领":r.StageKind==2?"主线 · 精英":"主线 · 普通",r.Boss?Accent:Muted);
                Label(row,"Opponent",r.EnemyName);
                Label(row,"Rounds",r.RoundCount.ToString());
                DateTime utc=new DateTime(r.UtcTicks,DateTimeKind.Utc);
                TimeSpan age=DateTime.UtcNow-utc;
                Label(row,"Time",age.TotalMinutes<1?"刚刚":age.TotalHours<1?(int)age.TotalMinutes+"分钟前":
                    age.TotalDays<1?(int)age.TotalHours+"小时前":utc.ToLocalTime().ToString("MM-dd HH:mm"));
            }
            Set(view,"Empty",list.Count==0);
            view.Find("Prev").GetComponent<Button>().interactable=pageIndex>0;
            view.Find("Next").GetComponent<Button>().interactable=pageIndex+1<pages;
            Label(view,"Number",$"{pageIndex+1} / {pages}");
        }
    }
}
