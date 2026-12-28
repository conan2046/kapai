#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        // Fixed local smoke route. Never redirect a normal save or accept a path or input script.
        private static string OfflineCheckRoot()
        {
            string arg = Environment.GetEnvironmentVariable("PROJECTX_OFFLINE_CHECK");
            if (string.IsNullOrEmpty(arg)) return null;
            Guid id = Guid.ParseExact(arg.Split('|')[1], "N");
            return Path.Combine(Application.temporaryCachePath, "ProjectX-Checks", id.ToString("N"));
        }

        private static bool CheckPress(Selectable button)
        {
            if (!button || !button.isActiveAndEnabled || !button.IsInteractable() || !EventSystem.current) return false;
            var rect = (RectTransform)button.transform;
            var canvas = button.GetComponentInParent<Canvas>().rootCanvas;
            var p = new PointerEventData(EventSystem.current);
            p.position = RectTransformUtility.WorldToScreenPoint(
                canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                rect.TransformPoint(rect.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(p, hits);
            if (hits.Count == 0) return false;
            var hit = hits[0].gameObject;
            if (ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit) != button.gameObject
                && !hit.transform.IsChildOf(rect))
            {
                if (button.name == "btn_ReturnToCity" || button.name == "btn_fuben" || button.name == "Panel")
                    Debug.Log($"[OfflineCheck] blocked {button.name} by {hit.name} pos={p.position}");
                return false;
            }
            if (button.name == "btn_ReturnToCity" && (p.position.x > Screen.width * .2f ||
                p.position.y < Screen.height * .85f)) return false;
            Debug.Log($"[OfflineCheck] press {button.name} hit={hit.name} position={p.position}");
            p.pointerCurrentRaycast = p.pointerPressRaycast = hits[0];
            p.pressPosition = p.position;
            p.pointerPress = ExecuteEvents.ExecuteHierarchy(hit, p, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.ExecuteHierarchy(hit, p, ExecuteEvents.pointerUpHandler);
            ExecuteEvents.ExecuteHierarchy(hit, p, ExecuteEvents.pointerClickHandler);
            return true;
        }

        private static bool CheckClick(string key, string label = null)
        {
            return FindObjectsOfType<Selectable>().Any(b => b.name == key
                && (label == null || b.GetComponentsInChildren<Text>().Any(t => t.text.Contains(label)))
                && CheckPress(b));
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr FindWindow(string className,string windowName);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool PostMessage(IntPtr hwnd,uint msg,IntPtr w,IntPtr l);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern bool IsWindowVisible(IntPtr hwnd);
        static IntPtr CheckIslandWindow() => FindWindow("ProjectX.Island."+System.Diagnostics.Process.GetCurrentProcess().Id,
            "ProjectX.Check.Desktop.Realm");
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hwnd,int index);
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
        static extern IntPtr FindWindowEx(IntPtr parent,IntPtr previous,string className,string title);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
        static int checkedDesktopPopup;
        static bool CheckDesktopPopup(bool tray)
        {
            IntPtr hwnd=CheckIslandWindow();
            if(hwnd==IntPtr.Zero || !PostMessage(hwnd,tray?0x8001u:0x205u,IntPtr.Zero,tray?(IntPtr)0x205:IntPtr.Zero))return false;
            int process=System.Diagnostics.Process.GetCurrentProcess().Id;
            checkedDesktopPopup=0;
            System.Threading.ThreadPool.QueueUserWorkItem(_=>{
                for(int i=0;i<50;i++)
                {
                    System.Threading.Thread.Sleep(40);
                    IntPtr menu=IntPtr.Zero;
                    while((menu=FindWindowEx(IntPtr.Zero,menu,"#32768",null))!=IntPtr.Zero)
                    {
                        GetWindowThreadProcessId(menu,out uint pid);
                        if(pid!=process || !IsWindowVisible(menu))continue;
                        System.Threading.Interlocked.Exchange(ref checkedDesktopPopup,1);
                        PostMessage(menu,0x102,(IntPtr)'p',IntPtr.Zero);
                        System.Threading.Thread.Sleep(420);
                        if(IsWindowVisible(menu))PostMessage(hwnd,0x1F,IntPtr.Zero,IntPtr.Zero);
                        return;
                    }
                }
                PostMessage(hwnd,0x1F,IntPtr.Zero,IntPtr.Zero);
            });
            return true;
        }
        bool DesktopCheckKey(int key)
        {
            IntPtr hwnd=CheckIslandWindow();
            Debug.Log($"[DesktopCheck] key={key} handle={hwnd} state={desktop?.Diagnostics}");
            return hwnd!=IntPtr.Zero && PostMessage(hwnd,0x312,(IntPtr)key,IntPtr.Zero);
        }
        static bool CheckDesktopFrame(string name,string suffix="")
        {
            var tex=Resources.FindObjectsOfTypeAll<Texture2D>().FirstOrDefault(t=>t.name=="Desktop."+name+".Readback");
            if(!tex)return false;
            File.WriteAllBytes(Path.Combine(OfflineCheckRoot(),name+suffix+".png"),tex.EncodeToPNG());
            int visible=0,solid=0;
            var raw=tex.GetRawTextureData<Color32>();
            for(int i=0;i<raw.Length;i++)
            {
                if(raw[i].a>20)visible++;
                if(raw[i].a>=200)solid++;
            }
            Debug.Log($"[DesktopCheck] {name} {tex.width}x{tex.height} visible={visible} solid={solid} total={raw.Length}");
            return solid>100 && visible<raw.Length*.92f;
        }

        private IEnumerator RunOfflineCheck()
        {
            Application.runInBackground = true;
            string mode = Environment.GetEnvironmentVariable("PROJECTX_OFFLINE_CHECK").Split('|')[0];
            bool retry = mode == "retry";
            bool final = mode == "last" || mode == "both";
            bool progression = final || mode == "frontier";
            bool resume = mode == "resume" || mode=="desktop" || progression;
            bool observedDeferred = false;
            bool resumed = false;
            bool loss = retry || mode == "loss";
            string phase = "title";
            float start = Time.realtimeSinceStartup, nextLog = start;
            uint last = 0;
            int count = 0;
            Debug.Log($"[OfflineCheck] root={OfflineCheckRoot()} retry={retry} loss={loss} resume={resume}");
            while (Time.realtimeSinceStartup - start < (mode=="desktop"?100:360))
            {
                yield return new WaitForSecondsRealtime(.35f);
                int step = CurrentStoryStep;
                var replay = services.WorldBattleReplay;
                if (Time.realtimeSinceStartup >= nextLog)
                {
                    Debug.Log($"[OfflineCheck] phase={phase} step={step} slot={activeSaveSlotId} stage={GetWorldSelectedStageId()} status={status}");
                    nextLog = Time.realtimeSinceStartup + 5;
                }
                if (phase == "title")
                {
                    if (CheckClick(resume ? "Btn_Old" : "Btn_New")) phase = resume ? "enter" : "role";
                }
                else if (phase == "enter")
                {
                    if (CheckClick("Btn_Enter")) phase = "reload";
                }
                else if (phase == "reload")
                {
                    if (CheckClick("Btn_Confirm")) continue;
                    if (step >= 0 && activeSaveSlotId == 1 && GetPlayerRoleId() > 0 && services.Player.IsLoaded)
                    {
                        Debug.Log($"[OfflineCheck] reloaded step={step} role={GetPlayerRoleId()} slot={activeSaveSlotId}");
                        phase = mode=="desktop"?"desktop-hub":progression ? "world" : "pass";
                    }
                }
                else if (phase == "desktop-hub")
                {
                    if (CheckClick("Btn_Confirm")) continue;
                    if (CheckClick("Head") || CheckClick("btn_jingjie")) phase = "desktop-system";
                }
                else if (phase == "desktop-system")
                {
                    if (CheckClick("Button4_Runtime")) phase = "desktop-settings";
                }
                else if (phase == "desktop-settings")
                {
                    if (!IsSettingsOpen) continue;
                    ScreenCapture.CaptureScreenshot(Path.Combine(OfflineCheckRoot(),"settings.png"));
                    yield return new WaitForEndOfFrame();
                    yield return null;
                    Debug.Log($"[DesktopCheck] ready={DesktopReady} step={step} chapter={services.World.CurrentChapterId} realm={services.JingJie.CurrentId} role={GetPlayerRoleId()}");
                    if (!CheckClick("DesktopMode")) break;
                    phase = "desktop-meditate";
                }
                else if (phase == "desktop-meditate")
                {
                    if (desktop == null || !IsWindowVisible(CheckIslandWindow())) break;
                    yield return new WaitForSecondsRealtime(1.2f);
                    Debug.Log($"[DesktopCheck] active={DesktopActive} canStart={CanDesktopFight} world={services.World.CurrentChapterId} status={desktop?.BattleStatus}");
                    if (!CheckDesktopFrame(desktop.IsIsland?"Island":"Meditation") || !DesktopCheckKey(0x5053)) break;
                    phase="desktop-island";
                }
                else if (phase=="desktop-island")
                {
                    yield return new WaitForSecondsRealtime(.85f);
                    if (desktop==null || !CheckDesktopFrame(desktop.IsIsland?"Island":"Meditation") || !DesktopCheckKey(0x5053)) break;
                    if(!DesktopCheckKey(0x5051))break;
                    phase="desktop-hide";
                }
                else if (phase=="desktop-hide")
                {
                    if (desktop==null || !desktop.Hidden || IsWindowVisible(CheckIslandWindow()) || !DesktopCheckKey(0x5051))break;
                    phase="desktop-restore";
                }
                else if (phase=="desktop-restore")
                {
                    if (desktop==null || desktop.Hidden || !IsWindowVisible(CheckIslandWindow()) || !CanDesktopFight || !DesktopCheckKey(0x5054))break;
                    phase="desktop-run";
                }
                else if (phase=="desktop-run")
                {
                    if (desktop==null)break;
                    if (desktop.Playback==null || !replay.HasAuthoritativeReplay || replay.FightId==last || replay.Actions.Count==0)continue;
                    last=replay.FightId;
                    count++;
                    yield return new WaitForSecondsRealtime(.45f);
                    Debug.Log($"[DesktopCheck] fight={last} actions={replay.Actions.Count} stage={GetWorldSelectedStageId()} units={replay.Units.Count} won={replay.Won} bg={worldBattleBackgrounded} {desktop?.Diagnostics} {DesktopReport()}");
                    if (!worldBattleBackgrounded || !CheckDesktopFrame("Battle",count.ToString()))break;
                    if(count==1)
                    {
                        yield return new WaitForSecondsRealtime(1.1f);
                        CheckDesktopFrame("Battle","motion");
                    }
                    if(count==2)
                    {
                        if(!DesktopCheckKey(0x5054))break;
                        phase="desktop-pause";
                    }
                }
                else if (phase=="desktop-pause")
                {
                    if(desktop==null)break;
                    if(DesktopBusy || desktopStop)continue;
                    Debug.Log("[DesktopCheck] stop "+DesktopReport());
                    if(!CheckDesktopPopup(false))break;
                    phase="desktop-popup";
                }
                else if (phase=="desktop-popup")
                {
                    yield return new WaitForSecondsRealtime(.8f);
                    bool locked=(GetWindowLong(CheckIslandWindow(),-20)&0x20)!=0;
                    Debug.Log($"[DesktopCheck] nativePopup={checkedDesktopPopup} clickThrough={locked} {desktop?.Diagnostics}");
                    if (checkedDesktopPopup==0 || desktop==null)break;
                    if(locked)
                    {
                        if(!CheckDesktopPopup(true))break;
                        yield return new WaitForSecondsRealtime(1);
                        bool unlocked=(GetWindowLong(CheckIslandWindow(),-20)&0x20)==0;
                        Debug.Log($"[DesktopCheck] trayPopup={checkedDesktopPopup} unlocked={unlocked}");
                        if(!unlocked)break;
                    }
                    if(!DesktopCheckKey(0x5052))break;
                    phase="desktop-return";
                }
                else if (phase=="desktop-return")
                {
                    yield return new WaitForSecondsRealtime(2);
                    if(DesktopActive || CheckIslandWindow()!=IntPtr.Zero || services.UiStack.Current!=mainView || !EventSystem.current || !EventSystem.current.enabled || WorldChainRunning)break;
                    if(!CheckClick("Head") && !CheckClick("btn_jingjie"))break;
                    phase="pass";
                }
                else if (phase == "world")
                {
                    if (step == 0 && CheckClick("btn_fuben")) phase = "select";
                }
                else if (phase == "select")
                {
                    if (services.World.CurrentChapterId != (final ? 1127 : 1005)) continue;
                    if (!final && services.World.SelectedChapterId == 1005)
                    {
                        CheckClick("btn_1");
                        continue;
                    }
                    if (GetWorldSelectedStageId() != (final ? 11270 : 10001)) continue;
                    if (!worldChainAutoNext) CheckClick("CheckBox_2");
                    else if (worldChainAuto != (mode == "both")) CheckClick("CheckBox_1");
                    else if (CheckClick("Button_1", "挑战")) phase = "chain";
                }
                else if (phase == "chain")
                {
                    if (!replay.HasAuthoritativeReplay || replay.FightId == last || replay.Actions.Count == 0) continue;
                    last = replay.FightId;
                    count++;
                    uint target = final ? 11270u : count <= 6 ? (uint)(10000 + count) : 10043u;
                    Debug.Log($"[OfflineCheck] chain mode={mode} count={count} fight={last} stage={GetWorldSelectedStageId()} target={target} won={replay.Won} auto={worldChainAuto} autoNext={worldChainAutoNext}");
                    if (GetWorldSelectedStageId() != target || !worldChainAutoNext || worldChainAuto != (mode == "both")) break;
                    if (count == (final ? 2 : 7)) phase = "pass";
                    else if (!replay.Won) break;
                    else if (replay.CanSkip) CheckClick("btn_jump");
                }
                else if (phase == "role")
                {
                    var field = FindObjectsOfType<InputField>().FirstOrDefault(b => b.isActiveAndEnabled);
                    if (field && CheckPress(field))
                    {
                        field.text = "青瞳试行";
                        phase = "create";
                    }
                }
                else if (phase == "create")
                {
                    if (CheckClick("btn_Start")) phase = "tutorial";
                }
                else if (phase == "tutorial")
                {
                    if (CheckClick("Btn_Confirm")) continue;
                    switch (step)
                    {
                        case 1:
                        case 3: CheckClick("DialogUI"); break;
                        case 2: CheckClick("btn_jingjie"); break;
                        case 17: CheckClick("Button", "升级"); break;
                        case 15: if (!CheckClick("CloseBtn")) CheckClick("btn_jingjie"); break;
                        case 6:
                            if (!IsWorldOpen) { CheckClick("btn_fuben"); break; }
                            if (GetWorldSelectedStageId() != 10001) break;
                            if (worldChainAuto != retry) CheckClick("CheckBox_1");
                            else if (CheckClick("Button_1", "挑战")) phase = "battle";
                            break;
                    }
                }
                else if (phase == "battle")
                {
                    if (replay.HasAuthoritativeReplay && replay.FightId != last && replay.Actions.Count > 0)
                    {
                        last = replay.FightId;
                        count++;
                        Debug.Log($"[OfflineCheck] fight={last} stage={GetWorldSelectedStageId()} won={replay.Won} actions={replay.Actions.Count} auto={worldChainAuto} next={worldChainNextStageId} role={GetPlayerRoleId()}");
                        if (replay.Won == loss || worldChainAuto != retry ||
                            GetWorldSelectedStageId() != (loss ? 10001 : 10000 + count)) break;
                        if (retry && count == 2) phase = "pass";
                        if (!loss && (count == 2 || count == 6))
                        {
                            yield return new WaitForSecondsRealtime(1.2f);
                            ScreenCapture.CaptureScreenshot(Path.Combine(OfflineCheckRoot(), "battle-" + count + ".png"));
                            yield return new WaitForEndOfFrame();
                            yield return null;
                            if (!CheckClick("btn_ReturnToCity")) break;
                            yield return new WaitForSecondsRealtime(.7f);
                            Debug.Log($"[OfflineCheck] background={worldBattleBackgrounded} main={services.UiStack.Current == mainView} world={IsWorldOpen} playback={worldBattleWorldPresenter.IsVisible} running={WorldChainRunning}");
                            if (!worldBattleBackgrounded || services.UiStack.Current != mainView
                                || !mainView.GameObject.activeInHierarchy || IsWorldOpen
                                || worldBattleWorldPresenter.IsVisible || !WorldChainRunning) break;
                            Debug.Log($"[OfflineCheck] city fight={last} HUD={mainView.GameObject.activeInHierarchy}");
                            if (count == 6) resumed = true;
                            if (!CheckClick("btn_fuben")) break;
                            yield return new WaitForSecondsRealtime(.5f);
                            if (!IsWorldOpen || !worldBattleWorldPresenter.IsVisible || worldBattleBackgrounded
                                || replay.FightId != last || services.UiStack.Current != worldView) break;
                            Debug.Log($"[OfflineCheck] resumed fight={replay.FightId} stage={GetWorldSelectedStageId()}");
                        }
                        if ((mode == "loss" || resumed) && !observedDeferred)
                        {
                            yield return new WaitForSecondsRealtime(.25f);
                            if (!CheckClick("btn_ReturnToCity")) break;
                            phase = "city";
                            continue;
                        }
                        if (!retry && replay.CanSkip) CheckClick("btn_jump");
                    }
                    if (worldOutcomePresenter?.IsBattleVisible == true)
                    {
                        if (retry || count != (loss ? 1 : 6)) break;
                        Debug.Log($"[OfflineCheck] result fight={last} next={worldChainNextStageId} auto={worldChainAuto}");
                        if (loss && worldChainNextStageId != 10001) break;
                        yield return new WaitForSecondsRealtime(4);
                        if (replay.FightId != last || worldOutcomePresenter?.IsBattleVisible != true) break;
                        if (CheckClick("Panel")) phase = "closed";
                    }
                }
                else if (phase == "city")
                {
                    if (services.UiStack.Current != mainView || IsWorldOpen || worldOutcomePresenter?.IsBattleVisible == true) break;
                    if (!worldResultWaitingInCity) continue;
                    if (WorldChainRunning || replay.FightId != last || worldResultRewards == null) break;
                    var saved = worldResultRewards;
                    int stars = worldBattleRuntime.PendingStars;
                    Debug.Log($"[OfflineCheck] deferred fight={last} stars={stars} rewards={saved.Count} main=true");
                    if (loss ? stars != 0 || saved.Count != 0 : stars <= 0 || saved.Count == 0) break;
                    yield return new WaitForSecondsRealtime(.6f);
                    if (!CheckClick("btn_fuben")) break;
                    yield return new WaitForSecondsRealtime(.4f);
                    if (!IsWorldOpen || worldResultWaitingInCity || worldOutcomePresenter?.IsBattleVisible != true
                        || replay.FightId != last || !saved.SequenceEqual(services.Rewards.Items)) break;
                    Debug.Log($"[OfflineCheck] restored fight={last} stars={stars} rewards={services.Rewards.Count}");
                    ScreenCapture.CaptureScreenshot(Path.Combine(OfflineCheckRoot(), "restored.png"));
                    observedDeferred = true;
                    phase = "battle";
                }
                else if (phase == "closed")
                {
                    yield return new WaitForSecondsRealtime(3);
                    if (!observedDeferred || worldResultWaitingInCity || worldBattleInFlight || worldOutcomePresenter?.IsBattleVisible == true
                        || (replay.FightId != 0 && replay.FightId != last)) break;
                    phase = "pass";
                }
                if (phase != "pass") continue;
                Debug.Log($"[OfflineCheck] PASS count={count} step={CurrentStoryStep} slot={activeSaveSlotId}");
                Application.Quit();
                yield break;
            }
            Debug.LogError($"[OfflineCheck] FAIL phase={phase} step={CurrentStoryStep} status={status} UI="
                + string.Join(",", FindObjectsOfType<Selectable>().Where(b => b.IsInteractable()).Select(b => b.name)));
            Application.Quit(2);
        }
    }
}
#endif
