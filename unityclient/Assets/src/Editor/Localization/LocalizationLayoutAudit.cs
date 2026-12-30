using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using ProjectX.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Editor
{
    // Measure the authored frames with the exact font assets. No prefab instances are saved.
    public static class LocalizationLayoutAudit
    {
        private struct Footprint
        {
            public Text Text;
            public Rect Bounds;
            public string Path;
        }
        private static string PathOf(Transform t)
        {
            var path=t.name;
            for(t=t.parent;t!=null;t=t.parent)path=t.name+"/"+path;
            return path;
        }

        private static bool InitiallyVisible(Text t)
        {
            if(!t.enabled || t.color.a < .01f) return false;
            for(var p=t.transform;p!=null;p=p.parent)
                if(!p.gameObject.activeSelf || (p.TryGetComponent<CanvasGroup>(out var g)&&g.alpha<.01f))return false;
            return true;
        }

        private static Rect Measure(TextGenerator gen,TextGenerationSettings settings,string value,RectTransform rect,out int size,out int lines,out bool clipped)
        {
            settings.scaleFactor=1;
            int requested=settings.fontSize;
            bool ok=gen.Populate(value,settings);
            size=settings.resizeTextForBestFit?gen.fontSizeUsedForBestFit:requested;
            if(size<=0)size=requested;
            var visible=gen.characterCountVisible;
            var lineCount=gen.lineCount;
            settings.resizeTextForBestFit=false;
            settings.fontSize=size;
            settings.verticalOverflow=VerticalWrapMode.Overflow;
            gen.Populate(value,settings);
            lines=gen.lineCount;
            clipped=!ok||visible<gen.characterCountVisible||lineCount<lines;
            var points=gen.verts;
            Vector2 lo=Vector2.positiveInfinity,hi=Vector2.negativeInfinity;
            for(int k=0;k+3<points.Count;k+=4)
            {
                var a=points[k].position; var b=points[k+2].position;
                if(Math.Abs(a.x-b.x)<.01f || Math.Abs(a.y-b.y)<.01f)continue;
                lo=Vector2.Min(lo,Vector2.Min(a,b));hi=Vector2.Max(hi,Vector2.Max(a,b));
            }
            if(float.IsInfinity(lo.x))return new Rect();
            return Rect.MinMaxRect(lo.x,lo.y,hi.x,hi.y);
        }

        private static Rect World(Rect local,Transform t)
        {
            var a=t.TransformPoint(new Vector3(local.xMin,local.yMin,0));
            var b=t.TransformPoint(new Vector3(local.xMax,local.yMax,0));
            return Rect.MinMaxRect(Math.Min(a.x,b.x),Math.Min(a.y,b.y),Math.Max(a.x,b.x),Math.Max(a.y,b.y));
        }

        public static string Check(int start,int take,string pass)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling) throw new InvalidOperationException("Run in edit mode.");
            if(pass!="before"&&pass!="after")throw new ArgumentException(nameof(pass));
            var dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../.local/localization-fe61/qa"));
            Directory.CreateDirectory(dir);
            if(start==0||LanguageCatalog.Count==0)
                LanguageCatalog.Load(Resources.Load<TextAsset>("ProjectXData/Localization/Catalog").text);
            var paths=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Prefabs"}).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p,StringComparer.Ordinal).Skip(start).Take(take).ToArray();
            var codes=LanguageCatalog.Modes.Skip(1).ToArray();
            int count=0,controls=0,deferred=0,empty=0,visible=0,clips=0,buttons=0,overlaps=0,small=0;
            var findings=new List<string>();

            using(var gen=new TextGenerator())
            foreach(var file in paths)
            {
                var root=AssetDatabase.LoadAssetAtPath<GameObject>(file);
                if(root==null)throw new InvalidOperationException(file);
                var labels=root.GetComponentsInChildren<Text>(true);
                var name=file.Substring("Assets/Prefabs/".Length);
                var boxes=codes.Select(x=>new List<Footprint>()).ToArray();
                foreach(var t in labels)
                {
                    count++;
                    bool control=UiTextFit.IsControl(t);
                    if(control)controls++;
                    var rect=t.rectTransform.rect;
                    string text=t.text;
                    if(string.IsNullOrWhiteSpace(text)){empty++;continue;}
                    string path=PathOf(t.transform);
                    bool active=InitiallyVisible(t);
                    if(rect.width<1 || rect.height<1 || t.font==null)
                    {
                        deferred++;
                        findings.Add(JsonConvert.SerializeObject(new object[]{"defer",name,path,text,control,active}));
                        continue;
                    }
                    bool skip=t.GetComponentInParent<InputField>(true)!=null||t.GetComponentInParent<Dropdown>(true)!=null;
                    for(int i=0;i<codes.Length;i++)
                    {
                        string code=codes[i];
                        string val=skip?text:LanguageCatalog.Lookup(text.Trim(),code)??text;
                        var settings=t.GetGenerationSettings(rect.size);
                        if(pass=="after")
                        {
                            if(!skip)val=UiTextFit.Compact(t,val,code==GameLanguage.English,control);
                            UiTextFit.Preview(t,val,ref settings);
                        }
                        Rect ink=Measure(gen,settings,val,t.rectTransform,out int fs,out int lines,out bool cut);
                        if(active)visible++;
                        float spill=Mathf.Max(ink.xMax-rect.xMax,rect.xMin-ink.xMin,ink.yMax-rect.yMax,rect.yMin-ink.yMin);
                        if(ink.width<=0 && !cut)continue;
                        bool fine=control&&fs<11&&t.fontSize>=13;
                        if(fine)small++;
                        if(cut||spill>2.0f||fine)
                        {
                            if(cut||spill>2){clips++;if(control)buttons++;}
                            findings.Add(JsonConvert.SerializeObject(new object[]{cut?"cut":spill>2?"spill":"small",name,path,text,control,active,code,fs,Math.Round(spill,2),lines,Math.Round(rect.width,1),Math.Round(rect.height,1),val}));
                        }
                        if(!active||ink.width<=0)continue;
                        var box=World(ink,t.transform);
                        foreach(var b in boxes[i])
                        {
                            if(!b.Bounds.Overlaps(box))continue;
                            float dx=Math.Min(b.Bounds.xMax,box.xMax)-Math.Max(b.Bounds.xMin,box.xMin);
                            float dy=Math.Min(b.Bounds.yMax,box.yMax)-Math.Max(b.Bounds.yMin,box.yMin);
                            if(dx<=2||dy<=2||dx*dy<.08f*Math.Min(b.Bounds.width*b.Bounds.height,box.width*box.height))continue;
                            overlaps++;
                            findings.Add(JsonConvert.SerializeObject(new object[]{"overlap",name,path,text,control,true,code,b.Path,b.Text.text,Math.Round(dx,1),Math.Round(dy,1)}));
                        }
                        boxes[i].Add(new Footprint{Text=t,Bounds=box,Path=path});
                    }
                }
            }
            var result=new{start,files=paths.Length,count,controls,deferred,empty,visible,clips,buttons,overlaps,small};
            File.WriteAllLines(Path.Combine(dir,pass+"-"+start+".jsonl"),findings,new System.Text.UTF8Encoding(false));
            return JsonConvert.SerializeObject(result);
        }
    }
}
