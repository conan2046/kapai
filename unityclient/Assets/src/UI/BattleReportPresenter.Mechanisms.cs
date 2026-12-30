using System;
using System.Linq;
using ProjectX.Data;

namespace ProjectX.UI
{
    internal sealed partial class BattleReportPresenter
    {
        void ToggleMechanisms(bool on)
        {
            foreach (var key in new[]{"Analysis","Sep","Tabs"}) Set(page,key,!on);
            Set(page,"Mechanisms",on);
            Label(page,"Title",on?"机制复盘":"战斗统计");
        }

        void ShowMechanisms()
        {
            var data=EncounterGuide.ForReport(report);
            if (data==null) return;
            ToggleMechanisms(true);
            var view=page.Find("Mechanisms");
            Label(view,"Heading",Stage(report,true));
            Portrait(view,report.Units.First(x=>x.Enemy && x.Name==data.Name));
            Label(view,"Skill",data.Skill);
            Label(view,"Effect",data.Effect);
            var pair=new BattleComparison(report,(query??Recent)?.Invoke(BattleFilter.All));
            var old=pair.Earlier;
            bool healing=data.Stage==10170, shield=data.Stage==10720;
            var names=healing ? new[]{"首次有效群疗","群疗前敌方减员","群疗实际回复","特殊词条"} :
                shield ? new[]{"敌方施盾","敌方护盾吸收","击破 / 到期 / 驱散","特殊词条"} :
                new[]{"首个阵亡","我方护盾吸收","我方战法次数","特殊词条"};

            string[] Values(BattleReport r,string[] stats)
            {
                var p=r.Party;
                bool recorded=p!=null && p.MechanismVersion>0;
                const string none="未记录";
                string Absorbed(bool enemy)=>!r.Detailed ? none :
                    r.Units.Where(x=>x.Enemy==enemy).Sum(x=>(decimal)x.Absorbed).ToString("N0");
                if(healing)return new[] {
                    !recorded?none:p.FirstRestoration>0?$"第 {p.FirstRestoration} 回合":p.GroupCasts>0?"已施放，无回复":"未施放",
                    !recorded?none:p.FirstRestoration>0?p.MissingBeforeHeal+" 人":"不适用",
                    !recorded?none:p.Restored.ToString("N0"),stats[6]};
                if(shield)return new[] {
                    !recorded?none:p.ShieldsRaised+" 次",Absorbed(true),
                    !recorded?none:$"{p.Broken} / {p.Expired} / {p.Dispelled}",stats[6]};
                return new[]{stats[3],Absorbed(false),stats[4],stats[6]};
            }
            var last=old==null?null:Values(old,pair.Last);
            var values=Values(report,pair.Current);
            Label(view,"Previous",old==null?"上次    无记录":pair.PriorLabel+"    "+pair.Last[0],old==null?Muted:old.Won?Jade:Accent);
            Label(view,"Current",pair.ActiveLabel+"    "+pair.Current[0],report.Won?Jade:Accent);
            for(int i=0;i<names.Length;i++)
            {
                Label(view,"Field"+i,names[i]);
                Label(view,"Last"+i,last?[i]??"—");
                Label(view,"Now"+i,values[i]);
            }
            var summary=pair.Summary;
            if(old!=null && !healing && !shield)
            {
                var moved=report.Party.Members.Where(x=>old.Party.ForHero(x.Hero)?.Position!=x.Position).ToArray();
                int delta=report.Units.Where(x=>!x.Enemy).Sum(x=>(int)x.Tactics)-old.Units.Where(x=>!x.Enemy).Sum(x=>(int)x.Tactics);
                if(moved.Length==2 && old.Party.ForHero(moved[0].Hero)?.Position==moved[1].Position &&
                    old.Party.ForHero(moved[1].Hero)?.Position==moved[0].Position)
                    summary=$"本次 {moved.Min(x=>x.Position)}、{moved.Max(x=>x.Position)} 号位互换，"+
                        (delta==0?"我方战法次数不变。":$"我方战法{(delta>0?"多":"少")}放了 {Math.Abs(delta)} 次。");
            }
            Label(view,"Note",summary);
            Set(view,"Plans",CanAdjust);
        }
    }
}
