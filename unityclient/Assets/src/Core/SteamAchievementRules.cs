using System;
using System.Collections.Generic;
using System.Globalization;

namespace ProjectX.Core
{
    // Evaluate one complete slot at a time. Only earned API names may be merged.
    internal static class SteamAchievementRules
    {
        // Fact indices must match the PX_AchievementFactsV1 contract.
        private enum Fact
        {
            Realm=70, BookCount, Deployed, Xiqi, Sage, Family, Sisters, Rival,
            HarvestMask, Crafted, Awakened, FishMask, Journeys, Perfect, BiographyMask,
            Finish, Tree, Wheel, Pills, Roots, Library, River, Desktop, Chapter15,
            Milestones=94, AllChapters=101, HighestChapter=102, Wins, Landed, Brews, Harvests, PeakPower, Count=108
        }

        // This is the original roster, deliberately independent of future draw-pool changes.
        private static readonly int[][] Roster =
        {
            new[] {64,65,36,48,57},
            new[] {16,17,18,19,35,23,20,21,22,34,39,24,25,26,33,37,42,43,44,45,46,47,60,62,63,40,41,49,38},
            new[] {13,14,15,27,28,29,30,31,32},
            new[] {10,11,12,68,69}
        };

        internal static bool CollectProgress(int[] slot, int[] best, int[] scores)
        {
            if (slot == null || slot.Length != (int)Fact.Count || slot[(int)Fact.Realm] <= 0) return false;
            int heroes = 0, seven = 0, points = 0;
            foreach (var group in Roster)
            foreach (int id in group)
            {
                int stars = Math.Min(slot[id], 7);
                if (stars <= 0) continue;
                heroes++;
                if (stars == 7) seven++;
                points += stars;
            }
            int realm = Math.Min(slot[(int)Fact.Realm], 550);
            best[0] = Math.Max(best[0], realm);
            best[1] = Math.Max(best[1], Math.Min(slot[(int)Fact.HighestChapter], 127));
            best[2] = Math.Max(best[2], heroes);
            best[3] = Math.Max(best[3], seven);
            for (int i = 0; i < 4; ++i)
                best[4+i] = Math.Max(best[4+i], slot[(int)Fact.Wins+i]);
            scores[0] = Math.Max(scores[0], realm);
            scores[1] = Math.Max(scores[1], slot[(int)Fact.PeakPower]);
            scores[2] = Math.Max(scores[2], points);
            return true;
        }

        internal static void Evaluate(int[] slot, ISet<string> earned)
        {
            if (slot == null || (slot.Length != 102 && slot.Length != (int)Fact.Count)) return;
            bool Has(Fact fact, int minimum=1) => slot[(int)fact] >= minimum;
            void Grant(string group, int number, bool condition)
            {
                if (condition) earned.Add("FS_" + group + number.ToString("D2", CultureInfo.InvariantCulture));
            }

            for (int realm=1; realm<=55; ++realm)
                Grant("R", realm, Has(Fact.Realm, realm == 1 ? 2 : (realm-1)*10+1));

            int complete = 0;
            var stars = new int[8];
            for (int q=0; q<Roster.Length; ++q)
            {
                int owned = 0;
                foreach (int id in Roster[q])
                {
                    if (slot[id] < 1) continue;
                    ++owned;
                    for (int s=2; s<=7 && s<=slot[id]; ++s) ++stars[s];
                }
                if (owned == Roster[q].Length) ++complete;
                Grant("H", q+1, owned == Roster[q].Length);
            }
            Grant("H", 5, complete == Roster.Length);
            Grant("H", 6, slot[57] > 0);
            Grant("H", 7, Has(Fact.Deployed,5));
            Grant("H", 8, Has(Fact.Xiqi));
            Grant("H", 9, Has(Fact.BookCount,20));
            Grant("H",10, Has(Fact.Sage));

            Grant("S",1,stars[2]>=1);
            Grant("S",2,stars[3]>=5);
            Grant("S",3,stars[3]>=10);
            Grant("S",4,stars[4]>=3);
            Grant("S",5,stars[5]>=1);
            Grant("S",6,stars[5]>=5);
            Grant("S",7,stars[6]>=3);
            Grant("S",8,stars[7]>=1);
            Grant("S",9,stars[7]>=5);

            for(int i=0; i<8; ++i)
                Grant("M", i+1, slot[(int)Fact.Milestones+i]>0);

            Grant("P", 1,Has(Fact.Family));
            Grant("P", 2,Has(Fact.Sisters));
            Grant("P", 3,Has(Fact.Rival));
            Grant("P", 4,slot[(int)Fact.HarvestMask]==15);
            Grant("P", 5,Has(Fact.Crafted));
            Grant("P", 6,Has(Fact.Awakened));
            Grant("P", 7,slot[(int)Fact.FishMask]==1023);
            Grant("P", 8,Has(Fact.Journeys,10));
            Grant("P", 9,Has(Fact.Perfect));
            Grant("P",10,slot[(int)Fact.BiographyMask]==15);
            Grant("P",11,Has(Fact.Finish));
            Grant("P",12,Has(Fact.Tree) && Has(Fact.Wheel));
            Grant("P",13,Has(Fact.HarvestMask));
            Grant("P",14,Has(Fact.Pills));
            Grant("P",15,Has(Fact.Roots));
            Grant("P",16,Has(Fact.Library));
            Grant("P",17,Has(Fact.River));
            Grant("P",18,Has(Fact.Desktop));
        }
    }
}
