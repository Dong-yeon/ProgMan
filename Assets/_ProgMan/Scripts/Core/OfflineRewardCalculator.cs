using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public sealed class OfflineRewardResult
    {
        public long ElapsedMs { get; set; }
        public long CappedElapsedMs { get; set; }
        public int OfflineMinutes { get; set; }
        public int RewardGold { get; set; }
        public int RewardExp { get; set; }
        public int GoldPerMinute { get; set; }
        public int ExpPerMinute { get; set; }
        public string BaseStageId { get; set; }
        public string BaseStageName { get; set; }
        public int BaseStageNumber { get; set; }
        public bool CappedByMaxTime { get; set; }
        public long CalculatedAtMs { get; set; }
    }

    public static class OfflineRewardCalculator
    {
        public const long MinOfflineRewardMs = 60L * 1000L;
        public const long MaxOfflineRewardMs = 4L * 60L * 60L * 1000L;
        public const double OfflineGoldPerMinuteMultiplier = 0.35d;
        public const double OfflineExpPerMinuteMultiplier = 0.45d;

        public static StageDefinition GetOfflineRewardBaseStage(
            IReadOnlyList<StageDefinition> stages,
            IReadOnlyList<RegionDefinition> regions,
            IEnumerable<string> clearedStageIds)
        {
            List<string> knownClearedStageIds = RegionService.GetKnownClearedStageIds(clearedStageIds, stages);
            HashSet<string> clearedIds = new HashSet<string>(knownClearedStageIds);
            StageDefinition highestStage = null;

            foreach (StageDefinition stage in stages)
            {
                if (!clearedIds.Contains(stage.Id) ||
                    !RegionService.IsStageUnlocked(regions, stage, knownClearedStageIds, stages))
                {
                    continue;
                }

                if (highestStage == null || stage.StageNumber > highestStage.StageNumber)
                {
                    highestStage = stage;
                }
            }

            return highestStage ?? stages[0];
        }

        public static OfflineRewardResult CalculateOfflineReward(
            long lastOfflineRewardAtMs,
            long nowMs,
            IReadOnlyList<StageDefinition> stages,
            IReadOnlyList<RegionDefinition> regions,
            IEnumerable<string> clearedStageIds,
            AggregatedCompanionBonuses companionBonuses = null)
        {
            long safeLastOfflineRewardAtMs = Math.Max(0L, lastOfflineRewardAtMs);
            long elapsedMs = Math.Max(0L, nowMs - safeLastOfflineRewardAtMs);

            if (elapsedMs < MinOfflineRewardMs)
            {
                return null;
            }

            long cappedElapsedMs = Math.Min(elapsedMs, MaxOfflineRewardMs);
            int offlineMinutes = (int)(cappedElapsedMs / 60000L);

            if (offlineMinutes <= 0)
            {
                return null;
            }

            StageDefinition baseStage = GetOfflineRewardBaseStage(stages, regions, clearedStageIds);
            double offlineRewardMultiplier = 1d + Math.Max(
                0d,
                companionBonuses != null ? companionBonuses.OfflineRewardPercent : 0d);
            int goldPerMinute = Math.Max(
                1,
                Numeric.JsRoundToInt(baseStage.RewardGold * OfflineGoldPerMinuteMultiplier * offlineRewardMultiplier));
            int expPerMinute = Math.Max(
                4,
                Numeric.JsRoundToInt(baseStage.RewardExp * OfflineExpPerMinuteMultiplier * offlineRewardMultiplier));

            return new OfflineRewardResult
            {
                ElapsedMs = elapsedMs,
                CappedElapsedMs = cappedElapsedMs,
                OfflineMinutes = offlineMinutes,
                RewardGold = goldPerMinute * offlineMinutes,
                RewardExp = expPerMinute * offlineMinutes,
                GoldPerMinute = goldPerMinute,
                ExpPerMinute = expPerMinute,
                BaseStageId = baseStage.Id,
                BaseStageName = baseStage.Name,
                BaseStageNumber = baseStage.StageNumber,
                CappedByMaxTime = elapsedMs > MaxOfflineRewardMs,
                CalculatedAtMs = nowMs
            };
        }
    }
}
