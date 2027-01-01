#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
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
        readonly RectTransform root,frame,closeRect;
        readonly Vector3 optionsOrigin;
        readonly Vector2 campaignFrameSize,campaignFramePosition,campaignClosePosition;
        readonly bool campaignSummary;
        readonly Vector3[] corners=new Vector3[4];
        readonly DesktopPointer pointer;
        readonly List<(string label, Action action, bool selected)> choices=new List<(string,Action,bool)>();
        readonly Text heading,summary,report,counter;
        readonly GameObject home,options;
        const int MaxOptions=10;
        readonly Button[] slots=new Button[MaxOptions];
        readonly Vector2[] slotPositions=new Vector2[MaxOptions];
        readonly Button prev,next;
        readonly Toggle challenge,advance;
        readonly Button rewardPrev,rewardNext,speed;
        readonly Text speedLabel;
        DesktopSession campaignSession;
        int shownSpeed;
        readonly Transform campaign;
        WorldStore campaignWorld;
        WorldPresenter campaignPresenter,reportPresenter;
        const int LootColumns=4, LootRows=2;
        const float LootGap=8f;
        readonly RectTransform lootView,lootThumb,lootTemplate;
        float lootOffset,lootLimit;
        float displayScale=1f;
        int lastBattleTop;
        int firstLootRow=-1;
        readonly List<RectTransform> lootCells=new List<RectTransform>();
        (RewardRecord item,ulong amount)[] loot;
        int rewardPage;
        bool campaignDirty,showChallengeHint;
        float speedHintUntil;
        Button hover;
        int index,pageSize;
        bool dirty;
        public bool Open => projection.Active;

        public DesktopQuickPanel(Transform layout,IntPtr player,EventSystem input)
        {
            root=(RectTransform)layout.Find("QuickPanel");
            pointer=new DesktopPointer(root,input);
            heading=root.Find("Heading").GetComponent<Text>();
            summary=root.Find("Summary").GetComponent<Text>();
            frame=(RectTransform)root.Find("Frame");
            closeRect=(RectTransform)root.Find("Close");
            campaignFrameSize=frame.sizeDelta;
            campaignFramePosition=frame.anchoredPosition;
            campaignClosePosition=closeRect.anchoredPosition;
            campaignSummary=summary.gameObject.activeSelf;
            home=root.Find("Home").gameObject;
            options=root.Find("Options").gameObject;
            optionsOrigin=options.transform.localPosition;
            campaign=root.Find("Campaign");
            challenge=campaign.Find("AutoChallenge").GetComponent<Toggle>();
            advance=campaign.Find("AutoNext").GetComponent<Toggle>();
            speed=Find("Campaign/Speed");
            speedLabel=speed.transform.Find("Label").GetComponent<Text>();
            rewardPrev=Find("Campaign/Previous");
            rewardNext=Find("Campaign/Next");
            Bind(rewardPrev,()=>{rewardPage--;RefreshCampaign();});
            Bind(rewardNext,()=>{rewardPage++;RefreshCampaign();});
            report=options.transform.Find("Report").GetComponent<Text>();
            lootView=(RectTransform)report.transform.Find("LootViewport");
            lootThumb=(RectTransform)lootView.Find("ScrollThumb");
            lootTemplate=(RectTransform)campaign.Find("Rewards").GetChild(0);
            counter=options.transform.Find("Counter").GetComponent<Text>();
            for(int i=0;i<slots.Length;i++)
            {
                slots[i]=Find("Options/Option"+i);
                slotPositions[i]=((RectTransform)slots[i].transform).anchoredPosition;
            }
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

        public void Begin(DesktopSession.Page page,string title,string description,bool privacy)
        {
            if(!Open)projection.Show(true);
            window.Configure(false,true,privacy);
            Hover(null);
            heading.text=title;
            summary.text=description;
            bool campaignPage=page==DesktopSession.Page.Battle;
            home.SetActive(page==DesktopSession.Page.Home);
            options.SetActive(!home.activeSelf && !campaignPage);
            summary.gameObject.SetActive(campaignPage?campaignSummary:!string.IsNullOrEmpty(description));
            if(options.activeSelf)
                options.transform.localPosition=optionsOrigin+(summary.gameObject.activeSelf?Vector3.zero:Vector3.up*summary.rectTransform.rect.height);
            ClearCampaign();
            choices.Clear();
            pageSize=page==DesktopSession.Page.Quality?slots.Length:6;
            report.gameObject.SetActive(false);
            reportPresenter=null;
            loot=null;
            lootOffset=lootLimit=0;
            window.ScrollArea=default;
            index=0;
            dirty=true;
        }

        public void Add(string label,Action action,bool selected=false)=>choices.Add((label,action,selected));
        void ClearCampaign()
        {
            if(campaignWorld!=null)campaignWorld.Changed-=RefreshCampaign;
            campaignWorld=null;
            campaignSession=null;
            speedHintUntil=0;
            campaignPresenter=null;
            campaign.gameObject.SetActive(false);
            challenge.onValueChanged.RemoveAllListeners();
            advance.onValueChanged.RemoveAllListeners();
        }

        public void Campaign(DesktopSession session,WorldPresenter presenter,Action fight,Action<bool> start,
            Action<bool> nextChapter)
        {
            campaign.gameObject.SetActive(true);
            campaignSession=session;
            shownSpeed=0;
            Bind(speed,()=>session.Request(DesktopSession.Route.Speed));
            Bind(Find("Campaign/SpeedPrevious"),()=>session.Request(DesktopSession.Route.Speed,1));
            Bind(Find("Campaign/SpeedNext"),()=>session.Request(DesktopSession.Route.Speed));
            Bind(Find("Campaign/History"),()=>session.Request(DesktopSession.Route.History));
            Bind(Find("Campaign/Statistics"),()=>session.Request(DesktopSession.Route.Statistics));
            Bind(Find("Campaign/Formation"),()=>session.Request(DesktopSession.Route.Formation));
            campaignPresenter=presenter;
            campaignWorld=session.World;
            campaignWorld.Changed+=RefreshCampaign;
            bool lesson=session.GuidingBattle;
            showChallengeHint=session.ShowChallengeHint;
            SyncCampaignControls();
            challenge.interactable=advance.interactable=lesson || session.CanStart || session.Busy;
            challenge.transform.Find("Finger").gameObject.SetActive(showChallengeHint);
            challenge.onValueChanged.AddListener(on=>start(on));
            advance.onValueChanged.AddListener(on=>nextChapter(on));
            var main=Find("Campaign/Fight");
            Bind(main,fight,GameLanguage.ById(session.CanResumeResult?"TXT_008383":
                session.Busy?"TXT_008079":"TXT_016238"));
            main.interactable=lesson || session.CanStart || session.Busy || session.CanResumeResult;
            rewardPage=0;
            RefreshCampaign();
        }

        internal void SpeedHint(string message)
        {
            if(campaignSession==null)return;
            heading.text=message;
            speedHintUntil=Time.unscaledTime+3f;
            dirty=true;
        }

        void SyncCampaignControls()
        {
            var session=campaignSession;
            if(showChallengeHint && !session.ShowChallengeHint)
            {
                showChallengeHint=false;
                challenge.transform.Find("Finger").gameObject.SetActive(false);
                RefreshCampaign();
            }
            if(speedHintUntil>0 && Time.unscaledTime>=speedHintUntil)
            {
                speedHintUntil=0;
                RefreshCampaign();
            }
            bool retry=!session.GuidingBattle && session.Retry;
            if(challenge.isOn!=retry || advance.isOn!=session.AutoNext)
            {
                challenge.SetIsOnWithoutNotify(retry);
                advance.SetIsOnWithoutNotify(session.AutoNext);
                dirty=true;
            }
            if(shownSpeed==session.SpeedMultiplier)return;
            shownSpeed=session.SpeedMultiplier;
            speedLabel.text=GameLanguage.Translate("速度")+" ×"+shownSpeed;
            dirty=true;
        }

        void RefreshCampaign() => dirty=campaignDirty=true;

        void DrawCampaign()
        {
            campaignDirty=false;
            var world=campaignWorld;
            var chapter=world.SelectedChapterId;
            bool ready=world.StageCount>0 && chapter!=0;
            if(!ready)chapter=world.CurrentChapterId;
            string chapterName=ready?world.SelectedChapterName:world.Chapters.FirstOrDefault(c=>c.Id==chapter)?.Name;
            if(speedHintUntil==0)heading.text=GameLanguage.ById("TXT_007016")+(string.IsNullOrEmpty(chapterName)?"":$" · {chapter%1000} {GameLanguage.Translate(chapterName)}");
            if(!showChallengeHint && ready && world.SelectedStage!=null)
            {
                int step=1;
                foreach(var row in world.Stages){if(row.Id==world.SelectedStageId)break;step++;}
                summary.text=$"{Math.Min(step,world.StageCount)}/{world.StageCount}  {GameLanguage.Translate(world.SelectedStage.Name)}";
            }
            var items=campaignPresenter.ChapterRewardPreview();
            var cells=campaign.Find("Rewards");
            int pages=Math.Max(1,(items.Count+cells.childCount-1)/cells.childCount);
            rewardPage=Mathf.Clamp(rewardPage,0,pages-1);
            campaign.Find("RewardsLabel").GetComponent<Text>().text=GameLanguage.ById("TXT_013319")+
                (pages>1?$"  {rewardPage+1}/{pages}":"");
            campaign.Find("Empty").GetComponent<Text>().text=!ready?GameLanguage.ById("TXT_002976"):
                items.Count==0?GameLanguage.ById("TXT_007532"):string.Empty;
            for(int i=0;i<cells.childCount;i++)
            {
                var cell=cells.GetChild(i);
                int n=rewardPage*cells.childCount+i;
                if(n<items.Count)campaignPresenter.ApplyRewardRow(cell,items[n]);
                else cell.gameObject.SetActive(false);
            }
            rewardPrev.gameObject.SetActive(rewardPage>0);
            rewardNext.gameObject.SetActive(rewardPage+1<pages);
        }

        public void Report(string text,WorldPresenter presenter,(RewardRecord item,ulong amount)[] rewards)
        {
            reportPresenter=presenter;
            loot=rewards;
            report.gameObject.SetActive(true);
            report.text=text;
            report.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,Mathf.Ceil(report.preferredHeight));
        }

        // Project only the visible rows and the partial row during a drag.
        float DrawLoot()
        {
            int rows=(loot.Length+LootColumns-1)/LootColumns;
            int shown=Math.Min(rows,LootRows);
            float stride=lootTemplate.rect.height+LootGap;
            lootView.gameObject.SetActive(shown>0);
            lootLimit=(rows-shown)*stride;
            lootOffset=Mathf.Clamp(lootOffset,0,lootLimit);
            if(shown>0)
            {
                float height=shown*stride-LootGap;
                lootView.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height);
                lootThumb.gameObject.SetActive(lootLimit>0);
                if(lootLimit>0)
                    lootThumb.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                        Mathf.Max(16f,height*height/(height+lootLimit)));
                firstLootRow=-1;
                PositionLoot();
            }
            return report.rectTransform.rect.height+shown*stride+10f;
        }

        void PositionLoot()
        {
            var stride=lootTemplate.rect.size+Vector2.one*LootGap;
            int first=Mathf.FloorToInt(lootOffset/stride.y);
            int start=first*LootColumns;
            int count=Math.Min((LootRows+1)*LootColumns,loot.Length-start);
            while(lootCells.Count<count)
            {
                var cell=UnityEngine.Object.Instantiate(lootTemplate,lootView,false);
                cell.anchorMin=cell.anchorMax=cell.pivot=new Vector2(.5f,1f);
                lootCells.Add(cell);
            }
            for(int i=0;i<lootCells.Count;i++)
            {
                var cell=lootCells[i];
                if(i>=count){cell.gameObject.SetActive(false);continue;}
                int row=first+i/LootColumns;
                int columns=Math.Min(LootColumns,loot.Length-row*LootColumns);
                cell.anchoredPosition=new Vector2((i%LootColumns-(columns-1)*.5f)*stride.x,lootOffset-row*stride.y);
                if(first==firstLootRow)continue;
                var entry=loot[start+i];
                reportPresenter.ApplyRewardRow(cell,entry.item,entry.amount);
            }
            firstLootRow=first;
            if(lootLimit>0)
            {
                var p=lootThumb.anchoredPosition;
                p.y=-(lootView.rect.height-lootThumb.rect.height)*lootOffset/lootLimit;
                lootThumb.anchoredPosition=p;
            }
        }

        void ScrollLoot(DesktopWindow.Command cmd)
        {
            float delta=window.TakeScrollPixels()/displayScale;
            if(lootLimit<=0)return;
            float step=lootTemplate.rect.height+LootGap;
            if(cmd==DesktopWindow.Command.ZoomIn)delta-=step;
            if(cmd==DesktopWindow.Command.ZoomOut)delta+=step;
            float target=Mathf.Clamp(lootOffset+delta,0,lootLimit);
            if(target==lootOffset)return;
            lootOffset=target;
            PositionLoot();
            dirty=true;
        }

        void UpdateScrollArea()
        {
            if(lootLimit<=0){window.ScrollArea=default;return;}
            var cam=root.GetComponent<Canvas>().worldCamera;
            var min=RectTransformUtility.WorldToScreenPoint(cam,lootView.TransformPoint(lootView.rect.min));
            var max=RectTransformUtility.WorldToScreenPoint(cam,lootView.TransformPoint(lootView.rect.max));
            window.ScrollArea=new RectInt(Mathf.RoundToInt(min.x),window.Height-Mathf.RoundToInt(max.y),
                Mathf.RoundToInt(max.x-min.x),Mathf.RoundToInt(max.y-min.y));
        }

        // The campaign is laid out in the prefab. Other pages share this scroll
        // but have a different number of rows, including the optional report.
        void FitPage()
        {
            frame.sizeDelta=campaignFrameSize;
            frame.anchoredPosition=campaignFramePosition;
            closeRect.anchoredPosition=campaignClosePosition;
            if(!campaign.gameObject.activeSelf)
            {
                // The scroll's rolled sides and end caps are outside its writing area.
                const float side=60f, bottom=36f, gap=10f, minHeight=300f;
                float top=root.rect.yMax;
                float extent=heading.rectTransform.rect.width*.5f;
                float low=top;
                void Include(RectTransform rect)
                {
                    if(!rect.gameObject.activeSelf)return;
                    rect.GetWorldCorners(corners);
                    foreach(var corner in corners)
                    {
                        var local=root.InverseTransformPoint(corner);
                        extent=Mathf.Max(extent,Mathf.Abs(local.x));
                        low=Mathf.Min(low,local.y);
                    }
                }
                if(summary.gameObject.activeSelf)
                {
                    extent=Mathf.Max(extent,Mathf.Min(summary.preferredWidth,summary.rectTransform.rect.width)*.5f);
                    low=summary.rectTransform.localPosition.y+summary.rectTransform.rect.yMin;
                }
                if(home.activeSelf)
                {
                    foreach(RectTransform button in home.transform)Include(button);
                }
                else
                {
                    foreach(var slot in slots)Include((RectTransform)slot.transform);
                    Include(report.rectTransform);
                    if(counter.gameObject.activeSelf)
                    {
                        var previous=(RectTransform)prev.transform;
                        float row=low-gap-previous.rect.yMax-options.transform.localPosition.y;
                        void Footer(RectTransform rect)
                        {
                            var p=rect.localPosition;
                            p.y=row;
                            rect.localPosition=p;
                            Include(rect);
                        }
                        Footer(previous);
                        Footer((RectTransform)next.transform);
                        Footer(counter.rectTransform);
                    }
                }
                float halfWidth=Mathf.Ceil(extent+side);
                float height=Mathf.Max(minHeight,Mathf.Ceil(top-low+bottom));
                float extra=halfWidth-frame.rect.width*.5f;
                frame.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,halfWidth*2);
                frame.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,height);
                frame.localPosition=new Vector3(0,top-height*.5f,frame.localPosition.z);
                closeRect.anchoredPosition=campaignClosePosition+Vector2.right*extra;
            }
            projection.FitPanel(frame);
            if(!window.Shown)window.PlaceByPointer(projection.Width,projection.Height);
        }

        public void Finish()
        {
            if(!options.activeSelf){FitPage();return;}
            int count=(choices.Count+pageSize-1)/pageSize;
            index=Mathf.Clamp(index,0,Math.Max(0,count-1));
            int start=index*pageSize;
            int visible=Math.Min(pageSize,choices.Count-start);
            float offset=loot!=null?DrawLoot():0f;
            for(int i=0;i<slots.Length;i++)
            {
                var b=slots[i];
                b.gameObject.SetActive(i<visible);
                if(i>=visible)continue;
                var pos=slotPositions[i];
                if(visible==1)pos.x=0;
                pos.y-=offset;
                ((RectTransform)b.transform).anchoredPosition=pos;
                var item=choices[start+i];
                Bind(b,item.action,item.label);
                b.image.color=item.selected?new Color(.65f,1,.8f):Color.white;
            }
            prev.gameObject.SetActive(count>1);
            next.gameObject.SetActive(count>1);
            prev.interactable=index>0;
            next.interactable=index+1<count;
            counter.gameObject.SetActive(count>1);
            counter.text=count>1?$"{index+1} / {count}":"";
            FitPage();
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

        public void Tick(DesktopWindow actors)
        {
            if(!Open)return;
            var cmd=window.Poll();
            if(cmd==DesktopWindow.Command.Restore){Close();return;}
            ScrollLoot(cmd);
            if(cmd==DesktopWindow.Command.ZoomIn && prev.isActiveAndEnabled && prev.interactable)Turn(-1);
            if(cmd==DesktopWindow.Command.ZoomOut && next.isActiveAndEnabled && next.interactable)Turn(1);
            if(cmd==DesktopWindow.Command.Click)
            {
                var b=pointer.HitControl(window.TakeTap());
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
                if(outside && !window.ScrollHeld){Close();return;}
                Hover(pointer.Hit(pos));
            }
            if(campaignSession!=null)SyncCampaignControls();
            int battleTop=actors.Shown?actors.Y:int.MaxValue;
            if(!dirty && battleTop==lastBattleTop)return;
            lastBattleTop=battleTop;
            if(campaignWorld!=null && campaignDirty)DrawCampaign();
            displayScale=window.FitAboveBattle(actors,projection.Width,projection.Height);
            Canvas.ForceUpdateCanvases();
            projection.Draw(window,displayScale,255);
            UpdateScrollArea();
            window.Visible(true);
            dirty=false;
        }

        public void Close()
        {
            if(!Open)return;
            Hover(null);
            ClearCampaign();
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
