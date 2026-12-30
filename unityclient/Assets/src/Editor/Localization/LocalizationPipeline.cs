using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using ProjectX.UI;
using UnityEditor;
using UnityEngine;
using Newtonsoft.Json;

namespace ProjectX.Editor
{
    public static class LocalizationPipeline
    {
        static string Root => Path.GetFullPath(Path.Combine(Application.dataPath,"../..")).Replace('\\','/')+"/";
        static string Book => Root+"unitydata/excel/localization.xlsx";
        static string Output => Application.dataPath+"/Resources/ProjectXData/Localization/";
        static string Temp => Root+".local/localization-fe61/";
        static readonly UTF8Encoding Encoding=new UTF8Encoding(false,true);
        static readonly Regex Keys=new Regex(@"(\{[^{}\r\n]+\}|%[-+0-9.]*[dsfiu]|%%|</?(?:[a-zA-Z_]+[0-9]*)(?:=[^>]+)?>|\[(?:/?c[0-9]*|c/|/?color[^\]]*)\])",RegexOptions.IgnoreCase);
        static string Tokens(string s)=>string.Join("\t",Keys.Matches(s).Cast<Match>().Select(m=>m.Value).OrderBy(v=>v,StringComparer.Ordinal));
        static string[] Header(string columns)=>columns.Split('|');
        static List<string[]> Read(string file,string sheet)
        {
            using(var stream=File.Open(file,FileMode.Open,FileAccess.Read,FileShare.Read))
            using(var z=new ZipArchive(stream,ZipArchiveMode.Read))return LanguageWorkbook.Sheet(z,sheet);
        }
        static void Check(bool condition,string message)
        {
            if(!condition)throw new InvalidDataException(message);
        }
        static void Ready()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isCompiling && !BuildPipeline.isBuildingPlayer,"请在编辑模式空闲时使用本地化工具");
            Directory.CreateDirectory(Temp);
        }

        [MenuItem("Tools/ProjectX/多语言/1 提取新增文字")]
        public static void Append()
        {
            Ready();
            var texts=Read(Book,"Texts");
            var before=File.GetLastWriteTimeUtc(Book);
            var cols=texts[0];
            var items=texts.Skip(4).ToArray();
            int id=Array.IndexOf(cols,"id"), cn=Array.IndexOf(cols,"schinese");
            int tc=Array.IndexOf(cols,"tchinese"), source=Array.IndexOf(cols,"source"), origin=Array.IndexOf(cols,"origin");
            var known=new HashSet<string>(items.Select(row=>row[cn]),StringComparer.Ordinal);
            var ids=new HashSet<string>(items.Select(row=>row[id]),StringComparer.Ordinal);
            Check(ids.Count==items.Length && known.Count==items.Length,"请先修正重复 ID 或原文");
            var extra=texts.GetRange(0,4);
            int n=items.Length;
            foreach(var pair in new LanguageSources(Root).Scan().OrderBy(k=>k.Key,StringComparer.Ordinal))
            {
                if(known.Contains(pair.Key))continue;
                string key;
                do { key="TXT_"+(++n).ToString("D6"); } while(!ids.Add(key));
                var row=Enumerable.Repeat("",cols.Length).ToArray();
                row[id]=key;
                row[cn]=pair.Key;
                row[tc]=TraditionalText.Translate(pair.Key);
                row[source]=string.Join(" | ",pair.Value.Take(3));
                row[origin]="待译";
                extra.Add(row);
            }
            if(extra.Count==4){ Debug.Log("没有新增文案。");return; }
            var temp=Temp+"append.xlsx";
            File.Copy(Book,temp,true);
            using(var stream=File.Open(temp,FileMode.Open,FileAccess.ReadWrite))
            using(var zip=new ZipArchive(stream,ZipArchiveMode.Update))LanguageWorkbook.Write(zip,"Texts",extra,false);
            var verify=Read(temp,"Texts");
            Check(verify.Count==texts.Count+extra.Count-4&&texts.Zip(verify,(a,b)=>a.SequenceEqual(b)).All(v=>v),"追加后原数据校验失败");
            Check(before==File.GetLastWriteTimeUtc(Book),"语言表已被修改，请重新提取");
            File.Replace(temp,Book,Temp+"before-append-"+Guid.NewGuid().ToString("N")+".xlsx");
            Debug.Log("已追加 "+(extra.Count-4)+" 条，请补齐译文后校验并导出。");
        }

        [MenuItem("Tools/ProjectX/多语言/2 仅校验 Excel")]
        public static void ValidateMenu(){Debug.Log(Validate(Book,false));}
        [MenuItem("Tools/ProjectX/多语言/3 校验并导出")]
        public static void Export(){Debug.Log(Validate(Book,true));}
        public static string Validate(string file,bool write)
        {
            Ready();
            var table=Read(file,"Texts");
            var registry=Read(file,"Languages");
            var head=table[0];
            var locales=new List<string[]>();
            var codes=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var sys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var columns=new List<int>();
            Check(registry[0].SequenceEqual(Header("code|name|steam|system|enabled|wide")),"Languages 表头错误");
            foreach(string key in Header("id|schinese|tchinese|english|source|origin")) Check(head.Contains(key),"缺少列 "+key);
            foreach(var lang in registry.Skip(4))
            {
                string code=lang[0];
                Check(Regex.IsMatch(code,"^[a-z][a-z0-9_-]*$") && !Header("auto|id|source|origin").Contains(code) && codes.Add(code),"语言代码无效或重复 "+code);
                Check(!string.IsNullOrWhiteSpace(lang[1]) && head.Contains(code),"缺少显示名或文本列 "+code);
                Check((lang[4]=="0"||lang[4]=="1")&&(lang[5]=="0"||lang[5]=="1"),"启用和横排标牌必须填 0 或 1 "+code);
                foreach(var a in lang[2].Split(',').Where(a=>a.Length>0)) Check(codes.Add(a.Trim()),"Steam 别名重复 "+a);
                foreach(var a in lang[3].Split(',').Where(a=>a.Length>0)) Check(sys.Add(a.Trim()),"系统语言重复 "+a);
                if(lang[4]=="1"){locales.Add(lang);columns.Add(Array.IndexOf(head,code));}
            }
            Check(locales.Count>0&&locales[0][0]=="schinese","首个启用语言必须为 schinese");
            var ids=new HashSet<string>(StringComparer.Ordinal);
            var keys=new HashSet<string>(StringComparer.Ordinal);
            var output=new List<string[]>();
            var errors=new List<string>();
            int ix=Array.IndexOf(head,"id");
            foreach(var row in table.Skip(4))
            {
                string id=row[ix], cn=row[columns[0]];
                Check(Regex.IsMatch(id,"^[a-zA-Z0-9_.-]+$") && ids.Add(id),"ID 无效或重复 "+id);
                Check(!string.IsNullOrWhiteSpace(cn)&&cn==cn.Trim()&&keys.Add(cn),"原文重复、为空或含首尾空白 "+id);
                string mask=Tokens(cn);
                var values=new List<string>{id};
                foreach(int col in columns)
                {
                    var value=row[col];
                    if(string.IsNullOrWhiteSpace(value))errors.Add(id+" "+head[col]+" 缺译");
                    else if(Tokens(value)!=mask) errors.Add(id+" "+head[col]+" 参数或标签不匹配");
                    values.Add(value);
                }
                output.Add(values.ToArray());
            }

            if(errors.Count>0)
            {
                File.WriteAllLines(Temp+"errors.txt",errors,Encoding);
                throw new InvalidDataException(errors.Count+" 处错误 "+string.Join("，",errors.Take(5))+"，详见 "+Temp+"errors.txt");
            }
            var json=JsonConvert.SerializeObject(new{languages=locales,rows=output});
            if(write)
            {
                Check(file==Book,"仅允许从正式维护源导出");
                string target=Output+"Catalog.txt",temp=Temp+"export.txt";
                File.WriteAllText(temp,json,Encoding);
                if(File.Exists(target)) File.Replace(temp,target,null); else File.Move(temp,target);
                AssetDatabase.ImportAsset("Assets/Resources/ProjectXData/Localization/Catalog.txt",ImportAssetOptions.ForceSynchronousImport);
            }
            return $"{output.Count} 条文本，{locales.Count} 个启用语种，缺译和参数错误 0，已导出 {write}";
        }
        [MenuItem("Tools/ProjectX/多语言/4 检查未收录原文")]
        public static void CheckCoverage()
        {
            Ready();
            var texts=Read(Book,"Texts");
            int col=Array.IndexOf(texts[0],"schinese");
            var existing=new HashSet<string>(texts.Skip(4).Select(row=>row[col]),StringComparer.Ordinal);
            var sources=new LanguageSources(Root).Scan();
            var absent=sources.Where(pair=>!existing.Contains(pair.Key)).Select(pair=>JsonConvert.SerializeObject(new[]{pair.Key,pair.Value.First()})).ToArray();
            File.WriteAllLines(Temp+"not-in-book.jsonl",absent,Encoding);
            if(absent.Length!=0)throw new InvalidDataException($"尚有 {absent.Length} 条未提取，详见 {Temp}not-in-book.jsonl");
            Debug.Log($"扫描 {sources.Count} 条候选原文，未收录 0。");
        }
    }
}
