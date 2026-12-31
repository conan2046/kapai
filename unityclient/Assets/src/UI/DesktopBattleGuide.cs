#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using ProjectX.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // The hint and the fixed campaign button share a canvas and a single input target.
    internal sealed class DesktopBattleGuide
    {
        readonly Transform dock;
        readonly StoryBubble bubble;
        internal DesktopBattleGuide(Transform battle)
        {
            dock = battle.Find("SettingsHint");
            var guide = UnityEngine.Object.Instantiate(ResourceLoader.Load<GameObject>("UI/StoryGuide"), dock, false);
            var rect = (RectTransform)guide.transform;
            rect.sizeDelta = rect.anchoredPosition = Vector2.zero;
            bubble = new StoryBubble(rect);
            bubble.Box.pivot = Vector2.one * .5f;
            bubble.Box.anchoredPosition = Vector2.zero;
            bubble.Tap.enabled = false;
            foreach (var g in guide.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            var effect = (RectTransform)rect.Find("SelectImage");
            effect.pivot = Vector2.one * .5f;
            effect.gameObject.SetActive(true);
            effect.position = battle.Find("Settings").position;
            // The badge already has a rim. The shared selection ring crosses its lettering.
            effect.Find("Image").gameObject.SetActive(false);
            var finger = (RectTransform)effect.Find("Finger");
            finger.localScale = new Vector3(1, -1, 1);
            finger.anchoredPosition = new Vector2(22, 16);
            DesktopProjection.LayerTree(dock);
        }

        internal void Show(bool visible)
        {
            if (dock.gameObject.activeSelf == visible) return;
            dock.gameObject.SetActive(visible);
            if (visible) bubble.Hint(GameLanguage.ById("TXT_009665"), true);
        }
    }
}
#endif
