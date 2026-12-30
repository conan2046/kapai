using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    // Only the selected conditions survive login. Never serialize a running
    // hunt, a network session, or inventory receipts as a reusable target.
    public sealed class HuntPreset
    {
        public uint Chapter;
        public int[] Targets;
        public int Part, Minimum, Losses, Routes;
        public bool All;
        public bool[] Enabled;

        internal bool Valid()=>Chapter!=0 && Part>=0 && Part<=4 && Minimum>=4 && Minimum<=7 &&
            Targets!=null && Targets.Length>0 && Targets.Length<=68 && Targets.All(i=>i>0 && i<=68) &&
            Targets.Distinct().Count()==Targets.Length && Losses>=1 && Losses<=99 && Routes>=1 && Routes<=99 &&
            Enabled?.Length==4 && Enabled.Any(x=>x);

        public static HuntPreset Capture(ChapterHunt plan)=>new HuntPreset {
            Chapter=plan.Chapter,Targets=plan.Ids.ToArray(),Part=plan.Part,Minimum=plan.Minimum,
            All=plan.RequireAll,Losses=plan.LossLimit,Routes=plan.RouteLimit,Enabled=plan.Enabled.ToArray()
        };

        public bool Same(HuntPreset other)=>other!=null && Chapter==other.Chapter && Part==other.Part &&
            Minimum==other.Minimum && All==other.All && Targets.SequenceEqual(other.Targets) &&
            Enabled.SequenceEqual(other.Enabled) && Losses==other.Losses && Routes==other.Routes;

        public ChapterHunt Use(int hero)
        {
            if (!Valid()) return null;
            var d=new ChapterHunt { Chapter=Chapter, Hero=hero, Affix=Targets[0], Part=Part, Minimum=Minimum,
                RequireAll=All, LossLimit=Losses, RouteLimit=Routes };
            d.Others.AddRange(Targets.Skip(1));
            Array.Copy(Enabled,d.Enabled,4);
            return d;
        }
    }

    // Scoped to one explicit run and one login. A receipt is never reconstructed
    // from rewards on a replay or from the contents of an existing bag.
    public sealed class ChapterHunt
    {
        public int Affix, Hero, Part, Minimum, Session;
        public readonly List<int> Others=new List<int>();
        public IEnumerable<int> Ids=>new[]{Affix}.Concat(Others);
        public bool RequireAll;
        public readonly HashSet<int> Hits=new HashSet<int>();
        public readonly Dictionary<uint,string> Highlights=new Dictionary<uint,string>();
        readonly Dictionary<uint,int> firstInRun=new Dictionary<uint,int>();
        public string Progress=>Hits.Count+" / "+(1+Others.Count);
        public bool Accepts(EquipmentDefinition item)=>item!=null && item.Quality>=Minimum && (Part==0 || item.Part==Part);
        public int[] AvailableTargets(EquipmentCatalog catalog,WorldStore world,int level)
        {
            // Resolve accessible parts once for this chapter. Different lines
            // may come from different drops, including a full-clear bonus.
            var templates=AffixDropSource.Find(catalog,0,world,level,Part,Chapter)
                .Where(s=>s.Available && Accepts(s.Gear)).Select(s=>s.Gear).Distinct().ToArray();
            return catalog.SelectableAffixes(Part).Where(id=>templates.Any(x=>catalog.CanReceive(x,id))).ToArray();
        }
        public bool ValidFor(EquipmentCatalog catalog,WorldStore world,int level)
        {
            if(!HuntPreset.Capture(this).Valid())return false;
            var pool=AvailableTargets(catalog,world,level);
            return Ids.All(pool.Contains);
        }
        public bool Matches(HeroEquipmentRecord gear)=>gear.FormationPosition==0 && gear.PendingSlot==0 &&
            Accepts(gear.Definition) && gear.Lines.Any(x=>x.IsValid && Ids.Contains(x.Id));
        public HeroEquipmentAffix Line(HeroEquipmentRecord gear)
        {
            firstInRun.TryGetValue(gear.Uid,out int prefer);
            return gear.Lines.Where(x=>x.IsValid && Ids.Contains(x.Id))
                .OrderByDescending(x=>x.Id==prefer).ThenByDescending(x=>x.Tier).FirstOrDefault();
        }

        public static string Highlight(HeroEquipmentRecord item,int discoveryBits,IEnumerable<int> targets,
            out int first)
        {
            var lines=item.Lines;
            var tags=new List<string>();
            first=0;
            for(int i=0;i<lines.Length;i++)
                if((discoveryBits&(1<<i))!=0 && lines[i].IsValid && targets.Contains(lines[i].Id))
                { first=lines[i].Id; tags.Add("首次获得"); break; }
            if(lines.Any(x=>x.IsValid && x.Tier>=3))tags.Add("三阶");
            int[] actual=lines.Where(x=>x.IsValid).Select(x=>x.Id).Distinct().ToArray();
            if(actual.Count(targets.Contains)>=2)tags.Add("多目标");
            else if(BattleBuildGuide.All.Any(g=>actual.Contains(g.Lines[0]) && actual.Contains(g.Lines[1])))
                tags.Add("搭配组合");
            return string.Join(" · ",tags);
        }
        public uint Chapter, Origin, OriginStage;
        public bool Story, Running, PreviousAuto, PreviousNext;
        public readonly bool[] Enabled={true,true,true,false};
        public int LossLimit=3, RouteLimit=5;
        public int Routes, Losses, Stored, Salvaged, Converted;
        public readonly List<(uint Uid,uint Stage)> Found=new List<(uint,uint)>();
        public readonly List<string> Reasons=new List<string>();
        readonly HashSet<uint> known=new HashSet<uint>();
        readonly HashSet<uint> stages=new HashSet<uint>();
        public bool Stopped=>Reasons.Count!=0;
        public void Stop(string reason)
        {
            if(!Reasons.Contains(reason)) Reasons.Add(reason);
        }
        public void Begin(HeroEquipmentStore bag,IEnumerable<uint> nodes)
        {
            Running=true;
            stages.UnionWith(nodes);
            foreach(var item in bag.Items)known.Add(item.Uid);
        }
        public bool Defeat(uint stage)
        {
            if(!stages.Contains(stage))Stop("章节已变化");
            if(++Losses>=LossLimit && Enabled[2])Stop("连续战败 "+Losses+" 次");
            return Stopped;
        }
        public bool Win(HeroEquipmentStore bag,uint stage,int full,int salvage,int converted,uint first,uint extra,int count)
        {
            if(full<0 || !stages.Contains(stage)){Stop("本场掉落信息不完整");return true;}
            Losses=0;
            Routes+=full&1;
            Converted+=converted;
            Salvaged+=salvage;
            foreach(uint id in new[]{first,extra})
            {
                if(id==0 || !known.Add(id))continue;
                if(!bag.TryGet(id,out var gear)){Stop("装备同步中，请核对背包");continue;}
                Stored++;
                if(!Matches(gear))continue;
                Found.Add((id,stage));
                int bits=(full>>(id==first?1:4))&7;
                Highlights[id]=Highlight(gear,bits,Ids,out int discovered);
                firstInRun[id]=discovered;
            }
            // Only the current run's still-present receipts count. A single
            // item may satisfy two targets and duplicates count only once.
            Hits.Clear();
            foreach(var drop in Found)
                if(bag.TryGet(drop.Uid,out var live) && Matches(live))
                    Hits.UnionWith(live.Lines.Where(x=>x.IsValid).Select(x=>x.Id).Intersect(Ids));
            if(Enabled[0] && Hits.Count>0 && (!RequireAll || Hits.Count==Others.Count+1))
                Stop(Others.Count==0?"目标装备已入包":(RequireAll?"目标已集齐 ":"已命中目标 ")+Progress);
            if(Enabled[1] && count>=1000)Stop("背包已满");
            if(Enabled[3] && Routes>=RouteLimit)Stop("已完成 "+Routes+" 次通章");
            return Stopped;
        }
    }
}
