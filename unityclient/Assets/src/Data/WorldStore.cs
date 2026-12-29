using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjectX.Data
{
    public sealed class WorldChapterRecord
    {
        public uint Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ushort OpenLevel { get; set; }
        public byte MaximumStars { get; set; }
        public ushort OwnedStars { get; set; }
        // /320 op=1 ownBoxNum is the number of unlocked, unclaimed boxes.
        public byte ClaimedBoxes { get; set; }
    }

    public sealed class WorldStarBoxRecord
    {
        public byte RequiredStars { get; set; }
        public uint RewardId { get; set; }
        public byte State { get; set; }
    }

    public sealed class WorldStageRecord
    {
        private readonly List<RewardRecord> rewards = new List<RewardRecord>();
        private readonly List<RewardRecord> currencyRewards = new List<RewardRecord>();
        private readonly List<RewardRecord> itemRewards = new List<RewardRecord>();

        public uint Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public byte Stars { get; set; }
        public byte RemainingAttempts { get; set; }
        public byte SpiritCost { get; set; }
        public byte RemainingResets { get; set; }
        public ushort ResetCost { get; set; }
        public uint NextStageId { get; set; }
        public uint RewardBoxId { get; set; }
        public byte RewardBoxState { get; set; }
        public byte FoughtCount { get; set; }
        public IReadOnlyList<RewardRecord> Rewards => rewards;
        public IReadOnlyList<RewardRecord> CurrencyRewards => currencyRewards;
        public IReadOnlyList<RewardRecord> ItemRewards => itemRewards;
        public bool IsUnlocked => Stars != byte.MaxValue;

        internal void RemoveReceivedEquipment(uint id)
        {
            rewards.RemoveAll(r => r.Type == 60005 && r.Id == id);
            itemRewards.RemoveAll(r => r.Type == 60005 && r.Id == id);
        }

        public void AddReward(RewardRecord reward, bool isCurrency)
        {
            if (reward.Amount == 0) return;
            rewards.Add(reward);
            (isCurrency ? currencyRewards : itemRewards).Add(reward);
        }
    }

    public sealed class WorldStore
    {
        private readonly List<WorldChapterRecord> chapters = new List<WorldChapterRecord>();
        private readonly List<WorldStageRecord> stages = new List<WorldStageRecord>();
        private readonly List<WorldStarBoxRecord> starBoxes = new List<WorldStarBoxRecord>();

        public event Action Changed;
        public bool HasChapterState { get; private set; }
        public bool HasAchievementState { get; private set; }
        public byte AchievementType { get; private set; } = 1;
        public byte AchievementBitmap { get; private set; }
        public int PendingAchievementIndex { get; private set; }
        public uint PendingBoxId { get; private set; }
        public uint PendingBoxChapterId { get; private set; }
        private sealed class KnownBox { public byte State; public bool Normal; public bool Star; }
        private readonly Dictionary<uint, Dictionary<uint, KnownBox>> knownBoxes = new Dictionary<uint, Dictionary<uint, KnownBox>>();
        public void SetAchievement(byte type, byte bitmap)
        {
            HasAchievementState = true; AchievementType = type; AchievementBitmap = bitmap; Changed?.Invoke();
        }
        public void SetAchievementPending(int index) { PendingAchievementIndex = index; Changed?.Invoke(); }
        public void SetBoxPending(uint chapterId, uint boxId)
        {
            PendingBoxChapterId = chapterId; PendingBoxId = boxId; Changed?.Invoke();
        }
        public bool CanClaimAchievement(int index)
        {
            IReadOnlyList<WorldAchievementDefinition> definitions = WorldVisualCatalog.GetAchievements(AchievementType);
            return HasChapterState && MapType == 1 && HasAchievementState && index > 0 && index <= definitions.Count
                && PendingAchievementIndex != index && (AchievementBitmap & (1 << index)) == 0
                && chapters.Sum(c => (int)c.OwnedStars) >= definitions[index - 1].Condition;
        }
        public bool CanClaimBox(uint chapterId, uint boxId) => HasChapterState && MapType == 1
            && !(PendingBoxChapterId == chapterId && PendingBoxId == boxId)
            && knownBoxes.TryGetValue(chapterId, out Dictionary<uint, KnownBox> boxes)
            && boxes.TryGetValue(boxId, out KnownBox box) && box.State == 1;
        public bool HasReadyBoxes(int playerLevel) => HasChapterState && MapType == 1
            && chapters.Where(c => c.Id <= CurrentChapterId && playerLevel >= c.OpenLevel)
                .Sum(c => Math.Max(0, c.ClaimedBoxes - (PendingBoxId > 0 && PendingBoxChapterId == c.Id ? 1 : 0))) > 0;
        public bool HasReadyBoxKind(bool star, int playerLevel) => HasReadyBoxes(playerLevel) && chapters
            .Where(c => c.Id <= CurrentChapterId && playerLevel >= c.OpenLevel && c.ClaimedBoxes > 0)
            .Any(c => knownBoxes.TryGetValue(c.Id, out Dictionary<uint, KnownBox> boxes)
                && boxes.Any(pair => (star ? pair.Value.Star : pair.Value.Normal) && CanClaimBox(c.Id, pair.Key)));
        public IReadOnlyList<WorldChapterRecord> Chapters => chapters;
        public IReadOnlyList<WorldStageRecord> Stages => stages;
        public IReadOnlyList<WorldStarBoxRecord> StarBoxes => starBoxes;
        public byte MapType { get; private set; } = 1;
        public uint CurrentChapterId { get; private set; }
        public uint CurrentStageId { get; private set; }
        public uint SelectedChapterId { get; private set; }
        public string SelectedChapterName { get; private set; } = string.Empty;
        public uint SelectedStageId { get; private set; }
        public uint BossRewardId { get; private set; }
        public void SetBossReward(uint rewardId) { BossRewardId = rewardId; Changed?.Invoke(); }
        public int ChapterCount => chapters.Count;
        public int StageCount => stages.Count;
        public WorldStageRecord SelectedStage => stages.FirstOrDefault(value => value.Id == SelectedStageId);

        public void ReplaceChapters(byte mapType, uint currentChapterId, uint currentStageId,
            IEnumerable<WorldChapterRecord> values)
        {
            MapType = mapType;
            HasChapterState = true;
            CurrentChapterId = currentChapterId;
            CurrentStageId = currentStageId;
            chapters.Clear();
            if (values != null) chapters.AddRange(values.OrderBy(value => value.Id));
            Changed?.Invoke();
        }

        public void ReplaceStages(byte mapType, uint chapterId, string chapterName,
            IEnumerable<WorldStageRecord> values, IEnumerable<WorldStarBoxRecord> boxes)
        {
            MapType = mapType;
            SelectedChapterId = chapterId;
            SelectedChapterName = chapterName ?? string.Empty;
            BossRewardId = 0;
            stages.Clear();
            if (values != null) stages.AddRange(values);
            starBoxes.Clear();
            if (boxes != null) starBoxes.AddRange(boxes);
            ApplyKnownBoxes(chapterId, stages, starBoxes);
            WorldStageRecord preferred = stages.FirstOrDefault(value => value.Id == CurrentStageId)
                ?? stages.FirstOrDefault(value => value.IsUnlocked)
                ?? stages.FirstOrDefault();
            SelectedStageId = preferred?.Id ?? 0;
            Changed?.Invoke();
        }

        private void ApplyKnownBoxes(uint chapterId, IEnumerable<WorldStageRecord> values, IEnumerable<WorldStarBoxRecord> boxes)
        {
            var snapshot = new Dictionary<uint, KnownBox>();
            foreach (WorldStageRecord stage in values.Where(s => s.RewardBoxId > 0))
                snapshot[stage.RewardBoxId] = new KnownBox { State = stage.RewardBoxState, Normal = true };
            foreach (WorldStarBoxRecord box in boxes)
            {
                if (!snapshot.TryGetValue(box.RewardId, out KnownBox known)) snapshot[box.RewardId] = known = new KnownBox();
                known.State = box.State; known.Star = true;
            }
            knownBoxes[chapterId] = snapshot;
        }

        public void ApplyBoxSnapshot(uint chapterId, IEnumerable<WorldStageRecord> values, IEnumerable<WorldStarBoxRecord> boxes)
        {
            ApplyKnownBoxes(chapterId, values, boxes);
            if (SelectedChapterId == chapterId)
            {
                foreach (WorldStageRecord stage in stages)
                {
                    WorldStageRecord fresh = values.FirstOrDefault(s => s.Id == stage.Id);
                    if (fresh != null) stage.RewardBoxState = fresh.RewardBoxState;
                }
                foreach (WorldStarBoxRecord box in starBoxes)
                {
                    WorldStarBoxRecord fresh = boxes.FirstOrDefault(b => b.RewardId == box.RewardId);
                    if (fresh != null) box.State = fresh.State;
                }
            }
            Changed?.Invoke();
        }

        public bool SelectStage(uint stageId)
        {
            if (!stages.Any(value => value.Id == stageId)) return false;
            SelectedStageId = stageId;
            Changed?.Invoke();
            return true;
        }

        public void UpdateStageStatus(byte mapType, uint chapterId, uint stageId, byte stars,
            byte foughtCount, byte remainingResets)
        {
            MapType = mapType;
            SelectedChapterId = chapterId;
            WorldStageRecord stage = stages.FirstOrDefault(value => value.Id == stageId);
            if (stage == null) return;
            stage.Stars = stars;
            stage.FoughtCount = foughtCount;
            stage.RemainingResets = remainingResets;
            SelectedStageId = stageId;
            Changed?.Invoke();
        }

        public void ApplyBattleResult(byte foughtCount, uint foughtStageId, uint unlockedChapterId,
            uint unlockedStageId, byte stars, uint receivedEquipmentId = 0)
        {
            WorldStageRecord stage = stages.FirstOrDefault(value => value.Id == foughtStageId);
            if (stage != null)
            {
                if (receivedEquipmentId != 0) stage.RemoveReceivedEquipment(receivedEquipmentId);
                stage.Stars = Math.Max(stage.Stars == byte.MaxValue ? (byte)0 : stage.Stars, stars);
                stage.FoughtCount = foughtCount;
                if (stage.RemainingAttempts > 0) stage.RemainingAttempts--;
            }
            if (unlockedChapterId > 0) CurrentChapterId = unlockedChapterId;
            if (unlockedStageId > 0) CurrentStageId = unlockedStageId;
            Changed?.Invoke();
        }

        public void ApplySweep(uint stageId, byte count)
        {
            WorldStageRecord stage = stages.FirstOrDefault(value => value.Id == stageId);
            if (stage == null) return;
            stage.RemainingAttempts = (byte)Math.Max(0, stage.RemainingAttempts - count);
            stage.FoughtCount = (byte)Math.Min(byte.MaxValue, stage.FoughtCount + count);
            SelectedStageId = stageId;
            Changed?.Invoke();
        }

        public void ApplyReset(uint stageId, byte usedResets)
        {
            WorldStageRecord stage = stages.FirstOrDefault(value => value.Id == stageId);
            if (stage == null) return;
            if (WorldVisualCatalog.TryGetStage(stageId, out WorldStageVisualDefinition visual)
                && visual.MaxAttempts > 0)
                stage.RemainingAttempts = checked((byte)Math.Min(byte.MaxValue, visual.MaxAttempts));
            if (usedResets > 0 && stage.RemainingResets > 0) stage.RemainingResets--;
            SelectedStageId = stageId;
            Changed?.Invoke();
        }

        public void ApplyClaimedBox(uint chapterId, uint boxId)
        {
            if (knownBoxes.TryGetValue(chapterId, out Dictionary<uint, KnownBox> known) && known.TryGetValue(boxId, out KnownBox claim)) claim.State = 2;
            if (SelectedChapterId == chapterId)
            {
                foreach (WorldStarBoxRecord box in starBoxes.Where(value => value.RewardId == boxId)) box.State = 2;
                foreach (WorldStageRecord stage in stages.Where(value => value.RewardBoxId == boxId)) stage.RewardBoxState = 2;
            }
            WorldChapterRecord chapter = chapters.FirstOrDefault(value => value.Id == chapterId);
            if (chapter != null && chapter.ClaimedBoxes > 0) chapter.ClaimedBoxes--;
            Changed?.Invoke();
        }

        public void Clear()
        {
            BossRewardId = 0;
            HasChapterState = HasAchievementState = false;
            AchievementType = 1; AchievementBitmap = 0; PendingAchievementIndex = 0;
            PendingBoxId = PendingBoxChapterId = 0; knownBoxes.Clear();
            chapters.Clear();
            stages.Clear();
            starBoxes.Clear();
            MapType = 1;
            CurrentChapterId = CurrentStageId = SelectedChapterId = SelectedStageId = 0;
            SelectedChapterName = string.Empty;
            Changed?.Invoke();
        }
    }
}
