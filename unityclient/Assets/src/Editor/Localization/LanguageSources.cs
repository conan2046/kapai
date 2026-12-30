using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using UnityEngine;
using Newtonsoft.Json.Linq;

namespace ProjectX.Editor
{
    // Read the shipped Unity texts only. Never modify gameplay data during extraction.
    public sealed class LanguageSources
    {
        static readonly Regex Han = new Regex(@"[\u3400-\u9fff]");
        static readonly Regex Quoted = new Regex(@"(?<prefix>[$@]{0,2})""(?<s>(?:\\.|[^""\\\r\n])*)""");
        static readonly Regex Inline = new Regex(@"\{[^{}\r\n]+\}");
        static readonly Regex Skip = new Regex(@"^(?:remark\d*|notes?|comments?|editor.*|debug.*|memo|tips_editor|field_description|config_status|source_table|author|explanation|design_.*|.*_remark)$",RegexOptions.IgnoreCase);
        readonly Dictionary<string,SortedSet<string>> found = new Dictionary<string,SortedSet<string>>(StringComparer.Ordinal);
        readonly string root;
        public LanguageSources(string path) { root = path; }
        void Add(string text,string where)
        {
            if (string.IsNullOrWhiteSpace(text) || !Han.IsMatch(text)) return;
            text = text.Replace("\r\n","\n").Trim();
            if (!found.TryGetValue(text,out var refs)) found.Add(text,refs=new SortedSet<string>(StringComparer.Ordinal));
            refs.Add(where);
        }
        IEnumerable<string> Files(string folder,string glob)
        {
            return Directory.EnumerateFiles(Path.Combine(root,folder),glob,SearchOption.AllDirectories)
                .Select(p=>p.Replace('\\','/')).OrderBy(p=>p,StringComparer.Ordinal);
        }
        void JsonValues(JToken obj,string key)
        {
            if (obj is JProperty prop)
            {
                if (!Skip.IsMatch(prop.Name)) JsonValues(prop.Value,key.Split(':')[0]+":"+prop.Name);
                return;
            }
            if (obj.Type == JTokenType.String) Add((string)obj,key);
            else foreach(var child in obj.Children()) JsonValues(child,key);
        }

        void Code(string path,string group)
        {
            int n=0;
            foreach(var raw in File.ReadLines(path))
            {
                n++;
                var s=raw.Trim();
                if(s.Length==0 || !Han.IsMatch(s) || s.StartsWith("//") || s.StartsWith("*") || s.StartsWith("--") ||
                    Regex.IsMatch(s,@"^(?:Debug\.|Log\.|logger\.|LOG_|throw new |#|static_assert)") ||
                    Regex.IsMatch(s,@"(?:\b(?:LogWarning|LogError|LogException|LogDebug|LogInfo|Trace|DebugLog)\(|\bnew \w*Exception\()")) continue;
                if(s.Contains("$\""))
                    s=Regex.Replace(s,@"\{[^{}]*""[^{}]*\}",match=>"{value}");
                foreach(Match m in Quoted.Matches(s))
                {
                    if (s.Substring(0,m.Index).Contains("//")) break;
                    string v=m.Groups["s"].Value;
                    if(!Han.IsMatch(v)) continue;
                    if(!m.Groups["prefix"].Value.Contains("@"))
                        v=v.Replace("\\n","\n").Replace("\\t","\t").Replace("\\\"","\"");
                    if(m.Groups["prefix"].Value.Contains("$"))
                    {
                        int i=0;
                        v=Inline.Replace(v,x=>"{"+(i++)+"}");
                    }
                    if(v.Length>2 && v.IndexOf('/')>=0 && Regex.IsMatch(v,@"(?:Assets/|\.json|\.prefab|\.png|Layer/|\.xml)")) continue;
                    if(v.StartsWith("- Formal table")||v.StartsWith("- Dynamic question")||v.Contains("xunbao-latest.json"))continue;
                    Add(v,group+Path.GetFileName(path)+":"+n);
                }
            }
        }
        void Prefab(string path)
        {
            var lines=File.ReadAllLines(path);
            for(int n=1;n<=lines.Length;n++)
            {
                string s=lines[n-1].TrimStart();
                if(!s.StartsWith("m_Text: ") && !s.StartsWith("m_text: ") && !s.StartsWith("- m_Text: ")) continue;
                var v=s.Substring(s.IndexOf(':')+1).Trim();
                if(v.StartsWith("'") || v.StartsWith("\""))
                {
                    char quote=v[0];
                    while(n<lines.Length && (v.Length<2 || v[v.Length-1]!=quote))
                    {
                        var more=lines[n++].Trim();
                        v=v.EndsWith("\\") ? v.Substring(0,v.Length-1)+more : v+(more.Length==0?"\n":" ")+more;
                    }
                }
                if(v.Length<2) continue;
                if(v.StartsWith("\"") && v.EndsWith("\"")) v=Regex.Replace(v.Substring(1,v.Length-2),@"\\(?:U[0-9a-fA-F]{8}|u[0-9a-fA-F]{4}|x[0-9a-fA-F]{2}|.)",m=>{
                    var t=m.Value;
                    if(t.Length==10) return char.ConvertFromUtf32(Convert.ToInt32(t.Substring(2),16));
                    if(t.Length>2) return ((char)Convert.ToInt32(t.Substring(2),16)).ToString();
                    return t=="\\_"?"\u00a0":t=="\\n"?"\n":t=="\\r"?"\r":t=="\\t"?"\t":t.Substring(1);
                });
                else if(v.StartsWith("'") && v.EndsWith("'")) v=v.Substring(1,v.Length-2).Replace("''","'");
                Add(v,"UI/"+Path.GetFileName(path)+":"+n);
            }
        }
        public Dictionary<string,SortedSet<string>> Scan()
        {
            const string assets="unityclient/Assets/";
            foreach(var folder in new[]{"Prefabs","Scenes"})
                foreach(var file in Files(assets+folder,folder=="Scenes"?"*.unity":"*.prefab")) Prefab(file);
            foreach(var path in Files(assets+"src","*.cs"))
            {
                if(Regex.IsMatch(path,@"/(?:Editor|Validation|Diagnostics)/|/(?:EnglishText|TraditionalText|GameLanguage|LanguageCatalog)\.cs$")) continue;
                Code(path,"C#/");
            }
            foreach(var path in Files(assets+"Resources/ProjectXData","*"))
            {
                var key="Data/"+Path.GetFileName(path);
                if(path.Contains("/Localization/")) continue;
                switch(Path.GetExtension(path))
                {
                    case ".json": JsonValues(JToken.Parse(File.ReadAllText(path)),key); break;
                    case ".xml":
                        foreach(var el in XDocument.Load(path).Descendants())
                        {
                            foreach(var attr in el.Attributes()) if(!Skip.IsMatch(attr.Name.LocalName)) Add(attr.Value,key+":"+attr.Name);
                            if(!el.HasElements) Add(el.Value,key);
                        }
                        break;
                    case ".txt": case ".bytes":
                        foreach (string s in File.ReadLines(path))
                            if (Han.IsMatch(s)) foreach(Match m in Quoted.Matches(s)) Add(m.Groups["s"].Value,key);
                        break;
                }
            }
            foreach(var path in Files("unityserver/config","*.json"))
            {
                if(!Regex.IsMatch(Path.GetFileNameWithoutExtension(path),@"^(?:sanjie_dialogue|mission_dialog|npc_template|draw_basic|draw_config|zhenfa_config|map_achievement|hero_skill_role|happywheel|shop_config|function|xiulian|config|fish_position|fight_config|bigmap|maplist|master)$")) continue;
                JsonValues(JToken.Parse(File.ReadAllText(path)),"Server/"+Path.GetFileName(path));
            }
            foreach(var path in Files("unityserver/src","*.cpp"))
            {
                if(Regex.IsMatch(Path.GetFileName(path),@"^(?:arena|bangpai|guild|friend|blood_|vip|charge|huo_dong|chat|team|kunlun|seven|recharge|pay)")) continue;
                Code(path,"Server/");
            }
            foreach(var file in Files(assets+"Resources/Lua","*.txt"))
                Code(file,"Lua/");
            string answer=Path.Combine(root,"unitydata/excel/answer_config.xlsx");
            using(var fs=File.OpenRead(answer))
            using(var zip=new System.IO.Compression.ZipArchive(fs,System.IO.Compression.ZipArchiveMode.Read))
            {
                var quiz=LanguageWorkbook.Sheet(zip,"question");
                for(int row=4;row<quiz.Count;row++)
                    for(int col=1;col<quiz[row].Length;col++)
                        Add(quiz[row][col],"Answer/"+quiz[row][0]+":"+quiz[0][col]);
            }
            foreach(var file in Files("unityserver/config/xml","*.xml"))
            {
                if(!Regex.IsMatch(Path.GetFileNameWithoutExtension(file),@"^(?:fight_dialog|mission_config|chuangguan_event|reward_notice|skill_buff|title_config|pet_draw_basic|zhenfa_config|tongtiantower|fengshen_shilian|team_fabu|arrt_type|suit|pet_equip|shenqi_config)$")) continue;
                foreach(var el in XDocument.Load(file).Descendants())
                foreach(var attr in el.Attributes())
                    if(!Skip.IsMatch(attr.Name.LocalName)) Add(attr.Value,"Server/"+Path.GetFileName(file)+":"+attr.Name);
            }
            var used=new HashSet<string>();
            foreach(var path in Files("unityserver/script","*.lua"))
            {
                if(path.EndsWith("/language.lua")) continue;
                Code(path,"Lua/");
                foreach(Match m in Regex.Matches(File.ReadAllText(path),@"LANGUAGE_TRANSFORM_\d+")) used.Add(m.Value);
            }
            foreach(var line in File.ReadLines(Path.Combine(root,"unityserver/script/language.lua")))
            {
                var key=line.Split('=')[0].Trim();
                if(used.Contains(key)) Add(Quoted.Match(line).Groups["s"].Value,"Lua/"+key);
            }
            Add("跟随 Steam","UI/Settings");
            Add("{0}级","UI/HUD");
            return found;
        }
    }
}
