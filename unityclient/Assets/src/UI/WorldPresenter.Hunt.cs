using System;
using System.Linq;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.UI
{
    public sealed partial class WorldPresenter
    {
        Transform huntView;
        Action<bool> finishHunt;
        Action refreshHunt;
        bool ShowingHunt=>huntView && huntView.gameObject.activeSelf;
        public bool CloseHunt(bool returnToOrigin=false)
        {
            if(!huntView || !huntView.gameObject.activeInHierarchy)return false;
            huntView.gameObject.SetActive(false);
            SetActive(worldView,"ChapterNavigation",showChapters);
            var close=finishHunt;
            refreshHunt=null;
            finishHunt=null;
            close?.Invoke(returnToOrigin);
            return true;
        }

        public void ShowHunt(ChapterHunt data,HeroEquipmentStore bag,Action<uint> compare,Action<bool> finish)
        {
            huntView=mapView.GameObject.transform.Find("FarmResult");
            finishHunt=finish;
            SetActive(worldView,"ChapterNavigation",false);
            huntView.gameObject.SetActive(true);
            void Write(string path,string value,Color? color=null)
            {
                var text=huntView.Find(path).GetComponent<Text>();
                text.text=value;
                if(color.HasValue)text.color=color.Value;
            }
            void Bind(string path,Action onClick)
            {
                var b=huntView.Find(path).GetComponent<Button>();
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(()=>onClick());
            }
            string title=WorldVisualCatalog.TryGetChapter(data.Chapter,out var def)?def.Name:store.SelectedChapterName;
            Write("Heading",$"第{data.Chapter%1000}章    {title}");
            var jade=new Color32(54,117,79,255);
            string reason=string.Join("、",data.Reasons);
            if(data.Others.Count>0 && !reason.Contains(data.Progress))reason+="，命中 "+data.Progress;
            Write("Reason",reason+"，本次刷取已停止",data.Hits.Count>0?jade:new Color32(134,103,76,255));
            Write("Value0",data.Routes+" 次");
            Write("Value1",data.Stored+" 件");
            Write("Value2",data.Salvaged+" 件");
            Write("Value3",data.Converted+" 件");
            int index=0;
            void Refresh()
            {
                var list=data.Found.Where(x=>bag.TryGet(x.Uid,out var live) && data.Matches(live)).ToArray();
                huntView.Find("Empty").gameObject.SetActive(list.Length==0);
                huntView.Find("Match").gameObject.SetActive(list.Length>0);
                huntView.Find("Page").gameObject.SetActive(list.Length>0);
                huntView.Find("Previous").gameObject.SetActive(list.Length>1);
                huntView.Find("Next").gameObject.SetActive(list.Length>1);
                if(list.Length==0)return;
                index=Math.Min(index,list.Length-1);
                Bind("Previous",()=>{index=(index+list.Length-1)%list.Length;Refresh();});
                Bind("Next",()=>{index=(index+1)%list.Length;Refresh();});
                var drop=list[index];
                var compareButton=huntView.Find("Match/Compare").GetComponent<Button>();
                compareButton.interactable=false;
                if(!bag.TryGet(drop.Uid,out var item))return;
                var line=data.Line(item);
                compareButton.interactable=line.IsValid;
                var gear=item.Definition;
                var match=huntView.Find("Match");
                LootView.Picture(match.Find("Gear"),resources.LoadEquipmentIcon(gear.Picture),gear.Quality,resources);
                int quality=equipmentCatalog.AffixQuality(line.Id);
                LootView.Picture(match.Find("Frame"),lootPanel.GetComponent<EquipmentAffixIcons>().Get(line.Id),quality,resources);
                Write("Match/Name",gear.Name,ItemQualityVisual.NameColor(gear.Quality));
                Write("Match/Stat",HeroEquipmentPresenter.AttributeName(item.BaseAttributeType)+"  +"+item.BaseAttributeValue);
                Write("Match/Line",line.Name+" · "+line.Tier+"阶",ItemQualityVisual.NameColor(quality));
                data.Highlights.TryGetValue(drop.Uid,out string tag);
                Write("Match/Origin",$"第 {(drop.Stage-1)%10+1} 关"+(string.IsNullOrEmpty(tag)?"获得":" · "+tag),jade);
                Write("Page",$"{index+1} / {list.Length}");
                Bind("Match/Compare",()=>compare(drop.Uid));
            }
            Bind("Stay",()=>CloseHunt());
            Bind("Close",()=>CloseHunt());
            Bind("Return",()=>CloseHunt(true));
            refreshHunt=Refresh;
            Refresh();
        }
    }
}
