using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using ProjectX.Data;
using ProjectX.Foundation;
using ProjectX.Network;
using ProjectX.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        JObject storyState;
        Dictionary<int,JObject> storySteps;
        JObject[] storyLines;
        UnityUiView storyDialog,storyGuide;
        StoryBubble storyBubble;
        uint storyRole; int storySession,storyShownStep,storyLineIndex;
        float storyNextRead,storyPendingUntil,storyLineStarted;
        bool storyPending,storyFinishing,storyWasWorld,storySuppressOfflineNotice;
        string storyUiSurface;
        string storyText;
        Button storyRequiredButton;
        readonly List<Button> storyRequiredClickButtons=new List<Button>();
        UnityAction storyRequiredListener;
        int storyRequiredStep;
        public int CurrentStoryStep => storyState?.Value<int>("step") ?? -1;
        public bool IsStoryDialogueOpen => storyDialog?.GameObject.activeInHierarchy==true;
        void ResetStory()
        {
            ResetCampaign();
            storyPlacementErrors.Clear();
            ClearStoryRequiredButton();
            storyAppliedLayouts.Clear();
            storySuppressOfflineNotice=false;
            storyState=null;storyRole=0;storyPending=false;storyShownStep=0;storyFinishing=false;storyUiSurface=null;storyWasWorld=false;
            storyDialog?.SetVisible(false);storyGuide?.SetVisible(false);
        }
        void TickStory()
        {
            if(services==null)return;
            if(!services.Player.IsLoaded||!services.Network.IsConnected){if(storyRole!=0)ResetStory();return;}
            if(storyRole!=services.Player.RoleId||storySession!=services.Network.SessionVersion)
            {ResetStory();storyRole=services.Player.RoleId;storySession=services.Network.SessionVersion;storyNextRead=Time.realtimeSinceStartup+0.5f;}
            if(storyState!=null){ReportStoryUiSurface();if(!storyState.Value<bool>("enabled")||CurrentStoryStep==0)return;}
            if(storyPending&&Time.realtimeSinceStartup>=storyPendingUntil){storyPending=false;storyFinishing=false;storyNextRead=Time.realtimeSinceStartup+1f;}
            // Dialogue advances only on input. A periodic read here would mark the
            // story pending and discard a click until the local response arrives.
            bool readingDialogue=IsStoryDialogueOpen && storyShownStep==CurrentStoryStep && !storyFinishing;
            if(!readingDialogue&&!storyPending&&Time.realtimeSinceStartup>=storyNextRead)RequestStory(0);
            if(storyState==null||!storyState.Value<bool>("enabled")||CurrentStoryStep==0)return;
            if(storySteps==null)LoadStoryCatalog();
            if(!storySteps.TryGetValue(CurrentStoryStep,out JObject step))return;
            // Playback flags can clear while the result, statistics or chapter
            // completion notice is still covering the world map.
            if(worldBattleInFlight||IsBattlePresentationActive||worldChapterUnlockNoticeView?.GameObject.activeInHierarchy==true)
            {
                ClearStoryRequiredButton();storyGuide?.SetVisible(false);storyDialog?.SetVisible(false);return;
            }
            bool started=storyState.Value<bool>("started");
            if(!started || step.Value<int>("force_click")!=1)ClearStoryRequiredButton();
            int expected=step.Value<int>(started?"complete_event_id":"trigger_event_id");
            GlobalEventDefinition e=services.GlobalEvents.Get(expected);
            bool atMain=mainView?.GameObject.activeInHierarchy==true&&services.UiStack.Current==mainView;
            if(!storyPending&&((e.Type==1002&&atMain)||(e.Type==1003&&e.Parameter1==22&&IsJingJieOpen)))
            {RequestStory(1,expected);return;}
            if(!started){ShowStoryGuide(step);return;}
            if(SecondLesson) { storyGuide?.SetVisible(false); return; }
            // Reloading a save restores the main screen, not the nested page whose
            // button is required. Point back to its entry without completing the step.
            // The companion dialogue is anchored to the realm page even though
            // it has no forced click. On reload the player starts on the main page.
            bool realmDialogue=step.Value<int>("dialogid")>0
                && step.Value<string>("parent_node")?.StartsWith("JingjieLayer/",StringComparison.Ordinal)==true;
            if(atMain && (step.Value<int>("force_click")==1 || realmDialogue))
            {
                int action=step.Value<int>("action_type");
                if(action==5)
                {
                    // On a restored save the map's close button does not exist yet.
                    var worldEntry=storySteps.Values.FirstOrDefault(s=>s.Value<int>("action_type")==2);
                    if(worldEntry!=null){ShowStoryGuide(worldEntry);return;}
                }
                int page=(realmDialogue || action==9 || action==10)?22:action==6?1030:0;
                if(page!=0)
                {
                    var entryStep=storySteps.Values.FirstOrDefault(s=>s.Value<int>("action_type")==1
                        && s.Value<int>("action_id")==page);
                    if(entryStep!=null){ShowStoryGuide(entryStep);return;}
                }
            }
            if(step.Value<int>("action_type")==7 && worldMapView?.GameObject.activeInHierarchy!=true && storySteps.TryGetValue(step.Value<int>("pre_id"),out JObject entry))
            {ShowStoryGuide(entry);return;}
            if(step.Value<int>("dialogid")>0)
            {
                if(worldBattleInFlight||worldBattlePlaybackCoroutine!=null||worldBattleRuntime.PendingResult)return;
                if(storyShownStep!=CurrentStoryStep||storyDialog==null||!storyDialog.IsAlive)BeginStoryDialogue(step);
                if(storyLines==null||storyLineIndex<0||storyLineIndex>=storyLines.Length)return;
                PlaceStoryView(storyDialog,storyLines[storyLineIndex],false);
                TickStoryText();
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
                // Only the floating role needs a bubble. Feature windows keep the original
                // full portrait, nameplate and bottom dialogue bar, just like normal play.
                if(DesktopActive && atMain && IsStoryDialogueOpen)
                {
                    var face=storyDialog.FindNode("DialogUI/NPC").GetComponent<Image>();
                    desktop.Story.Dialogue(storyText,storyDialog.FindNode("DialogUI/Content").GetComponent<Text>().text,
                        face.gameObject.activeSelf?face.sprite:null,NextStoryLine);
                }
#endif
                return;
            }
            storyDialog?.SetVisible(false);ShowStoryGuide(step);
        }
        void ReportStoryUiSurface()
        {
            bool main=mainView?.GameObject.activeInHierarchy==true&&services.UiStack.Current==mainView;
            bool world=worldView?.GameObject.activeInHierarchy==true||worldMapView?.GameObject.activeInHierarchy==true;
            if(world)storyWasWorld=true;
            string surface=main?"main":IsJingJieOpen?"realm":IsHeroOpen?"hero":"";
            if(surface==storyUiSurface)return;
            storyUiSurface=surface;if(surface.Length==0)return;
            int type=surface=="main"?1002:1003,parameter=surface=="realm"?22:surface=="hero"?1030:storyWasWorld?2:0;
            if(main&&storyState.Value<bool>("enabled")&&CurrentStoryStep>0)
            {
                if(storySteps==null)LoadStoryCatalog();
                var step=storySteps[CurrentStoryStep];var e=services.GlobalEvents.Get(step.Value<int>(storyState.Value<bool>("started")?"complete_event_id":"trigger_event_id"));
                if(e.Type==1002&&step.Value<int>("pre_id")==0)parameter=1;
            }
            if(main)storyWasWorld=false;
            var packet=LegacyTcpMessage.New();packet.WriteWord(328);packet.WriteByte(2);packet.WriteString(new JObject{["type"]=type,["parameter"]=parameter}.ToString(Newtonsoft.Json.Formatting.None));
            services.Network.Send(packet);
        }
        void LoadStoryCatalog()
        {
            var a=ResourceLoader.Load<TextAsset>("ProjectXData/Configs/story_event");
            storySteps=JArray.Parse(a.text).Cast<JObject>().ToDictionary(x=>x.Value<int>("id"));
        }
        void RequestStory(int op,int eventId=0)
        {
            if(storyPending||!services.Network.IsConnected)return;
            var payload=new JObject{["step"]=CurrentStoryStep,["revision"]=storyState?.Value<int>("revision")??0,["event_id"]=eventId};
            var packet=LegacyTcpMessage.New();packet.WriteWord(328);packet.WriteByte((byte)op);packet.WriteString(payload.ToString(Newtonsoft.Json.Formatting.None));
            storyPending=true;storyPendingUntil=Time.realtimeSinceStartup+8;storyNextRead=Time.realtimeSinceStartup+1;
            try{services.Network.Send(packet);}catch{storyPending=false;throw;}
        }
        void ApplyStoryPacket(LegacyTcpMessage packet)
        {
            byte kind=packet.ReadByte();
            if(kind==129){ApplyUiVisitAck(JObject.Parse(packet.ReadString()));return;}
            if(kind!=128)throw new InvalidOperationException("剧情回包版本错误");
            var next=JObject.Parse(packet.ReadString());
            if(storyRole!=services.Player.RoleId||storySession!=services.Network.SessionVersion)return;
            storyPending=false;storyNextRead=Time.realtimeSinceStartup+1f;
            int old=CurrentStoryStep;storyState=next;
            string error=next.Value<string>("error");
            if(!string.IsNullOrEmpty(error)){storyFinishing=false;ShowToast(error,4);storyNextRead=Time.realtimeSinceStartup+3;}
            if(CurrentStoryStep!=old)
            {
                nextCampaignCheck=0;
                ClearStoryRequiredButton();
                storyFinishing=false;storyDialog?.SetVisible(false);storyGuide?.SetVisible(false);storyShownStep=0;
                // Refresh authoritative hero/formation data without navigating away.
                InvokeLuaOrFail(onHeroRedDotRefresh,"Story.HeroSnapshot");
            }
            if(!next.Value<bool>("enabled")||CurrentStoryStep==0){storyGuide?.SetVisible(false);storyDialog?.SetVisible(false);}
        }
        UnityUiView StoryView(ref UnityUiView view,string key)
        {
            if(view==null||!view.IsAlive)
            {
                var prefab=ResourceLoader.Load<GameObject>(key);
                if(prefab==null)throw new InvalidOperationException("剧情预制体缺失："+key);
                // BindControls and localization inspect the root name during UnityUiView construction.
                var instance=Instantiate(prefab,GetDynamicUiRoot(),false);
                instance.name=prefab.name;
                view=new UnityUiView(instance);
                // These two buttons contain the entire portrait and dialogue. Keep
                // their authored scale on pointer down/up, including the last line.
                var surface = view.FindNode(key == "UI/StoryDialog" ? "DialogUI" : "GuideBg");
                if (surface != null && surface.TryGetComponent<Button>(out var tapArea))
                    UiButtonPressFeedback.Ensure(tapArea).enabled = false;
                // Story guidance and dialogue always render above ordinary UI,
                // even when their configured anchor belongs to a nested panel.
                ConfigureStoryOverlay(view.GameObject);
                if(key=="UI/StoryGuide")
                {
                    storyBubble=new StoryBubble(view.GameObject.transform);
                    view.SetVisible(false);
                }
            }
            return view;
        }
        static void ConfigureStoryOverlay(GameObject obj)
        {
            var canvas=obj.GetComponent<Canvas>();
            if(canvas==null)canvas=obj.AddComponent<Canvas>();
            canvas.overrideSorting=true;
            canvas.overridePixelPerfect=true;
            canvas.pixelPerfect=true;
            var sortingLayers=SortingLayer.layers;
            if(sortingLayers.Length>0)canvas.sortingLayerID=sortingLayers[sortingLayers.Length-1].id;
            canvas.sortingOrder=short.MaxValue;
            if(obj.GetComponent<GraphicRaycaster>()==null)obj.AddComponent<GraphicRaycaster>();
        }
        static void AlignStoryGuideCenter(RectTransform effect,RectTransform target)
        {
            effect.position+=target.TransformPoint(target.rect.center)-effect.TransformPoint(effect.rect.center);
        }
        // Wait for this login's story snapshot, then suppress this session's notice if dialogue takes priority.
        bool TryResolveOfflineStoryPriority(out bool suppress)
        {
            suppress=storySuppressOfflineNotice||IsStoryDialogueOpen;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            // A resumed guide cannot dismiss a modal on the hidden city canvas.
            if((DesktopActive || desktopStartupPending) && CurrentStoryStep>0 && storyState.Value<bool>("enabled"))
                suppress=true;
#endif
            if(suppress)return true;
            return services!=null&&storyRole==services.Player.RoleId
                &&storySession==services.Network.SessionVersion&&storyState!=null&&!storyPending;
        }
        void BeginStoryDialogue(JObject step)
        {
            storySuppressOfflineNotice=true;
            StoryView(ref storyDialog,"UI/StoryDialog");
            storyGuide?.SetVisible(false);
            var rows=JArray.Parse(ResourceLoader.Load<TextAsset>("ProjectXData/Configs/story_dialog").text);
            storyLines=rows.Cast<JObject>().Where(r=>r.Value<int>("dialogid")==step.Value<int>("dialogid")).OrderBy(r=>r.Value<int>("order")).ToArray();
            if(storyLines.Length==0)throw new InvalidOperationException("剧情对白为空");
            storyShownStep=CurrentStoryStep;storyLineIndex=0;storyFinishing=false;
            storyDialog.FindNode("DialogUI").GetComponent<Button>().onClick.RemoveAllListeners();
            storyDialog.FindNode("DialogUI").GetComponent<Button>().onClick.AddListener(NextStoryLine);
            var skip=storyDialog.FindNode("DialogUI/Image_1/btn_Skip").GetComponent<Button>();
            skip.onClick.RemoveAllListeners();skip.onClick.AddListener(FinishStoryDialogue);
            ShowStoryLine();
        }
        void ShowStoryLine()
        {
            var line=storyLines[storyLineIndex];storyText=GameLanguage.Translate(line.Value<string>("dialog"));storyLineStarted=Time.realtimeSinceStartup;
            var name=storyDialog.FindNode("DialogUI/bg_Name/Name").GetComponent<Text>();
            var portrait=storyDialog.FindNode("DialogUI/NPC").GetComponent<Image>();
            bool hero=line.Value<int>("actor_type")==3;
            HeroDefinition actor=default;
            if(hero&&!HeroCatalog.TryGet(line.Value<int>("actor_id"),out actor))throw new InvalidOperationException("剧情神将配置缺失");
            // Speaker names are player input except for catalog actors.
            name.text=hero?GameLanguage.Translate(actor.Name):services.Player.Name;
            var playerPortrait=storyDialog.FindNode("DialogUI/SpineAnchor").GetComponent<RoleSpinePortrait>();
            portrait.gameObject.SetActive(hero);
            playerPortrait.gameObject.SetActive(!hero);
            if(hero)portrait.sprite=services.Resources.LoadHeroBodyPortrait(actor.Picture);
            else playerPortrait.Show(mainHudPresenter?.RoleTemplate ?? RoleVisualCatalog.Current.CreationDefault.Template,
                services.Player.Sex);
            storyDialog.FindNode("DialogUI/Image_1/btn_Skip").SetActive(line.Value<int>("showskip")==1);
            storyDialog.FindNode("DialogUI/Content").GetComponent<Text>().text="";
            PlaceStoryView(storyDialog,line,false);
        }
        void TickStoryText()
        {
            if(storyFinishing||storyLines==null)return;
            int speed=storyLines[storyLineIndex].Value<int>("speed");
            int count=Math.Min(storyText.Length,(int)((Time.realtimeSinceStartup-storyLineStarted)*speed));
            storyDialog.FindNode("DialogUI/Content").GetComponent<Text>().text=storyText.Substring(0,count);
        }
        void NextStoryLine()
        {
            if(storyFinishing||storyPending)return;
            var line=storyLines[storyLineIndex];
            float elapsed=Time.realtimeSinceStartup-storyLineStarted;
            if(elapsed<storyText.Length/(float)line.Value<int>("speed"))
            {storyLineStarted=Time.realtimeSinceStartup-storyText.Length/(float)line.Value<int>("speed");TickStoryText();return;}
            if(elapsed<storyText.Length/(float)line.Value<int>("speed")+line.Value<int>("delay")/1000f)return;
            if(storyLineIndex+1<storyLines.Length){storyLineIndex++;ShowStoryLine();}
            else FinishStoryDialogue();
        }
        void FinishStoryDialogue()
        {
            if(storyFinishing||storyPending)return;
            storyFinishing=true;RequestStory(1,storySteps[CurrentStoryStep].Value<int>("complete_event_id"));
            storyDialog.FindNode("DialogUI/Content").GetComponent<Text>().text=GameLanguage.Translate("正在继续……");
        }
        readonly HashSet<string> storyPlacementErrors=new HashSet<string>();
        readonly Dictionary<UnityUiView,string> storyAppliedLayouts=new Dictionary<UnityUiView,string>();
        bool PlaceStoryView(UnityUiView view,JObject row,bool guide)
            =>PlaceStoryView(view,row,guide,out _);
        bool PlaceStoryView(UnityUiView view,JObject row,bool guide,out bool configurationChanged,bool useViewport=false)
        {
            configurationChanged=false;
            string parentPath=useViewport?"Canvas":row.Value<string>("parent_node");
            string scope=guide?"story_event "+row.Value<int>("id"):"story_dialog "+row.Value<int>("dialogid")+":"+row.Value<int>("order");
            if(string.IsNullOrWhiteSpace(parentPath))return FailStoryPlacement(view,scope,"parent_node is empty");
            Transform parent=GetDynamicUiRoot();
            if(parentPath!="Canvas")
            {
                string[] parts=parentPath.Split('/');
                var existing=services.UiAssets.FindExisting(parts[0]);
                if(existing!=null)parent=existing.transform;
                else
                {
                    var active=Resources.FindObjectsOfTypeAll<UiPrefabKey>()
                        .Where(x=>x.Key==parts[0]&&x.gameObject.scene==parent.gameObject.scene&&x.gameObject.activeInHierarchy).ToArray();
                    if(active.Length==0){view.SetVisible(false);return false;}
                    if(active.Length!=1)return FailStoryPlacement(view,scope,"multiple visible UI instances: "+parts[0]);
                    parent=active[0].transform;
                }
                if(!parent.gameObject.activeInHierarchy){view.SetVisible(false);return false;}
                for(int i=1;i<parts.Length;i++)
                {
                    parent=parent.Find(parts[i]);
                    if(parent==null)return FailStoryPlacement(view,scope,"node not found: "+parentPath);
                }
                if(!parent.gameObject.activeInHierarchy){view.SetVisible(false);return false;}
            }
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            // The tabbed host offsets the live feature sheet. Keep dialogue aligned to the window.
            if(!guide && desktop?.PageActive==true)parent=GetDynamicUiRoot();
#endif
            var root=view.GameObject.transform as RectTransform;
            var target=parent as RectTransform;
            if(root==null||target==null||parent==root||parent.IsChildOf(root))
                return FailStoryPlacement(view,scope,"invalid UI parent: "+parentPath);
            float x=row.Value<float>("offset_x"),y=row.Value<float>("offset_y");
            if(float.IsNaN(x)||float.IsInfinity(x)||float.IsNaN(y)||float.IsInfinity(y))
                return FailStoryPlacement(view,scope,"offset must be finite");
            string layoutKey=CurrentStoryStep+"|"+scope+"@"+parent.GetInstanceID();
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if(guide && desktopFrame!=null)layoutKey+="/"+desktopFrame.CloseButton.GetInstanceID();
#endif
            Transform overlayParent=GetDynamicUiRoot();
            if(!storyAppliedLayouts.TryGetValue(view,out string applied)||applied!=layoutKey||root.parent!=overlayParent)
            {
                root.SetParent(parent,false);
                if(guide)
                {
                    // story_event coordinates belong to the StoryGuide root, using its authored anchors/pivot.
                    root.anchoredPosition=new Vector2(x,y);
                }
                else
                {
                    var box=view.FindNode("DialogUI").GetComponent<RectTransform>();
                    Vector3 center=root.InverseTransformPoint(box.TransformPoint(box.rect.center));
                    Vector3 displacement=root.localRotation*Vector3.Scale(center,root.localScale);
                    root.anchorMin=root.anchorMax=new Vector2(.5f,.5f);
                    root.anchoredPosition=new Vector2(x-displacement.x,y-displacement.y);
                }
                // Preserve the configured anchor position but escape the anchor's
                // sibling order and masks so the complete guide is always on top.
                if(root.parent!=overlayParent)root.SetParent(overlayParent,true);
                storyAppliedLayouts[view]=layoutKey;
                configurationChanged=true;
            }
            view.ShowPopup();
            return true;
        }
        bool FailStoryPlacement(UnityUiView view,string scope,string message)
        {
            view.SetVisible(false);
            string error=scope+": "+message;
            if(storyPlacementErrors.Add(error))Debug.LogError("[Story placement] "+error);
            return false;
        }
        // A returning player may already have given the tutorial weapon to another hero.
        // Point to its actual wearer first. Only the normal equipment event completes the step.
        int StoryEquipmentPosition(JObject step, out bool removeFirst)
        {
            int target=services.Formation.GetDisplayPosition(step.Value<int>("param1"));
            uint uid=storyState.Value<uint>("equip_uid");
            removeFirst=false;
            if(uid!=0 && services.HeroEquipment.TryGet(uid,out var weapon)
               && weapon.FormationPosition>0 && weapon.FormationPosition!=target)
            {
                removeFirst=true;
                return weapon.FormationPosition;
            }
            return target;
        }

        bool storyWaitingForCultivation;
        int storySelectionTarget;
        bool storyRemovingWeapon;

        bool BlockWrongTutorialSlot(int formationPosition, int slot)
        {
            if(storySteps==null || !storySteps.TryGetValue(CurrentStoryStep,out var step)
                || step.Value<int>("action_type")!=6 || slot!=step.Value<int>("param2"))return false;
            int expected=StoryEquipmentPosition(step,out bool removeFirst);
            if(expected<=0 || formationPosition==expected)return false;
            int row=services.Formation.GetCombatPositionForDisplaySlot(expected);
            if(row<=0)return false;
            ShowToast(removeFirst?$"请先卸下第{row}位神将的教学武器":$"请先为第{row}位神将穿戴教学武器");
            return true;
        }
        // The first chapter is already a story event. The two prompts follow live controls
        // instead of introducing separate save state or completing a step on a UI click.
        bool FirstChapterLesson => CurrentStoryStep>0 && storyState.Value<bool>("started") && storySteps!=null
            && storySteps.TryGetValue(CurrentStoryStep,out var step) && step.Value<int>("action_type")==2
            && step.Value<int>("force_click")==0 && step.Value<int>("action_id")==1001;
        GameObject chapterGuideTarget;
        string storyHintLanguage;
        static string StoryHint(string source, int action, int page)
        {
            string hint=GameLanguage.Translate(source);
            string keyword=action==1?(page==22?"境界":"神将"):action==10?"升级":null;
            if(keyword==null)return hint;
            string mark=GameLanguage.Translate(keyword);
            return string.IsNullOrEmpty(mark)?hint:hint.Replace(mark,"<color=#FFDB77>"+mark+"</color>");
        }

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        void ShowDesktopStoryGuide(JObject step,bool forced)
        {
            int action=step.Value<int>("action_type"),page=step.Value<int>("action_id");
            string entry=action==1?(page==22?"Realm":"Hero"):action==2?"World":null;
            if(entry==null)return;
            if(desktop.GuidingBattle || DesktopBusy)return;
            string hint=StoryHint(step.Value<string>("hint"),action,page);
            UnityAction tap=null;
            if(!forced)tap=action==2?(UnityAction)OpenDesktopWorld:()=>OpenDesktopPage(()=>NavigateStory(step));
            var target=desktop.Story.Guide(hint,entry,tap);
            if(forced)BindStoryRequiredButton(target,step.Value<int>("id"));
        }
#endif

        void ShowStoryGuide(JObject step)
        {
            if(IsErrorVisible || IsGameplayOpen){storyGuide?.SetVisible(false);return;}
            bool forced=step.Value<int>("force_click")==1 && storyState.Value<bool>("started");
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if(DesktopActive && services.UiStack.Current==mainView)
            {
                storyGuide?.SetVisible(false);
                if(!worldBattleInFlight && worldBattlePlaybackCoroutine==null && !worldBattleRuntime.PendingResult)
                    if(!FirstChapterLesson)ShowDesktopStoryGuide(step,forced);
                return;
            }
#endif
            GameObject required=forced?FindStoryRequiredTarget(step.Value<string>("target_node")):null;
            if(forced && (required==null || !required.activeInHierarchy))
            {ClearStoryRequiredButton();storyGuide?.SetVisible(false);return;}
            int selectionTarget=0;
            bool removeFirst=false;
            if(forced && step.Value<int>("action_type")==6 && heroPresenter!=null)
            {
                if(IsHeroEquipmentSurfaceVisible){storyGuide?.SetVisible(false);return;}
                int position=services.Formation.GetCombatPositionForDisplaySlot(StoryEquipmentPosition(step,out removeFirst));
                if(position>0 && heroPresenter.SelectedPosition!=position)
                {
                    var row=heroPresenter.FormationButton(position);
                    if(row==null || !row.gameObject.activeInHierarchy){storyGuide?.SetVisible(false);return;}
                    required=row.gameObject;
                    selectionTarget=position;
                }
            }
            if(selectionTarget!=0 || removeFirst)ClearStoryRequiredButton();
            else if(forced && !BindStoryRequiredButton(required,step.Value<int>("id")))
            {storyGuide?.SetVisible(false);return;}
            if(step.Value<int>("action_type")==8){storyGuide?.SetVisible(false);return;}
            bool chapter=FirstChapterLesson && services.UiStack.Current==worldView &&
                worldPresenter?.ShowingChallengeControls==true && formationPopupView?.GameObject.activeInHierarchy!=true &&
                worldOutcomePresenter?.IsStatisticsVisible!=true && worldOutcomePresenter?.IsBattleVisible!=true;
            var auto=chapter ? worldMapView.FindNode("bg/CheckBox_1")?.GetComponent<Toggle>() : null;
            bool ready=auto && auto.isOn;
            var focus=auto ? (ready ? worldMapView.FindNode("bg/Button_1") : auto.gameObject) : null;
            if(!focus && step.Value<int>("action_type")==2 &&
               (services.UiStack.Current!=mainView || shopHubOpen ||
                worldView?.GameObject.activeInHierarchy==true || worldStageView?.GameObject.activeInHierarchy==true ||
                worldMapView?.GameObject.activeInHierarchy==true))
            {storyGuide?.SetVisible(false);return;}
            if(worldBattleInFlight||worldBattlePlaybackCoroutine!=null||worldBattleRuntime.PendingResult){storyGuide?.SetVisible(false);return;}
            StoryView(ref storyGuide,"UI/StoryGuide");
            var effect=storyGuide.FindNode("SelectImage");
            var bg=storyGuide.FindNode("GuideBg");
            var leftImage=storyGuide.FindNode("GuideBg/Image_1");
            var leftText=storyGuide.FindNode("GuideBg/Text_1");
            var rightImage=storyGuide.FindNode("GuideBg/Image_2");
            var rightText=storyGuide.FindNode("GuideBg/Text_2");
            string scope="story_event "+step.Value<int>("id");
            if(effect==null||bg==null||leftImage==null||leftText==null||rightImage==null||rightText==null)
            {FailStoryPlacement(storyGuide,scope,"StoryGuide requires SelectImage and GuideBg with both image/text pairs");return;}
            int visible=step.Value<int>("select_visible"),side=step.Value<int>("hint_side");
            if((visible!=0&&visible!=1)||(side!=1&&side!=2))
            {FailStoryPlacement(storyGuide,scope,"select_visible must be 0/1 and hint_side must be 1/2");return;}
            var hintPosition=new Vector2(step.Value<float>("hint_offset_x"),step.Value<float>("hint_offset_y"));
            if(!IsFiniteStoryPoint(hintPosition))
            {FailStoryPlacement(storyGuide,scope,"child offsets must be finite");return;}
            // Preserve Inspector adjustments until the step or visible surface changes.
            // Inside the chapter, the HUD entry is hidden. The same step now
            // follows the map controls, independently of the city anchor.
            if(!PlaceStoryView(storyGuide,step,true,out bool configurationChanged,focus!=null))return;
            if(chapterGuideTarget!=focus)
            {
                chapterGuideTarget=focus;
                configurationChanged=true;
                effect.transform.Find("Image").localScale=Vector3.one*(focus && !ready ? .58f : 1f);
            }
            if(focus)visible=1;
            bool aimWorld=forced || visible==1;
            var worldTarget=focus?focus:forced?required:aimWorld?FindStoryRequiredTarget(step.Value<string>("parent_node")):null;
            aimWorld=worldTarget!=null && worldTarget.activeInHierarchy;
            RectTransform finger=null;
            if(aimWorld)
            {
                var targetRect=worldTarget.transform as RectTransform;
                var effectRect=effect.transform as RectTransform;
                if(targetRect==null || effectRect==null){FailStoryPlacement(storyGuide,scope,"guide target must have a RectTransform");return;}
                // The effect's pivot is not its visual centre; align centres in world space.
                AlignStoryGuideCenter(effectRect,targetRect);
                finger=(RectTransform)effectRect.Find("Finger");
                var viewport=(RectTransform)GetDynamicUiRoot();
                float available=viewport.rect.xMax-viewport.InverseTransformPoint(effectRect.TransformPoint(effectRect.rect.center)).x;
                float direction=available<finger.rect.width || (focus && ready) ? -1 : 1;
                float below=viewport.InverseTransformPoint(effectRect.TransformPoint(effectRect.rect.center)).y-viewport.rect.yMin;
                finger.localScale=new Vector3(direction,focus || below<finger.rect.height ? -1 : 1,1);
            }
            // The first breakthrough can become available without changing story step or page.
            bool waiting=forced && step.Value<int>("action_type")==10 && !storyRequiredButton.interactable;
            if(!configurationChanged && waiting==storyWaitingForCultivation && selectionTarget==storySelectionTarget
                && removeFirst==storyRemovingWeapon && storyHintLanguage==GameLanguage.Current)return;
            storyHintLanguage=GameLanguage.Current;
            storySelectionTarget=selectionTarget;
            storyRemovingWeapon=removeFirst;
            storyWaitingForCultivation=waiting;
            if(configurationChanged)bg.GetComponent<RectTransform>().anchoredPosition=hintPosition;
            effect.SetActive(!waiting && visible==1 && aimWorld);
            bg.SetActive(true);
            leftImage.SetActive(side==1);leftText.SetActive(side==1);
            rightImage.SetActive(side==2);rightText.SetActive(side==2);
            string hint=waiting?"修为自动积累，满后即可升级。":step.Value<string>("hint");
            if(selectionTarget!=0)
                hint=removeFirst?$"先选第{selectionTarget}位，卸下教学武器。":$"请选择第{selectionTarget}位神将，再穿戴武器。";
            else if(removeFirst)hint="点击武器栏，先卸下教学武器。";
            if(focus)forced=true; // Only the actual toggle and challenge button should receive taps.
            storyBubble.Hint(focus?StoryBubble.ChapterPrompt(ready):
                StoryHint(hint,step.Value<int>("action_type"),step.Value<int>("action_id")),side==2);
            FitStoryHint(storyBubble,side==2,aimWorld?worldTarget.transform as RectTransform:null,
                effect.activeSelf && !focus ? finger : null);
            var button=bg.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.enabled=!forced;
            // Only the hint panel handles taps. Transparent portrait margins extend far beyond it.
            foreach(var graphic in bg.GetComponentsInChildren<Graphic>(true))
                graphic.raycastTarget=!forced && graphic.gameObject==bg;
            foreach(var graphic in effect.GetComponentsInChildren<Graphic>(true))graphic.raycastTarget=false;
            if(!forced)button.onClick.AddListener(()=>NavigateStory(step));

        }
        void FitStoryHint(StoryBubble bubble,bool right,RectTransform target,RectTransform finger)
        {
            // Keep the entire portrait inside the viewport, away from the required button.
            var view=(RectTransform)GetDynamicUiRoot();
            var box=bubble.Box;
            var center=(Vector2)view.InverseTransformPoint(box.TransformPoint(box.rect.center));
            float face=bubble.PortraitWidth+6;
            float half=box.rect.width*.5f;
            var bounds=view.rect;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if(desktopFrame?.Outline!=null)
            {
                var host=(RectTransform)desktopFrame.Outline.transform;
                bounds=Rect.MinMaxRect(view.InverseTransformPoint(host.TransformPoint(host.rect.min)).x+40,
                    view.InverseTransformPoint(host.TransformPoint(host.rect.min)).y+38,
                    view.InverseTransformPoint(host.TransformPoint(host.rect.max)).x-40,
                    view.InverseTransformPoint(host.TransformPoint(host.rect.max)).y-40);
            }
#endif
            var point=center;
            if(target)
            {
                var aim=(Vector2)view.InverseTransformPoint(target.TransformPoint(target.rect.center));
                float clearance=Mathf.Max(76,target.rect.width*.5f+12);
                bool placeLeft=aim.x>bounds.center.x;
                // A mirrored hand near a screen edge extends toward the hint.
                if(finger && placeLeft==(finger.localScale.x<0))
                    clearance=Mathf.Max(clearance,finger.rect.width+12);
                point.x=aim.x+(placeLeft?-1:1)*(clearance+half+((placeLeft==right)?face:0));
                point.y=aim.y+(chapterGuideTarget?146:0);
            }
            float h=Mathf.Max(86,box.rect.height*.5f);
            point.x=Mathf.Clamp(point.x,bounds.xMin+half+(right?0:face)+6,bounds.xMax-half-(right?face:0)-6);
            point.y=Mathf.Clamp(point.y,bounds.yMin+h+4,bounds.yMax-h-4);
            box.position+=view.TransformVector(point-center);
        }

        GameObject FindStoryRequiredTarget(string path)
        {
            if(string.IsNullOrWhiteSpace(path))return null;
            foreach(string alternative in path.Split('|'))
            {
                GameObject target=FindStoryRequiredTargetSingle(alternative);
                if(target!=null && target.activeInHierarchy)return target;
            }
            return null;
        }
        GameObject FindStoryRequiredTargetSingle(string path)
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if(desktopFrame!=null && path=="OneLevelLayer/Panel_12/Title/CloseBtn")
                return desktopFrame.CloseButton.gameObject;
#endif
            string[] parts=path.Split('/');
            GameObject root=services.UiAssets.FindExisting(parts[0]);
            if(root==null || !root.activeInHierarchy)
            {
                var matches=Resources.FindObjectsOfTypeAll<UiPrefabKey>().Where(x=>x.Key==parts[0]&&x.gameObject.scene.IsValid()&&x.gameObject.activeInHierarchy).ToArray();
                if(matches.Length!=1)return null;
                root=matches[0].gameObject;
            }
            Transform node=root.transform;
            for(int i=1;i<parts.Length && node!=null;i++)node=node.Find(parts[i]);
            return node==null?null:node.gameObject;
        }
        bool BindStoryRequiredButton(GameObject target,int stepId)
        {
            var button=target.GetComponent<Button>();
            if(button==null){Debug.LogError("[Story guide] Required target has no Button: "+target.name);return false;}
            if(storyRequiredButton!=button || storyRequiredStep!=stepId)
            {
                ClearStoryRequiredButton();storyRequiredButton=button;storyRequiredStep=stepId;
                storyRequiredListener=()=>SendStoryClick(stepId);
            }
            // WorldPresenter places the actual clickable surface on a child
            // Button; Unity does not bubble that click to the configured Button.
            var surface=target.transform.Find("RuntimeHitSurface");
            var surfaceButton=surface!=null?surface.GetComponent<Button>():null;
            BindStoryClickButton(button);
            if(surfaceButton!=null)BindStoryClickButton(surfaceButton);
            return true;
        }
        void SendStoryClick(int stepId)
        {
            if(storyState?.Value<bool>("started")!=true||CurrentStoryStep!=stepId||services?.Network.IsConnected!=true)return;
            var packet=LegacyTcpMessage.New();packet.WriteWord(328);packet.WriteByte(4);
            packet.WriteString(new JObject{["step"]=stepId,["revision"]=storyState.Value<int>("revision")}.ToString(Newtonsoft.Json.Formatting.None));
            services.Network.Send(packet);
        }
        void BindStoryClickButton(Button button)
        {
            if(!storyRequiredClickButtons.Contains(button))storyRequiredClickButtons.Add(button);
            button.onClick.RemoveListener(storyRequiredListener);button.onClick.AddListener(storyRequiredListener);
        }
        void ClearStoryRequiredButton()
        {
            if(storyRequiredListener!=null)
                foreach(var button in storyRequiredClickButtons)
                    if(button!=null)button.onClick.RemoveListener(storyRequiredListener);
            storyRequiredClickButtons.Clear();
            storyRequiredButton=null;storyRequiredListener=null;storyRequiredStep=0;
        }
        static bool IsFiniteStoryPoint(Vector2 point)
            =>!float.IsNaN(point.x)&&!float.IsInfinity(point.x)&&!float.IsNaN(point.y)&&!float.IsInfinity(point.y);
        void NavigateStory(JObject step)
        {
            if(storyPending)return;
            int action=step.Value<int>("action_type");
            if(!storyState.Value<bool>("started"))
            {
                var trigger=services.GlobalEvents.Get(step.Value<int>("trigger_event_id"));
                if(trigger.Type==30){HandleStoryRealm();return;}
                return;
            }
            switch(action)
            {
                case 1:if(step.Value<int>("action_id")==22)HandleStoryRealm();else HandleFormationClick();break;
                case 2:
                    if(services.UiStack.Current!=mainView){HandleBack();if(services.UiStack.Current!=mainView)return;}
                    RememberLastWorldChapter((uint)step.Value<int>("action_id"));
                    if (!ResumeWorldBattleFromCity()) InvokeLuaOrFail(onWorldClicked,"Story.World.Open");
                    break;
                case 5:
                    if(worldBattleInFlight)return;
                    if(services.UiStack.Current!=mainView)HandleBack();
                    break;
                case 6:
                    if(!IsHeroOpen)HandleFormationClick();
                    break;
            }
        }
        void HandleStoryRealm(){if(!IsJingJieOpen)InvokeLuaOrFail(onJingJieClicked,"Story.JingJie.Open");}
        bool StoryBlocksAutoNext
        {
            get
            {
                if(storyState?.Value<bool>("enabled")!=true||CurrentStoryStep<=0||storySteps==null)return false;
                if(AwaitingCompanion)return true;
                JObject equip=storySteps.Values.FirstOrDefault(s=>s.Value<int>("action_type")==6);
                int cursor=equip?.Value<int>("id")??0;
                for(int guard=0;cursor>0&&guard<=storySteps.Count;guard++)
                {
                    if(cursor==CurrentStoryStep)return true;
                    if(!storySteps.TryGetValue(cursor,out JObject row))return false;
                    cursor=row.Value<int>("pre_id");
                }
                return false;
            }
        }
    }
}
