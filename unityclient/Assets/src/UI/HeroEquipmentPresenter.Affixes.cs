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
        private Transform AffixPage => cultivateView.GameObject.transform.Find("AffixPage");
        private uint editingUid, donorUid, previewUid, offerSeed;
        private int selectedLine, selectedOffer, donorPage, assigning;
        private bool transferring;
        private readonly int[] destinations = new int[3];
        private string affixDialog;
        private static readonly string[] Rank = { "", "一阶", "二阶", "三阶" };
        private static readonly Color Ink = new Color32(100, 76, 55, 255);
        private static readonly Color Red = new Color32(150, 51, 21, 255);
        private static readonly Color Dim = new Color32(140, 104, 76, 255);
        private static readonly Color Green = new Color32(54, 117, 79, 255);
        private static string LineTitle(HeroEquipmentAffix a) => a.Name + " · " + Rank[a.Tier];
        private static int Cap(int quality, int slot) => slot == 0 ? Mathf.Min(3, quality - 3) : 3 - slot;
        private static void Visible(Transform parent, string path, bool on) => parent.Find(path).gameObject.SetActive(on);
        private static void Label(Transform p, string path, string value, Color? tint = null)
        {
            var label = p.Find(path).GetComponent<Text>();
            label.text = value;
            if (tint.HasValue) label.color = tint.Value;
        }

        private static void ActionButton(Transform p, string path, Action click, bool enabled = true)
        {
            Button button = p.Find(path).GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.interactable = enabled;
            if (enabled) button.onClick.AddListener(() => click());
        }

        private static void ScrollText(Transform p, string path, string text)
        {
            var scroller = p.Find(path).GetComponent<ScrollRect>();
            var label = scroller.content.GetComponent<Text>();
            if (label.text == text) return;
            label.text = text;
            LayoutRebuilder.ForceRebuildLayoutImmediate(scroller.content);
            scroller.StopMovement();
            scroller.verticalNormalizedPosition = 1f;
        }

        private void GearIcon(Transform p, string path, HeroEquipmentRecord item)
        {
            var holder = p.Find(path);
            ApplyQualityFrame(holder.GetComponent<Image>(), item.Definition.Quality);
            holder.Find("Icon").GetComponent<Image>().sprite = resources.LoadEquipmentIcon(item.Definition.Picture);
        }

        private void SetAffixPageVisible(bool visible)
        {
            AffixPage.gameObject.SetActive(visible);
            cultivateView.GameObject.transform.Find("zhuangbeiyangchengUI").gameObject.SetActive(!visible);
            if (!visible) { affixDialog = null; editingUid = 0; }
        }

        private void ShowAffixPage(DisplayRecord item)
        {
            if (item.Kind != HeroEquipmentKind.Equipment) return;
            if (editingUid != item.Uid)
            {
                editingUid = item.Uid;
                selectedLine = 0;
                transferring = false;
                offerSeed = 0;
                selectedOffer = -1;
                SetDonor(0);
            }
            selected = item;
            activeCultivationMode = 4;
            HideCultivationEffects();
            showCultivationFrame?.Invoke(4, item.Kind);
            listView?.SetVisible(false);
            detailView?.SetVisible(false);
            changeView?.SetVisible(false);
            cultivateView.SetVisible(true);
            SetEquipmentCultivationSubview(4);
            RefreshAffixes();
        }

        private void SetDonor(uint uid)
        {
            donorUid = uid;
            Array.Clear(destinations, 0, destinations.Length);
            affixDialog = null;
        }

        private void OpenAffixDialog(string dialog)
        {
            affixDialog = dialog;
            RefreshAffixes();
        }

        public bool CloseAffixDialog()
        {
            if (!cultivationOnly && listView.GameObject.activeInHierarchy && listView.GameObject.transform.Find("SalvageMenu")?.gameObject.activeSelf == true)
            {
                SetSalvageOpen(false);
                return true;
            }
            if (activeCultivationMode != 4 || !cultivateView.GameObject.activeInHierarchy || affixDialog == null) return false;
            OpenAffixDialog(null);
            return true;
        }

        private void RefreshAffixes()
        {
            if (!equipment.TryGet(editingUid, out var item)) return;
            var page = AffixPage;
            var lines = item.Lines;
            bool pending = item.PendingSlot > 0 && item.Offers.Length > 0;
            bool locked = item.Affix.LockMask != 0;
            if (pending)
            {
                selectedLine = item.PendingSlot - 1;
                transferring = false;
                affixDialog = null;
                if (offerSeed != item.Affix.Seed || item.Offers.Length == 1)
                {
                    offerSeed = item.Affix.Seed;
                    selectedOffer = item.Offers.Length == 1 ? 0 : -1;
                }
            }
            selectedLine = Mathf.Clamp(selectedLine, 0, Math.Max(0,lines.Length-1));
            GearIcon(page,"Gear",item);
            Label(page,"Name",item.Definition.Name);
            Label(page,"Lock/Text",locked ? "解锁装备" : "锁定装备");
            ActionButton(page,"Lock",() => toggleAffixLock(item.Uid),!pending);
            Visible(page,"Empty",lines.Length == 0);
            Visible(page,"Reforge",!transferring && lines.Length > 0);
            Visible(page,"Transfer",transferring && lines.Length > 0);
            Visible(page,"Single",pending && item.Offers.Length == 1);
            Visible(page,"Ten",pending && item.Offers.Length == 10);
            Visible(page,"Select",affixDialog == "Select");
            Visible(page,"Destination",affixDialog == "Destination");
            Visible(page,"Confirm",affixDialog == "Confirm");
            for (int t = 0; t < 2; ++t)
            {
                bool isTransfer = t == 1;
                string tab = isTransfer ? "TransferTab" : "RollTab";
                Visible(page,tab+"/Active",transferring == isTransfer);
                Label(page,tab+"/Text",isTransfer ? "传承" : "重铸", transferring == isTransfer ? Red : Dim);
                ActionButton(page,tab,() => {transferring = isTransfer; RefreshAffixes();},!pending);
            }
            if (!pending) offerSeed = 0;
            if (lines.Length == 0)
            {
                for (int i = 0; i < 3; ++i) Visible(page, "Line" + i, false);
                return;
            }
            if (transferring) DrawTransfer(page,item);
            for (int i = 0; i < 3; ++i)
            {
                int slot = i;
                var row = page.Find("Line"+i);
                row.gameObject.SetActive(i < lines.Length);
                if (i >= lines.Length) continue;
                bool marked = transferring ? destinations.Contains(i+1) : selectedLine == i;
                Visible(row,"Highlight",marked);
                Label(row,"Name",lines[i].Name,LineColor(lines[i]));
                Label(row,"Tier",Rank[lines[i].Tier],LineColor(lines[i]));
                Label(row,"State",transferring ? (marked ? "待替换" : "保留") : (marked ? "已选" : ""), marked ? Red : Green);
                ActionButton(page,row.name,() => {selectedLine = slot; transferring = false; RefreshAffixes();});
            }
            if (transferring) return;
            var panel = page.Find("Reforge");
            var line = lines[selectedLine];
            int price = item.Definition.Quality == 7 ? 50000 : 30000;
            int available = catalog.RemainingAffixes(item);
            Label(panel,"Name", LineTitle(line), LineColor(line));
            AffixIcon(panel,"Frame",line);
            ScrollText(panel,"Description",catalog.GetAffixDescription(line));
            Label(panel,"Rule",locked ? "请先解锁装备" : $"只替换第{selectedLine+1}条，保留原阶数。");
            Label(panel,"Pool",available >= 10 ? "十连可从10条不同的词条中任选1条。" : $"只有{available}条可替换词条，十连至少需要10条。");
            Label(panel,"OncePrice",price.ToString("N0"));
            Label(panel,"TenPrice",available >= 10 ? (price*10).ToString("N0") : "词条不足");
            Visible(panel,"TenGold",available >= 10);
            ActionButton(panel,"Once",() => rerollAffix(item.Uid,42,(uint)selectedLine+1,1),!locked && !pending && available > 0);
            ActionButton(panel,"Batch",() => rerollAffix(item.Uid,42,(uint)selectedLine+1,10),!locked && !pending && available >= 10);
            if (pending) DrawOffers(page,item,price);
        }


        private Color LineColor(HeroEquipmentAffix a) => ItemQualityVisual.NameColor(catalog.AffixQuality(a.Id));

        private void AffixIcon(Transform p, string path, HeroEquipmentAffix line)
        {
            var frame = p.Find(path);
            ApplyQualityFrame(frame.GetComponent<Image>(), catalog.AffixQuality(line.Id));
            var icon = frame.Find("Icon").GetComponent<Image>();
            icon.sprite = AffixPage.GetComponent<EquipmentAffixIcons>().Get(line.Id);
            icon.enabled = icon.sprite != null;
        }

        private void BindSpecialDetails(DisplayRecord item)
        {
            bool gear = item.Kind == HeroEquipmentKind.Equipment;
            var panel = detailBaseAttribute.transform.parent.parent.parent;
            var header = panel.Find("SpecialTitle");
            var lines = gear ? item.Equipment.Lines : null;
            header.gameObject.SetActive(lines != null && lines.Length > 0);
            for (int i = 0; i < 3; ++i)
            {
                var row = panel.Find("Special" + i);
                bool active = lines != null && i < lines.Length;
                row.gameObject.SetActive(active);
                if (!active) continue;
                var line = lines[i];
                AffixIcon(row, "Frame", line);
                Label(row, "Name", LineTitle(line), LineColor(line));
                Label(row, "Description", catalog.GetAffixDescription(line));
            }
        }

        private void DrawOffers(Transform page, HeroEquipmentRecord item, int price)
        {
            bool ten = item.Offers.Length == 10;
            var dialog = page.Find(ten ? "Ten" : "Single");
            Label(dialog, "Target", item.Definition.Name + "  第" + item.PendingSlot + "条");
            var before = item.Lines[item.PendingSlot-1];
            Label(dialog, "OldName", LineTitle(before), LineColor(before));
            AffixIcon(dialog, "OldIcon", before);
            ScrollText(dialog, "OldDesc", catalog.GetAffixDescription(before));
            Label(dialog, "Paid", $"已消耗 {price*item.Offers.Length:N0} 金币");
            if (ten)
                for (int i = 0; i < 10; ++i)
                {
                    int ix = i;
                    var offer = item.Offers[i];
                    var row = dialog.Find("Offer"+i);
                    bool picked = i == selectedOffer;
                    Visible(row, "Highlight", picked);
                    Visible(row, "Tick", picked);
                    AffixIcon(row, "Frame", offer);
                    Label(row, "Name", LineTitle(offer), LineColor(offer));
                    Label(row, "Description", catalog.GetAffixSummary(offer));
                    ActionButton(dialog, row.name, () => { selectedOffer = ix; RefreshAffixes(); });
                }
            bool chosen = selectedOffer >= 0 && selectedOffer < item.Offers.Length;
            var after = chosen ? item.Offers[selectedOffer] : default;
            Visible(dialog, "NewIcon", chosen);
            Visible(dialog, "NewLabel", chosen);
            if (chosen) AffixIcon(dialog, "NewIcon", after);
            Label(dialog, "NewName", chosen ? LineTitle(after) : "请选择一条", chosen ? LineColor(after) : Dim);
            ScrollText(dialog, "NewDesc", chosen ? catalog.GetAffixDescription(after) : "点击上方词条查看效果");
            Label(dialog, "Replace/Text", chosen && ten ? "替换为"+after.Name : "替换词条");
            ActionButton(dialog, "Keep", () => rerollAffix(item.Uid, 63, item.Affix.Seed, 0));
            ActionButton(dialog, "Replace", () => rerollAffix(item.Uid, 63, item.Affix.Seed, (uint)selectedOffer+1), chosen);
        }

        private int tentative;
        private static void Fee(Transform panel, int count)
        {
            Label(panel, "GoldCost", $"金币 {count * 50000:N0}");
            Label(panel, "EssenceCost", $"星宿精华 {count * 10000:N0}");
        }

        private void DrawTransfer(Transform page, HeroEquipmentRecord item)
        {
            var panel = page.Find("Transfer");
            var donors = equipment.Items.Where(x => x.Uid != item.Uid && x.Slot == item.Slot
                && x.FormationPosition == 0 && x.Experience == 0 && x.Affix.IsValid
                && !x.Protected && !x.Cultivation.Any(l => l.Level > 0)).ToArray();
            var donor = donors.FirstOrDefault(x => x.Uid == donorUid);
            bool valid = donor.Uid > 0;
            if (!valid && donorUid != 0)
            {
                SetDonor(0);
                foreach (string modal in new[] { "Select", "Destination", "Confirm" }) Visible(page, modal, false);
            }
            int count = destinations.Count(x => x > 0);
            bool locked = item.Affix.LockMask != 0;
            Visible(panel, "Gear", valid);
            if (valid) GearIcon(panel, "Gear", donor);
            Label(panel, "Name", valid ? donor.Definition.Name : "请选择装备",
                valid ? ItemQualityVisual.NameColor(donor.Definition.Quality) : Dim);
            Label(panel, "Choose/Text", valid ? "更换" : "选择");
            Label(panel, "Warning", locked ? "请先解锁目标装备" : valid ?
                donor.Definition.Name + "将被消耗，未选词条也会消失。" : "选择未培养、未穿戴且未锁定的同部位装备");
            ActionButton(panel, "Choose", () =>
            {
                if (donors.Length == 0) { showFeedback?.Invoke("没有符合条件的同部位装备"); return; }
                previewUid = donorUid;
                donorPage = Math.Max(0, Array.FindIndex(donors, d => d.Uid == previewUid)) / 3;
                OpenAffixDialog("Select");
            }, !locked);
            for (int i = 0; i < 3; i++)
            {
                int slot = i;
                var row = panel.Find("Source" + i);
                row.gameObject.SetActive(valid && i < donor.Lines.Length);
                if (!row.gameObject.activeSelf) continue;
                var line = donor.Lines[i];
                int dest = destinations[i];
                Visible(row, "Highlight", dest != 0);
                Visible(row, "Tick", dest != 0);
                Label(row, "Title", LineTitle(line), LineColor(line));
                Label(row, "Pick/Text", dest == 0 ? "选择位置" : $"替换第{dest}条");
                void Pick()
                {
                    assigning = slot;
                    tentative = destinations[slot];
                    OpenAffixDialog("Destination");
                }
                ActionButton(panel, row.name, () => {
                    if (dest == 0) Pick();
                    else { destinations[slot] = 0; RefreshAffixes(); }
                }, !locked);
                ActionButton(row, "Pick", Pick, !locked);
            }
            Fee(panel, count);
            Label(panel, "Start/Text", count == 0 ? "传 承" : $"传承 {count} 条");
            ActionButton(panel, "Start", () =>
            {
                var ids = item.Lines.Select(x => x.Id).ToArray();
                for (int i = 0; i < donor.Lines.Length; i++)
                    if (destinations[i] != 0) ids[destinations[i]-1] = donor.Lines[i].Id;
                if (ids.Distinct().Count() != ids.Length) { showFeedback?.Invoke("同一装备不能有重复词条"); return; }
                OpenAffixDialog("Confirm");
            }, valid && !locked && count > 0);
            if (affixDialog == "Select") DrawDonors(page.Find("Select"), donors);
            else if (valid && affixDialog == "Destination") DrawDestinations(page.Find("Destination"), item, donor);
            else if (valid && affixDialog == "Confirm") DrawConfirmation(page.Find("Confirm"), item, donor, count);
        }

        private void DrawDonors(Transform panel, HeroEquipmentRecord[] donors)
        {
            donorPage = Mathf.Clamp(donorPage, 0, Math.Max(0, (donors.Length - 1) / 3));
            Visible(panel, "Prev", donorPage > 0);
            Visible(panel, "Next", (donorPage+1)*3 < donors.Length);
            ActionButton(panel, "Prev", () => { --donorPage; RefreshAffixes(); });
            ActionButton(panel, "Next", () => { ++donorPage; RefreshAffixes(); });
            for (int i = 0; i < 3; i++)
            {
                var row = panel.Find("Row" + i);
                int index = donorPage*3+i;
                row.gameObject.SetActive(index < donors.Length);
                if (index >= donors.Length) continue;
                var entry = donors[index];
                Visible(row, "Highlight", previewUid == entry.Uid);
                Visible(row, "Tick", previewUid == entry.Uid);
                GearIcon(row, "Frame", entry);
                Label(row, "Name", entry.Definition.Name, ItemQualityVisual.NameColor(entry.Definition.Quality));
                Label(row, "Count", entry.Lines.Length + "条词条");
                for (int j = 0; j < 3; j++)
                {
                    Visible(row, "Line" + j, j < entry.Lines.Length);
                    if (j >= entry.Lines.Length) continue;
                    var line = entry.Lines[j];
                    Label(row, "Line" + j, LineTitle(line), LineColor(line));
                }
                ActionButton(panel, row.name, () => { previewUid = entry.Uid; RefreshAffixes(); });
            }
            ActionButton(panel, "Cancel", () => OpenAffixDialog(null));
            ActionButton(panel, "Accept", () => {
                if (previewUid != donorUid) SetDonor(previewUid);
                OpenAffixDialog(null);
            }, donors.Skip(3 * donorPage).Take(3).Any(d => d.Uid == previewUid));
        }

        private void DrawDestinations(Transform panel, HeroEquipmentRecord item, HeroEquipmentRecord donor)
        {
            var line = donor.Lines[assigning];
            AffixIcon(panel, "Frame", line);
            Label(panel, "Name", LineTitle(line), LineColor(line));
            ScrollText(panel, "Description", catalog.GetAffixDescription(line));
            Label(panel, "Target", item.Definition.Name);
            for (int i = 0; i < 3; i++)
            {
                int slot = i+1;
                var row = panel.Find("Row" + i);
                row.gameObject.SetActive(i < item.Lines.Length);
                if (i >= item.Lines.Length) continue;
                var before = item.Lines[i];
                int other = Array.IndexOf(destinations, slot);
                string reason = other >= 0 && other != assigning ? "已分配给「" + donor.Lines[other].Name + "」"
                    : !catalog.CanReceive(item.Definition, line.Id) ? "不符合目标装备品质"
                    : Cap(item.Definition.Quality, i) < line.Tier ? "该位置最高" + Rank[Cap(item.Definition.Quality,i)]
                    : before.Id == line.Id && before.Tier >= line.Tier ? "相同词条没有提升" : "";
                bool available = reason.Length == 0;
                Visible(row, "Highlight", tentative == slot);
                Visible(row, "Tick", tentative == slot);
                Label(row, "Title", LineTitle(before), LineColor(before));
                bool lower = line.Tier < before.Tier;
                Label(row, "State", !available ? reason : lower ? $"替换后{Rank[before.Tier]}降为{Rank[line.Tier]}"
                    : "替换为「" + line.Name + "」", !available ? Dim : lower ? Red : Ink);
                ActionButton(panel, row.name, () => { tentative = slot; RefreshAffixes(); }, available);
            }
            ActionButton(panel, "Cancel", () => OpenAffixDialog(null));
            ActionButton(panel, "Accept", () => { destinations[assigning] = tentative; OpenAffixDialog(null); }, tentative > 0);
        }

        private void DrawConfirmation(Transform panel, HeroEquipmentRecord item, HeroEquipmentRecord donor, int count)
        {
            foreach (string path in new[] { "Before", "After" })
            {
                GearIcon(panel, path, item);
                Label(panel, path+"Name", item.Definition.Name, ItemQualityVisual.NameColor(item.Definition.Quality));
            }
            for (int i = 0; i < 3; i++)
            {
                var row = panel.Find("Row"+i);
                row.gameObject.SetActive(i < item.Lines.Length);
                if (i >= item.Lines.Length) continue;
                int source = Array.IndexOf(destinations, i+1);
                var old = item.Lines[i];
                var next = source < 0 ? old : donor.Lines[source];
                Label(row, "Old", LineTitle(old), LineColor(old));
                Label(row, "New", LineTitle(next), LineColor(next));
                Visible(row, "Arrow", source >= 0);
                Visible(row, "Keep", source < 0);
                Visible(row, "Replace", source >= 0);
            }
            GearIcon(panel, "Donor", donor);
            string lost = string.Join("、", donor.Lines.Where((_, i) => destinations[i] == 0).Select(l => l.Name));
            Label(panel, "Warning", "将消耗" + donor.Definition.Name + (lost.Length == 0 ? "。" : "，未选的「"+lost+"」也会消失。"));
            Fee(panel, count);
            ActionButton(panel, "Cancel", () => OpenAffixDialog(null));
            ActionButton(panel, "Accept", () => {
                uint mapping = 0;
                for (int i = 0; i < 3; i++) mapping |= (uint)destinations[i] << (2*i);
                OpenAffixDialog(null);
                rerollAffix(item.Uid, 61, donor.Uid, mapping);
            });
        }

        // Same bit order as MainLoot::QualityBit. Legacy values 2 and 3 mean green and green+blue.
        private static readonly int[] SalvageBits = { 2, 1, 4, 8, 16, 32 };
        private static readonly string[] SalvageLabels = { "绿装", "蓝装", "紫装", "橙装", "红装", "金装" };

        private void SetSalvageOpen(bool open)
        {
            var root = listView.GameObject.transform;
            Visible(root, "SalvageMenu", open);
            Label(root, "Salvage/Arrow", open ? "∧" : "∨");
        }

        private void BindSalvageMenu()
        {
            var root = listView.GameObject.transform;
            bool available = dismantling && activeKind == HeroEquipmentKind.Equipment;
            Visible(root, "Salvage", available);
            if (!available)
            {
                SetSalvageOpen(false);
                return;
            }

            var menu = root.Find("SalvageMenu");
            ActionButton(root, "Salvage", () => SetSalvageOpen(true));
            ActionButton(root, "SalvageMenu", () => SetSalvageOpen(false));
            int mask = equipment.LootFilter;
            int count = 0;
            string summary = "关闭";
            for (int i = 0; i < SalvageBits.Length; ++i)
            {
                int quality = i + 2;
                string path = "Quality" + quality;
                bool selected = (mask & SalvageBits[i]) != 0;
                Visible(menu, path + "/Tick", selected);
                Label(menu, path + "/Text", SalvageLabels[i], ItemQualityVisual.NameColor(quality));
                if (selected)
                {
                    count++;
                    summary = SalvageLabels[i];
                }
                // Each click changes one bit on the server. Let the reply refresh the ticks in-place.
                ActionButton(menu, path, () => rerollAffix(0, 62, (uint)quality, 0));
            }
            if (count > 1) summary = count == SalvageBits.Length ? "全部品质" : $"已选{count}种";
            Label(root, "Salvage/Text", "自动分解 · " + summary);
            bool highQuality = (mask & ~3) != 0;
            Label(menu, "Warning", highQuality ? "同名装备即使词条不同，也会被分解" : "全部取消勾选即可关闭",
                highQuality ? Red : Dim);
        }
    }
}
