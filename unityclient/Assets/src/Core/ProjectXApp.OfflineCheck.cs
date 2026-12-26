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

        private IEnumerator RunOfflineCheck()
        {
            Application.runInBackground = true;
            string mode = Environment.GetEnvironmentVariable("PROJECTX_OFFLINE_CHECK").Split('|')[0];
            bool retry = mode == "retry";
            bool final = mode == "last" || mode == "both";
            bool progression = final || mode == "frontier";
            bool resume = mode == "resume" || progression;
            bool observedDeferred = false;
            bool resumed = false;
            bool loss = retry || mode == "loss";
            string phase = "title";
            float start = Time.realtimeSinceStartup, nextLog = start;
            uint last = 0;
            int count = 0;
            Debug.Log($"[OfflineCheck] root={OfflineCheckRoot()} retry={retry} loss={loss} resume={resume}");
            while (Time.realtimeSinceStartup - start < 360)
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
                        phase = progression ? "world" : "pass";
                    }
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
