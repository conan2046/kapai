using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using Newtonsoft.Json;
using ProjectX.Foundation;

namespace ProjectX.UI
{
    // Generated from unitydata/excel/localization.xlsx. Both IDs and source keys are stable across switches.
    public static class LanguageCatalog
    {
        [UnityEngine.Scripting.Preserve]
        private sealed class Data
        {
            [JsonProperty("languages")] public string[][] Languages { get; set; }
            [JsonProperty("rows")] public string[][] Rows { get; set; }
            [UnityEngine.Scripting.Preserve] public Data() {}
        }

        private sealed class Pattern
        {
            public string[] Row;
            public Regex Rule;
            public Dictionary<string,int> Groups;
        }

        private static readonly Dictionary<string,int> Locales=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string,string> Systems=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string,string[]> ByKey=new Dictionary<string,string[]>(StringComparer.Ordinal);
        private static readonly Dictionary<string,string[]> ById=new Dictionary<string,string[]>(StringComparer.Ordinal);
        private static readonly Dictionary<char,List<Pattern>> Formats=new Dictionary<char,List<Pattern>>();
        private static readonly Regex Parameter=new Regex(@"\{(?:\d+(?:-\d+)*|[a-zA-Z_][a-zA-Z_0-9]*)(?::[^{}]+)?\}|%[-+0-9.]*[dfsui]");
        private static readonly Regex Rich=new Regex(@"\[/?c[0-9]*\]|\[c/\]|</?(?:color|size|b|i)(?:=[^>]+)?>");
        private static string[][] languages;
        public static string[] Modes { get; private set; } = new[]{GameLanguage.Auto,GameLanguage.Simplified,GameLanguage.Traditional,GameLanguage.English};
        public static int Count=>ByKey.Count;
        public static void Initialize()
        {
            var file=ResourceLoader.Load<TextAsset>("ProjectXData/Localization/Catalog");
            if(file==null)throw new InvalidOperationException("Localization/Catalog is missing.");
            Load(file.text);
        }
        public static void Load(string json)
        {
            var data=JsonConvert.DeserializeObject<Data>(json);
            Locales.Clear();Systems.Clear();ByKey.Clear();ById.Clear();Formats.Clear();
            languages=data.Languages;
            Modes=new[]{GameLanguage.Auto}.Concat(languages.Select(x=>x[0])).ToArray();
            for(int i=0;i<languages.Length;i++)
            {
                var l=languages[i];
                Locales.Add(l[0],i+1);
                foreach(string k in l[2].Split(','))if(!string.IsNullOrWhiteSpace(k))Locales.Add(k.Trim(),i+1);
                foreach(string k in l[3].Split(','))if(!string.IsNullOrWhiteSpace(k))Systems.Add(k.Trim(),l[0]);
            }
            foreach(var row in data.Rows)
            {
                ByKey.Add(row[1],row);
                ById.Add(row[0],row);
            }
            foreach(var row in data.Rows)
            {
                AddTemplate(row,row[1]);
                string clean=Rich.Replace(row[1],"");
                if(clean!=row[1] && clean.Length>0 && !ByKey.ContainsKey(clean))
                {
                    var flat=row.Select(s=>Rich.Replace(s,"")).ToArray();
                    ByKey.Add(clean,flat);
                    AddTemplate(flat,clean);
                }
            }
        }

        public static string Resolve(string code,SystemLanguage system)
        {
            if(string.IsNullOrWhiteSpace(code))
                return Systems.TryGetValue(system.ToString(),out string value)?value:GameLanguage.Simplified;
            return Locales.TryGetValue(code.Trim(),out int column)?languages[column-1][0]:GameLanguage.Simplified;
        }
        public static string Option(int index)=>index==0?GameLanguage.Translate("跟随 Steam"):languages[index-1][1];
        public static bool Wide=>Locales.TryGetValue(GameLanguage.Current,out int i)&&languages[i-1][5]=="1";
        public static string Get(string id,string code)
        {
            if(!ById.TryGetValue(id,out var row))return null;
            return Locales.TryGetValue(code,out int i)&&!string.IsNullOrEmpty(row[i])?row[i]:row[1];
        }
        private static void AddTemplate(string[] row,string key)
        {
            if(!Parameter.IsMatch(key))return;
            var matches=Parameter.Matches(key);
            if(matches.Count>15)return;
            // ResolveSkillDescription adds Unity color markup around each computed value.
            if(key.Contains("%%"))key=key.Replace("%%","%");
            matches=Parameter.Matches(key);
            var groups=new Dictionary<string,int>(StringComparer.Ordinal);
            var pattern=new StringBuilder(@"\A");
            int start=0,count=0;
            foreach(Match match in matches)
            {
                pattern.Append(Regex.Escape(key.Substring(start,match.Index-start)));
                // Restrict substituted values to actual numeric fields. Avoid reinterpreting names as UI tokens.
                pattern.Append(@"((?:<color=#[a-fA-F0-9]{6,8}>)?[+\-−]?[0-9][0-9,.]*(?:万|亿|[KMB])?[%％]?(?:</color>)?)");
                count++;
                if(!groups.ContainsKey(match.Value))groups[match.Value]=count;
                start=match.Index+match.Length;
            }
            pattern.Append(Regex.Escape(key.Substring(start))).Append(@"\z");
            char first=matches[0].Index==0?'\0':key[0];
            if(!Formats.TryGetValue(first,out var list))Formats.Add(first,list=new List<Pattern>());
            list.Add(new Pattern{Row=row,Groups=groups,Rule=new Regex(pattern.ToString(),RegexOptions.CultureInvariant,TimeSpan.FromMilliseconds(20))});
        }
        public static string Lookup(string key,string code)
        {
            if(string.IsNullOrEmpty(key)||!Locales.TryGetValue(code,out int col))return null;
            if(ByKey.TryGetValue(key,out var row))return row[col];
            if(key.Length>1024||!key.Any(char.IsDigit))return null;
            if(code==GameLanguage.English && key.EndsWith("折",StringComparison.Ordinal) &&
                ByKey.TryGetValue("{0}折",out var discount) &&
                decimal.TryParse(key.Substring(0,key.Length-1).Trim().Replace(',','.'),
                    System.Globalization.NumberStyles.AllowDecimalPoint,
                    System.Globalization.CultureInfo.InvariantCulture,out decimal tenths) &&
                tenths >= 0m && tenths <= 10m)
            {
                // Chinese discounts give the fraction paid in tenths. English badges show percent off.
                string saving=(100m-10m*tenths).ToString("0.##",System.Globalization.CultureInfo.InvariantCulture);
                return discount[col].Replace("{0}",saving);
            }
            if(code==GameLanguage.English && (key.Contains("万")||key.Contains("亿"))&&Regex.IsMatch(key,@"\d[万亿]"))return null;
            char group=char.IsDigit(key[0])||"+-−".IndexOf(key[0])>=0?'\0':key[0];
            if(!Formats.TryGetValue(group,out var options))return null;
            foreach(var opt in options)
            {
                Match match;
                try { match=opt.Rule.Match(key); } catch(RegexMatchTimeoutException){continue;}
                if(match.Success)
                {
                    int pos=0;
                    return Parameter.Replace(opt.Row[col],p=>{
                        pos++;
                        if(p.Value.StartsWith("%")&&pos<match.Groups.Count)return match.Groups[pos].Value;
                        return opt.Groups.TryGetValue(p.Value,out int i)?match.Groups[i].Value:p.Value;
                    }).Replace("%%","%");
                }
            }
            return null;
        }
    }
}
