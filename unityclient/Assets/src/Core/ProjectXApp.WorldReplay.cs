using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ProjectX.Data;
using ProjectX.Network;
using ProjectX.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
        private enum BattlePlaybackContext { None, World, FengShenStory, Monopoly }
        private UnityUiView worldBattlePlaybackView;
        private UnityUiView fengShenBattlePlaybackView;
        private UnityUiView monopolyBattlePlaybackView;
        private WorldBattlePlaybackPresenter worldBattlePlaybackPresenter;
        private WorldBattlePlaybackPresenter worldBattleWorldPresenter;
        private WorldBattlePlaybackPresenter fengShenBattlePlaybackPresenter;
        private WorldBattlePlaybackPresenter monopolyBattlePlaybackPresenter;
        private BattlePlaybackContext battlePlaybackContext;
        private Coroutine worldBattlePlaybackCoroutine;
        private Coroutine fengShenBattlePlaybackCoroutine;
        private Coroutine monopolyBattlePlaybackCoroutine;

        private sealed class BattlePlaybackRuntimeState
        {
            public bool PendingResult;
            public int PendingStars;
            public int ActionIndex;
            public bool SuppressSettlementForSkippedPlayback;
        }

        private readonly BattlePlaybackRuntimeState worldBattleRuntime = new BattlePlaybackRuntimeState();
        private readonly BattlePlaybackRuntimeState fengShenBattleRuntime = new BattlePlaybackRuntimeState();
        private readonly BattlePlaybackRuntimeState monopolyBattleRuntime = new BattlePlaybackRuntimeState();

        private WorldBattleReplayStore ActiveBattleReplayStore => battlePlaybackContext switch
        {
            BattlePlaybackContext.FengShenStory => services.FengShenBattleReplay,
            BattlePlaybackContext.Monopoly => services.MonopolyBattleReplay,
            _ => services.WorldBattleReplay
        };

        private WorldBattleReplayStore GetBattleReplayStore(BattlePlaybackContext context)
        {
            return context switch
            {
                BattlePlaybackContext.FengShenStory => services.FengShenBattleReplay,
                BattlePlaybackContext.Monopoly => services.MonopolyBattleReplay,
                _ => services.WorldBattleReplay
            };
        }

        private WorldBattlePlaybackPresenter GetBattlePlaybackPresenter(BattlePlaybackContext context)
        {
            return context switch
            {
                BattlePlaybackContext.FengShenStory => fengShenBattlePlaybackPresenter,
                BattlePlaybackContext.Monopoly => monopolyBattlePlaybackPresenter,
                _ => worldBattleWorldPresenter
            };
        }

        private WorldBattlePlaybackPresenter ActiveBattlePlaybackPresenter
            => GetBattlePlaybackPresenter(battlePlaybackContext);

        private BattlePlaybackRuntimeState GetBattlePlaybackRuntime(BattlePlaybackContext context)
        {
            return context switch
            {
                BattlePlaybackContext.FengShenStory => fengShenBattleRuntime,
                BattlePlaybackContext.Monopoly => monopolyBattleRuntime,
                _ => worldBattleRuntime
            };
        }

        private Coroutine ActiveBattlePlaybackCoroutine => battlePlaybackContext switch
        {
            BattlePlaybackContext.FengShenStory => fengShenBattlePlaybackCoroutine,
            BattlePlaybackContext.Monopoly => monopolyBattlePlaybackCoroutine,
            _ => worldBattlePlaybackCoroutine
        };

        private void ClearBattlePlaybackCoroutine(BattlePlaybackContext context)
        {
            if (context == BattlePlaybackContext.FengShenStory) fengShenBattlePlaybackCoroutine = null;
            else if (context == BattlePlaybackContext.Monopoly) monopolyBattlePlaybackCoroutine = null;
            else worldBattlePlaybackCoroutine = null;
        }

        private bool IsBattlePresentationActive => worldBattlePlaybackCoroutine != null
            || fengShenBattlePlaybackCoroutine != null
            || monopolyBattlePlaybackCoroutine != null
            || worldBattlePlaybackPresenter?.IsVisible == true
            || fengShenBattlePlaybackPresenter?.IsVisible == true
            || monopolyBattlePlaybackPresenter?.IsVisible == true
            || worldBattleRuntime.PendingResult
            || fengShenBattleRuntime.PendingResult
            || monopolyBattleRuntime.PendingResult
            || worldOutcomePresenter?.IsBattleVisible == true
            || worldOutcomePresenter?.IsStatisticsVisible == true;

        public void ShowFengShenStoryBattleResult(int stars)
        {
            battlePlaybackContext = BattlePlaybackContext.FengShenStory;
            services.Rewards.Replace("封神列传结算", pendingRewards);
            if (fengShenBattleRuntime.SuppressSettlementForSkippedPlayback
                || fengShenBattlePlaybackPresenter?.SkipRequested == true)
            {
                fengShenBattleRuntime.PendingResult = false;
                fengShenBattleRuntime.PendingStars = 0;
                SetStatus($"FengShenStory skipped playback consumed op10 without presenting settlement: stars={stars}, rewards={services.Rewards.Count}.");
                return;
            }
            if (fengShenBattlePlaybackCoroutine != null || fengShenBattlePlaybackPresenter?.IsVisible == true)
            {
                fengShenBattleRuntime.PendingResult = true;
                fengShenBattleRuntime.PendingStars = stars;
                SetStatus($"FengShenStory authoritative result queued until natural playback completes: stars={stars}, rewards={services.Rewards.Count}.");
                return;
            }
            ShowWorldBattleResultNow(stars, BattlePlaybackContext.FengShenStory);
        }

        private void ResumeWorldAfterOverlay(BattlePlaybackContext overlay)
        {
            // Only a replay that took ownership can interrupt a running chain.
            // Closing a menu without fighting must not resend a stage in transit.
            if (battlePlaybackContext != overlay || !WorldChainRunning) return;
            battlePlaybackContext = BattlePlaybackContext.World;
            worldBattlePlaybackPresenter = worldBattleWorldPresenter;
            if (worldBattleRuntime.PendingResult)
            {
                if (worldBattlePlaybackCoroutine == null)
                    ShowWorldBattleResultNow(worldBattleRuntime.PendingStars, BattlePlaybackContext.World);
            }
            else if (worldChainNextStageId != 0 && worldChainContinueCoroutine == null)
                ContinueWorldChain(worldChainNextStageId);
        }

        private void ShowWorldBattleResultNow(int stars, BattlePlaybackContext context)
        {
            // A background boss can finish while a story or board fight owns
            // the shared settlement panel. Keep the result until that page exits.
            if (context == BattlePlaybackContext.World && battlePlaybackContext != context)
            {
                worldBattleRuntime.PendingStars = stars;
                worldBattleRuntime.PendingResult = true;
                return;
            }
            EnsureWorldOutcomePresenter();
            WorldBattlePlaybackPresenter playbackPresenter = GetBattlePlaybackPresenter(context);
            if (worldChainAutoSettlementCoroutine != null)
            {
                worldChainAutoSettlementToken++;
                StopCoroutine(worldChainAutoSettlementCoroutine);
                worldChainAutoSettlementCoroutine = null;
            }
            bool fengShenStory = context == BattlePlaybackContext.FengShenStory;
            if (!fengShenStory && desktopStop)
            {
                desktopStop = false;
                if (worldChainAuto) SetWorldChainAuto(false);
                if (worldChainAutoNext) SetWorldChainAutoNext(false);
            }
            if (!fengShenStory && !CanShowWorldBattleUi())
            {
                // 玩家已经离开当前章节：结算仍以协议为准，但战斗层不能重新
                // 抢回前台。自动模式继续走既有后续逻辑；手动模式保持后台结束。
                playbackPresenter?.Hide();
                worldBattleResultView?.SetVisible(false);
                if(!worldOutcomePresenter.IsArchiveVisible)worldBattleStatisticsView?.SetVisible(false);
                GetBattlePlaybackRuntime(context).PendingResult = false;
                worldBattleInFlight = false;
                if (!HuntStopped && worldChainNextStageId == 0 && (worldChainAuto || worldChainAutoNext) && !StoryBlocksAutoNext)
                    ContinueBattleOutcomeControl();
                else
                {
                    // The gameplay transaction has already awarded this fight. Defer only its UI.
                    worldBattleRuntime.PendingStars = stars;
                    worldResultWaitingInCity = true;
                }
                SetStatus("World battle completed in background because the current chapter view is not active.");
                return;
            }
            worldOutcomePresenter.SetReplayStore(GetBattleReplayStore(context));
            // A story defeat has no op=10 award push. Its result and replay
            // must never render the previous world chapter's cached rewards.
            if (fengShenStory && !services.FengShenBattleReplay.Won)
                services.Rewards.Clear();
            if (!fengShenStory)
            {
                // 首领胜利和未开自动挑战的战败都需要收起布点层。胜负由战报决定。
                if (worldResultRewards != null && !ReferenceEquals(services.Rewards.Items, worldResultRewards))
                    services.Rewards.Replace("关卡结算", worldResultRewards);
                worldPresenter?.ReleaseStageWalkHold();
                worldPresenter?.EndChainStage();
            }
            worldOutcomePresenter.ShowBattle(stars, showStars: false, allowReplay: fengShenStory);
            SetStatus($"{(fengShenStory ? "FengShenStory" : "World")} battle result active: stars={stars}, rewards={services.Rewards.Count}.");
            // 龙崖 Boss 胜利：任一自动流程开启时，结算面板展示 2 秒后自动执行“继续”。
            // 普通关和失败不走这里；两个自动开关都关闭时必须等待玩家点击。
            if (!fengShenStory && !HuntStopped && worldChainNextStageId == 0
                && (worldChainAuto || worldChainAutoNext))
            {
                int autoSettlementToken = ++worldChainAutoSettlementToken;
                worldChainAutoSettlementCoroutine = StartCoroutine(
                    AutoContinueWorldChainSettlement(BattlePlaybackContext.World, autoSettlementToken));
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (services.Options.WorldBattleValidation && worldG4BattleReplayValidated)
                StartCoroutine(CaptureWorldBattleResult(services.Rewards.Count));
#endif
            GetBattlePlaybackRuntime(context).PendingResult = false;
            if (context == BattlePlaybackContext.World)
                worldBattleInFlight = false;
        }

        public void StopExpedition(string reason)
        {
            RestoreHuntSettings();
            desktopStop = false;
            pendingAutoNextChapter = 0;
            if (worldBattlePlaybackCoroutine != null) StopCoroutine(worldBattlePlaybackCoroutine);
            worldBattlePlaybackCoroutine = null;
            worldBattleInFlight = false;
            worldBattleForegroundRequested = false;
            worldBattleRuntime.PendingResult = false;
            worldResultWaitingInCity = false;
            worldResultRewards = null;
            worldBattleWorldPresenter?.Hide();
            services.WorldBattleReplay.Clear();
            CancelWorldChain();
            worldPresenter?.ShowChapterPage();
            ShowToast(reason, 3f);
        }

        private void BeginWorldBattlePlayback()
        {
            EnsureWorldBattlePlaybackPresenter();
            WorldBattlePlaybackPresenter playbackPresenter = ActiveBattlePlaybackPresenter;
            if (battlePlaybackContext == BattlePlaybackContext.Monopoly)
            {
                // The shared replay presenter survives between guard fights;
                // SkipRequested is valid only for this newly loaded replay.
                playbackPresenter.ResetSkipRequest();
            }
            // Current Cocos suppresses HUD chat and transient system broadcasts
            // for the whole fight/result stack. A queued login broadcast used to
            // float above the imported FightLayer in Unity.
            chatMiniView?.SetVisible(false);
            toastPresenter?.Clear();
            if (ActiveBattlePlaybackCoroutine != null) StopCoroutine(ActiveBattlePlaybackCoroutine);
            GetBattlePlaybackRuntime(battlePlaybackContext).SuppressSettlementForSkippedPlayback = false;
            // 龙崖模式 2：BOSS 结算经 ShowWorldBattleResult 排队（pending=true）后，
            // /38 回放可能晚到并触发本函数；此处不得冲掉已排队的结算，否则 BOSS 结算丢失。
            // Preserve a result already queued for this same battle context.
            Coroutine playbackCoroutine = StartCoroutine(PlayWorldBattleReplay());
            if (battlePlaybackContext == BattlePlaybackContext.FengShenStory) fengShenBattlePlaybackCoroutine = playbackCoroutine;
            else if (battlePlaybackContext == BattlePlaybackContext.Monopoly) monopolyBattlePlaybackCoroutine = playbackCoroutine;
            else worldBattlePlaybackCoroutine = playbackCoroutine;
        }

        private void ResetBattlePlaybackStateAfterDisconnect()
        {
            if(hunt?.Running==true){worldChainAuto=hunt.PreviousAuto;worldChainAutoNext=hunt.PreviousNext;}
            hunt=null;
            returningToStage=guideChapter=0;
            ExitDesktop();
            desktopStop = false;
            pendingAutoNextChapter = 0;
            if (worldBattlePlaybackCoroutine != null) StopCoroutine(worldBattlePlaybackCoroutine);
            if (fengShenBattlePlaybackCoroutine != null) StopCoroutine(fengShenBattlePlaybackCoroutine);
            if (monopolyBattlePlaybackCoroutine != null) StopCoroutine(monopolyBattlePlaybackCoroutine);
            if (worldChainContinueCoroutine != null)
            {
                worldChainContinueToken++;
                StopCoroutine(worldChainContinueCoroutine);
            }
            if (worldChainAutoSettlementCoroutine != null)
            {
                worldChainAutoSettlementToken++;
                StopCoroutine(worldChainAutoSettlementCoroutine);
            }
            worldBattlePlaybackCoroutine = null;
            fengShenBattlePlaybackCoroutine = null;
            monopolyBattlePlaybackCoroutine = null;
            worldChainContinueCoroutine = null;
            worldChainAutoSettlementCoroutine = null;

            worldBattleWorldPresenter?.Hide();
            fengShenBattlePlaybackPresenter?.Hide();
            monopolyBattlePlaybackPresenter?.Hide();
            worldBattleResultView?.SetVisible(false);
            worldBattleStatisticsView?.SetVisible(false);
            monopolyView?.SetVisible(false);
            monopolyHudView?.SetVisible(false);
            monopolyHandView?.SetVisible(false);

            worldBattleRuntime.PendingResult = false;
            worldBattleRuntime.PendingStars = 0;
            worldResultWaitingInCity = false;
            worldResultRewards = null;
            pendingAutoNextChapter = 0;
            worldBattleRuntime.SuppressSettlementForSkippedPlayback = false;
            fengShenBattleRuntime.PendingResult = false;
            fengShenBattleRuntime.PendingStars = 0;
            fengShenBattleRuntime.SuppressSettlementForSkippedPlayback = false;
            monopolyBattleRuntime.PendingResult = false;
            monopolyBattleRuntime.PendingStars = 0;
            monopolyBattleRuntime.SuppressSettlementForSkippedPlayback = false;
            services.WorldBattleReplay.Clear();
            services.FengShenBattleReplay.Clear();
            services.MonopolyBattleReplay.Clear();
            hasPendingMonopolyBattleResult = false;
            monopolyBattlePlaybackActive = false;
            monopolyBattlePlaybackReturned = false;
            worldBattleInFlight = false;
            worldBattleBackgrounded = false;
            worldBattleForegroundRequested = false;
            battlePlaybackContext = BattlePlaybackContext.None;
            pendingRewards.Clear();
            services.Rewards.Clear();
        }

        private IEnumerator PlayWorldBattleReplay()
        {
            BattlePlaybackContext battlePlaybackContext = this.battlePlaybackContext;
            BattlePlaybackRuntimeState runtime = GetBattlePlaybackRuntime(battlePlaybackContext);
            WorldBattlePlaybackPresenter worldBattlePlaybackPresenter = battlePlaybackContext switch
            {
                BattlePlaybackContext.FengShenStory => fengShenBattlePlaybackPresenter,
                BattlePlaybackContext.Monopoly => monopolyBattlePlaybackPresenter,
                _ => worldBattleWorldPresenter
            };
            WorldBattleReplayStore replay = battlePlaybackContext switch
            {
                BattlePlaybackContext.FengShenStory => services.FengShenBattleReplay,
                BattlePlaybackContext.Monopoly => services.MonopolyBattleReplay,
                _ => services.WorldBattleReplay
            };
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            bool captureFengShenStory = services.Options.BattleFengShenStoryValidation
                && battlePlaybackContext == BattlePlaybackContext.FengShenStory;
#endif
            bool backgroundAtStart = battlePlaybackContext == BattlePlaybackContext.World
                && !CanShowWorldBattleUi();
            worldBattlePlaybackPresenter.Show(!backgroundAtStart);
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (backgroundAtStart && desktop != null)
                desktop.BattleRoute.Begin(worldBattlePlaybackPresenter, services.World, replay.Report, services.Player.Model == 4);
#endif
            worldBattlePlaybackPresenter.PrepareAffixCues(services.EquipmentCatalog);
            ProjectX.Diagnostics.ClientLog.Verbose($"[ProjectX][WorldBattle] ReplayStarted context={battlePlaybackContext} fight={replay.FightId} actions={replay.Actions.Count} skip={worldBattlePlaybackPresenter.SkipRequested}");
            if (backgroundAtStart)
                SetStatus("World battle replay running in background; authoritative action timing is preserved.");
            foreach (WorldBattleUnitRecord unit in replay.Units)
                ProjectX.Diagnostics.ClientLog.Verbose($"WORLD_BATTLE_UNIT_DATA position={unit.Position} type={unit.Type} picture={unit.Picture} "
                    + $"quality={unit.Quality} scale={unit.ScaleRatio:0.##} state={unit.State} buffs={string.Join(",", unit.BuffIds)}");
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (services.Options.WorldBattleValidation)
            {
                MarkValidationControl("WORLD-28-BATTLE-PLAYBACK-ENTER");
                if (replay.Units.Count > 0)
                    MarkValidationControl("WORLD-29-BATTLE-UNIT-IDENTITY");
            }
            if (captureFengShenStory)
            {
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-START.png"));
            }
#endif
            string playbackOwner = battlePlaybackContext == BattlePlaybackContext.FengShenStory ? "FengShenStory"
                : battlePlaybackContext == BattlePlaybackContext.Monopoly ? "Monopoly" : "World";
            SetStatus($"{playbackOwner} authoritative /38 replay active: fight={replay.FightId}, units={replay.Units.Count}, actionGroups={replay.Actions.Count}.");
            float battleStartElapsed = 0f;
            while (battleStartElapsed < 1.12f)
            {
                battleStartElapsed += Time.unscaledDeltaTime;
                worldBattlePlaybackPresenter.SetBattleStartElapsed(battleStartElapsed);
                yield return null;
            }
            // WORLD-BATTLE-ENTRY is paired with the frozen Cocos standing frame,
            // not its transient zhandoukaishi overlay. Capture only after the
            // authoritative 1.1-second start effect has fully cleared and before
            // the first /22 action begins.
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (services.Options.WorldBattleValidation)
            {
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-entry.png"));
            }
            if (captureFengShenStory)
            {
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-STAND.png"));
            }
#endif
            // Small local-test fights may contain only one to three authoritative
            // action groups.  Playing every group at the old fixed 0.78 seconds
            // made the complete battle disappear behind the packet/scene refresh
            // and look like a direct jump to settlement.  Preserve every /22
            // action while guaranteeing a readable action phase at normal speed;
            // the explicit x3 control still accelerates it.
            float normalActionDuration = Mathf.Max(1.35f, 4.2f / Mathf.Max(1, replay.Actions.Count));
            runtime.ActionIndex = 0;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            bool shakeFrameCaptured = false;
            bool normalAttackFrameCaptured = false;
            bool skillFrameCaptured = false;
            bool hurtDamageFrameCaptured = false;
            bool deathFrameCaptured = false;
            int stableDeathCaptureRound = 0;
            HashSet<int> stableDeadPositions = new HashSet<int>();
            bool roundRhythmFrameCaptured = false;
            bool fengMoveFrameCaptured = false;
            bool fengSkillFrameCaptured = false;
            bool fengDamageFrameCaptured = false;
            bool fengStatusFrameCaptured = false;
            bool fengDeathFrameCaptured = false;
#endif
            bool preservePassiveDamage = false;
            foreach (WorldBattleActionRecord action in replay.Actions)
            {
                int actionIndex = ++runtime.ActionIndex;
                if (worldBattlePlaybackPresenter.SkipRequested)
                {
                    ProjectX.Diagnostics.ClientLog.Verbose($"[ProjectX][WorldBattle] ReplayInterruptedBeforeAction index={actionIndex} skip=true");
                    break;
                }
                bool passiveAction = action.FirstActionType == 6;
                if (!passiveAction && preservePassiveDamage)
                    yield return new WaitForSecondsRealtime(.5f
                        / Mathf.Max(1f, worldBattlePlaybackPresenter.PlaybackSpeed));
                bool actionHasPassiveCarry = preservePassiveDamage;
                worldBattlePlaybackPresenter.BeginAction(action, actionHasPassiveCarry);
                preservePassiveDamage = false;
                ProjectX.Diagnostics.ClientLog.Verbose($"WORLD_BATTLE_PRESENTATION sequence={action.Sequence} {worldBattlePlaybackPresenter.LastActionTrace}");
                string actionTargets = string.Join(",", action.Targets.Select(value =>
                    $"{value.Position}:hit={value.Hit}:crit={value.Critical}:damage={value.Damage}:healing={value.Healing}:state={value.State}:dead={value.Dead}:buffs=[{string.Join("/", value.BuffIds)}]"));
                ProjectX.Diagnostics.ClientLog.Verbose($"WORLD_BATTLE_ACTION_DATA sequence={action.Sequence} round={action.Round} "
                    + $"type={action.FirstActionType} source={action.FirstSourcePosition} skill={action.SkillId} "
                    + $"sourceState={action.SourceState} sourceBuffs=[{string.Join("/", action.SourceBuffIds)}] targets={actionTargets}");
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (services.Options.WorldBattleValidation)
                    MarkValidationControl("WORLD-30-BATTLE-ACTION-SEQUENCE");
#endif
                // The current native Cocos death reference is a stable sw pose:
                // the following round is already visible, two defeated units
                // remain on the field, and impact damage/skill markers are gone.
                // Capture before advancing the first action of that next round;
                // an impact-time capture would compare a different lifecycle.
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (services.Options.WorldBattleValidation && !deathFrameCaptured
                    && stableDeathCaptureRound > 0 && action.Round >= stableDeathCaptureRound)
                {
                    deathFrameCaptured = true;
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-death.png"));
                }
                if (captureFengShenStory && !fengDeathFrameCaptured
                    && stableDeathCaptureRound > 0 && action.Round >= stableDeathCaptureRound)
                {
                    fengDeathFrameCaptured = true;
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-DEATH.png"));
                }
                if (services.Options.WorldBattleValidation && !roundRhythmFrameCaptured)
                {
                    roundRhythmFrameCaptured = true;
                    yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-round-rhythm.png"));
                }
#endif
                if (passiveAction)
                {
                    // LBattleLogic:ActionStart collapses consecutive BAT_PASSIVE
                    // records, applies them immediately, and carries only the
                    // maximum 0.5 second wait into the next visible action.
                    float stablePassiveProgress = Mathf.Min(1f,
                        worldBattlePlaybackPresenter.ImpactProgress + .12f
                        / Mathf.Max(.01f, worldBattlePlaybackPresenter.RecommendedActionDurationSeconds));
                    worldBattlePlaybackPresenter.SetActionProgress(stablePassiveProgress);
                    worldBattlePlaybackPresenter.EndAction(preserveDamage: true);
                    preservePassiveDamage = true;
                    continue;
                }
                float configuredDuration = worldBattlePlaybackPresenter.RecommendedActionDurationSeconds;
                // Advance the action clock at the current speed, including mid-action changes.
                float actionDuration = Mathf.Max(normalActionDuration, configuredDuration);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                bool canonicalLightningSkill = action.SkillId == 191;
                bool skillAction = action.SkillId > 0 || action.FirstActionType == 2 || action.FirstActionType == 3;
                float actionCaptureProgress = canonicalLightningSkill
                    ? worldBattlePlaybackPresenter.RecommendedSkillCaptureProgress
                    : Mathf.Clamp(worldBattlePlaybackPresenter.ImpactProgress + .02f, .45f, .96f);
                bool actionFrameCaptured = false;
#endif
                float elapsed = 0f;
                while (elapsed < actionDuration && !worldBattlePlaybackPresenter.SkipRequested)
                {
                    elapsed += Time.unscaledDeltaTime * Mathf.Max(1f, worldBattlePlaybackPresenter.PlaybackSpeed);
                    float progress = elapsed / actionDuration;
                    worldBattlePlaybackPresenter.SetActionProgress(progress);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    if (captureFengShenStory && !fengMoveFrameCaptured && action.FirstActionType == 1 && progress >= .25f)
                    {
                        fengMoveFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-MOVE.png"));
                    }
                    if (captureFengShenStory && !fengSkillFrameCaptured && skillAction && progress >= actionCaptureProgress)
                    {
                        fengSkillFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-SKILL.png"));
                    }
                    if (services.Options.WorldBattleValidation && !shakeFrameCaptured
                        && worldBattlePlaybackPresenter.IsCameraShaking)
                    {
                        shakeFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath($"world-battle-shake-{actionIndex:D2}.png"));
                    }
                    if (services.Options.WorldBattleValidation && !actionFrameCaptured
                        && progress >= actionCaptureProgress)
                    {
                        actionFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        string actionKind = action.SkillId > 0 || action.FirstActionType == 2 || action.FirstActionType == 3
                            ? "skill"
                            : "normal";
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath($"world-battle-{actionKind}-{actionIndex:D2}.png"));
                    }
                    if (services.Options.WorldBattleValidation && progress >= actionCaptureProgress
                        && canonicalLightningSkill && !skillFrameCaptured)
                    {
                        skillFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-skill.png"));
                    }
                    float normalAttackCaptureProgress = actionHasPassiveCarry ? .12f : actionCaptureProgress;
                    if (services.Options.WorldBattleValidation && progress >= normalAttackCaptureProgress
                        && !skillAction && action.FirstActionType == 1 && !normalAttackFrameCaptured)
                    {
                        normalAttackFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-normal-attack.png"));
                    }
                    // Computer Use captures the current Cocos damage state after
                    // its scale-in has settled. Capture the Unity comparison at
                    // the same stable post-impact phase, while the overlapping
                    // skill effect is still visible.
                    bool impactState = progress >= Mathf.Min(0.98f, worldBattlePlaybackPresenter.ImpactProgress + .22f);
                    if (captureFengShenStory && impactState && !fengDamageFrameCaptured
                        && action.Targets.Any(value => value.Hit && (value.Damage > 0 || value.Healing > 0)))
                    {
                        fengDamageFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-DAMAGE.png"));
                    }
                    if (captureFengShenStory && impactState && !fengStatusFrameCaptured
                        && (action.SourceBuffIds.Length > 0 || action.Targets.Any(value => value.BuffIds.Length > 0)))
                    {
                        fengStatusFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-STATUS.png"));
                    }
                    if (services.Options.WorldBattleValidation && impactState && canonicalLightningSkill
                        && !hurtDamageFrameCaptured
                        && action.Targets.Any(value => value.Hit && (value.Damage > 0 || value.Healing > 0)))
                    {
                        hurtDamageFrameCaptured = true;
                        yield return new WaitForEndOfFrame();
                        ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-hurt-damage.png"));
                    }
#endif
                    yield return null;
                }
                worldBattlePlaybackPresenter.EndAction();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (action.SourceDead)
                    stableDeadPositions.Add(action.FirstSourcePosition);
                foreach (WorldBattleTargetRecord target in action.Targets.Where(value => value.Dead))
                    stableDeadPositions.Add(target.Position);
                if (!deathFrameCaptured && stableDeadPositions.Count >= (captureFengShenStory ? 1 : 2))
                    stableDeathCaptureRound = Mathf.Max(stableDeathCaptureRound, action.Round + 1);
#endif
                if (worldBattlePlaybackPresenter.SkipRequested)
                {
                    ProjectX.Diagnostics.ClientLog.Verbose($"[ProjectX][WorldBattle] ReplayInterruptedAfterAction index={actionIndex} skip=true");
                    break;
                }
                yield return new WaitForSecondsRealtime(.18f
                    / Mathf.Max(1f, worldBattlePlaybackPresenter.PlaybackSpeed));
            }
            if (preservePassiveDamage && !worldBattlePlaybackPresenter.SkipRequested)
                yield return new WaitForSecondsRealtime(.5f
                    / Mathf.Max(1f, worldBattlePlaybackPresenter.PlaybackSpeed));
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // The current LieZhuan fixture resolves every action in round one.
            // There is therefore no next-round action on which the generic
            // stable-death capture can trigger. Preserve the final sw pose for
            // one readable frame before opening settlement.
            if (captureFengShenStory && !fengDeathFrameCaptured
                && stableDeadPositions.Count > 0 && !worldBattlePlaybackPresenter.SkipRequested)
            {
                yield return new WaitForSecondsRealtime(.35f
                    / Mathf.Max(1f, worldBattlePlaybackPresenter.PlaybackSpeed));
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-DEATH.png"));
                fengDeathFrameCaptured = true;
            }
#endif
            if (battlePlaybackContext == BattlePlaybackContext.FengShenStory
                && worldBattlePlaybackPresenter.SkipRequested)
            {
                // Only an explicit skip returns straight to the parent map.
                // Natural completion continues below into the authoritative
                // op10 settlement lifecycle.
                runtime.SuppressSettlementForSkippedPlayback = true;
                runtime.PendingResult = false;
                runtime.PendingStars = 0;
                deferredFengShenRewardPush = false;
                services.FengShenStory.AcknowledgeRewardPush();
                worldBattleResultView?.SetVisible(false);
                worldBattleStatisticsView?.SetVisible(false);
                worldBattlePlaybackPresenter.Hide();
                ClearBattlePlaybackCoroutine(battlePlaybackContext);
                InvokeLuaOrFail(onFengShenStoryClicked, "FengShenStory.BattleDirectReturn");
                SetStatus("FengShenStory fightType=19 returned directly to the parent map without Unity settlement.");
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (captureFengShenStory)
                {
                    yield return new WaitForEndOfFrame();
                    // Keep the natural settlement return (which owns the op26
                    // reward popup) distinct from the explicit-skip return.
                    // Reusing BFS-BATTLE-RETURN here overwrote the G5 state with
                    // the product-correct skip-without-settlement map frame.
                    ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("BFS-BATTLE-SKIP-RETURN.png"));
                }
#endif
                yield break;
            }
            if (battlePlaybackContext == BattlePlaybackContext.World && !CanShowWorldBattleUi())
            {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
                // A defeat can arrive before its replay finishes. Respect a changed retry
                // choice at the end of the fight, using the server's original restart point.
                if (desktop != null && !replay.Won && worldChainNextStageId != 0 && !desktopStop && !HuntStopped)
                {
                    if (runtime.PendingResult && worldChainAuto && worldChainContinueCoroutine == null)
                    {
                        runtime.PendingResult = false;
                        ContinueWorldChain(worldChainNextStageId);
                    }
                    else if (!worldChainAuto && worldChainContinueCoroutine != null)
                    {
                        ContinueWorldChain(0);
                        BeginRewardUpdate(0);
                        ShowWorldBattleResult(0);
                    }
                }
                // Keep the last party visible until it has cleared the right edge. The existing
                // result handler still owns manual settlement, chapter restart and auto-advance.
                if (desktop != null && replay.Won && runtime.PendingResult && worldChainNextStageId == 0)
                {
                    desktop.BattleRoute.Exit(WorldChainWalkSeconds);
                    yield return new WaitForSecondsRealtime(WorldChainWalkSeconds);
                }
#endif
                worldBattlePlaybackPresenter.Hide();
                ClearBattlePlaybackCoroutine(battlePlaybackContext);
                if (battlePlaybackContext != BattlePlaybackContext.Monopoly && runtime.PendingResult)
                {
                    int stars = runtime.PendingStars;
                    runtime.PendingResult = false;
                    ShowWorldBattleResultNow(stars, battlePlaybackContext);
                }
                yield break;
            }
            worldBattlePlaybackPresenter.ShowOutcome();
            ProjectX.Diagnostics.ClientLog.Verbose($"[ProjectX][WorldBattle] ReplayOutcome context={battlePlaybackContext} skip={worldBattlePlaybackPresenter.SkipRequested}");
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (services.Options.WorldBattleValidation)
            {
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-outcome.png"));
            }
#endif
            yield return new WaitForSecondsRealtime(.72f);
            // A defeat in story mode has no victory/reward push. The live
            // fight report supplies its result only after natural playback.
            if (battlePlaybackContext == BattlePlaybackContext.FengShenStory
                && replay.Report != null && !replay.Won && !runtime.PendingResult)
            {
                runtime.PendingResult = true;
                runtime.PendingStars = 0;
            }
            // Current Cocos keeps the completed battle scene, units and HUD
            // beneath zhandoujiesuanLayer. Hide only when no settlement is
            // queued; Continue/Replay performs the eventual lifecycle cleanup.
            if (battlePlaybackContext != BattlePlaybackContext.Monopoly && !runtime.PendingResult)
                worldBattlePlaybackPresenter.Hide();
            ClearBattlePlaybackCoroutine(battlePlaybackContext);
            if (battlePlaybackContext == BattlePlaybackContext.Monopoly)
            {
                CompleteMonopolyBattlePlayback();
                yield break;
            }
            if (battlePlaybackContext != BattlePlaybackContext.Monopoly && runtime.PendingResult)
            {
                int stars = runtime.PendingStars;
                runtime.PendingResult = false;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                if (services.Options.WorldBattleValidation)
                    MarkValidationControl("WORLD-31-BATTLE-TO-SETTLEMENT");
#endif
                ShowWorldBattleResultNow(stars, battlePlaybackContext);
            }
        }

        private void HandleReportCommand(BattleAdjustment command, int hero, int slot)
        {
            bool story = battlePlaybackContext == BattlePlaybackContext.FengShenStory;
            var report = ActiveBattleReplayStore?.Report;
            if (report == null || report.Won || !worldOutcomePresenter.IsBattleVisible
                || !worldOutcomePresenter.IsStatisticsVisible || report.Story != story) return;
            if (command == BattleAdjustment.Equipment && services.Player.Level < FunctionUnlockCatalog.Resolve(1110).OpenLevel)
            {
                ShowToast("装备功能尚未解锁", 2f);
                return;
            }
            if (command != BattleAdjustment.Retry)
            {
                int position = services.Formation.GetDisplayPosition(hero);
                if (report.Party?.ForHero(hero)==null || position==0 || services.Formation.GetCombatPosition(hero)==0 ||
                    !services.Heroes.TryGet(hero,out var unit))
                {
                    ShowToast("这位神将已不在当前阵容",2f);
                    return;
                }
                StartCoroutine(ReviewAdjustment(report,command,unit,position,slot));
                return;
            }
            if(!story && HuntStopped)
            {
                ShowToast("本次刷取已停止，请先返回结算查看收获",2f);
                return;
            }
            if (story && (services.FengShenStory.LevelId != report.Stage
                || !services.FengShenStory.CanChallenge(services.Player.Level)))
            {
                ShowToast("请返回列传查看当前关卡和剩余次数", 2f);
                return;
            }
            if (!story && (WorldChainRunning || services.World.SelectedChapterId != report.Chapter ||
                (report.Party!=null && report.Party.MapType!=services.World.MapType) ||
                (services.World.SelectedStageId != 0 && services.World.SelectedStageId != report.Stage)))
            {
                ShowToast("请返回副本选择当前章节", 2f);
                return;
            }

            if (story)
            {
                worldOutcomePresenter.DismissDefeat();
                fengShenBattleRuntime.PendingResult = false;
                fengShenBattlePlaybackPresenter?.Hide();
                services.FengShenStory.BeginChallenge();
                InvokeLuaOrFail(onFengShenStoryChallengeClicked, "FengShenStory.Challenge");
                return;
            }
            worldOutcomePresenter.InvokeContinue();
            worldPresenter.BeginChainStage();
            HandleWorldChallengeRequest();
        }

        // Keep the settled encounter and the selected review tab intact.
        // Only the explicit Retry action is allowed to start another fight.
        private IEnumerator ReviewAdjustment(BattleReport source, BattleAdjustment action,
            HeroRecord unit, int displayPosition, int preferredSlot)
        {
            var owner=worldOutcomePresenter;
            var playback=GetBattlePlaybackPresenter(battlePlaybackContext);
            bool wasVisible=playback?.IsVisible==true;
            owner.SetAdjustingReport(true);
            adjustingBattle=true;
            if (wasVisible) playback.SetVisible(false);
            try
            {
                if (action==BattleAdjustment.Position)
                {
                    ShowFormationPopup();
                    formationPopupPresenter.FocusHero(unit.Id);
                    ShowToast($"{unit.Name}在当前布阵第 {services.Formation.GetCombatPosition(unit.Id)} 位，点选两名神将可换位",2f);
                    while (formationPopupView?.GameObject.activeSelf==true && owner==worldOutcomePresenter)
                        yield return null;
                }
                else
                {
                    pendingHeroEntry=HeroEntry.Formation;
                    ShowHeroHubTab(HeroHubTab.Formation);
                    oneLevelFrameView.GameObject.transform.SetAsLastSibling();
                    InvokeLuaOrFail(onHeroSelected, "Hero.Select", unit.Id);
                    heroPresenter.SelectFromAuthority(unit.Id);
                    if (action==BattleAdjustment.Plans)
                    {
                        BindTeamGuide();
                        reviewingPlans=true;
                        RequestTeamPlan(0,0,0);
                    }
                    else if (action==BattleAdjustment.Strategy) heroBuildSelectionView?.Open();
                    else
                    {
                        var bag=services.HeroEquipment.Items;
                        // Open a usable slot, never equip a candidate on entry.
                        int slot=preferredSlot>0 && preferredSlot<=4 && bag.Any(x=>x.FormationPosition==displayPosition && x.Slot==preferredSlot)
                            ? preferredSlot : new[]{2,3,4,1}.FirstOrDefault(i=>bag.Any(x=>x.FormationPosition==displayPosition && x.Slot==i)
                                && bag.Any(x=>x.FormationPosition==0 && x.Slot==i));
                        if (slot==0) slot=new[]{preferredSlot,2,3,4,1}.Where(i=>i>0 && i<=4)
                            .FirstOrDefault(i=>bag.Any(x=>x.FormationPosition==displayPosition && x.Slot==i));
                        if (slot!=0) ShowHeroEquipmentSlot(displayPosition,slot);
                        else ShowToast($"{unit.Name}暂无已穿戴装备，点选部位可查看可用装备",2f);
                    }
                    while (heroHubOpen && owner==worldOutcomePresenter) yield return null;
                }
            }
            finally
            {
                reviewingPlans=false;
                adjustingBattle=false;
                if (worldOutcomePresenter==owner && ActiveBattleReplayStore?.Report==source)
                {
                    if (wasVisible) playback.SetVisible(true);
                    owner.SetAdjustingReport(false);
                }
            }
        }

        private void ReturnFromWorldBattleReplayControl()
        {
            BattlePlaybackContext context = battlePlaybackContext;
            GetBattlePlaybackRuntime(context).PendingResult = false;
            GetBattlePlaybackPresenter(context)?.Hide();
            EnsureWorldPresenter();
            worldPresenter.ShowChapterPage();
            StartCoroutine(ReplayWorldBattleAfterCocosDelay(context));
        }

        private void ContinueBattleOutcomeControl()
        {
            if (worldChainAutoSettlementCoroutine != null)
            {
                worldChainAutoSettlementToken++;
                StopCoroutine(worldChainAutoSettlementCoroutine);
                worldChainAutoSettlementCoroutine = null;
            }
            if (battlePlaybackContext == BattlePlaybackContext.FengShenStory)
            {
                // FirstFightResultUI sends ExitBattle before closing its result
                // layer. The imported result presenter hides itself, but the
                // sibling playback overlay must leave the stack here as well.
                // Otherwise the deferred reward modal covers a still-live fight
                // and closing that modal reveals the completed battlefield.
                fengShenBattleRuntime.PendingResult = false;
                fengShenBattlePlaybackPresenter?.Hide();
                InvokeLuaOrFail(onFengShenStoryClicked, "FengShenStory.Continue");
                if (deferredFengShenRewardPush)
                    StartCoroutine(PresentDeferredFengShenRewardPushAfterReturn());
                return;
            }
            // FirstFightResultUI exits the completed fight before it refreshes
            // the chapter map.  The settlement view hides itself, but its
            // sibling playback overlay otherwise remains above the refreshed
            // World UI and leaves the player looking at a dead battlefield.
            worldBattleRuntime.PendingResult = false;
            worldResultWaitingInCity = false;
            worldResultRewards = null;
            worldBattleWorldPresenter?.Hide();
            if(HuntStopped){FinishHunt();return;}
            // 本章内逐关续战由 Lua 在存在下一关时处理；结算层区分 Boss 胜利与失败。
            if (worldChainNextStageId != 0)
            {
                // 失败时服务端下发本章第一关作为 nextNodeId；自动挑战未勾选时停止，
                // 不能因为 CheckBox_2 勾选就把普通关失败误判成 Boss 胜利并切下一章。
                worldPresenter?.ShowChapterPage();
                StartCoroutine(RefreshWorldInteractionsAfterVisibilityChange());
                SetStatus("World chain stopped after defeat: returned to chapter page.");
            }
            else if (worldChainAutoNext && !StoryBlocksAutoNext)
            {
                // nextNodeId == 0 表示本章 Boss 胜利；此时才允许「自动挑战下一章」切章。
                // 旧版龙崖按最远进度续战。回打旧章和末章通关都沿用进度关卡。
                uint nextChapter = services.World.CurrentChapterId;
                bool hasChapter = nextChapter > 0 && services.World.Chapters.Any(c => c.Id == nextChapter);
                if (hasChapter)
                {
                    pendingAutoNextChapter = nextChapter;
                    RememberLastWorldChapter(nextChapter);
                    InvokeLuaOrFail(onWorldRequestChapter, "World.RequestChapter", (double)nextChapter);
                    SetStatus($"World chain auto next chapter: requesting {nextChapter}.");
                }
                else
                {
                    pendingAutoNextChapter = 0;
                    worldPresenter?.ShowChapterPage();
                    SetStatus("World chain auto next chapter: no progress chapter available.");
                }
            }
            else if (worldChainAuto && !StoryBlocksAutoNext)
            {
                // Boss 胜利、只勾「自动挑战」：从本章第一关重新开始，不切下一章。
                worldPresenter?.BeginChainStage();
                worldBattleInFlight = true;
                InvokeLuaOrFail(onWorldRestartChain, "World.RestartChain");
                SetStatus("World chain auto challenge: restarting current chapter.");
            }
            else
            {
                // 类型 2 未勾任何自动：返回章节选择页。
                // 不能只调用 ShowStages() 停在大底图，否则 WorldMapNewLayer 根节点虽在，
                // chapterPage 的 btn_1..5 / Button_1 / Button_2 会因 showChapters=false 被隐藏。
                worldPresenter?.ShowChapterPage();
                StartCoroutine(RefreshWorldInteractionsAfterVisibilityChange());
                SetStatus("World chain stopped after settlement: returned to chapter page.");
            }
        }

        private IEnumerator PresentDeferredFengShenRewardPushAfterReturn()
        {
            yield return new WaitForEndOfFrame();
            if (deferredFengShenRewardPush && IsFengShenStoryOpen
                && fengShenBattlePlaybackCoroutine == null
                && monopolyBattlePlaybackCoroutine == null
                && worldBattlePlaybackCoroutine == null)
                PresentFengShenRewardPush();
        }

        private void ReplayBattleOutcomeControl()
        {
            BattlePlaybackContext context = battlePlaybackContext;
            if (context == BattlePlaybackContext.FengShenStory)
            {
                fengShenBattleRuntime.PendingResult = false;
                fengShenBattlePlaybackPresenter?.Hide();
                EnsureFengShenStoryPresenter();
                SetStatus("FengShenStory replay control entered the current Cocos transient parent state.");
                StartCoroutine(ReplayWorldBattleAfterCocosDelay(context));
                return;
            }
            ReturnFromWorldBattleReplayControl();
        }

        private IEnumerator ReplayWorldBattleAfterCocosDelay(BattlePlaybackContext context)
        {
            // FirstFightResultUI:OnBtnReplayClick closes immediately, then calls
            // ReplayBattle(true) after 0.5 seconds.  Current native evidence for
            // stage 10023 proves the transient map, replay and second settlement.
            yield return new WaitForSecondsRealtime(.5f);
            if (battlePlaybackContext != context)
            {
                SetStatus($"Discarded stale {context} replay request after the active battle context changed to {battlePlaybackContext}.");
                yield break;
            }
            BeginWorldBattlePlayback();
            // BeginWorldBattlePlayback clears any result queued for the previous
            // run. Queue the cached authoritative result only after that reset so
            // this replay reaches its own second settlement.
            GetBattlePlaybackRuntime(context).PendingResult = true;
            SetStatus($"{(context == BattlePlaybackContext.FengShenStory ? "FengShenStory" : "World")} cached authoritative /38 replay restarted after the current Cocos 0.5-second delay.");
        }

    }
}

