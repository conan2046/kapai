using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed partial class HeroEquipmentPresenter
    {
        private Transform WishPanel => listView.GameObject.transform.Find("LootWishes");
        private readonly uint[] wishDraft = new uint[3];
        private int wishPart, wishPage;

        private bool CloseLootOverlay()
        {
            if (changeView != null && ComparePanel.gameObject.activeInHierarchy)
            {
                SetCompareVisible(false);
                return true;
            }
            if (listView != null && WishPanel.gameObject.activeInHierarchy)
            {
                WishPanel.gameObject.SetActive(false);
                return true;
            }
            return false;
        }

        private static bool HasLine(uint[] words, int id) =>
            (words[(id-1)/32] & (1u << ((id-1)%32))) != 0;

        private IEnumerable<int> Wishes(uint[] words) => catalog.SelectableAffixes(0).Where(id => HasLine(words, id));

        private void SaveProtection(int flags, uint[] words)
        {
            rerollAffix(words[0], 64, words[1], (words[2] & 15u) | ((uint)flags << 8));
        }

        private void BindProtection(Transform menu)
        {
            int count = Wishes(equipment.Wanted).Count();
            for (int i=0; i<4; ++i)
            {
                int bit = 1 << i;
                string path = "Guard" + i;
                Visible(menu, path + "/Tick", (equipment.Protection & bit) != 0);
                ActionButton(menu, path, () =>
                {
                    if (bit == 8 && count == 0) EditWishes();
                    else SaveProtection(equipment.Protection ^ bit, equipment.Wanted);
                });
            }
            Label(menu,"Choose/Text", count == 0 ? "选择" : $"选择({count})");
            ActionButton(menu, "Choose", EditWishes);
            Label(menu, "Warning", equipment.LootFilter == 0 ? "未选择品质，自动分解已关闭" :
                equipment.Protection != 0 ? "满足任一保护条件，就保留整件装备" : "未启用保护，重复装备即使词条不同也会被分解", Red);
        }

        private void EditWishes()
        {
            Array.Copy(equipment.Wanted, wishDraft, 3);
            wishPart = wishPage = 0;
            var panel = WishPanel;
            panel.SetAsLastSibling();
            panel.gameObject.SetActive(true);
            Action cancel = () => panel.gameObject.SetActive(false);
            ActionButton(panel, "Close", cancel);
            ActionButton(panel, "Cancel", cancel);
            ActionButton(panel, "Confirm", () =>
            {
                bool any = wishDraft.Any(n => n != 0);
                SaveProtection(any ? equipment.Protection | 8 : equipment.Protection & ~8, wishDraft);
                cancel();
            });
            for (int i=0; i<=4; ++i)
            {
                int part = i;
                ActionButton(panel,"Tab" + i, () => { wishPart=part; wishPage=0; RenderWishes(); });
            }
            RenderWishes();
        }

        private void RenderWishes()
        {
            var panel = WishPanel;
            int[] ids = catalog.SelectableAffixes(wishPart).ToArray();
            int pages = Math.Max(1, (ids.Length + 7)/8);
            for (int i=0; i<=4; ++i)
            {
                Visible(panel,"Tab" + i + "/On", i == wishPart);
                panel.Find("Tab" + i + "/Text").GetComponent<Text>().color = i == wishPart ? Red : Dim;
            }
            for (int i=0; i<8; ++i)
            {
                int index = wishPage * 8 + i;
                string path = "Row" + i;
                var row = panel.Find(path);
                row.gameObject.SetActive(index < ids.Length);
                if (index >= ids.Length) continue;
                int id = ids[index];
                LootView.Line(row, catalog.ResolveLine(id, 1, 0, 0), panel, catalog, resources, false);
                bool selected = HasLine(wishDraft,id);
                Visible(row,"On",selected);
                Visible(row,"Tick",selected);
                ActionButton(panel,path, () =>
                {
                    wishDraft[(id-1)/32] ^= 1u << ((id-1)%32);
                    RenderWishes();
                });
            }
            Label(panel, "Page", $"{wishPage+1} / {pages}");
            ActionButton(panel, "Previous", () => { --wishPage; RenderWishes(); }, wishPage > 0);
            ActionButton(panel, "Next", () => { ++wishPage; RenderWishes(); }, wishPage+1 < pages);
            int[] chosen = Wishes(wishDraft).ToArray();
            Label(panel,"Count",$"已选 {chosen.Length} 条");
            for (int j=0; j<6; ++j)
            {
                var frame = panel.Find("Selected" + j);
                frame.gameObject.SetActive(j < chosen.Length);
                if (j < chosen.Length)
                    LootView.Picture(frame,panel.GetComponent<EquipmentAffixIcons>().Get(chosen[j]),catalog.AffixQuality(chosen[j]),resources);
            }
        }
    }
}
