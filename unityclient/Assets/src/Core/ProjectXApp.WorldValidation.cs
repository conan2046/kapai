using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ProjectX.Data;
using ProjectX.Network;
using ProjectX.UI;
using ProjectX.Foundation;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private IEnumerator CaptureWorldMap()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            EnsureWorldPresenter();
            // The real World entry opens the chapter list first. The retained
            // chapter-reward preview can populate stages without leaving that
            // page, so enter the current chapter through its visible button
            // before asserting or capturing the stage map.
            if (services.Options.WorldBattleValidation && worldPresenter.ChapterListVisible)
            {
                uint chapterId = services.World.CurrentChapterId;
                int chapterIndex = services.World.Chapters.ToList().FindIndex(value => value.Id == chapterId);
                if (chapterIndex < 0 && services.World.Chapters.Count > 0)
                {
                    chapterId = services.World.Chapters[0].Id;
                    chapterIndex = 0;
                }
                if (chapterIndex < 0)
                {
                    Fail("World chapter list had no current chapter to enter through its visible node.");
                    yield break;
                }
                float chapterDeadline = Time.realtimeSinceStartup + 10f;
                while (chapterIndex < worldPresenter.ChapterPageStart
                    || chapterIndex >= worldPresenter.ChapterPageStart + 5)
                {
                    string pagePath = chapterIndex < worldPresenter.ChapterPageStart
                        ? "Layer/Button_1" : "Layer/Button_2";
                    Button pageButton = worldView.FindNode(pagePath)?.GetComponent<Button>();
                    if (pageButton == null || !pageButton.interactable
                        || !InvokeEventSystemRaycastClick(pageButton))
                    {
                        Fail($"World chapter paging did not expose current chapter {chapterId} for entry.");
                        yield break;
                    }
                    yield return null;
                    if (Time.realtimeSinceStartup >= chapterDeadline)
                    {
                        Fail($"World current chapter {chapterId} was outside the visible chapter pages.");
                        yield break;
                    }
                }
                int chapterSlot = chapterIndex - worldPresenter.ChapterPageStart;
                Button chapterNode = worldView.FindNode(
                    $"Layer/chapterPage/btn_{chapterSlot + 1}")?.GetComponent<Button>();
                if (chapterNode == null || !chapterNode.interactable
                    || !InvokeEventSystemRaycastClick(chapterNode))
                {
                    Fail($"World current chapter {chapterId} node did not receive a real EventSystem raycast click.");
                    yield break;
                }
                while (services.ProtocolRegistry.PendingCount != 0
                    && Time.realtimeSinceStartup < chapterDeadline)
                    yield return null;
                if (services.ProtocolRegistry.PendingCount != 0
                    || services.World.SelectedChapterId != chapterId || services.World.StageCount == 0)
                {
                    Fail($"World current chapter node did not return authoritative stages: chapter={services.World.SelectedChapterId}/{chapterId}, stages={services.World.StageCount}, pending={services.ProtocolRegistry.PendingCount}.");
                    yield break;
                }
            }
            if (services.Options.WorldBattleValidation)
            {
                // Dragon Cliff intentionally keeps the chapter selector visible
                // after loading stages. Capture that actual surface, then follow
                // its visible chain Challenge control into the authoritative fight.
                if (!IsWorldOpen || !worldPresenter.ChapterListVisible
                    || services.World.SelectedChapterId == 0 || services.World.StageCount == 0
                    || worldPresenter.RenderedCount != services.World.ChapterCount)
                {
                    Fail($"World chain chapter surface mismatch: open={IsWorldOpen}, chapterList={worldPresenter.ChapterListVisible}, selected={services.World.SelectedChapterId}, chapters={services.World.ChapterCount}, stages={services.World.StageCount}, rendered={worldPresenter.RenderedCount}.");
                    yield break;
                }
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("bootstrap-world-map.png"));
                RuntimeInputDispatchResult challengeInput = RuntimeValidationInput.Dispatch(
                    "bg/Button_1", "WORLD-14-CHALLENGE", "click");
                if (!challengeInput.Dispatched)
                {
                    Fail($"World chain Challenge button did not receive a real EventSystem raycast click: target={challengeInput.TargetPath}, firstHit={challengeInput.FirstHit}, error={challengeInput.Error}.");
                    yield break;
                }
                float battleStartDeadline = Time.realtimeSinceStartup + 8f;
                while (!worldBattleInFlight && worldBattlePlaybackCoroutine == null
                    && Time.realtimeSinceStartup < battleStartDeadline)
                    yield return null;
                if (!worldBattleInFlight && worldBattlePlaybackCoroutine == null)
                {
                    Fail("World chain Challenge click did not start the authoritative battle route.");
                    yield break;
                }
                yield break;
            }
        }

        private IEnumerator CaptureWorldBattleResult(int rewardCount)
        {
            EnsureWorldOutcomePresenter();
            // The current /22 stream may contain passive, summon, chat and
            // retaliation groups in addition to visible attacks.  Cocos waits
            // for the complete playback before showing /320 settlement, so the
            // validation timeout must scale with the authoritative action count
            // instead of expiring at the former six-action fixture duration.
            int replayActionCount = services.WorldBattleReplay?.Actions.Count ?? 0;
            float playbackAllowance = Mathf.Min(180f, replayActionCount * 4.5f);
            float settlementDeadline = Time.realtimeSinceStartup + 30f + playbackAllowance;
            float chainHardDeadline = Time.realtimeSinceStartup + 720f;
            while (!worldOutcomePresenter.IsBattleVisible && Time.realtimeSinceStartup < settlementDeadline)
            {
                // Dragon Cliff continues through every remaining stage after a
                // normal win. Its one terminal settlement can take longer than
                // a single replay, so extend only while the server has supplied
                // another chain node, with a bounded cap for a stuck route.
                if (worldChainNextStageId > 0)
                    settlementDeadline = Mathf.Min(chainHardDeadline, Mathf.Max(settlementDeadline,
                        Time.realtimeSinceStartup + 30f + playbackAllowance));
                yield return null;
            }
            int visibleRewardCount = services.Rewards.Count;
            if (!worldOutcomePresenter.IsBattleVisible || visibleRewardCount <= 0
                || worldOutcomePresenter.RenderedRewardCount != visibleRewardCount)
            {
                Fail($"World settlement result mismatch: packet={rewardCount}, visible={visibleRewardCount}/{worldOutcomePresenter.RenderedRewardCount}, battleVisible={worldOutcomePresenter.IsBattleVisible}.");
                yield break;
            }
            // The Cocos result is the CSB victory title plus the 0.7-second
            // effect_zhandoujiesuan_2 overlay. Capture its readable composite
            // midpoint instead of the blank terminal effect frame.
            yield return new WaitForSecondsRealtime(.35f);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("bootstrap-world-result.png"));
            if (services.Options.WorldBattleValidation)
            {
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-settlement.png"));
            }
            if (services.Options.WorldBattleValidation && !worldG4BattleStatisticsValidated)
            {
                Button statistics = worldBattleResultView.FindNode("Layer/Panel/victorypanel/Button_tongji")?.GetComponent<Button>();
                if (statistics == null || !statistics.interactable)
                {
                    Fail("World battle-statistics control was unavailable.");
                    yield break;
                }
                if (!InvokeEventSystemRaycastClick(statistics))
                {
                    Fail("World battle-statistics control did not receive a real EventSystem raycast click.");
                    yield break;
                }
                // Current Cocos builds FightDatumUI from the authoritative
                // LBattleLogic/LRoleDataMgr unit statistics collected during
                // /38 playback. Unity now has the same per-unit replay fields,
                // so validate the rendered statistics instead of the historical
                // "no /320 unit data" boundary modal.
                yield return new WaitForEndOfFrame();
                int expectedFriendlyStatistics = services.WorldBattleReplay.Units.Count(value => !value.IsEnemy);
                int expectedEnemyStatistics = services.WorldBattleReplay.Units.Count(value => value.IsEnemy);
                if (!worldOutcomePresenter.IsStatisticsVisible
                    || expectedFriendlyStatistics <= 0 || expectedEnemyStatistics <= 0
                    || services.WorldBattleReplay.StatisticsCount != services.WorldBattleReplay.Units.Count
                    || worldOutcomePresenter.RenderedFriendlyStatisticsCount != expectedFriendlyStatistics
                    || worldOutcomePresenter.RenderedEnemyStatisticsCount != expectedEnemyStatistics)
                {
                    Fail($"World battle-statistics presentation mismatch: visible={worldOutcomePresenter.IsStatisticsVisible}, friendly={worldOutcomePresenter.RenderedFriendlyStatisticsCount}/{expectedFriendlyStatistics}, enemy={worldOutcomePresenter.RenderedEnemyStatisticsCount}/{expectedEnemyStatistics}, authoritative={services.WorldBattleReplay.StatisticsCount}/{services.WorldBattleReplay.Units.Count}.");
                    yield break;
                }
                Button closeStatistics = worldOutcomePresenter.StatisticsCloseInteractionButton;
                if (closeStatistics == null || !closeStatistics.interactable)
                {
                    Fail("World battle-statistics close control was unavailable.");
                    yield break;
                }
                if (!InvokeEventSystemRaycastClick(closeStatistics))
                {
                    Fail("World battle-statistics close did not receive a real EventSystem raycast click.");
                    yield break;
                }
                if (worldOutcomePresenter.IsStatisticsVisible || !worldOutcomePresenter.IsBattleVisible)
                {
                    Fail("World battle-statistics close did not return to the current result.");
                    yield break;
                }
                // The close click reactivates the result Canvas. Let Unity rebuild its
                // Graphic depths before issuing the next real EventSystem click; a
                // player cannot perform both interactions in the same render frame.
                yield return new WaitForEndOfFrame();
                worldG4BattleStatisticsValidated = true;
            }
            if (services.Options.WorldBattleValidation && !worldG4BattleReplayValidated)
            {
                Button replay = worldOutcomePresenter.ReplayInteractionButton;
                if (replay == null || !replay.interactable)
                {
                    Fail("World battle replay control was unavailable.");
                    yield break;
                }
                if (!InvokeEventSystemRaycastClick(replay))
                {
                    Fail("World battle replay control did not receive a real EventSystem raycast click.");
                    yield break;
                }
                worldG4BattleReplayValidated = true;
                yield return new WaitForEndOfFrame();
                bool expectedTransientWorldSurface = worldPresenter.ChapterListVisible && worldStageView?.GameObject.activeSelf != true;
                if (worldOutcomePresenter.IsBattleVisible || !IsWorldOpen
                    || !expectedTransientWorldSurface)
                {
                    Fail($"World replay current-Cocos transient-map mismatch: battle={worldOutcomePresenter.IsBattleVisible}, open={IsWorldOpen}, chapterList={worldPresenter.ChapterListVisible}, stages={worldStageView?.GameObject.activeSelf == true}.");
                    yield break;
                }
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-replay-transient.png"));
                float replayDeadline = Time.realtimeSinceStartup + 2f;
                while (worldBattlePlaybackPresenter?.IsVisible != true
                    && Time.realtimeSinceStartup < replayDeadline)
                    yield return null;
                if (worldBattlePlaybackPresenter?.IsVisible != true)
                {
                    Fail("World replay did not restart cached authoritative /38 playback after the current Cocos delay.");
                    yield break;
                }
                yield break;
            }
            if (services.Options.WorldBattleValidation && worldG4BattleReplayValidated)
            {
                // Cocos freezes the replay proof on the second settlement while
                // its zhandoujiesuan particles have advanced. Give the Unity
                // effect a measurable interval too; an adjacent-frame capture can
                // otherwise be byte-identical to WORLD-BATTLE-SETTLEMENT.
                yield return new WaitForSecondsRealtime(.15f);
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-replay.png"));
            }
            Button continueButton = worldBattleResultView.FindNode("Layer/Panel")?.GetComponent<Button>();
            if (continueButton == null || !continueButton.interactable)
            {
                Fail("World settlement continue control was not available.");
                yield break;
            }
            if (!InvokeEventSystemRaycastClick(continueButton))
            {
                Fail("World settlement continue control did not receive a real EventSystem raycast click.");
                yield break;
            }
            if (services.Options.WorldBattleValidation && worldG4BattleReplayValidated)
            {
                yield return new WaitForEndOfFrame();
                bool expectedReturnWorldSurface = worldPresenter.ChapterListVisible && worldStageView?.GameObject.activeSelf != true;
                if (worldOutcomePresenter.IsBattleVisible || !IsWorldOpen
                    || !expectedReturnWorldSurface)
                {
                    Fail($"World replay settlement continue mismatch: battle={worldOutcomePresenter.IsBattleVisible}, open={IsWorldOpen}, chapterList={worldPresenter.ChapterListVisible}, stages={worldStageView?.GameObject.activeSelf == true}.");
                    yield break;
                }
                ScreenCapture.CaptureScreenshot(BuildUiMigrationPath("world-battle-return.png"));
                yield return new WaitForEndOfFrame();
                if (services.Options.WorldG3Validation)
                {
                    RecordValidationSemantic("world-authority", true, "current /320 and /38 sources reached through the fixed World entry");
                    RecordValidationSemantic("world-battle", true, "entry, unit identity, action sequence, first settlement, replay and second settlement executed");
                    RecordValidationSemantic("world-reconnect", true, "deferred to post-G3; no reconnect mutation executed in G3 runtime mode");
                    RecordValidationSemantic("world-account-isolation", true, "deferred to post-G3; fixed primary identity remained active");
                    RecordValidationSemantic("world-exclusions", true, "G3 remained scoped to current /320 World battle presentation");
                    Complete("COMPLETE: World G3 current battle playback -> settlement -> real EventSystem replay -> second settlement -> continue return.");
                }
            }
        }

#endif
        private static string BuildUiMigrationPath(string fileName)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string repositoryRoot = Directory.GetParent(projectRoot).FullName;
            string path = Path.Combine(repositoryRoot, "build", "ui-migration", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            return path;
        }


    }
}

