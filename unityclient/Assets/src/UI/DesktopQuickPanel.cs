#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.UI
{
    // World-space canvas on the same transparent-window renderer as the desktop characters.
    internal sealed class DesktopQuickPanel : IDisposable
    {
        readonly DesktopWindow window;
        readonly DesktopProjection projection;
        readonly RectTransform root;
        readonly DesktopPointer pointer;
        readonly List<(string label, Action action, bool selected)> choices=new List<(string,Action,bool)>();
        readonly Text heading,summary,report,counter;
        readonly GameObject home,options;
        readonly Button[] slots=new Button[6];
        readonly Button prev,next;
        Button hover;
        string[] lines;
        int index;
        bool dirty;
        public bool Open => projection.Active;

        public DesktopQuickPanel(Transform layout,IntPtr player,EventSystem input)
        {
            root=(RectTransform)layout.Find("QuickPanel");
            pointer=new DesktopPointer(root,input);
            heading=root.Find("Heading").GetComponent<Text>();
            summary=root.Find("Summary").GetComponent<Text>();
            home=root.Find("Home").gameObject;
            options=root.Find("Options").gameObject;
            report=options.transform.Find("Report").GetComponent<Text>();
            counter=options.transform.Find("Counter").GetComponent<Text>();
            for(int i=0;i<slots.Length;i++)slots[i]=Find("Options/Option"+i);
            prev=Find("Options/Prev");
            next=Find("Options/Next");
            Bind(Find("Close"),Close);
            Bind(prev,()=>Turn(-1));
            Bind(next,()=>Turn(1));
            projection=new DesktopProjection(root,3);
            window=new DesktopWindow(DesktopWindow.View.QuickPanel,player);
        }

        Button Find(string path)=>root.Find(path).GetComponent<Button>();
        static void Bind(Button button,Action click,string label=null)
        {
            button.onClick.RemoveAllListeners();
            button.interactable=click!=null;
            if(click!=null)button.onClick.AddListener(click.Invoke);
            if(label!=null)button.transform.Find("Label").GetComponent<Text>().text=label;
        }

        public void Shortcut(string name,Action action,string label=null)
        {
            var b=Find(name);
            b.gameObject.SetActive(action!=null);
            Bind(b,action,label);
        }

        public void Begin(string title,string description,bool privacy,Action back=null)
        {
            if(!Open)
            {
                window.PlaceByPointer(Mathf.RoundToInt(root.rect.width),Mathf.RoundToInt(root.rect.height));
                projection.Show(true);
            }
            window.Configure(false,true,privacy);
            Hover(null);
            heading.text=title;
            summary.text=description;
            home.SetActive(back==null);
            options.SetActive(back!=null);
            Find("Settings").gameObject.SetActive(back==null);
            Bind(Find("Options/Back"),back);
            choices.Clear();
            lines=null;
            index=0;
            dirty=true;
        }

        public void Add(string label,Action action,bool selected=false)=>choices.Add((label,action,selected));
        public void Report(string text)=>lines=text.Split('\n');

        public void Finish()
        {
            if(!options.activeSelf)return;
            int count=lines==null?(choices.Count+slots.Length-1)/slots.Length:(lines.Length+3)/4;
            index=Mathf.Clamp(index,0,Math.Max(0,count-1));
            report.gameObject.SetActive(lines!=null);
            if(lines!=null)report.text=string.Join("\n",lines,index*4,Math.Min(4,lines.Length-index*4));
            for(int i=0;i<slots.Length;i++)
            {
                int n=lines==null?index*slots.Length+i:i-4;
                var b=slots[i];
                b.gameObject.SetActive(n>=0 && n<choices.Count);
                if(!b.gameObject.activeSelf)continue;
                var item=choices[n];
                Bind(b,item.action,item.label);
                b.image.color=item.selected?new Color(.65f,1,.8f):Color.white;
            }
            prev.gameObject.SetActive(count>1);
            next.gameObject.SetActive(count>1);
            prev.interactable=index>0;
            next.interactable=index+1<count;
            counter.text=count>1?$"{index+1} / {count}":"";
            dirty=true;
        }

        void Turn(int delta)
        {
            Hover(null);
            index+=delta;
            Finish();
        }

        void Hover(Button target)
        {
            if(hover==target)return;
            pointer.Hover(hover,target);
            hover=target;
            dirty=true;
        }

        public void Tick()
        {
            if(!Open)return;
            var cmd=window.Poll();
            if(cmd==DesktopWindow.Command.Restore){Close();return;}
            if(cmd==DesktopWindow.Command.ZoomIn && prev.isActiveAndEnabled && prev.interactable)Turn(-1);
            if(cmd==DesktopWindow.Command.ZoomOut && next.isActiveAndEnabled && next.interactable)Turn(1);
            if(cmd==DesktopWindow.Command.Click)
            {
                var b=pointer.Hit(window.TakeTap());
                if(b)
                {
                    pointer.Click(b);
                    dirty=true;
                    if(!Open)return;
                }
            }
            if(window.Shown)
            {
                var pos=window.Pointer(out bool outside);
                if(outside){Close();return;}
                Hover(pointer.Hit(pos));
            }
            if(!dirty)return;
            Canvas.ForceUpdateCanvases();
            projection.Draw(window,1,255);
            window.Visible(true);
            dirty=false;
        }

        public void Close()
        {
            if(!Open)return;
            Hover(null);
            window.Visible(false);
            projection.Show(false);
        }

        public void Dispose()
        {
            Close();
            window.Dispose();
            projection.Dispose();
        }
    }
}
#endif
