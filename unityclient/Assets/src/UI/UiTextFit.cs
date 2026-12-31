using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ProjectX.UI
{
    // Fitting text must not change the authored anchors, size, scale or click target.
    public static class UiTextFit
    {
        public static bool IsControl(Component node)
        {
            var parent = node.GetComponentInParent<Selectable>(true);
            // A tap-anywhere story surface is not a caption. Its text must wrap at the authored size.
            if (parent is Button && (parent.name == "DialogUI" || parent.name == "GuideBg") &&
                (parent.transform.parent?.name == "StoryDialog" || parent.transform.parent?.name == "StoryGuide")) return false;
            return parent is Button || parent is Toggle || parent is Dropdown;
        }

        // Scroll bodies, input and self-sizing descriptions own their layout.
        internal static bool IsFixedCaption(Text t, string caption)
        {
            if (t.font == null || !t.font.dynamic || t.fontSize <= 10 ||
                string.IsNullOrEmpty(caption) || t.GetComponent<ContentSizeFitter>() != null) return false;
            var rect = t.rectTransform.rect;
            if (rect.width <= 1 || rect.height <= 1) return false;
            if (t.verticalOverflow == VerticalWrapMode.Truncate && t.horizontalOverflow == HorizontalWrapMode.Wrap) return true;
            return IsShortCaption(t, caption) || IsPlaque(t);
        }

        internal static bool IsShortCaption(Text t, string caption)
        {
            var rect = t.rectTransform.rect;
            // Only short single-line captions should give up their original overflow behaviour.
            return rect.height < t.fontSize * 1.85f && caption.Length <= 64 &&
                caption.IndexOf('\n') < 0 && !t.TryGetComponent<LayoutElement>(out _) &&
                t.GetComponent<Mask>() == null && !t.name.Contains("Description");
        }

        internal static int CaptionMax(Text t)
        {
            int height = Mathf.FloorToInt(t.rectTransform.rect.height);
            return height > 12 && height <= t.fontSize + 2 ? Mathf.Min(t.fontSize, height - 3) : t.fontSize;
        }

        // Use the full catalog text whenever the original font fits. Never abbreviate prose or player input.
        private static readonly System.Collections.Generic.Dictionary<string,string> ShortForms =
            new System.Collections.Generic.Dictionary<string,string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "physical defense", "P.DEF" },
            { "magic defense", "M.DEF" },
            { "magic attack", "M.ATK" },
            { "physical attack", "P.ATK" },
            { "critical hit rate", "Crit Rate" },
            { "critical damage", "Crit DMG" },
            { "experience", "XP" },
            { "critical", "Crit" },
            { "health", "HP" },
            { "level", "Lv." },
            { "attack", "ATK" },
            { "defense", "DEF" },
            { "damage", "DMG" },
            { "speed", "SPD" },
            { "cooldown", "CD" },
            { "chapter", "Ch." },
            { "quantity", "Qty" },
            { "amount", "Qty" },
            { "recommended", "Rec." },
            { "equipment", "Gear" },
            { "attribute", "Stat" },
            { "attributes", "Stats" },
            { "maximum", "Max" },
            { "minimum", "Min" },
            { "required", "Req." },
            { "requirement", "Req." },
            { "resistance", "Res." },
            { "accuracy", "Acc." },
            { "enhancement", "Enh." },
            { "materials", "Mats" },
            { "information", "Info" },
            { "battle power", "Power" },
            { "rankings", "Ranks" },
            { "purchase", "Buy" },
            { "seconds", "sec" },
            { "minutes", "min" },
            { "hours", "hr" },
            { "days ago", "d ago" },
            { "arena shop", "Arena" },
            { "soul shop", "Souls" },
            { "yuanshi tianzun shard", "Yuanshi Shard" },
            { "statistics", "Stats" },
            { "spirit array", "Array" },
            { "tyrant plate shard", "Plate Shard" },
            { "yuanshi tianzun", "Yuanshi" },
            { "battle report", "Report" },
            { "stamina", "STA" },
            { "stages", "Stg." },
            { "guild war", "War" },
            { "level required", "Lv. Req." },
            { "automatic", "Auto" },
        };
        private static readonly System.Text.RegularExpressions.Regex Term = new System.Text.RegularExpressions.Regex(
            @"\b(?:" + string.Join("|", System.Linq.Enumerable.OrderByDescending(ShortForms.Keys, k => k.Length)) + @")\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

        // A tall text area alone may also be a wrapped paragraph. Match the plaque art and its slot.
        internal static bool IsPlaque(Text t)
        {
            var parent = t.transform.parent;
            if (parent == null || t.rectTransform.rect.height < t.rectTransform.rect.width * 2) return false;
            if (t.name == "temp_text" && parent.name == "EnglishBanner") return true;
            if (!parent.TryGetComponent<Image>(out var image) || image.sprite == null) return false;
            switch (image.sprite.name.Replace("(Clone)", ""))
            {
                case "ui_juesexuanze_zhiye_bg":
                case "ui_common_mingcheng_bg":
                    return t.name == "Name" && parent.name == "Namebg";
                case "ui_shenjiangbeibao_biaozhu_bg":
                    return (t.name == "Name" && parent.name == "Namebg") || (t.name == "Text" && parent.name == "shangzhen");
                case "ui_zhuangbeibeibao_biaoqian":
                    return t.name == "Text" && parent.name == "yichuandai";
                case "ui_fengshen_juanzhou_shuqian":
                    return t.name == "text1" || t.name == "text2";
                case "ui_yeqian_shu_01":
                    return t.name == "shenjiangtext" || t.name == "zhujuetext";
                default:
                    return false;
            }
        }

        private static string PlaqueCaption(Text t, string caption)
        {
            // The chapter number has its own centered label on the same bookmark.
            if (t.name == "text1") return caption + "\n\n\u00a0";
            if (t.transform.parent.name == "yichuandai") caption = "EQP";
            if (t.transform.parent.name == "shangzhen") caption = "TEAM";
            if (t.name == "zhujuetext") caption = "XP";
            if (t.name == "shenjiangtext") caption = caption.Contains("XP") || caption.Contains("EXP") ? "Hero XP" : "Loot";
            if (t.name == "Name" && caption.Length > 10)
            {
                foreach (var suffix in new[] { " Pass", " Palace", " Island" })
                    if (caption.EndsWith(suffix, System.StringComparison.Ordinal)) caption = caption.Substring(0, caption.Length - suffix.Length);
            }
            var result = new System.Text.StringBuilder();
            foreach (var c in caption)
            {
                if (char.IsWhiteSpace(c)) continue;
                if (result.Length > 0) result.Append('\n');
                result.Append(char.ToUpperInvariant(c));
            }
            return result.ToString();
        }

        public static string Compact(Text t, string caption, bool english, bool control)
        {
            if (string.IsNullOrEmpty(caption) || caption.Length > 64 ||
                t.font == null || !t.font.dynamic) return caption;
            if (IsPlaque(t))
            {
                if (english) return PlaqueCaption(t, caption);
                if (t.name != "text1" && caption.IndexOf('\n') < 0)
                    return string.Join("\n", caption.ToCharArray());
                return caption;
            }
            if (!english) return caption;
            if (caption.IndexOfAny(SkipShortening) >= 0) return caption;
            var rect = t.rectTransform.rect;
            if (rect.width <= 1 || rect.height <= 1 || (!control && rect.height > t.fontSize * 2.1f) ||
                !Term.IsMatch(caption)) return caption;
            var settings = t.GetGenerationSettings(rect.size);
            settings.resizeTextForBestFit = false;
            settings.horizontalOverflow = HorizontalWrapMode.Overflow;
            settings.verticalOverflow = VerticalWrapMode.Overflow;
            settings.scaleFactor = 1;
            if (t.cachedTextGeneratorForLayout.GetPreferredWidth(caption,settings) <= rect.width + .01f) return caption;
            return Term.Replace(caption, match => ShortForms[match.Value]);
        }
        private static readonly char[] SkipShortening = { '\n', '<', '[', '{', '!', '?', ';' };

        internal static void BindControls(GameObject root)
        {
            foreach (var t in root.GetComponentsInChildren<Text>(true))
                if (IsControl(t)) FitControl(t);
            foreach (var t in root.GetComponentsInChildren<TMP_Text>(true))
            {
                var control = t.GetComponentInParent<Selectable>(true);
                if (!(control is Button || control is Toggle || control is TMP_Dropdown)) continue;
                float max = t.enableAutoSizing ? t.fontSizeMax : t.fontSize;
                t.fontSizeMin = Mathf.Min(10, max);
                t.fontSizeMax = max;
                t.enableAutoSizing = true;
            }
        }

        private static void ControlSize(Text t,out int min,out int max)
        {
            max = CaptionMax(t);
            if (t.resizeTextForBestFit && t.resizeTextMaxSize > 0)
                max = Mathf.Min(max, t.resizeTextMaxSize);
            min = Mathf.Min(10, max);
            if (t.resizeTextForBestFit && t.resizeTextMinSize > 0)
                min = Mathf.Min(min, t.resizeTextMinSize);
        }

#if UNITY_EDITOR
        public static void Preview(Text t,string caption,ref TextGenerationSettings settings)
        {
            if (t.font == null || !t.font.dynamic || t.fontSize < 1) return;
            if (IsControl(t))
            {
                ControlSize(t,out int min,out int max);
                settings.horizontalOverflow = HorizontalWrapMode.Wrap;
                settings.verticalOverflow = VerticalWrapMode.Truncate;
                settings.resizeTextMinSize = min;
                settings.resizeTextMaxSize = max;
                settings.resizeTextForBestFit = true;
            }
            else if (IsFixedCaption(t,caption))
            {
                settings.horizontalOverflow = HorizontalWrapMode.Wrap;
                settings.verticalOverflow = VerticalWrapMode.Truncate;
                int cap = CaptionMax(t);
                settings.resizeTextMaxSize = t.resizeTextForBestFit ? Mathf.Min(cap,t.resizeTextMaxSize) : cap;
                settings.resizeTextMinSize = Mathf.Min(10,settings.resizeTextMaxSize);
                settings.resizeTextForBestFit = true;
            }
        }
#endif

        internal static void FitControl(Text t)
        {
            if (t == null || !t.font || !t.font.dynamic || t.fontSize < 1) return;
            ControlSize(t,out int min,out int max);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.resizeTextMinSize = min;
            t.resizeTextMaxSize = max;
            t.resizeTextForBestFit = true;
        }
    }
}
