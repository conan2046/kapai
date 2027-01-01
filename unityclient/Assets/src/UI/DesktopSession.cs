#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

namespace ProjectX.UI
{
    // One point per encounter, in chapter order. Only the world chain can start the next fight.
    public sealed class DesktopBattleRoute
    {
        enum Leg { Enter, Fight, Advance, Exit }
        Leg leg;
        float start, duration, from, to;
        int index, count;
        uint destination;
        internal WorldBattlePlaybackPresenter Party { get; private set; }
        internal bool Female { get; private set; }
        internal float LeftInset { get; set; }
        float Progress => duration>0 ? Mathf.Clamp01((Time.unscaledTime-start)/duration) : 1f;
        internal bool Travelling => Party!=null && (leg==Leg.Advance || leg==Leg.Exit ||
            (leg==Leg.Enter && Progress<1f));

        static float Point(int step,int total) => total>1 ? Mathf.Clamp01((step-1f)/(total-1)) : .5f;

        public void Begin(WorldBattlePlaybackPresenter playback,WorldStore world,BattleReport report,bool female)
        {
            Female=female;
            uint stage=report?.Stage>0 ? report.Stage : world.SelectedStageId;
            bool arrived=leg==Leg.Advance && destination==stage && destination!=0;
            Party=playback;
            count=world.StageCount;
            index=report?.StageIndex??0;
            if(index<1)
            {
                for(int i=0;i<count;i++)
                    if(world.Stages[i].Id==stage){index=i+1;break;}
            }
            from=to=Point(index,count);
            // The entrance shares the replay's opening beat, before any attack can start.
            Move(arrived?Leg.Fight:Leg.Enter,arrived?0f:1f);
        }

        public void Advance(uint next,float seconds)
        {
            destination=next;
            from=to;
            to=Point(index+1,count);
            Move(Leg.Advance,seconds);
        }

        public void Exit(float seconds)
        {
            from=to;
            Move(Leg.Exit,seconds);
        }

        public void Clear()
        {
            Party=null;
            destination=0;
            Move(Leg.Fight,0);
        }

        void Move(Leg next,float seconds)
        {
            leg=next;
            start=Time.unscaledTime;
            duration=seconds;
        }

        internal float Center(float width,float margin)
        {
            float last=width-margin,first=Mathf.Min(last,margin+LeftInset);
            float a=leg==Leg.Enter ? 0f : Mathf.Lerp(first,last,from);
            float b=leg==Leg.Exit ? width+margin : Mathf.Lerp(first,last,to);
            return Mathf.Lerp(a,b,Progress);
        }
    }

    public sealed class DesktopSession : IDisposable
    {
        public enum Route { Return, Upgrade, World, Gear, Start, Loop, Pause, Chapter, Challenge, Advance, Fight, Speed, History, Statistics, Formation }
        internal static readonly string Prefix=string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROJECTX_OFFLINE_CHECK"))
            ?"ProjectX.Desktop.":"ProjectX.Check.Desktop.";
        public Action<Route,uint> Requested;
        public Func<(string summary,WorldPresenter presenter,(RewardRecord item,ulong amount)[] rewards)> GetReport;
        bool reportDirty;
        public Func<WorldPresenter> PrepareCampaign;
        public string BattleStatus="点击战场打开推图面板";
        public bool Busy, CanStart, CanResumeResult, AutoNext, Retry;
        public int SpeedMultiplier=1;
        public uint Selected;
        public string RealmName;
        public JingJieDefinition Realm;
        public JingJieViewState State;
        readonly DesktopCultivation effects;
        public bool BreakingThrough => effects.Playing;
        public void ShowExperience(ulong gain) => effects.Gain(gain);
        public void PlayBreakthrough(int strikes,float spacing,Action finished) => effects.Play(strikes,spacing,finished);
        public bool CanUpgrade;
        public byte Sex;
        public WorldStore World;
        public WorldBattlePlaybackPresenter Playback;
        public readonly DesktopBattleRoute BattleRoute=new DesktopBattleRoute();
        public int Quality {get;private set;}
        public int FailureLimit {get;private set;}
        public bool Hidden => hidden;
        public bool Compact => compact;
        public bool Quiet => quiet;
        public string Diagnostics => $"hero={heroWindow?.Shown} {heroWindow?.Width}x{heroWindow?.Height} battle={armyWindow?.Shown} {armyWindow?.Width}x{armyWindow?.Height} units={army?.LiveUnits} terrain={terrainWindow?.Shown} {terrainWindow?.Width}x{terrainWindow?.Height} tray={heroWindow?.HasTray} battleShortcut={heroWindow?.BattleShortcut} shortcuts={heroWindow?.HideShortcut}/{heroWindow?.RestoreShortcut} locked={locked} hidden={hidden} page={PageVisible}";

        readonly GameObject layout;
        readonly IntPtr player;
        DesktopBattleGuide battleGuide;
        Action<bool> startLesson;
        public bool GuidingBattle => startLesson!=null;
        bool previewBattle;
        float challengeHintUntil;
        internal bool ShowChallengeHint => GuidingBattle && !Busy && !CanResumeResult && !Retry &&
            Time.unscaledTime<challengeHintUntil;

        // Preparing a panel again (including a reward refresh) must not restart the tutorial.
        public void OfferAutoChallengeHint()
        {
            if(challengeHintUntil==0 && !Retry)challengeHintUntil=Time.unscaledTime+3f;
        }

        public void ShowBattlefield(bool waiting,Action<bool> challenge)
        {
            if(waiting && battleGuide==null)battleGuide=new DesktopBattleGuide(layout.transform.Find("BattleControl"));
            showBattle=true;
            previewBattle=waiting;
            story?.Hide();
            panel.Close();
            CloseEntries();
            startLesson=challenge;
            nextRole=nextBattle=0;
            redrawTerrain=true;
        }
        public void HideBattleGuide()
        {
            if(!previewBattle)return;
            previewBattle=false;
            startLesson=null;
            battleGuide.Show(false);
            if(page==Page.Battle)panel.Close();
            nextBattle=0;
            redrawTerrain=true;
        }

        DesktopStory story;
        public DesktopStory Story => story ?? (story = new DesktopStory(layout.transform,entries));
        bool StoryVisible => story?.Visible == true;
        readonly DesktopWindow heroWindow,armyWindow,terrainWindow,controlWindow;
        readonly DesktopProjection hero,army,terrain,battleControl;
        RectInt battleArea;
        bool redrawTerrain;
        readonly bool wasBackground,wasMuted;
        readonly int oldRate,oldSync;
        readonly EventSystem input;
        readonly bool inputEnabled;
        bool hidden,locked,quiet,muted,pin,compact,showRole,showBattle,avoid,privacy;
        bool heroCovered,battleCovered,ready,disposed;
        float heroScale,battleScale,nextFullCheck,nextRole,nextBattle;
        int opacity;
        readonly DesktopQuickPanel panel;
        readonly RectTransform entries;
        readonly DesktopPointer heroPointer;
        readonly MainTaskTrackerPresenter.TaskLine mainTask;
        readonly GameObject taskDock;
        public Action<MainTaskGoal> OpenTask;

        public void ShowTask(MainTaskGoal task,string progress)
        {
            bool visible=task!=null && task.IsMain && !PageActive;
            if(taskDock.activeSelf!=visible){taskDock.SetActive(visible);nextRole=0;}
            if(!visible)return;
            MainTaskTrackerPresenter.SetLine(mainTask,task,task.goal,progress,true);
        }
        public bool PageActive {get;private set;}
        public bool PageVisible {get;private set;}
        const int PageWidth=1334, PageHeight=750;
#if UNITY_EDITOR_WIN
        UnityEditor.EditorWindow pageWindow;
        public bool PageWindowClosed => PageVisible && !pageWindow;
        public void ReopenPageWindow() { if(PageWindowClosed)ShowEditorPage(); }

        // An Editor has no Unity player HWND. Give the running game a separate, borderless
        // native host, leaving the user's docked Game view and editor layout untouched.
        void ShowEditorPage()
        {
            pageClip.Dispose();
            var type=typeof(UnityEditor.EditorWindow).Assembly.GetType("UnityEditor.GameView",true);
            var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
            var area=heroWindow.WorkArea();
            float dpi=UnityEditor.EditorGUIUtility.pixelsPerPoint;
            int x=area.x+Math.Max(0,(area.width-PageWidth)/2);
            int y=area.y+Math.Max(0,(area.height-PageHeight)/2);
            // Leave space above or below the role when the monitor has room.
            if(heroWindow.Y-PageHeight-12>=area.y)y=Math.Min(y,heroWindow.Y-PageHeight-12);
            else if(heroWindow.Y+heroWindow.Height+12+PageHeight<=area.yMax)
                y=Math.Max(y,heroWindow.Y+heroWindow.Height+12);
            var rect=new Rect(x/dpi,y/dpi,PageWidth/dpi,PageHeight/dpi);
            pageWindow=(UnityEditor.EditorWindow)ScriptableObject.CreateInstance(type);
            pageWindow.position=rect;
            pageWindow.ShowPopup();
            // Free Aspect fills this exact client rectangle without a toolbar or letterboxing.
            type.GetProperty("selectedSizeIndex",flags).SetValue(pageWindow,0);
            type.GetProperty("showToolbar",flags).SetValue(pageWindow,false);
            type.GetProperty("showGizmos",flags).SetValue(pageWindow,false);
            pageWindow.titleContent=new GUIContent("桌面版 · 功能窗口");
            pageWindow.position=rect;
            pageWindow.Focus();
            pageWindow.Repaint();
        }
#endif
        readonly int originalWidth=Screen.width,originalHeight=Screen.height;
        readonly FullScreenMode originalMode=Screen.fullScreenMode;
        bool resized;
        string notice;
        float noticeUntil;
        public DesktopSession(GameObject prefab)
        {
            player=DesktopWindow.Player();
            wasBackground=Application.runInBackground;
            wasMuted=AudioListener.pause;
            oldRate=Application.targetFrameRate;
            oldSync=QualitySettings.vSyncCount;
            input=EventSystem.current;
            inputEnabled=input && input.enabled;
            try
            {
                heroWindow=new DesktopWindow(DesktopWindow.View.Realm,player);
                armyWindow=new DesktopWindow(DesktopWindow.View.World,player);
                terrainWindow=new DesktopWindow(DesktopWindow.View.Terrain,player);
                controlWindow=new DesktopWindow(DesktopWindow.View.BattleControl,player);
                layout=Object.Instantiate(prefab);
                layout.name="DesktopStage";
                LocalizedLabel.Bind(layout);
                hero=new DesktopProjection(layout.transform.Find("Meditation"),0);
                army=new DesktopProjection(layout.transform.Find("Battle"),2);
                terrain=new DesktopProjection(layout.transform.Find("Terrain"),4);
                battleControl=new DesktopProjection(layout.transform.Find("BattleControl"),5);
                BattleRoute.LeftInset=battleControl.ControlRight;
                effects=new DesktopCultivation(layout.transform,input,()=>Request(Route.Upgrade));
                panel=new DesktopQuickPanel(layout.transform,player,input);
                entries=(RectTransform)layout.transform.Find("Shortcuts");
                entries.gameObject.SetActive(false);
                heroPointer=new DesktopPointer(layout.transform.Find("Meditation"),input);
                taskDock=layout.transform.Find("Meditation/MainTask").gameObject;
                mainTask=MainTaskTrackerPresenter.BindLine((RectTransform)taskDock.transform.Find("Row"),task=>OpenTask?.Invoke(task));
                layout.SetActive(true);
                Load();
                Apply();
                Application.runInBackground=true;
                // The docked Game view still renders in Play mode. It must not accept HUD
                // clicks behind the desktop overlay while the feature host is closed.
                if(input)input.enabled=false;
                Note("点击角色展开入口",4);
#if UNITY_EDITOR
                // Destroy HWNDs before the managed window procedure is unloaded during a Play recompile.
                UnityEditor.AssemblyReloadEvents.beforeAssemblyReload+=Dispose;
#endif
            }
            catch { Dispose();throw; }
        }

        static bool Read(string key,bool initial)=>PlayerPrefs.GetInt(Prefix+key,initial?1:0)==1;
        void Load()
        {
            // The old Compact flag was written on every startup, including the old mini default.
            compact=Read("MiniBattle",false);
            showRole=Read("Role",true);
            showBattle=Read("Battle",true);
            if(!showRole && !showBattle)showRole=true;
            pin=Read("Pinned",true);
            avoid=Read("Avoid",true);
            quiet=Read("Quiet",false);
            privacy=Read("Privacy",false);
            muted=Read("Mute",true);
            heroScale=Mathf.Clamp(PlayerPrefs.GetFloat(Prefix+"RoleScale",.75f),.5f,1.5f);
            battleScale=Mathf.Clamp(PlayerPrefs.GetFloat(Prefix+"BattleScale",1),.5f,1.5f);
            opacity=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Opacity",255),100,255);
            Quality=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Quality",0),0,9);
            FailureLimit=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Fail",0),0,10);
        }

        static void Remember(string key,bool value)=>PlayerPrefs.SetInt(Prefix+key,value?1:0);
        void Apply()
        {
            if(!showRole&&!showBattle)showRole=true;
            redrawTerrain=true;
            bool allowed=terrainWindow.Configure(true,pin,privacy) & armyWindow.Configure(locked,pin,privacy)
                & controlWindow.Configure(locked,pin,privacy)
                & heroWindow.Configure(locked,pin,privacy);
            if(privacy && !allowed)
            {
                privacy=false;
                terrainWindow.Configure(true,pin,false);
                armyWindow.Configure(locked,pin,false);
                controlWindow.Configure(locked,pin,false);
                heroWindow.Configure(locked,pin,false);
                Note("当前系统不支持会议保护");
            }
            Remember("MiniBattle",compact);Remember("Role",showRole);
            Remember("Battle",showBattle);Remember("Pinned",pin);Remember("Avoid",avoid);
            Remember("Quiet",quiet);Remember("Mute",muted);Remember("Privacy",privacy);
            PlayerPrefs.SetFloat(Prefix+"RoleScale",heroScale);
            PlayerPrefs.SetFloat(Prefix+"BattleScale",battleScale);
            PlayerPrefs.SetInt(Prefix+"Opacity",opacity);
            PlayerPrefs.SetInt(Prefix+"Quality",Quality);
            PlayerPrefs.SetInt(Prefix+"Fail",FailureLimit);
            AudioListener.pause=muted||wasMuted;
            nextFullCheck=nextRole=nextBattle=0;
        }

        public void SpeedHint(string message)
        {
            if(quiet || !heroWindow.Shown || effects.Playing)panel.SpeedHint(message);
            else Note(message);
        }

        public void Note(string value,float duration=3)
        {
            notice=value;noticeUntil=Time.unscaledTime+duration;
        }

        void Zoom(bool right,float direction)
        {
            if(right)heroScale=Mathf.Clamp(heroScale+direction*.125f,.5f,1.5f);
            else battleScale=Mathf.Clamp(battleScale+direction*.125f,.5f,1.5f);
        }

        internal void Request(Route route,uint value=0) => Requested?.Invoke(route,value);
        internal enum Page { Home, Battle, BattleOptions, Chapter, Rewards, Quality, Settings, Layout, Display }
        Page page;
        bool wasBusy,wasReady,wasResult;
        string Cultivation => State==null?RealmName??"修行中":State.NextId==0?RealmName+"  已圆满":
            $"{RealmName}   {State.Experience:N0} / {State.RequiredExperience:N0}";

        void Change(Action action,bool stay=false)
        {
            if(!stay)panel.Close();
            action();
            if(disposed)return;
            Apply();
            if(stay)OpenPage(page);
        }

        void ToggleChallenge(bool enabled)
        {
            if(Busy || !enabled){Request(Route.Challenge,enabled?1u:0u);return;}
            showBattle=true;
            if(GuidingBattle)startLesson?.Invoke(true);
            else Change(()=>Request(Route.Challenge,1));
        }

        void Fight()
        {
            if(CanResumeResult){Request(Route.World);return;}
            if(Busy){Change(()=>Request(Route.Pause));return;}
            showBattle=true;
            if(GuidingBattle)startLesson?.Invoke(false);
            else Change(()=>Request(Route.Fight));
        }

        void OpenPage(Page target)
        {
            page=target;
            wasBusy=Busy;wasReady=CanStart;wasResult=CanResumeResult;
            void Begin(string title,string status="") => panel.Begin(target,title,status,privacy);
            void Option(string label,Action action,bool selected=false)=>panel.Add(label,action,selected);
            void Setting(string label,Action action,bool selected=false)=>
                Option(label,()=>Change(action,true),selected);
            string Toggle(string name,bool on)=>name+(on?" · 开":" · 关");
            switch(target)
            {
                case Page.Home:
                    Begin("桌面仙境",locked?"已开启鼠标穿透，点击下方解除":hidden?"已隐藏，正在后台挂机":Cultivation);
                    panel.Shortcut("Home/Preferences",()=>OpenPage(Page.Settings));
                    panel.Shortcut("Home/BattleOptions",()=>OpenPage(Page.BattleOptions));
                    panel.Shortcut("Home/Battle",()=>OpenPage(Page.Battle),CanResumeResult?"结算":"推图");
                    panel.Shortcut("Home/Rewards",()=>OpenPage(Page.Rewards));
                    panel.Shortcut("Home/Return",()=>Request(Route.Return));
                    if(heroWindow.HasTray)panel.Shortcut("Home/Pass",()=>Change(()=>locked=!locked),locked?"解除穿透":"鼠标穿透");
                    else panel.Shortcut("Home/Pass",null);
                    if(heroWindow.HasTray || heroWindow.HideShortcut)
                        panel.Shortcut("Home/Hide",()=>Change(()=>hidden=!hidden),hidden?"显示游戏":"隐藏挂机");
                    else panel.Shortcut("Home/Hide",null);
                    break;
                case Page.Battle:
                    var presenter=PrepareCampaign();
                    Begin("推图",ShowChallengeHint?GameLanguage.ById("TXT_016237"):BattleStatus);
                    panel.Campaign(this,presenter,Fight,ToggleChallenge,
                        enabled=>Request(Route.Advance,enabled?1u:0u));
                    break;
                case Page.BattleOptions:
                    Begin("推图选项");
                    Option(GameLanguage.ById("TXT_002954"),()=>Request(Route.World));
                    Option(compact?"切换完整战场":"切换迷你战场",()=>Change(()=>{compact=!compact;showBattle=true;}));
                    if(!CanResumeResult && (CanStart || Busy))
                    {
                        Option("自动推图",()=>Change(()=>{showBattle=true;Request(Route.Start);}),Busy&&AutoNext);
                        Option("循环刷本章",()=>Change(()=>{showBattle=true;Request(Route.Loop);}),Busy&&Retry&&!AutoNext);
                        if(Busy)Option("本场结束后停战",()=>Change(()=>Request(Route.Pause)));
                        else Option("选择循环章节",()=>OpenPage(Page.Chapter));
                        Setting(FailureLimit==0?"卡关 · 持续重试":$"失败 {FailureLimit} 次暂停",
                            ()=>FailureLimit=FailureLimit==0?3:FailureLimit==3?5:0);
                    }
                    break;
                case Page.Chapter:
                    Begin("选择章节","选择已解锁的章节开始循环");
                    if(World!=null)foreach(var row in World.Chapters)
                    {
                        if(row.Id>World.CurrentChapterId)break;
                        uint id=row.Id;
                        Option(row.Name,()=>Change(()=>{showBattle=true;Request(Route.Chapter,id);}),id==Selected);
                    }
                    break;
                case Page.Rewards:
                    Begin("挂机收获","本次桌面挂机收益已自动结算");
                    BindReport();
                    Option("提醒 · "+(Quality==0?"全部":"品质 ≥ "+Quality),()=>OpenPage(Page.Quality));
                    Option("前往背包",()=>Request(Route.Gear));
                    break;
                case Page.Quality:
                    Begin("掉落提醒","仅筛选提示，所有掉落都会保留");
                    for(int n=0;n<=9;n++)
                    {
                        int q=n;
                        Option(q==0?"全部掉落":"品质 ≥ "+q,()=>{Quality=q;Apply();OpenPage(Page.Rewards);},q==Quality);
                    }
                    break;
                case Page.Settings:
                    Begin("桌面设置","神将左右拖动，滚轮缩放，双击返回游戏");
                    Option("桌面布局",()=>OpenPage(Page.Layout));
                    Option("大小与显示",()=>OpenPage(Page.Display));
                    Setting(Toggle("专注模式",quiet),()=>quiet=!quiet,quiet);
                    Setting(Toggle("桌面静音",muted),()=>muted=!muted,muted);
                    Setting(Toggle("全屏时避让",avoid),()=>avoid=!avoid,avoid);
                    Setting(Toggle("会议保护",privacy),()=>privacy=!privacy,privacy);
                    break;
                case Page.Layout:
                    Begin("桌面布局","选择要在桌面显示的内容");
                    Setting("仅显示打坐",()=>{showRole=true;showBattle=false;},showRole&&!showBattle);
                    Setting("仅显示战斗",()=>{showRole=false;showBattle=true;},!showRole&&showBattle);
                    Setting("打坐与战斗",()=>{showBattle=showRole=true;},showRole&&showBattle);
                    Option("移到本屏贴边",()=>Change(()=>{heroWindow.ResetPosition();armyWindow.ResetPosition();}));
                    break;
                case Page.Display:
                    Begin("大小与显示",$"打坐角色 {heroScale:P0}     战场 {battleScale:P0}");
                    Setting("放大主角",()=>Zoom(true,1));Setting("缩小主角",()=>Zoom(true,-1));
                    Setting("放大战场",()=>Zoom(false,1));Setting("缩小战场",()=>Zoom(false,-1));
                    Setting("不透明度 "+(opacity*100/255)+"%",()=>opacity=opacity==255?191:opacity==191?128:255);
                    Setting(Toggle("始终置顶",pin),()=>pin=!pin,pin);
                    break;
            }
            panel.Finish();
        }

        public void BindEntry(string name,Action open,string panelPath=null)
        {
            void Enter()
            {
                CloseEntries();
                panel.Close();
                open();
            }
            entries.Find(name).GetComponent<UnityEngine.UI.Button>().onClick.AddListener(Enter);
            if(panelPath!=null)panel.Shortcut(panelPath,Enter);
        }

        void CloseEntries()
        {
            if(!entries.gameObject.activeSelf)return;
            entries.gameObject.SetActive(false);
            nextRole=0;
        }

        void ClickRole(Vector2 position)
        {
            nextRole=0;
            if(StoryVisible)
            {
                var hit=heroPointer.Hit(position);
                if(story.Owns(hit))heroPointer.Click(hit);
                return;
            }
            if(!PageActive && taskDock.activeSelf && !State.UpgradePending && !effects.Playing &&
                heroPointer.ClickLink(position,mainTask.Goal.gameObject))return;
            if(entries.gameObject.activeSelf)
            {
                var button=heroPointer.Hit(position);
                if(button && button.transform.IsChildOf(entries)){heroPointer.Click(button);return;}
                CloseEntries();
                effects.Click(position);
                return;
            }
            if(effects.Click(position) || State.UpgradePending || effects.Playing)return;
            hero.AttachEntries(entries);
            entries.gameObject.SetActive(true);
            noticeUntil=0;
            Canvas.ForceUpdateCanvases();
        }

        void BindReport()
        {
            var report=GetReport();
            panel.Report(report.summary,report.presenter,report.rewards);
            reportDirty=false;
        }

        public void RefreshReport()
        {
            if(panel.Open && page==Page.Rewards)reportDirty=true;
        }

        public void OpenControls() => OpenPage(Page.Home);
        public void OpenCampaign() => OpenPage(Page.Battle);

        // Keep the role interactive while the destination loads and while its window is open.
        public void BeginPage()
        {
            PageActive=true;
            HideBattleGuide();
            story?.Hide();
            CloseEntries();
            panel.Close();
            heroWindow.ClearInput();
            armyWindow.ClearInput();
            controlWindow.ClearInput();
            nextRole=0;
            TickPage(false);
            if(!Application.isEditor)
            {
                QualitySettings.vSyncCount=oldSync;
                Application.targetFrameRate=oldRate;
                if(Screen.fullScreenMode!=FullScreenMode.Windowed || Screen.width!=PageWidth || Screen.height!=PageHeight)
                {
                    Screen.SetResolution(PageWidth,PageHeight,FullScreenMode.Windowed);
                    resized=true;
                }
            }
        }

        public void PollPageInput()
        {
            InputEvent(heroWindow,true);
            if(!disposed && PageActive)CheckEntries(heroWindow.Shown);
        }

        public void TickPage(bool reveal)
        {
            // The page owns its input, but background fights still advance and draw.
            armyWindow.ClearInput();
            controlWindow.ClearInput();
            TickStage();
#if UNITY_EDITOR_WIN
            if(PageVisible && input && inputEnabled)
                input.enabled=pageWindow && UnityEditor.EditorWindow.focusedWindow==pageWindow;
#endif
            if(!reveal || PageVisible)return;
            PageVisible=true;
            if(input)input.enabled=inputEnabled;
            AudioListener.pause=wasMuted;
#if UNITY_EDITOR_WIN
            ShowEditorPage();
#else
            DesktopWindow.SetPlayerVisible(player,true);
#endif
            if(heroWindow.Shown)heroWindow.Configure(locked,pin,privacy);
        }

        readonly DesktopWindow.PageClip pageClip = new DesktopWindow.PageClip();

        public void FitPage(DesktopWindowOutline outline, Transform frame)
        {
            if (!PageVisible || (!outline && !frame))
            {
                if (pageClip.Applied) pageClip.Dispose();
                return;
            }
#if UNITY_EDITOR_WIN
            if (!pageWindow || pageWindow.docked) return;
            var popup = pageClip.Applied ? IntPtr.Zero :
                DesktopWindow.FindPagePopup(pageWindow.position, UnityEditor.EditorGUIUtility.pixelsPerPoint);
            pageClip.Fit(popup, outline, frame);
#else
            if (Screen.fullScreenMode == FullScreenMode.Windowed) pageClip.Fit(player, outline, frame);
            else pageClip.Dispose();
#endif
        }

        void HidePageWindow()
        {
            pageClip.Dispose();
#if UNITY_EDITOR_WIN
            if(pageWindow)pageWindow.Close();
            pageWindow=null;
#else
            if(PageVisible)DesktopWindow.SetPlayerVisible(player,false);
#endif
        }

        public void EndPage()
        {
            HidePageWindow();
            CloseEntries();
            PageVisible=PageActive=false;
            if(input)input.enabled=false;
            AudioListener.pause=wasMuted || muted;
            heroWindow.ClearInput();
            armyWindow.ClearInput();
            controlWindow.ClearInput();
            if(heroWindow.Shown)heroWindow.Configure(locked,pin,privacy);
            redrawTerrain=true;
            nextRole=nextBattle=nextFullCheck=0;
        }

        void TickRole(bool actor,float now)
        {
            hero.Show(actor);
            effects.Tick(actor,!StoryVisible && !PageActive && CanUpgrade && !State.UpgradePending);
            if(!actor || now<nextRole)return;
            hero.State(State,Realm,Sex,quiet);
            if(effects.Playing)hero.Hint(string.Empty,0);
            else if(now<noticeUntil && !quiet)hero.Hint(notice,.3f);
            hero.Draw(heroWindow,heroScale,(byte)opacity,entries.gameObject.activeSelf?entries:null,
                StoryVisible?story.Dock:null);
            nextRole=now+(effects.Playing?.03f:quiet?.1f:.064f);
        }

        void InputEvent(DesktopWindow window,bool right)
        {
            var cmd=window.Poll();
            if(cmd==DesktopWindow.Command.None)return;
            if(PageActive && cmd!=DesktopWindow.Command.Click && cmd!=DesktopWindow.Command.ZoomIn &&
                cmd!=DesktopWindow.Command.ZoomOut && cmd!=DesktopWindow.Command.Restore)return;
            if(!right || cmd!=DesktopWindow.Command.Click)CloseEntries();
            switch(cmd)
            {
                case DesktopWindow.Command.DoubleClick:
                    if(right && (State.UpgradePending || effects.Playing))return;
                    goto case DesktopWindow.Command.Restore;
                case DesktopWindow.Command.Restore:Request(Route.Return);return;
                case DesktopWindow.Command.Hide:hidden=!hidden;break;
                case DesktopWindow.Command.ToggleBattle:
                    if(Busy)Request(Route.Pause);
                    else if(CanStart){showBattle=true;Request(Route.Start);}
                    else Note("请先返回主城处理剧情或结算");
                    break;
                case DesktopWindow.Command.ZoomIn:Zoom(right,1);break;
                case DesktopWindow.Command.ZoomOut:Zoom(right,-1);break;
                case DesktopWindow.Command.Click:
                    if(right){panel.Close();ClickRole(window.TakeTap());}
                    else if(panel.Open)panel.Close();
                    else OpenPage(Page.Battle);
                    return;
                case DesktopWindow.Command.TrayClick:
                    if(!locked && !hidden && showRole)goto case DesktopWindow.Command.Restore;
                    if(panel.Open)panel.Close();
                    else OpenPage(Page.Home);
                    return;
            }
            if(!disposed){panel.Close();Apply();}
        }

        void CheckEntries(bool actor)
        {
            if(!entries.gameObject.activeSelf)return;
            heroWindow.Pointer(out bool outside);
            if(!actor || outside || State.UpgradePending || effects.Playing)CloseEntries();
        }

        public void Tick()
        {
            if(StoryVisible)
            {
                if(!story.Current){story.Hide();nextRole=0;}
                else CloseEntries();
            }
            InputEvent(heroWindow,true);
            if(disposed || PageActive)return;
            InputEvent(armyWindow,false);
            if(disposed || PageActive)return;
            InputEvent(controlWindow,false);
            if(disposed || PageActive)return;
            if(!heroWindow.Recovery){Request(Route.Return);return;}
            if(panel.Open)
            {
                if((page==Page.Battle || page==Page.BattleOptions || page==Page.Chapter || page==Page.Home) &&
                   (Busy!=wasBusy || CanStart!=wasReady || CanResumeResult!=wasResult))
                    OpenPage(page==Page.Home?Page.Home:Page.Battle);
                if(page==Page.Rewards && reportDirty)
                {
                    // Keep the scroll position when more rewards arrive.
                    BindReport();
                    panel.Finish();
                }
                panel.Tick(armyWindow);
                if(disposed || PageActive)return;
            }
            TickStage();
        }

        void TickStage()
        {
            float now=Time.unscaledTime;
            if(now>=nextFullCheck)
            {
                nextFullCheck=now+.4f;
                heroCovered=avoid&&heroWindow.CoveredByFullscreen();
                battleCovered=avoid&&armyWindow.CoveredByFullscreen();
                var area=armyWindow.WorkArea();
                if(!area.Equals(battleArea)){battleArea=area;redrawTerrain=true;nextBattle=0;}
            }
            if(!Busy && BattleRoute.Party!=null)BattleRoute.Clear();
            if(previewBattle && (Busy || CanResumeResult || !showBattle))HideBattleGuide();
            bool map=!hidden&&!battleCovered && showBattle;
            bool fight=map && (Busy || CanResumeResult);
            bool actor=(showRole||StoryVisible)&&!hidden&&!heroCovered;
            CheckEntries(actor);
            if(!Application.isEditor && !PageActive)
            {
                int target=actor && effects.Playing?30:fight && Busy?(quiet?20:30):actor?15:10;
                if(QualitySettings.vSyncCount!=0) QualitySettings.vSyncCount=0;
                if(Application.targetFrameRate!=target)Application.targetFrameRate=target;
            }
            TickRole(actor,now);
            // Keep the map and settings available before the first fight and between sessions.
            // The moving army has no render target while idle.
            if(map!=terrain.Active || fight!=army.Active){nextBattle=0;redrawTerrain=true;}
            army.Show(fight);terrain.Show(map);battleControl.Show(map);
            if(map && (redrawTerrain || now>=nextBattle))
            {
                if(redrawTerrain)terrain.DrawGround(terrainWindow,battleArea,(byte)opacity);
                if(previewBattle)battleGuide.Show(!panel.Open);
                if(redrawTerrain || previewBattle)
                {
                    controlWindow.Dock(battleArea,0);
                    battleControl.Draw(controlWindow,1f,(byte)opacity);
                }
                if(fight)
                {
                    // Reserve travel room on narrow monitors and at high zoom.
                    float available=BattleRoute.Party!=null ? battleArea.width*.8f : battleArea.width;
                    float scale=Mathf.Min(battleScale*(compact?.57f:1f),available/army.Width);
                    int lift=Mathf.RoundToInt(terrain.StandingHeight-army.FootCenter*Mathf.Min(1f,scale));
                    armyWindow.Dock(battleArea,lift);
                    army.Battle(Playback,BattleRoute,armyWindow,battleArea,quiet,scale);
                    army.Draw(armyWindow,scale,(byte)opacity);
                }
                nextBattle=now+(quiet?.05f:.032f);
            }
            terrainWindow.Visible(map);
            armyWindow.Visible(fight);controlWindow.Visible(map);heroWindow.Visible(actor);
            if(map && redrawTerrain)
            {
                if(fight)armyWindow.Behind(controlWindow);
                terrainWindow.Behind(fight?armyWindow:controlWindow);
                redrawTerrain=false;
            }
            if(!PageActive && !ready && (actor || map))
            {
                ready=true;
                DesktopWindow.SetPlayerVisible(player,false);
            }
        }

        public void Dispose()
        {
            if(disposed)return;
            disposed=true;
            pageClip.Dispose();
#if UNITY_EDITOR
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload-=Dispose;
            HidePageWindow();
#endif
            if(resized)Screen.SetResolution(originalWidth,originalHeight,originalMode);
            if(ready)DesktopWindow.SetPlayerVisible(player,true);
            if(input)input.enabled=inputEnabled;
            AudioListener.pause=wasMuted;
            Application.runInBackground=wasBackground;
            if(!Application.isEditor){QualitySettings.vSyncCount=oldSync;Application.targetFrameRate=oldRate;}
            panel?.Dispose();controlWindow?.Dispose();terrainWindow?.Dispose();armyWindow?.Dispose();heroWindow?.Dispose();
            hero?.Dispose();army?.Dispose();terrain?.Dispose();battleControl?.Dispose();
            if(layout)Object.Destroy(layout);
            PlayerPrefs.Save();
        }
    }
}
#endif
