using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed partial class TeamGuidePresenter
    {
        // /319 op 45 returns three snapshots, followed by per-reference conflict codes.
        sealed class Snapshot
        {
            readonly uint[] data, errors;
            public int Formation => (int)data[0];
            public bool Saved => Formation!=0;
            public bool Valid => Saved && errors.All(x=>x==0);
            public bool BadParty => errors[0]!=0;
            public Snapshot(string value,string issues)
            {
                data=value.Split(',').Select(uint.Parse).ToArray();
                errors=issues==null?new uint[31]:issues.Split(',').Select(uint.Parse).ToArray();
                if(data.Length!=106 || errors.Length!=31)throw new FormatException();
            }
            public int Display(int n)=>(int)data[1+n*21];
            public int Combat(int n)=>(int)data[2+n*21];
            public int Strategy(int n)=>(int)data[3+n*21];
            public int Index(int hero)
            {
                for(int i=0;i<5;i++)if(Display(i)==hero)return i;
                return -1;
            }
            public int Grid(int hero)
            {
                for(int i=0;i<5;i++)
                    if(Combat(i)==hero)return FormationPopupPresenter.SnapshotGrid(Formation,i);
                return 0;
            }
            public uint Uid(int n,int slot)=>data[4+n*21+slot*3];
            public int Template(int n,int slot)=>(int)data[5+n*21+slot*3];
            public uint Rolls(int n,int slot)=>data[6+n*21+slot*3];
            public int Error(int n,int slot)=>(int)errors[1+n*6+slot];
            public string Position(int hero)
            {
                int n=Index(hero);
                return n<0?"未上阵":$"{Grid(hero)} 号位    "+HeroBuildSelection.StrategyName(Strategy(n));
            }
        }
        uint revision;
        string DescribeReroll(Snapshot plan,int row,int slot)
        {
            if(!Bag.TryGet(plan.Uid(row,slot),out var piece))return "词条已改变，请检查装备后重新保存。";
            uint rolls=plan.Rolls(row,slot);
            string Describe(int id,int rank)=>id>0?Catalog.ResolveLine(id,rank,0,0).Name+" "+rank+"阶":"空";
            var changed=new List<string>();
            for(int i=0;i<3;i++)
            {
                var line=i<piece.Lines.Length?piece.Lines[i]:default;
                int old=(int)(rolls>>(i*9))&511;
                if(old==(line.Id | line.Tier<<7))continue;
                changed.Add(Describe(old&127,old>>7)+" → "+Describe(line.Id,line.Tier));
            }
            if(changed.Count==0)return "词条已改变，请重新查看背包后保存。";
            return changed[0]+(changed.Count>1?$"等 {changed.Count} 处变化":"")+"，请重新保存。";
        }
        Snapshot now;
        Snapshot[] stored;
        static string SlotName(int n)=>n==0?"方案一":"方案二";
        string FormationName(Snapshot p)
        {
            int level=formation.Formations.FirstOrDefault(x=>x.Id==p.Formation).Level;
            return FormationPopupPresenter.SnapshotName(p.Formation,level);
        }
        static string Owner(int hero)=>HeroCatalog.TryGet(hero,out var data)?data.Name:"空位";

        public void ReceivePlans(uint token,string current,string first,string second,string a,string b)
        {
            if(!host||!host.activeInHierarchy)return;
            try
            {
                now=new Snapshot(current,null);
                stored=new[]{new Snapshot(first,a),new Snapshot(second,b)};
            }
            catch(Exception error) when(error is FormatException || error is OverflowException)
            {toast("方案数据不完整，请重新打开");Close();return;}
            revision=token;
            Plans();
        }
        void Plans()
        {
            var t=OpenPage("Plans","阵容方案");
            for(int i=0;i<5;i++)Face(t.Find("Member"+i),"Frame","Name",now.Combat(i));
            TextOf(t,"State",FormationName(now)+"     ·     保存神将、站位、自动策略、装备和法宝");
            for(int i=0;i<2;i++)
            {
                int n=i;
                var p=stored[n];
                var entry=t.Find("Plan"+n);
                TextOf(entry,"Name",SlotName(n)+"   ·   "+(p.Saved?FormationName(p):"未保存"));
                Show(entry,"Replace",p.Saved);
                Show(entry,"Empty",!p.Saved);
                TextOf(entry,"Empty","可将当前阵容保存到此处。");
                for(int j=0;j<5;j++)Face(entry,"Hero"+j,null,p.Combat(j));
                TextOf(entry,"Open/Label",p.Saved?"切换预览":"保存当前");
                Click(entry,"Open",()=>{ if(p.Saved) Preview(n,false); else plans(1,n,revision); });
                Click(entry,"Replace",()=>Preview(n,true));
            }
        }

        void Preview(int n,bool save)
        {
            var t=OpenPage("Preview",save?"覆盖保存":"切换预览");
            var before=save?stored[n]:now;
            var after=save?now:stored[n];
            TextOf(t,"Heading/Label",(save?"覆盖":"切换到")+SlotName(n));
            var members=new List<int>();
            var gear=new List<(int row,int slot,int problem)>();
            int moved=0, blocked=0;
            for(int i=0;i<5;i++)
            {
                int unit=after.Combat(i);
                if(unit>0 && after.Position(unit)!=before.Position(unit))
                {
                    members.Add(unit);
                    if(before.Index(unit)>=0 && before.Grid(unit)!=after.Grid(unit))moved++;
                }
                int previous=before.Combat(i);
                if(previous>0&&after.Index(previous)<0)members.Add(previous);
                for(int j=0;j<6;j++)
                {
                    int error=after.Error(i,j);
                    if(error!=0)blocked++;
                    if(error!=0 || before.Uid(i,j)!=after.Uid(i,j) ||
                        (after.Uid(i,j)>0 && before.Display(i)!=after.Display(i)))
                        gear.Add((i,j,error));
                }
            }
            bool allowed=after.Valid;
            TextOf(t,"State",save?"将用当前阵容覆盖"+SlotName(n)+"，原方案将被替换。":
                after.BadParty?"神将或阵位不可用，请检查后重新保存。":
                FormationName(before)+"  →  "+FormationName(after)+$"    ·    {moved} 名神将换位    ·    "+
                (blocked>0?$"{blocked} 件装备需处理":$"{gear.Count} 处装备变化"));
            Show(t,"Same",members.Count==0);
            TextOf(t,"Same","上阵神将、出战位置与自动策略均未改变");
            var people=Rows(t,"Members",members.Count);
            for(int i=0;i<members.Count;i++)
            {
                var row=people.GetChild(i);
                int id=members[i];
                Face(row,"Frame","Name",id);
                TextOf(row,"Before",before.Position(id));
                TextOf(row,"After",after.Position(id));
            }
            Show(t,"Keep",gear.Count==0);
            TextOf(t,"Keep","装备和法宝保持不变");
            var changes=Rows(t,"Changes",gear.Count);
            int at=0;
            foreach(var x in gear.OrderByDescending(x=>x.problem!=0))
            {
                var row=changes.GetChild(at++);
                int i=x.row, j=x.slot;
                int template=after.Template(i,j);
                bool remove=template==0;
                if(remove)template=before.Template(i,j);
                Gear(row,j<4?Catalog.GetEquipment(template):Catalog.GetFaBao(template),j>=4);
                string reason=x.problem switch {
                    1=>"装备已分解或不在背包中，请重新保存方案。",
                    2=>"部位不符或装备引用冲突，请重新保存方案。",
                    3=>"有待选的重铸结果，请先处理。",
                    4=>DescribeReroll(after,i,j),
                    _=>null};
                if(reason==null)
                {
                    int source=-1;
                    for(int k=0;k<5&&!remove;k++)for(int z=j<4?0:4;z<(j<4?4:6);z++)
                        if(before.Uid(k,z)==after.Uid(i,j))source=k;
                    var old=before.Template(i,j);
                    reason=remove?Owner(before.Display(i))+"卸下，放回背包":
                        (source<0?"从背包":Owner(before.Display(source))+"转交")+" → "+Owner(after.Display(i))+
                        (old!=0 && before.Uid(i,j)!=after.Uid(i,j)?"，替换"+(j<4?Catalog.GetEquipment(old):Catalog.GetFaBao(old)).Name:"");
                }
                TextOf(row,"Reason",reason);
                TextOf(row,"Status",x.problem!=0?"无法切换":save?"将保存":remove?"卸下":"穿戴",x.problem==0?Muted:Red);
            }
            Show(t,"Back",!allowed);Show(t,"Cancel",allowed);Show(t,"Confirm",allowed);
            Click(t,"Back",Plans);Click(t,"Cancel",Plans);
            TextOf(t,"Confirm/Label",save?"确认覆盖":"确认切换");
            Click(t,"Confirm",()=>{if(allowed)plans(save?1:2,n,revision);});
        }
    }
}
