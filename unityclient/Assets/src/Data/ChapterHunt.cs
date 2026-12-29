using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    // Scoped to one explicit run and one login. A receipt is never reconstructed
    // from rewards on a replay or from the contents of an existing bag.
    public sealed class ChapterHunt
    {
        public int Affix, Hero, Part, Minimum, Session;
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
            Routes+=full;
            Converted+=converted;
            Salvaged+=salvage;
            foreach(uint id in new[]{first,extra})
            {
                if(id==0 || !known.Add(id))continue;
                if(!bag.TryGet(id,out var gear)){Stop("装备同步中，请核对背包");continue;}
                Stored++;
                if(gear.FormationPosition!=0 || gear.PendingSlot!=0 || gear.Definition.Quality<Minimum ||
                    Part!=0 && gear.Slot!=Part || !gear.Lines.Any(x=>x.Id==Affix))continue;
                Found.Add((id,stage));
                if(Enabled[0])Stop("目标装备已入包");
            }
            if(Enabled[1] && count>=1000)Stop("背包已满");
            if(Enabled[3] && Routes>=RouteLimit)Stop("已完成 "+Routes+" 次通章");
            return Stopped;
        }
    }
}
