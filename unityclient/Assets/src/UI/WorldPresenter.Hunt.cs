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
            Write("Reason",string.Join("、",data.Reasons)+"，本次刷取已停止");
            Write("Value0",data.Routes+" 次");
            Write("Value1",data.Stored+" 件");
            Write("Value2",data.Salvaged+" 件");
            Write("Value3",data.Converted+" 件");
            int index=0;
            var list=data.Found.Where(x=>bag.TryGet(x.Uid,out var item) && item.FormationPosition==0 &&
                item.PendingSlot==0 && item.Lines.Any(line=>line.Id==data.Affix)).ToArray();
            void Refresh()
            {
                huntView.Find("Empty").gameObject.SetActive(list.Length==0);
                huntView.Find("Match").gameObject.SetActive(list.Length>0);
                huntView.Find("Next").gameObject.SetActive(list.Length>0);
                if(list.Length==0)return;
                var drop=list[index];
                var compareButton=huntView.Find("Match/Compare").GetComponent<Button>();
                compareButton.interactable=false;
                if(!bag.TryGet(drop.Uid,out var item))return;
                var line=item.Lines.FirstOrDefault(x=>x.Id==data.Affix);
                compareButton.interactable=item.FormationPosition==0 && item.PendingSlot==0 && line.Id==data.Affix;
                var gear=item.Definition;
                var match=huntView.Find("Match");
                LootView.Picture(match.Find("Gear"),resources.LoadEquipmentIcon(gear.Picture),gear.Quality,resources);
                int quality=equipmentCatalog.AffixQuality(data.Affix);
                LootView.Picture(match.Find("Frame"),lootPanel.GetComponent<EquipmentAffixIcons>().Get(data.Affix),quality,resources);
                Write("Match/Name",gear.Name,ItemQualityVisual.NameColor(gear.Quality));
                Write("Match/Stat",HeroEquipmentPresenter.AttributeName(item.BaseAttributeType)+"  +"+item.BaseAttributeValue);
                Write("Match/Line",line.Name+" · "+line.Tier+"阶",ItemQualityVisual.NameColor(quality));
                Write("Match/Origin",$"第 {(drop.Stage-1)%10+1} 关获得");
                Write("Next/Page",$"{index+1} / {list.Length}"+(list.Length>1?"    下一件":""));
                Bind("Match/Compare",()=>compare(drop.Uid));
            }
            Bind("Next",()=>{if(list.Length>0){index=(index+1)%list.Length;Refresh();}});
            Bind("Stay",()=>CloseHunt());
            Bind("Close",()=>CloseHunt());
            Bind("Return",()=>CloseHunt(true));
            refreshHunt=Refresh;
            Refresh();
        }
    }
}
