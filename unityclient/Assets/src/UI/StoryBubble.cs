using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // Both displays instantiate StoryGuide. Only the text area stretches.
    public sealed class StoryBubble
    {
        public readonly RectTransform Box;
        internal readonly Button Tap;
        readonly Image left, right;
        readonly Sprite guide;
        readonly Text primary, secondary;
        readonly RectTransform tail;
        readonly GameObject next;
        readonly float maxWidth, minHeight;
        string last;
        Sprite actor;
        bool reversed, advance;
        Text label;

        public StoryBubble(Transform root)
        {
            Box = (RectTransform)root.Find("GuideBg");
            Tap = Box.GetComponent<Button>();
            left = Box.Find("Image_1").GetComponent<Image>();
            right = Box.Find("Image_2").GetComponent<Image>();
            guide = left.sprite;
            primary = Box.Find("Text_1").GetComponent<Text>();
            secondary = Box.Find("Text_2").GetComponent<Text>();
            tail = (RectTransform)Box.Find("Tail");
            next = Box.Find("Next").gameObject;
            maxWidth = Box.sizeDelta.x;
            var border = Box.GetComponent<Image>().sprite.border;
            minHeight = border.y + border.w;
        }

        public static string ChapterPrompt(bool enabled) => GameLanguage.ById(enabled ? "TXT_016235" : "TXT_016234");

        public float PortraitWidth => left.rectTransform.rect.width;
        public void Hint(string message, bool onRight)
            => Show(message, message, guide, onRight, false);

        internal void Show(string full, string visible, Sprite speaker, bool onRight, bool dialogue)
        {
            if (last != full || actor != speaker || reversed != onRight || advance != dialogue)
            {
                last = full;
                actor = speaker;
                reversed = onRight;
                advance = dialogue;
                next.SetActive(dialogue);
                left.gameObject.SetActive(speaker && !onRight);
                right.gameObject.SetActive(speaker && onRight);
                if (speaker) (onRight ? right : left).sprite = speaker;
                primary.gameObject.SetActive(!onRight);
                secondary.gameObject.SetActive(onRight);
                label = onRight ? secondary : primary;
                label.resizeTextForBestFit = false;
                label.horizontalOverflow = HorizontalWrapMode.Wrap;
                label.verticalOverflow = VerticalWrapMode.Truncate;
                var tr = label.rectTransform;
                var pad = -tr.sizeDelta;
                var density = label.pixelsPerUnit;
                var settings = label.GetGenerationSettings(Vector2.zero);
                var generator = label.cachedTextGeneratorForLayout;
                float width = Mathf.Min(maxWidth - pad.x, Mathf.Ceil(generator.GetPreferredWidth(full, settings) / density) + 2);
                settings.generationExtents = new Vector2(width, 0);
                float height = Mathf.Ceil(generator.GetPreferredHeight(full, settings) / density) + 2;
                // Tighten long lines without adding a row. Measure the entire localized string once.
                if (width >= maxWidth - pad.x)
                {
                    int hi = Mathf.CeilToInt(width), lo = Mathf.CeilToInt(width * .45f);
                    while (lo < hi)
                    {
                        int mid = (lo + hi) / 2;
                        settings.generationExtents = new Vector2(mid, 0);
                        if (Mathf.Ceil(generator.GetPreferredHeight(full, settings) / density) + 2 <= height) hi = mid;
                        else lo = mid + 1;
                    }
                    width = Mathf.Min(width, hi + 3);
                }
                // Whole-pixel edges keep the glyph baselines stable in the transparent window.
                Box.sizeDelta = new Vector2(Mathf.Max(64, Mathf.Ceil((width + pad.x) * .5f) * 2),
                    Mathf.Max(minHeight, Mathf.Ceil((height + pad.y) * .5f) * 2));
                // Keep the tip clear of the tassel, which occupies the top-left corner.
                bool pointRight = !speaker || onRight;
                tail.anchorMin = tail.anchorMax = new Vector2(pointRight ? 1 : 0, .5f);
                tail.anchoredPosition = pointRight ? new Vector2(-2, 0) : new Vector2(5, Mathf.Min(0, Box.sizeDelta.y * .5f - 42));
                tail.localRotation = Quaternion.Euler(0, 0, pointRight ? 45 : 225);
            }
            if (label.text != visible) label.text = visible;
        }
    }
}
