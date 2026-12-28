#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
using System;
using System.Collections.Generic;
using ProjectX.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

namespace ProjectX.UI
{
    public sealed class DesktopSession : IDisposable
    {
        public enum Route { Return, Realm, World, Home, Garden, Alchemy, Library, Spirit, Gear, Start, Loop, Pause, Chapter }
        internal static readonly string Prefix=string.IsNullOrEmpty(Environment.GetEnvironmentVariable("PROJECTX_OFFLINE_CHECK"))
            ?"ProjectX.Desktop.":"ProjectX.Check.Desktop.";
        public Action<Route,uint> Requested;
        public Func<string> GetReport;
        public string BattleStatus="右键开始推图";
        public bool Busy, CanStart, CanResumeResult, AutoNext, Retry, AlertHerbs, AlertPills, AlertBooks;
        public uint Selected;
        public string RealmName;
        public JingJieDefinition Realm;
        public JingJieViewState State;
        public byte Sex;
        public WorldStore World;
        public HeroStore Heroes;
        int weather,scenery,companionId,companionPicture,companionSlot=-1,companionCount=-1;
        string companionName;
        bool GateUnlocked => World!=null && World.Chapters.Count>0 && World.CurrentChapterId>World.Chapters[0].Id;
        public void Treasure()=>army?.Treasure();
        void UpdateCompanion()
        {
            if(Heroes==null || !Heroes.HasAuthoritativeState)return;
            int follow=Heroes.FollowHeroId;
            if(companionCount==Heroes.Count && companionSlot==follow && companionPicture>=0)return;
            companionSlot=follow;companionCount=Heroes.Count;
            companionName=null;
            companionPicture=0;
            if(companionId<0 || Heroes.Count==0)return;
            if(!Heroes.TryGet(companionId==0?follow:companionId,out var member))
                member=Heroes.Items[0];
            if(!HeroCatalog.TryGet(member.Id,out var def))return;
            companionName=member.Name;companionPicture=def.Picture;
        }
        public WorldBattlePlaybackPresenter Playback;
        public GardenEnvelope Garden;
        public AlchemyEnvelope Alchemy;
        public int Quality {get;private set;}
        public int FailureLimit {get;private set;}
        public bool Hidden => hidden;
        public bool IsIsland => island;
        public bool Compact => compact;
        public bool Quiet => quiet;
        public string Diagnostics => $"hero={heroWindow?.Shown} {heroWindow?.Width}x{heroWindow?.Height} battle={armyWindow?.Shown} {armyWindow?.Width}x{armyWindow?.Height} units={army?.LiveUnits} tray={heroWindow?.HasTray} switches={heroWindow?.IslandShortcut}/{heroWindow?.BattleShortcut} shortcuts={heroWindow?.HideShortcut}/{heroWindow?.RestoreShortcut} locked={locked} hidden={hidden} island={island}";

        readonly GameObject layout;
        readonly IntPtr player;
        readonly DesktopWindow heroWindow,armyWindow;
        readonly DesktopProjection hero,home,army;
        readonly bool wasBackground,wasMuted;
        readonly int oldRate,oldSync;
        readonly EventSystem input;
        readonly bool inputEnabled;
        bool hidden,locked,quiet,muted,pin,island,compact,showRole,showBattle,avoid,privacy;
        bool heroCovered,battleCovered,ready,disposed;
        float heroScale,battleScale,nextFullCheck,nextRole,nextBattle,nextHome;
        int opacity;
        readonly List<string> menu=new List<string>();
        readonly List<Action> actions=new List<Action>();
        int page;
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
                heroWindow=new DesktopWindow("Realm",true,player);
                armyWindow=new DesktopWindow("World",false,player);
                layout=Object.Instantiate(prefab);
                layout.name="DesktopStage";
                hero=new DesktopProjection(layout.transform.Find("Meditation"),0);
                home=new DesktopProjection(layout.transform.Find("Island"),1);
                army=new DesktopProjection(layout.transform.Find("Battle"),2);
                layout.SetActive(true);
                Load();
                Apply();
                Application.runInBackground=true;
                if(!Application.isEditor && input)input.enabled=false;
                Note("右键菜单  ·  拖动移动",4);
            }
            catch { Dispose();throw; }
        }

        static bool Read(string key,bool initial)=>PlayerPrefs.GetInt(Prefix+key,initial?1:0)==1;
        void Load()
        {
            island=Read("Island",false);
            scenery=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Scenery",0),0,1);
            weather=Mathf.Clamp(PlayerPrefs.GetInt(Prefix+"Weather",1),0,2);
            companionId=PlayerPrefs.GetInt(Prefix+"Companion",0);
            compact=Read("Compact",true);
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
            bool allowed=heroWindow.Configure(locked,pin,privacy) & armyWindow.Configure(locked,pin,privacy);
            if(privacy && !allowed)
            {
                privacy=false;
                heroWindow.Configure(locked,pin,false);
                armyWindow.Configure(locked,pin,false);
                Note("当前系统不支持会议保护");
            }
            Remember("Island",island);Remember("Compact",compact);Remember("Role",showRole);
            PlayerPrefs.SetInt(Prefix+"Scenery",scenery);
            PlayerPrefs.SetInt(Prefix+"Weather",weather);
            PlayerPrefs.SetInt(Prefix+"Companion",companionId);
            Remember("Battle",showBattle);Remember("Pinned",pin);Remember("Avoid",avoid);
            Remember("Quiet",quiet);Remember("Mute",muted);Remember("Privacy",privacy);
            PlayerPrefs.SetFloat(Prefix+"RoleScale",heroScale);
            PlayerPrefs.SetFloat(Prefix+"BattleScale",battleScale);
            PlayerPrefs.SetInt(Prefix+"Opacity",opacity);
            PlayerPrefs.SetInt(Prefix+"Quality",Quality);
            PlayerPrefs.SetInt(Prefix+"Fail",FailureLimit);
            AudioListener.pause=muted||wasMuted;
            nextFullCheck=nextRole=nextBattle=nextHome=0;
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

        void Request(Route route,uint value=0) => Requested?.Invoke(route,value);
        void Add(string label,Action act=null,bool check=false)
        {
            menu.Add(string.IsNullOrEmpty(label)?"":(act==null?"#":check?"+":"")+label);
            actions.Add(act);
        }
        void BuildMenu(bool right)
        {
            menu.Clear();actions.Clear();
            if(page>1)Add("‹  返回上级",()=>page=1);
            if(page==2)
            {
                Add("仅显示打坐",()=>{showRole=true;showBattle=false;island=false;},showRole&&!showBattle&&!island);
                Add("仅显示战斗",()=>{showRole=false;showBattle=true;},!showRole&&showBattle);
                Add("打坐与战斗",()=>{showBattle=showRole=true;island=false;},showRole&&showBattle&&!island);
                Add("悬浮洞府与战斗",()=>{showBattle=showRole=island=true;},showRole&&showBattle&&island);
                Add("只显示洞府",()=>{showRole=island=true;showBattle=false;},island&&!showBattle);
                Add("");
                Add("主角与洞府  "+heroScale.ToString("P0"));
                Add("放大主角",()=>Zoom(true,1)); Add("缩小主角",()=>Zoom(true,-1));
                Add("战场  "+battleScale.ToString("P0"));
                Add("放大战场",()=>Zoom(false,1));Add("缩小战场",()=>Zoom(false,-1));
                Add("不透明度  "+(opacity*100/255)+"%   ·   切换",()=>opacity=opacity==255?191:opacity==191?128:255);
                Add("移到鼠标所在屏幕并贴边",()=>{heroWindow.ResetPosition();armyWindow.ResetPosition();});
                Add("始终置顶",()=>pin=!pin,pin);
                Add("其他程序全屏时避让",()=>avoid=!avoid,avoid);
                Add("会议保护（依赖系统支持）",()=>privacy=!privacy,privacy);
                return;
            }
            if(page==3)
            {
                Add("本次桌面挂机  ·  已自动结算");
                foreach(string line in (GetReport?.Invoke()??"").Split('\n'))Add(line);
                Add("");
                Add("掉落提醒  ·  "+(Quality==0?"全部":"品质 ≥ "+Quality),()=>page=4);
                Add("前往背包",()=>Request(Route.Gear));
                return;
            }
            if(page==4)
            {
                Add("只筛选收获提示，保留全部物品");
                for(int n=0;n<=9;n++)
                {
                    int q=n;
                    Add(q==0?"全部掉落":"品质 ≥ "+q,()=>Quality=q,q==Quality);
                }
                return;
            }
            if(page==5)
            {
                Add("仅在空闲时开始已解锁的章节");
                if(World!=null)
                {
                    foreach(var row in World.Chapters)
                    {
                        if(row.Id>World.CurrentChapterId)break;
                        uint id=row.Id;
                        Add(row.Name,()=>{showBattle=true;Request(Route.Chapter,id);},id==Selected);
                    }
                }
                return;
            }
            if(page==6)
            {
                Add("灵园"+(AlertHerbs?"   ·   可收获":""),()=>Request(Route.Garden));
                Add("炼丹房"+(AlertPills?"   ·   可收丹":""),()=>Request(Route.Alchemy));
                Add("聚灵阵",()=>Request(Route.Spirit));
                Add("藏书阁"+(AlertBooks?"   ·   可激活":""),()=>Request(Route.Library));
                Add("进入完整洞府",()=>Request(Route.Home));
                return;
            }
            if(page==7)
            {
                UpdateCompanion();
                Add("洞府景观");
                Add("云中仙宫",()=>{showRole=island=true;scenery=0;},scenery==0 || !GateUnlocked);
                if(GateUnlocked)Add("星河天门",()=>{showRole=island=true;scenery=1;},scenery==1);
                else Add("星河天门   ·   通关第一章后解锁");
                Add("");
                Add("晴空",()=>{showRole=island=true;weather=0;},weather==0);
                Add("流云",()=>{showRole=island=true;weather=1;},weather==1);
                Add("飞雪",()=>{showRole=island=true;weather=2;},weather==2);
                Add("");
                Add("护法    "+(companionName??"无")+"    ›",()=>page=8);
                return;
            }
            if(page==8)
            {
                Add("关闭护法",()=>{companionId=-1;companionSlot=-2;},companionId<0);
                Add("自动跟随",()=>{companionId=0;companionSlot=-2;showRole=island=true;},companionId==0);
                if(Heroes!=null)foreach(var member in Heroes.Items)
                {
                    int id=member.Id;
                    Add(member.Name,()=>{companionId=id;companionSlot=-2;showRole=island=true;},companionId==id);
                }
                return;
            }
            Add("返回完整游戏"+(heroWindow.RestoreShortcut?"\tCtrl+Alt+F10":""),()=>Request(Route.Return));
            if(State!=null)
                Add($"{RealmName}   {State.Experience:N0} / {State.RequiredExperience:N0}    进入境界",()=>Request(Route.Realm));
            Add("洞府管理    ›",()=>page=6);
            Add("洞府景观、天气与护法    ›",()=>page=7);
            Add("查看挂机收获    ›",()=>page=3);
            Add("");
            Add(BattleStatus);
            if(!CanResumeResult && (CanStart || Busy))
            {
                Add("自动推图   ·   推进下一章"+(!Busy&&heroWindow.BattleShortcut?"\tCtrl+Alt+F8":""),()=>{showBattle=true;Request(Route.Start);},Busy&&AutoNext);
                Add("循环刷本章",()=>{showBattle=true;Request(Route.Loop);},Busy&&Retry&&!AutoNext);
                if(!Busy)Add("选择章节循环    ›",()=>page=5);
                if(Busy)Add("本场结束后停战"+(heroWindow.BattleShortcut?"\tCtrl+Alt+F8":""),()=>Request(Route.Pause));
                Add("卡关保护   ·   "+(FailureLimit==0?"持续重试":"同一关失败 "+FailureLimit+" 次暂停"),
                    ()=>FailureLimit=FailureLimit==0?3:FailureLimit==3?5:0);
            }
            Add(CanResumeResult?"查看战斗结算":"进入副本",()=>Request(Route.World));
            Add("");
            Add((island?"收起洞府，切回打坐":"展开悬浮洞府")+(heroWindow.IslandShortcut?"\tCtrl+Alt+F7":""),()=>{island=!island;showRole=true;});
            Add(compact?"切换完整战场":"切换迷你战场",()=>{compact=!compact;showBattle=true;});
            Add("布局、缩放与显示    ›",()=>page=2);
            Add("专注模式   ·   精简特效和提示",()=>quiet=!quiet,quiet);
            Add("桌面版静音",()=>muted=!muted,muted);
            if(heroWindow.HasTray)Add("鼠标完全穿透(&P)   ·   托盘可解锁",()=>locked=!locked,locked);
            if(heroWindow.HasTray || heroWindow.HideShortcut)
                Add((hidden?"显示桌面版":"隐藏并继续挂机")+(heroWindow.HideShortcut?"\tCtrl+Alt+F9":""),()=>hidden=!hidden);
        }

        void InputEvent(DesktopWindow window,bool right)
        {
            var cmd=window.Poll();
            if(cmd==DesktopWindow.Command.None)return;
            switch(cmd)
            {
                case DesktopWindow.Command.Restore:Request(Route.Return);return;
                case DesktopWindow.Command.Hide:hidden=!hidden;break;
                case DesktopWindow.Command.ToggleIsland:island=!island;showRole=true;break;
                case DesktopWindow.Command.ToggleBattle:
                    if(Busy)Request(Route.Pause);
                    else if(CanStart){showBattle=true;Request(Route.Start);}
                    else Note("请先返回主城处理剧情或结算");
                    break;
                case DesktopWindow.Command.ZoomIn:Zoom(right,1);break;
                case DesktopWindow.Command.ZoomOut:Zoom(right,-1);break;
                case DesktopWindow.Command.Click:
                case DesktopWindow.Command.Menu:
                    page=0;
                    do
                    {
                        BuildMenu(right);
                        page=0;
                        int picked=window.Menu(menu);
                        if(picked<0||picked>=actions.Count)return;
                        actions[picked]?.Invoke();
                        if(disposed)return;
                        if(page==1)page=-1;
                    }while(page!=0);
                    break;
            }
            if(!disposed)Apply();
        }

        public void Tick()
        {
            InputEvent(heroWindow,true);
            if(disposed)return;
            InputEvent(armyWindow,false);
            if(disposed)return;
            if(!heroWindow.Recovery){Request(Route.Return);return;}
            float now=Time.unscaledTime;
            if(now>=nextFullCheck)
            {
                nextFullCheck=now+.4f;
                heroCovered=avoid&&heroWindow.CoveredByFullscreen();
                battleCovered=avoid&&armyWindow.CoveredByFullscreen();
            }
            bool fight=showBattle&&!hidden&&!battleCovered && (Busy||CanResumeResult||!showRole);
            bool actor=showRole&&!hidden&&!heroCovered;
            if(!Application.isEditor)
            {
                int target=fight && Busy?(quiet?20:30):actor?15:10;
                if(QualitySettings.vSyncCount!=0) QualitySettings.vSyncCount=0;
                if(Application.targetFrameRate!=target)Application.targetFrameRate=target;
            }
            hero.Show(actor&&!island);home.Show(actor&&island);army.Show(fight);
            var current=island?home:hero;
            if(actor && now>=nextRole)
            {
                current.State(State,Realm,Sex,quiet);
                if(island && now>=nextHome)
                {
                    home.Home(Garden,Alchemy,!quiet&&AlertHerbs,!quiet&&AlertPills);
                    nextHome=now+.5f;
                    UpdateCompanion();
                }
                if(island)home.Decorate(GateUnlocked?scenery:0,quiet?0:weather,quiet?0:companionPicture);
                if(now<noticeUntil && !quiet) current.Hint(notice,.3f);
                current.Draw(heroWindow,heroScale,(byte)opacity);
                nextRole=now+(quiet?.1f:.064f);
            }
            if(fight && now>=nextBattle)
            {
                army.Battle(Playback,quiet);
                if(!quiet||army.LiveUnits==0)army.Hint(!actor && !quiet && now<noticeUntil?notice:BattleStatus,.5f);
                army.Draw(armyWindow,battleScale*(compact?.57f:1),(byte)opacity);
                nextBattle=now+(quiet?.05f:.032f);
            }
            heroWindow.Visible(actor);armyWindow.Visible(fight);
            if(!ready && (actor || fight))
            {
                ready=true;
                DesktopWindow.SetPlayerVisible(player,false);
            }
        }

        public void Dispose()
        {
            if(disposed)return;
            disposed=true;
            if(ready)DesktopWindow.SetPlayerVisible(player,true);
            if(input && !Application.isEditor)input.enabled=inputEnabled;
            AudioListener.pause=wasMuted;
            Application.runInBackground=wasBackground;
            if(!Application.isEditor){QualitySettings.vSyncCount=oldSync;Application.targetFrameRate=oldRate;}
            armyWindow?.Dispose();heroWindow?.Dispose();
            hero?.Dispose();home?.Dispose();army?.Dispose();
            if(layout)Object.Destroy(layout);
            PlayerPrefs.Save();
        }
    }
}
#endif
