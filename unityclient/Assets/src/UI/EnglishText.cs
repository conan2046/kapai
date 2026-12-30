using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using ProjectX.Foundation;
using UnityEngine;

namespace ProjectX.UI
{
    internal static class EnglishText
    {
        private static readonly Dictionary<string,string> Cache = new Dictionary<string,string>(StringComparer.Ordinal);
        private static readonly Regex Parts = new Regex(@"<[^<>]+>|[\u3400-\u9fff]+|[：，。！？、（）％]|[0-9]+(?:\.[0-9]+)?");
        private static readonly Regex Slot = new Regex(@"^存档 (\d+)(.*)$");
        private static readonly Regex Stage = new Regex(@"^第(\d+)(章|阶|关|层|名|波|条|页|天|回合)$");
        private static readonly Regex Count = new Regex(@"^(\d+)(级解锁|级开启|级|阶|星|次|秒|分钟|小时|天|个|万|亿)$");
        private static readonly Regex Overwrite = new Regex(@"^确定用当前游戏进度覆盖存档 (\d+) 吗？$");
        private static readonly Regex Applied = new Regex(@"^已应用 (.+)（(全屏|窗口)）$");
        private static readonly Regex Joined = new Regex(@"(?<=[\u3400-\u9fff])[ \u3000]+(?=[\u3400-\u9fff])");

        private static bool Term(string key,out string result)
        {
            result=LanguageCatalog.Lookup(key,GameLanguage.English);
            return !string.IsNullOrEmpty(result);
        }

        internal static string Translate(string text)
        {
            if (Term(text, out string result) || Cache.TryGetValue(text, out result)) return result;
            string trimmed = text.Trim();
            result = Format(trimmed);
            if (result == trimmed) result = text;
            else if (trimmed.Length != text.Length)
            {
                int start = text.IndexOf(trimmed, StringComparison.Ordinal);
                result = text.Substring(0, start) + result + text.Substring(start + trimmed.Length);
            }
            if (text.Length < 180)
            {
                if (Cache.Count >= 2048) Cache.Clear();
                Cache[text] = result;
            }
            return result;
        }

        private static string Abbreviate(string number, string unit)
        {
            var culture = System.Globalization.CultureInfo.InvariantCulture;
            if (!double.TryParse(number, System.Globalization.NumberStyles.AllowDecimalPoint, culture, out var n))
                return number + unit;
            double scaled = n * (unit == "亿" ? 100000000d : 10000d);
            if (scaled >= 1e9) return (scaled / 1e9).ToString("0.###", culture) + "B";
            if (scaled >= 1e6) return (scaled / 1e6).ToString("0.###", culture) + "M";
            if (scaled >= 1e3) return (scaled / 1e3).ToString("0.###", culture) + "K";
            return scaled.ToString("0.###", culture);
        }

        private static string Format(string text)
        {
            if (Term(text, out string term)) return term;
            if (text.Length < 28 && (text.Contains(" ") || text.Contains("　"))
                && Term(Joined.Replace(text, ""), out term)) return term;
            if (text.StartsWith("达到", StringComparison.Ordinal))
            {
                int pos = text.IndexOf("后解锁", StringComparison.Ordinal);
                if (pos > 2 && Term(text.Substring(2,pos-2),out string realm)
                    && Term(text.Substring(pos+3),out string feature)) return feature + " unlocks at " + realm + ".";
            }
            var m = Slot.Match(text);
            if (m.Success)
            {
                string id = m.Groups[1].Value;
                switch (m.Groups[2].Value)
                {
                    case "": return "Slot " + id;
                    case " 已删除。": return "Slot " + id + " deleted.";
                    case " 将永久删除，确定继续吗？": return "Permanently delete slot " + id + "? This cannot be undone.";
                    case " 已损坏，请删除后重新创建。": return "Slot " + id + " is corrupt. Delete it before starting again.";
                    case " 的当前进度将被覆盖，确定开始新的回忆吗？": return "Starting over will overwrite slot " + id + ". Continue?";
                }
            }
            m = Overwrite.Match(text);
            if (m.Success) return "Overwrite slot " + m.Groups[1].Value + " with your current progress?";
            m = Applied.Match(text);
            if (m.Success) return m.Groups[1].Value + (m.Groups[2].Value == "全屏" ? " (fullscreen)" : " (windowed)") + " applied.";
            m = Stage.Match(text);
            if (m.Success && Term(m.Groups[2].Value, out term)) return term + " " + m.Groups[1].Value;
            m = Count.Match(text);
            if (m.Success)
            {
                string n = m.Groups[1].Value;
                switch (m.Groups[2].Value)
                {
                    case "级开启": case "级解锁": return "Unlocks at Lv. " + n;
                    case "级": return "Lv. " + n;
                    case "阶": return "Stage " + n;
                    case "星": return n + "★";
                    case "秒": return n + "s";
                    case "分钟": return n + " min";
                    case "小时": return n + " hr";
                    case "天": return n + (n == "1" ? " day" : " days");
                    case "次": return "×" + n;
                    case "个": return n;
                    case "万": case "亿": return Abbreviate(n, m.Groups[2].Value);
                }
            }
            if (text.IndexOf('\n') >= 0)
            {
                string[] lines = text.Split('\n');
                for (int i = 0; i < lines.Length; i++) lines[i] = GameLanguage.Translate(lines[i]);
                return string.Join("\n", lines);
            }
            // Composite stat labels, rich text, timestamps and counters. Unknown phrases
            // retain their original wording instead of guessing a word-by-word translation.
            var output = new StringBuilder();
            int cursor = 0;
            bool any = false;
            foreach (Match part in Parts.Matches(text))
            {
                output.Append(text, cursor, part.Index - cursor);
                cursor = part.Index + part.Length;
                string token = part.Value;
                if (token[0] == '<') { output.Append(token); continue; }
                if (token == "万" || token == "亿")
                {
                    int start = part.Index;
                    while (start > 0 && (char.IsDigit(text[start - 1]) || text[start - 1] == '.')) start--;
                    if (start == part.Index) return text;
                    string num = text.Substring(start,part.Index - start);
                    output.Length -= num.Length;
                    output.Append(Abbreviate(num,token));
                    any = true;
                }
                else if (Term(token, out term))
                {
                    any = true;
                    if (output.Length != 0 && char.IsLetterOrDigit(output[output.Length-1]) && char.IsLetter(term[0]))
                        output.Append(' ');
                    output.Append(term);
                    if (cursor < text.Length && char.IsDigit(text[cursor]) && char.IsLetter(term[term.Length-1])) output.Append(' ');
                }
                else
                {
                    switch (token)
                    {
                        case "：": output.Append(": "); break;
                        case "，": case "、": output.Append(", "); break;
                        case "。": output.Append(". "); break;
                        case "！": output.Append('!'); break;
                        case "？": output.Append('?'); break;
                        case "（": output.Append(" ("); break;
                        case "）": output.Append(')'); break;
                        case "％": output.Append('%'); break;
                        default:
                            if (token[0] >= '\u3400' && token[0] <= '\u9fff') return text;
                            output.Append(token);
                            break;
                    }
                }
            }
            if (!any) return text;
            output.Append(text,cursor,text.Length-cursor);
            return output.ToString().TrimEnd();
        }
    }
}
