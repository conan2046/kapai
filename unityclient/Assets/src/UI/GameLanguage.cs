using System;
using UnityEngine;

namespace ProjectX.UI
{
    // Device preference, independent of save slots. Values match Steam language codes.
    public static class GameLanguage
    {
        public const string Preference = "ProjectX.Settings.Language";
        public const string Auto = "auto", Simplified = "schinese", Traditional = "tchinese", English = "english";
        private static string[] Modes => LanguageCatalog.Modes;
        private static Func<string> readSteam;
        public static string Current { get; private set; } = Simplified;
        public static int Selection { get; private set; }
        internal static event Action Changed;

        public static void Initialize(Func<string> steam)
        {
            LanguageCatalog.Initialize();
            readSteam = steam;
            string saved = PlayerPrefs.GetString(Preference, Auto);
            Selection = Math.Max(0, Array.IndexOf(Modes, saved));
            Apply();
        }

        public static void Shutdown()
        {
            readSteam = null;
            Changed = null;
            Current = Simplified;
            Selection = 0;
            LocalizedLabel.ResetPending();
        }

        public static string Resolve(string mode, string steam, SystemLanguage system)
        {
            return LanguageCatalog.Resolve(mode == Auto ? steam : mode,system);
        }

        internal static void Select(int index)
        {
            if (index < 0 || index >= Modes.Length) return;
            int old = Selection;
            try
            {
                if (index == 0) PlayerPrefs.DeleteKey(Preference);
                else PlayerPrefs.SetString(Preference, Modes[index]);
                PlayerPrefs.Save();
            }
            catch (PlayerPrefsException)
            {
                if (old == 0) PlayerPrefs.DeleteKey(Preference);
                else PlayerPrefs.SetString(Preference, Modes[old]);
                throw;
            }
            Selection = index;
            Apply();
        }

        private static void Apply()
        {
            string code = Resolve(Modes[Selection], Selection == 0 ? readSteam?.Invoke() : null, Application.systemLanguage);
            if (Current == code) return;
            Current = code;
            Changed?.Invoke();
        }

        public static string ById(string id,params object[] values)
        {
            string format=LanguageCatalog.Get(id,Current)??id;
            return values==null||values.Length==0 ? format : string.Format(System.Globalization.CultureInfo.InvariantCulture,format,values);
        }

        public static string Translate(string source)
        {
            if (Current == Simplified || string.IsNullOrEmpty(source)) return source;
            int i = 0;
            while (i < source.Length && (source[i] < '\u3400' || source[i] > '\u9fff')) i++;
            if (i == source.Length) return source;
            // Role names are user data. Only the field label is translatable.
            if (source.StartsWith("角色：", StringComparison.Ordinal))
                return (LanguageCatalog.Lookup("角色：{0}", Current) ?? "角色：{0}").Replace("{0}",source.Substring(3));
            string key=source.Trim();
            // A realm name contains a Chinese ordinal, not the numeric argument used by generic patterns.
            if (key.EndsWith("阶开启", StringComparison.Ordinal))
            {
                string realm = LanguageCatalog.Lookup(key.Substring(0,key.Length-2),Current);
                string requirement = LanguageCatalog.Lookup("{0}开启",Current);
                if (!string.IsNullOrEmpty(realm) && requirement != null) return requirement.Replace("{0}",realm);
            }
            string translated=LanguageCatalog.Lookup(key,Current);
            if(!string.IsNullOrEmpty(translated))
            {
                if(key.Length==source.Length)return translated;
                int start=source.IndexOf(key,StringComparison.Ordinal);
                return source.Substring(0,start)+translated+source.Substring(start+key.Length);
            }
            if(Current==Traditional)return TraditionalText.Translate(source);
            if(Current==English)return EnglishText.Translate(source);
            if(source.Contains("\n"))return string.Join("\n",Array.ConvertAll(source.Split('\n'),Translate));
            return source;
        }
    }
}
