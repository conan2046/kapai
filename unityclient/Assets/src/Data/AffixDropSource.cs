using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    // Ordinary drops and the four-way full-route bonus are separate rolls.
    public sealed class AffixDropSource
    {
        public uint Chapter, Stage;
        public int Ordinal, Weight, Chance;
        public EquipmentDefinition Gear;
        public bool Bonus, Available, ProgressKnown;
        public string ChapterName;
        public string Status => !ProgressKnown ? "进度待确认" : Available ? "可刷" : "尚未解锁";
        public string Rate => Bonus ? "通章额外随机部位" : $"成装掉率 {Chance}%";
        public string Preference => Weight > 1 ? $"词条权重 {Weight} 倍" : "常规权重";

        // The normal and route rolls never share a probability. Group first,
        // then prefer the best accessible ordinary entry for each distinct part.
        public static AffixDropSource[][] Chapters(IEnumerable<AffixDropSource> entries, bool unlockedOnly,
            bool qualityFirst, int part, int quality)
        {
            var groups=entries.Where(x=>(!unlockedOnly || x.Available) && (part==0 || x.Gear.Part==part)
                    && (quality==0 || quality==x.Gear.Quality))
                .GroupBy(x=>x.Chapter)
                .Select(g=>g.OrderByDescending(x=>x.Available).ThenByDescending(x=>qualityFirst?x.Gear.Quality:x.Weight)
                    .ThenBy(x=>x.Bonus).ThenByDescending(x=>x.Weight).ThenBy(x=>x.Ordinal).ToArray());
            return groups.OrderByDescending(g=>g[0].Available)
                .ThenByDescending(g=>qualityFirst?g[0].Gear.Quality:g[0].Weight)
                .ThenByDescending(g=>qualityFirst?g[0].Weight:0)
                .ThenBy(g=>g[0].Chapter).ToArray();
        }

        public static IEnumerable<AffixDropSource> Find(EquipmentCatalog catalog, int affix, WorldStore world,
            int level, int part = 0, uint onlyChapter = 0)
        {
            var result = new List<AffixDropSource>();
            bool known = world!=null && world.HasChapterState && world.MapType==1 && world.CurrentChapterId!=0;
            foreach (var stage in WorldVisualCatalog.MainGearStages)
            {
                if (onlyChapter!=0 && stage.MapId!=onlyChapter) continue;
                var drop=stage.Drop;
                if (!WorldVisualCatalog.TryGetChapter(stage.MapId,out var chapter)) continue;
                var state = world?.Chapters.FirstOrDefault(x=>x.Id==stage.MapId);
                bool open=known && state!=null && level>=state.OpenLevel && level>=stage.LevelLimit &&
                    (stage.MapId<world.CurrentChapterId || (stage.MapId==world.CurrentChapterId && stage.Id<=world.CurrentStageId));
                void Add(int template, bool bonus)
                {
                    var gear=catalog.GetEquipment(template);
                    if (gear.Part<1 || gear.Part>4 || gear.Quality<4 || (part!=0 && gear.Part!=part)
                        || (affix!=0 && !catalog.CanReceive(gear,affix))) return;
                    int weight=affix!=0 && (drop.First==affix || drop.Second==affix) ? Math.Max(1,drop.Weight) : 1;
                    result.Add(new AffixDropSource { Chapter=stage.MapId, Stage=stage.Id,
                        Ordinal=(int)((stage.Id-1)%10)+1, Weight=weight, Chance=drop.Chance,
                        Gear=gear, Bonus=bonus, Available=open, ProgressKnown=known, ChapterName=chapter.Name });
                }
                if (drop.Chance>0) Add(drop.Equipment,false);
                if (drop.Bonus>0)
                    for (int offset=0;offset<4;++offset) Add(drop.Bonus+offset,true);
            }
            return result.OrderByDescending(x=>x.Available).ThenByDescending(x=>x.Weight)
                .ThenBy(x=>x.Bonus).ThenBy(x=>x.Chapter).ThenBy(x=>x.Ordinal).ThenBy(x=>x.Gear.Part);
        }
    }
}
