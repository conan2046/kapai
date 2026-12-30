using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    internal sealed partial class BattleReportPresenter
    {
        public Func<BattleFilter,IReadOnlyList<BattleReport>> Recent { get; set; }
        private IReadOnlyList<BattleAdvice> hints = Array.Empty<BattleAdvice>();
        private int hint;
        private BattleUnitTotals[] lineup = Array.Empty<BattleUnitTotals>();
        private int rosterIndex;
        private bool InRoster => page.Find("Roster").gameObject.activeSelf;
        private bool CanAdjust => !InHistory && !report.Won && report.Party != null;
        private BattleAdvice ActiveHint => hint < hints.Count ? hints[hint] : default;

        private void BindReview()
        {
            Bind("Tabs/Tab3", () => Tab(3));
            Bind("Analysis/Roster", ShowRoster);
            Bind("Analysis/Review",ShowMechanisms);
            Bind("Mechanisms/Return",()=>ToggleMechanisms(false));
            Bind("Mechanisms/Plans",()=>{
                if(CanAdjust)navigate(BattleAdjustment.Plans,report.Party.Members[0].Hero,0);
            });
            Bind("Analysis/Advice", () => {
                if (hints.Count < 2) return;
                hint=(hint+1)%hints.Count;
                RenderHint();
            });
            for (int i=0; i<4; ++i)
            {
                var command=(BattleAdjustment)i;
                Bind("Analysis/Go"+i,()=>Go(command));
            }
            Bind("Roster/Go0", LeaveRoster);
            Bind("Roster/Return", LeaveRoster);
            Bind("Roster/Go1", ()=>Go(BattleAdjustment.Position));
            Bind("Roster/Go2", ()=>Go(BattleAdjustment.Equipment));
            Bind("Roster/Go3", ()=>Go(BattleAdjustment.Strategy));
            for (int i=0; i<5; ++i)
            {
                int index=i;
                Bind("Roster/Pick"+i,()=>{ rosterIndex=index; RenderMember(); });
            }
        }

        private void Go(BattleAdjustment action)
        {
            if (InHistory || report.Won) return;
            if (action==BattleAdjustment.Retry) { navigate(action,0,0); return; }
            if (!CanAdjust) return;
            int hero = InRoster && rosterIndex < lineup.Length
                ? report.Party.AtPosition(lineup[rosterIndex].Position)?.Hero ?? 0 : ActiveHint.Hero;
            if (hero>0) navigate(action,hero,hero==ActiveHint.Hero ? ActiveHint.Slot : 0);
        }

        private void RenderHint()
        {
            var view=page.Find("Analysis");
            bool has=ActiveHint.Hero>0 && CanAdjust;
            string suffix=hints.Count>1 ? $"  （{hint+1}/{hints.Count}，点击切换）" : "";
            Label(view,"Advice",hints.Count==0?"本场没有明确的调整建议。":ActiveHint.Text+suffix);
            foreach(int index in new[]{0,1,3}) Set(view,"Go"+index,has);
            Set(view,"Go2",!InHistory && !report.Won);
            Set(view,"Back",InHistory || report.Won || !has);
            Set(view,"Review",EncounterGuide.ForReport(report)!=null);
        }

        private void ShowRoster()
        {
            lineup=report.Units.Where(u=>!u.Enemy && (report.Party==null || report.Party.AtPosition(u.Position)!=null))
                .OrderBy(u=>u.Position).Take(5).ToArray();
            if (lineup.Length==0) return;
            rosterIndex=Math.Max(0,Array.FindIndex(lineup,u=>u.Position==ActiveHint.Position));
            Set(page,"Tabs",false);Set(page,"Sep",false);Set(page,"Analysis",false);Set(page,"Roster",true);
            Label(page,"Title","战前阵容");
            RenderMember();
        }

        private void LeaveRoster()
        {
            Set(page,"Roster",false);Set(page,"Tabs",true);Set(page,"Sep",true);Set(page,"Analysis",true);
            Label(page,"Title","战斗统计");
        }

        private void RenderMember()
        {
            var root=page.Find("Roster");
            Label(root,"Stage/Label",Stage(report,false));
            for (int i=0; i<5; ++i)
            {
                Transform t=root.Find("Pick"+i);
                t.gameObject.SetActive(i<lineup.Length);
                if(i>=lineup.Length) continue;
                Portrait(t,lineup[i]);
                Set(t,"Selected",i==rosterIndex);
            }
            var unit=lineup[rosterIndex];
            var member=report.Party?.AtPosition(unit.Position);
            Label(root,"Hero/Label",unit.Name);
            Label(root,"Position","出战位置    "+unit.Position+" 号位");
            Label(root,"Formation",member==null?"阵法    未记录":
                FormationPopupPresenter.SnapshotName(report.Party.Formation,report.Party.FormationLevel));
            Label(root,"Strategy","自动策略    "+report.StrategyAt(unit.Position));
            for (int i=1;i<=6;i++)
            {
                var slot=root.Find("Slot"+i);
                var worn=member?.AtSlot(i);
                Set(slot,"Frame",worn!=null);Set(slot,"Empty",worn==null);Set(slot,"Status",worn==null);
                if (worn==null)
                {
                    Label(slot,"Status",member==null?"未记录":"未穿戴");
                    continue;
                }
                var gear=i<=4 ? equipment.GetEquipment((int)worn.Equipment) : equipment.GetFaBao((int)worn.Equipment);
                Sprite picture=i<=4 ? resources.LoadEquipmentIcon(gear.Picture) : resources.LoadFaBaoIcon(gear.Picture,out _);
                LootView.Picture(slot.Find("Frame"),picture,gear.Quality,resources);
            }
            var mods=report.Lines.Where(l=>l.Owner==unit.Position).OrderBy(l=>l.Slot).ToArray();
            Set(root,"Empty",mods.Length==0);
            Label(root,"Empty",report.Detailed?"本场未装备特殊词条":"未记录");
            var list=Rows(root,"List",(mods.Length+5)/6);
            for(int i=0;i<((mods.Length+5)/6)*6;i++)
            {
                var cell=list.GetChild(i/6).Find("Mod"+i%6);
                cell.gameObject.SetActive(i<mods.Length);
                if(i>=mods.Length)continue;
                var mod=mods[i];
                int quality=equipment.AffixQuality(mod.Affix);
                LootView.Picture(cell.Find("Frame"),icons.Get(mod.Affix),quality,resources);
                Label(cell,"Name",equipment.ResolveLine(mod.Affix,mod.Tier,0,0).Name,ItemQualityVisual.NameColor(quality));
                Label(cell,"Tier",mod.Tier>=1 && mod.Tier<=3?"一二三"[mod.Tier-1]+"阶":"未记录",mod.Active?Muted:Accent);
            }
            Set(root,"Return",!CanAdjust || member==null);
            for (int i=0;i<=3;i++) Set(root,"Go"+i,CanAdjust && member!=null);
        }

        private void Compare()
        {
            var root=page.Find("Comparison");
            var comparison=new BattleComparison(report,(query??Recent)?.Invoke(BattleFilter.All));
            Label(root,"Stage/Label",Stage(report,false));
            var before=comparison.Last;
            for (int i=0;i<comparison.Current.Length;i++)
            {
                var row=root.Find("Metric"+i);
                Label(row,"Last",before==null?(i==0?"暂无上次记录":"—"):(i==0?comparison.PriorLabel+"    ":"")+before[i]);
                Label(row,"Current",(i==0?comparison.ActiveLabel+"    ":"")+comparison.Current[i],
                    i==0 ? report.Won?Jade:Accent : Main);
            }
            var changes=comparison.Changes;
            var list=Rows(root,"List",(changes.Count+1)/2);
            for(int i=0;i<changes.Count+changes.Count%2;i++)
            {
                var cell=list.GetChild(i/2).Find("Change"+i%2);
                cell.gameObject.SetActive(i<changes.Count);
                if(i>=changes.Count)continue;
                Portrait(cell,changes[i].Unit);
                Label(cell,"Text",changes[i].Text);
            }
            Set(root,"Empty",changes.Count==0);
            Label(root,"Empty",before==null?"仅显示本场记录":"上阵神将、站位、策略与装备相同");
            Label(root,"Foot",comparison.Summary);
        }
    }
}
