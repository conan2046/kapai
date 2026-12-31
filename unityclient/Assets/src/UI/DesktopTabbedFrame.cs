#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectX.UI
{
    // The original presenters still own the page, callbacks, unlocks and red dots.
    // Only their desktop presentation and the parent of the live sheets change.
    public sealed class DesktopTabbedFrame : IDisposable
    {
        private readonly Transform frame, panel, strip, sourceTabs, pageHost, inventoryHost;
        private readonly GameObject window;
        public DesktopWindowOutline Outline { get; }
        public Button CloseButton => close;
        private readonly Transform recycleAnchor, bookAnchor;
        private readonly List<Action> restoreActions = new List<Action>();
        private Transform heroBag;
        private readonly Text title, sourceTitle;
        private readonly Button close, help, sourceClose, sourceHelp;
        private readonly List<Tab> slots = new List<Tab>();
        private readonly List<Mount> mounted = new List<Mount>();
        private readonly List<Mask> masks = new List<Mask>();
        private readonly GameObject footer, empty;
        private readonly Text quantity, message, recycleLabel;
        private readonly Toggle filter;
        private readonly Button recycle;
        private Transform inventory;
        private Toggle sourceFilter;
        private Button sourceRecycle;
        private Text sourceQuantity, sourceMessage, sourceRecycleLabel;
        private bool disposed;

        public DesktopTabbedFrame(GameObject template, Transform owner, Transform clouds, bool drawPreview)
        {
            frame = owner;
            panel = frame.Find("Panel_12");
            strip = panel.Find("Bg/Btn_ListView");
            sourceTabs = strip.Find("Panel_10");
            sourceTitle = panel.Find("Title/TitleName").GetComponent<Text>();
            sourceClose = panel.Find("Title/CloseBtn").GetComponent<Button>();
            sourceHelp = sourceTitle.transform.Find("Button_1").GetComponent<Button>();
            window = Object.Instantiate(template, panel, false);
            window.name = template.name;
            Outline = window.GetComponent<DesktopWindowOutline>();
            var root = window.transform;
            title = root.Find("Title/Title").GetComponent<Text>();
            close = root.Find("Btn_close").GetComponent<Button>();
            help = root.Find("Title/Help").GetComponent<Button>();
            foreach (Transform slot in root.Find("Body/Btn_ListView/Panel_10"))
                slots.Add(new Tab(slot));

            var paper = root.Find("Body/Paper");
            pageHost = paper.Find("PageHost");
            inventoryHost = paper.Find("InventoryHost");
            footer = paper.Find("Footer").gameObject;
            empty = paper.Find("Content/EmptyState").gameObject;
            quantity = footer.transform.Find("Number").GetComponent<Text>();
            message = empty.transform.Find("Message").GetComponent<Text>();
            filter = footer.transform.Find("CheckBox").GetComponent<Toggle>();
            recycle = footer.transform.Find("recycle").GetComponent<Button>();
            recycleLabel = recycle.transform.Find("Text").GetComponent<Text>();
            filter.onValueChanged.AddListener(on => { if (sourceFilter) sourceFilter.isOn = on; });
            footer.SetActive(false);
            empty.SetActive(false);
            // Keep visibility information on the originals intact, including the
            // cultivation strip which runs on a separate sorting canvas.
            Hide(frame.Find("Bg"));
            Hide(frame.Find("GoldCheck"));
            Hide(panel.Find("Bg"));
            Hide(panel.Find("Title"));
            Hide(strip);
            Hide(clouds);
            // The draw previews are children of the live recruitment scene.
            // Keep the underlying scene and the previous preview out of the margins.
            if (drawPreview)
                foreach (Transform sibling in frame.parent)
                    if (sibling != frame) Hide(sibling);

            recycleAnchor = root.Find("Body/Btn_ListView/HeroRecycleAnchor");
            bookAnchor = root.Find("Body/Btn_ListView/HeroBookAnchor");
        }

        public bool Owns(Transform owner) => window && frame == owner;

        public static bool CanShow(Transform owner)
        {
            if (!owner || !owner.gameObject.activeInHierarchy) return false;
            var list = owner.Find("Panel_12/Bg/Btn_ListView/Panel_10");
            return list && list.gameObject.activeInHierarchy;
        }

        public sealed class Mask
        {
            private readonly Transform target;
            private CanvasGroup group;
            private bool added, raycasts;
            private float alpha;

            public Mask(Transform node)
            {
                target = node;
                Apply();
            }

            // A previous frame can release its temporary group at end of frame
            // while a different preview takes over the same background.
            public void Apply()
            {
                if (group || !target) return;
                group = target.GetComponent<CanvasGroup>();
                added = !group;
                if (added) group = target.gameObject.AddComponent<CanvasGroup>();
                alpha = group.alpha;
                raycasts = group.blocksRaycasts;
                group.alpha = 0;
                group.blocksRaycasts = false;
            }

            public void Restore()
            {
                if (!group) return;
                group.alpha = alpha;
                group.blocksRaycasts = raycasts;
                if (added) Object.Destroy(group);
            }
        }

        private void Hide(Transform node)
        {
            if (node) masks.Add(new Mask(node));
        }

        private sealed class Mount
        {
            public readonly Transform Node;
            private readonly Transform parent, host;
            private readonly int index;

            public Mount(Transform node, Transform destination)
            {
                Node = node;
                parent = node.parent;
                index = node.GetSiblingIndex();
                host = destination;
                node.SetParent(host, false);
            }

            public bool Attached => Node && Node.parent == host;

            public void Restore()
            {
                if (!Attached || !parent) return;
                Node.SetParent(parent, false);
                Node.SetSiblingIndex(index);
            }
        }

        public void Attach(Transform node, bool equipmentList = false)
        {
            if (!node || !node.gameObject.activeSelf || node.parent == pageHost || node.parent == inventoryHost) return;
            mounted.Add(new Mount(node, equipmentList ? inventoryHost : pageHost));
            if (equipmentList) BindInventory(node);
        }

        public void AlignHeroActions(Transform bag)
        {
            if (!bag || bag == heroBag || bag.parent != pageHost) return;
            heroBag = bag;
            // Leave the real controls under the bag so its red-dot binding
            // and detail/recycle actions continue to find the same nodes.
            Align(bag.Find("yingxiongbeibaoUI/recycle") as RectTransform, recycleAnchor);
            Align(bag.Find("yingxiongbeibaoUI/cell") as RectTransform, bookAnchor);
        }

        private void Align(RectTransform control, Transform anchor)
        {
            if (!control || !anchor) return;
            var original = control.anchoredPosition;
            restoreActions.Add(() => { if (control) control.anchoredPosition = original; });
            control.position = anchor.position;
        }

        public void HideSheets(GameObject keep, GameObject preview)
        {
            foreach (var m in mounted)
                if (m.Attached && m.Node.gameObject != keep && m.Node.gameObject != preview)
                    m.Node.gameObject.SetActive(false);
        }

        private static void Bind(Button target, Button source)
        {
            if (target.onClick != source.onClick) target.onClick = source.onClick;
            target.interactable = source.enabled && source.interactable;
        }

        private sealed class Tab
        {
            public readonly Button Button;
            private readonly Text normal, chosen;
            private readonly GameObject selected, dot;
            private Transform origin, sourceSelected, sourceDot;
            private Text sourceLabel;
            private Button sourceButton;

            public Tab(Transform node)
            {
                Button = node.GetComponent<Button>();
                normal = node.Find("BtnName").GetComponent<Text>();
                selected = node.Find("ChooseBg").gameObject;
                chosen = selected.transform.Find("BtnName").GetComponent<Text>();
                dot = node.Find("Prompt").gameObject;
            }

            public void ShowSingle()
            {
                // A single fixed caption has no navigation or pending action.
                Button.interactable = false;
                dot.SetActive(false);
            }

            public void Show(Transform source)
            {
                if (origin != source)
                {
                    origin = source;
                    sourceLabel = source.Find("BtnName").GetComponent<Text>();
                    sourceSelected = source.Find("ChooseBg");
                    sourceDot = source.Find("Prompt");
                    sourceButton = source.GetComponent<Button>();
                }
                bool active = sourceSelected.gameObject.activeSelf;
                Button.gameObject.SetActive(true);
                Bind(Button, sourceButton);
                normal.text = chosen.text = sourceLabel.text;
                selected.SetActive(active);
                normal.gameObject.SetActive(!active);
                dot.SetActive(sourceDot && sourceDot.gameObject.activeSelf);
            }
        }

        private void BindInventory(Transform root)
        {
            if (inventory == root) return;
            inventory = root;
            var ui = root.Find("zhuangbeibeibaoUI");
            sourceFilter = ui.Find("CheckBox").GetComponent<Toggle>();
            sourceQuantity = ui.Find("Number").GetComponent<Text>();
            sourceRecycle = ui.Find("recycle").GetComponent<Button>();
            sourceRecycleLabel = sourceRecycle.transform.Find("Text").GetComponent<Text>();
            sourceMessage = ui.Find("Point/txt").GetComponent<Text>();
            Hide(sourceFilter.transform);
            Hide(sourceQuantity.transform);
            Hide(sourceRecycle.transform);
            Hide(sourceMessage.transform.parent);
        }

        private void RefreshInventory()
        {
            bool visible = inventory && inventory.parent == inventoryHost && inventory.gameObject.activeSelf;
            footer.SetActive(visible);
            empty.SetActive(visible && sourceMessage.transform.parent.gameObject.activeSelf);
            if (!visible) return;
            message.text = sourceMessage.text;
            quantity.text = sourceQuantity.text;
            filter.gameObject.SetActive(sourceFilter.gameObject.activeSelf);
            filter.SetIsOnWithoutNotify(sourceFilter.isOn);
            filter.interactable = sourceFilter.interactable;
            recycle.gameObject.SetActive(sourceRecycle.gameObject.activeSelf);
            recycleLabel.text = sourceRecycleLabel.text;
            Bind(recycle, sourceRecycle);
        }

        public void Refresh()
        {
            foreach (var mask in masks) mask.Apply();
            for (int i = mounted.Count - 1; i >= 0; i--)
            {
                var m = mounted[i];
                if (m.Attached && m.Node.gameObject.activeSelf) continue;
                m.Restore();
                mounted.RemoveAt(i);
            }
            title.text = sourceTitle.text;
            Bind(close, sourceClose);
            help.gameObject.SetActive(sourceHelp.gameObject.activeSelf);
            Bind(help, sourceHelp);
            int count = 0;
            for (int i = 0; i < sourceTabs.childCount; i++)
            {
                var tab = sourceTabs.GetChild(i);
                if (!tab.gameObject.activeSelf) continue;
                if (count == slots.Count) break;
                slots[count++].Show(tab);
            }
            if (count == 1) slots[0].ShowSingle();
            for (; count < slots.Count; count++) slots[count].Button.gameObject.SetActive(false);
            RefreshInventory();
        }

        private void ReturnOverlays(Transform host)
        {
            if (!host) return;
            while (host.childCount > 0) host.GetChild(0).SetParent(frame, false);
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            for (int i = mounted.Count - 1; i >= 0; i--) mounted[i].Restore();
            foreach (var restore in restoreActions) restore();
            // Presenters can temporarily parent shared objects (e.g. the
            // equipment toast) beside their sheet. They outlive this window.
            if (frame)
            {
                ReturnOverlays(pageHost);
                ReturnOverlays(inventoryHost);
            }
            foreach (var mask in masks) mask.Restore();
            if (window)
            {
                window.SetActive(false);
                Object.Destroy(window);
            }
        }
    }
}
#endif
