using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Globalization;

namespace ProjectX.Editor
{
    // Local authoring uses the same four metadata rows as unitydata. Only text cells are legal.
    internal static class LanguageWorkbook
    {
        static readonly XNamespace X="http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        static XDocument Read(ZipArchive zip,string path)
        {
            using(var stream=zip.GetEntry(path).Open()) return XDocument.Load(stream);
        }
        static string Column(int n)
        {
            string name="";
            for(n++;n>0;n=(n-1)/26) name=(char)('A'+(n-1)%26)+name;
            return name;
        }
        static string Part(ZipArchive zip,string name)
        {
            var sh=Read(zip,"xl/workbook.xml").Descendants(X+"sheet").Single(a=>(string)a.Attribute("name")==name);
            var id=sh.Attributes().Single(a=>a.Name.LocalName=="id").Value;
            var rel=Read(zip,"xl/_rels/workbook.xml.rels").Root.Elements().Single(a=>(string)a.Attribute("Id")==id);
            string path=((string)rel.Attribute("Target")).TrimStart('/');
            if(!path.StartsWith("xl/")) path="xl/"+path;
            return path;
        }
        public static List<string[]> Sheet(ZipArchive zip,string name)
        {
            var path=Part(zip,name);
            var strings=zip.GetEntry("xl/sharedStrings.xml")==null?Array.Empty<string>():Read(zip,"xl/sharedStrings.xml").Root.Elements(X+"si").Select(a=>string.Concat(a.Descendants(X+"t").Select(t=>t.Value))).ToArray();
            var result=new List<string[]>();
            foreach(var row in Read(zip,path).Descendants(X+"row"))
            {
                if(row.Descendants(X+"f").Any()) throw new InvalidDataException(name+" 含公式，行 "+row.Attribute("r"));
                var values=new List<string>();
                foreach(var cell in row.Elements(X+"c"))
                {
                    int pos=0;
                    foreach(char c in (string)cell.Attribute("r")) { if(!char.IsLetter(c)) break; pos=26*pos+c-'A'+1; }
                    string t=(string)cell.Attribute("t");
                    if(t=="e")throw new InvalidDataException("单元格错误 "+cell.Attribute("r"));
                    var value=(string)cell.Element(X+"v")??"";
                    if(t=="s")value=strings[int.Parse(value)];
                    if(t=="inlineStr")value=string.Concat(cell.Descendants(X+"t").Select(n=>n.Value));
                    if(value.Length==0)continue;
                    while(values.Count<pos)values.Add("");
                    values[pos-1]=value.Replace("\r\n","\n");
                }
                if(values.Count==0)continue;
                if(result.Count!=0)
                {
                    if(values.Count>result[0].Length)throw new InvalidDataException("未定义列 "+row.Attribute("r"));
                    while(values.Count<result[0].Length)values.Add("");
                }
                result.Add(values.ToArray());
            }
            if(result.Count<5||result[0].Distinct().Count()!=result[0].Length||result[0].Contains("")) throw new InvalidDataException(name+" 缺少数据或表头重复");
            return result;
        }

        static int Height(string value,int width)
        {
            int lines=0;
            foreach(string line in value.Split('\n')) lines+=1+(line.Sum(c=>c>255?2:1)/Math.Max(1,width-3));
            return lines;
        }
        public static void Write(ZipArchive zip,string name,List<string[]> rows,bool create)
        {
            var path=Part(zip,name);
            var doc=Read(zip,path);
            var body=doc.Root.Element(X+"sheetData");
            int columns=rows[0].Length;
            var formats=body.Elements(X+"row").Take(5).Select(r=>r.Elements(X+"c").Select(c=>(string)c.Attribute("s")??"0").ToArray()).ToArray();
            int[] widths=name=="Texts"?new[]{18,36,36,54,16,43}:new[]{20,22,27,35,14,16};
            var header=rows[0];
            if(create)
            {
                body.RemoveNodes();
                doc.Root.Elements(X+"cols").Remove();
                doc.Root.Elements(X+"sheetViews").Remove();
                doc.Root.Elements(X+"autoFilter").Remove();
                doc.Root.Elements(X+"sheetFormatPr").Remove();
                body.AddBeforeSelf(new XElement(X+"sheetViews",new XElement(X+"sheetView",new XAttribute("workbookViewId",0),new XAttribute("zoomScale",85),new XElement(X+"pane",new XAttribute("state","frozen"),new XAttribute("xSplit",2),new XAttribute("ySplit",4),new XAttribute("topLeftCell","C5"),new XAttribute("activePane","bottomRight")))));
                body.AddBeforeSelf(new XElement(X+"cols",widths.Select((w,i)=>new XElement(X+"col",new XAttribute("min",i+1),new XAttribute("max",i+1),new XAttribute("width",w),new XAttribute("customWidth",1)))));
            }
            int n=body.Elements(X+"row").Select(s=>(int)s.Attribute("r")).DefaultIfEmpty().Max();
            foreach(var values in rows.Skip(create?0:4))
            {
                ++n;
                var r=new XElement(X+"row",new XAttribute("r",n),new XAttribute("customHeight",1));
                int lines=1;
                for(int c=0;c<columns;c++)
                {
                    string val=values[c]??"";
                    if(val.Length>32767)throw new InvalidDataException("过长 "+values[0]);
                    var style=formats.ElementAtOrDefault(Math.Min(n-1,4))?.ElementAtOrDefault(c)??"0";
                    lines=Math.Max(lines,Height(val,c<widths.Length?widths[c]:50));
                    r.Add(new XElement(X+"c",new XAttribute("r",Column(c)+n),new XAttribute("s",style),new XAttribute("t","inlineStr"),
                        new XElement(X+"is",new XElement(X+"t",new XAttribute(XNamespace.Xml+"space","preserve"),val))));
                }
                r.SetAttributeValue("ht",n<=4?23:Math.Min(400,Math.Max(25,18*lines+6)));
                body.Add(r);
            }
            string end=Column(columns-1)+n;
            doc.Root.Element(X+"dimension")?.SetAttributeValue("ref","A1:"+end);
            if(create)body.AddAfterSelf(new XElement(X+"autoFilter",new XAttribute("ref","A4:"+end)));
            else if(doc.Root.Element(X+"autoFilter") is XElement filter)
                filter.SetAttributeValue("ref","A4:"+end);
            zip.GetEntry(path).Delete();
            using(var stream=zip.CreateEntry(path,CompressionLevel.Optimal).Open())doc.Save(stream,SaveOptions.DisableFormatting);
        }
    }
}
