using System;
using System.Collections.Generic;
using System.Text;
using ProjectX.Foundation;
using UnityEngine;

namespace ProjectX.UI
{
    // OpenCC 1.1.9 character and phrase data, unmodified. See OpenCC/LICENSE.txt.
    // Read the first candidate from each entry, prefer longer phrases, and apply
    // game terminology after the general dictionary. No online service is used.
    public static class TraditionalText
    {
        private sealed class Word
        {
            public readonly string Key, Value;
            public Word(string key, string value) { Key = key; Value = value; }
        }

        private static readonly Dictionary<char, List<Word>> Words = new Dictionary<char, List<Word>>();
        private static readonly Dictionary<char, string> Characters = new Dictionary<char, string>();
        private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>(StringComparer.Ordinal);
        private static bool ready;

        private static void Add(string key, string value)
        {
            if (key.Length == 1) { Characters[key[0]] = value; return; }
            if (!Words.TryGetValue(key[0], out var group)) Words[key[0]] = group = new List<Word>();
            group.Add(new Word(key, value));
        }

        private static void Read(string path)
        {
            string location="ProjectXData/Localization/" + path;
            var file = Application.isPlaying ? ResourceLoader.Load<TextAsset>(location) : Resources.Load<TextAsset>(location);
            if (file == null) throw new InvalidOperationException("Missing localization file: " + path);
            using (var reader = new System.IO.StringReader(file.text))
            {
                string row;
                while ((row = reader.ReadLine()) != null)
                {
                    if (row.Length == 0 || row[0] == '#') continue;
                    int tab = row.IndexOf('\t');
                    if (tab < 1 || tab + 1 == row.Length) continue;
                    int space = row.IndexOf(' ',tab + 1);
                    string value = space < 0 ? row.Substring(tab + 1) : row.Substring(tab + 1,space - tab - 1);
                    Add(row.Substring(0,tab),value);
                }
            }
        }

        private static void Load()
        {
            if (ready) return;
            Words.Clear();
            Characters.Clear();
            Read("OpenCC/STCharacters");
            Read("OpenCC/STPhrases");
            foreach (var list in Words.Values)
                list.Sort((a,b) => b.Key.Length.CompareTo(a.Key.Length));
            ready = true;
        }

        public static string Translate(string text)
        {
            if (Cache.TryGetValue(text, out string cached)) return cached;
            Load();
            var result = new StringBuilder(text.Length);
            for (int i=0; i<text.Length;)
            {
                char ch = text[i];
                if (ch == '<')
                {
                    int end = text.IndexOf('>', i+1);
                    if (end >= 0)
                    {
                        result.Append(text, i, end-i+1);
                        i = end+1;
                        continue;
                    }
                }
                Word match = null;
                if (Words.TryGetValue(ch, out var group))
                {
                    foreach (var word in group)
                    {
                        if (word.Key.Length > text.Length-i || word.Key[1] != text[i+1]) continue;
                        if (string.CompareOrdinal(text,i,word.Key,0,word.Key.Length) != 0) continue;
                        match = word;
                        break;
                    }
                }
                if (match != null)
                {
                    result.Append(match.Value);
                    i += match.Key.Length;
                }
                else
                {
                    if (Characters.TryGetValue(ch, out string mapped)) result.Append(mapped);
                    else result.Append(ch);
                    i++;
                }
            }
            string value = result.ToString().Replace("爲","為").Replace("遊戲設置","遊戲設定").Replace("分辨率","解析度")
                .Replace("是否全屏","全螢幕").Replace("全屏","全螢幕").Replace("窗口模式","視窗模式")
                .Replace("應用顯示","套用顯示").Replace("保存遊戲","儲存遊戲").Replace("保存回憶","儲存回憶")
                .Replace("最後保存","最後儲存").Replace("加載","載入")
                .Replace("登錄","登入").Replace("默認","預設").Replace("信息","資訊").Replace("服務器","伺服器")
                .Replace("鼠標","滑鼠").Replace("網絡","網路").Replace("視頻","影片").Replace("圖鑒","圖鑑")
                .Replace("屏幕","螢幕").Replace("回覆體力","回復體力").Replace("揹包","背包");
            if (text.Length <= 180)
            {
                if (Cache.Count >= 2048) Cache.Clear();
                Cache[text] = value;
            }
            return value;
        }
    }
}
