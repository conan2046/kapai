#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using ProjectX.Foundation;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // The desktop is an offscreen canvas. Project the active story onto it, never copy progress.
    public sealed class DesktopStory
    {
        internal readonly RectTransform Dock;
        readonly RectTransform entries, focus, effect;
        readonly StoryBubble bubble;
        RectTransform shortcut;
        int frame = -1, sibling;
        Vector2 home;
        UnityAction tap;

        internal DesktopStory(Transform stage, RectTransform entries)
        {
            this.entries = entries;
            Dock = (RectTransform)stage.Find("Meditation/StoryDock");
            focus = (RectTransform)Dock.Find("Focus");
            var guide = Object.Instantiate(ResourceLoader.Load<GameObject>("UI/StoryGuide"), Dock, false);
            guide.name = "StoryGuide";
            var root = (RectTransform)guide.transform;
            root.anchorMin = root.anchorMax = new Vector2(1, .5f);
            root.anchoredPosition = root.sizeDelta = Vector2.zero;
            effect = (RectTransform)root.Find("SelectImage");
            effect.pivot = Vector2.one * .5f;
            effect.anchoredPosition = focus.anchoredPosition;
            effect.localScale = Vector3.one * (focus.rect.width / effect.rect.width);
            foreach (var g in guide.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            bubble = new StoryBubble(root);
            bubble.Box.pivot = new Vector2(1, .5f);
            bubble.Tap.onClick.AddListener(() => tap?.Invoke());
            DesktopProjection.LayerTree(Dock);
        }

        internal bool Visible => Dock.gameObject.activeSelf;
        internal bool Current => frame == Time.frameCount;
        internal bool Owns(Button button) => button && (button == bubble.Tap || button.transform == shortcut);

        public void Dialogue(string full, string visible, Sprite portrait, UnityAction onTap)
        {
            RestoreShortcut();
            bubble.Show(full, visible, portrait, false, true);
            Place(portrait, onTap);
        }

        public GameObject Guide(string hint, string entry, UnityAction onTap)
        {
            if (shortcut && shortcut.name != entry) RestoreShortcut();
            if (!shortcut && entry != null)
            {
                // Borrow the actual bound shortcut, including its unlock and page callbacks.
                shortcut = (RectTransform)entries.Find(entry);
                home = shortcut.anchoredPosition;
                sibling = shortcut.GetSiblingIndex();
                shortcut.SetParent(focus, false);
                shortcut.anchoredPosition = Vector2.up * (focus.rect.height * .5f);
                DesktopProjection.LayerTree(shortcut);
            }
            bubble.Hint(hint, false);
            Place(true, onTap);
            return shortcut ? shortcut.gameObject : null;
        }

        void Place(bool portrait, UnityAction onTap)
        {
            frame = Time.frameCount;
            tap = onTap;
            bubble.Box.GetComponent<Image>().raycastTarget = tap != null;
            effect.gameObject.SetActive(shortcut);
            float gap = shortcut ? focus.rect.width + 22 : 4;
            bubble.Box.anchoredPosition = Vector2.left * gap;
            Dock.sizeDelta = new Vector2(gap + bubble.Box.sizeDelta.x + (portrait ? bubble.PortraitWidth + 6 : 0) + 6,
                Mathf.Max(180, bubble.Box.sizeDelta.y + 12));
            if (!Visible) Dock.gameObject.SetActive(true);
        }

        void RestoreShortcut()
        {
            if (!shortcut) return;
            shortcut.SetParent(entries, false);
            shortcut.SetSiblingIndex(sibling);
            shortcut.anchoredPosition = home;
            shortcut = null;
        }

        internal void Hide()
        {
            RestoreShortcut();
            tap = null;
            Dock.gameObject.SetActive(false);
        }
    }
}
#endif
