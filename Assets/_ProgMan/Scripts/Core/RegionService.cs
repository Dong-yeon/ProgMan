using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public sealed class RegionProgress
    {
        public int ClearedStageCount { get; set; }
        public int TotalStageCount { get; set; }
        public bool BossCleared { get; set; }
    }

    public static class RegionService
    {
        public static List<string> GetKnownClearedStageIds(
            IEnumerable<string> clearedStageIds,
            IReadOnlyList<StageDefinition> stages)
        {
            HashSet<string> knownStageIds = new HashSet<string>(stages.Select(stage => stage.Id));
            return (clearedStageIds ?? Enumerable.Empty<string>())
                .Where(stageId => knownStageIds.Contains(stageId))
                .Distinct()
                .ToList();
        }

        public static RegionDefinition GetRegionById(
            IReadOnlyList<RegionDefinition> regions,
            string regionId)
        {
            RegionDefinition region = regions.FirstOrDefault(candidate => candidate.Id == regionId);
            if (region == null)
            {
                throw new KeyNotFoundException("Unknown region id: " + regionId);
            }

            return region;
        }

        public static RegionDefinition GetRegionForStage(
            IReadOnlyList<RegionDefinition> regions,
            StageDefinition stage)
        {
            return GetRegionById(regions, stage.RegionId);
        }

        public static List<string> GetUnlockedRegionIds(
            IReadOnlyList<RegionDefinition> regions,
            IEnumerable<string> clearedStageIds,
            IReadOnlyList<StageDefinition> stages)
        {
            HashSet<string> clearedStages = new HashSet<string>(GetKnownClearedStageIds(clearedStageIds, stages));
            return regions
                .Where(region => region.UnlockRequirement == null ||
                    clearedStages.Contains(region.UnlockRequirement.StageId))
                .Select(region => region.Id)
                .ToList();
        }

        public static bool IsRegionUnlocked(
            IReadOnlyList<RegionDefinition> regions,
            string regionId,
            IEnumerable<string> clearedStageIds,
            IReadOnlyList<StageDefinition> stages)
        {
            return GetUnlockedRegionIds(regions, clearedStageIds, stages).Contains(regionId);
        }

        public static bool IsStageUnlocked(
            IReadOnlyList<RegionDefinition> regions,
            StageDefinition stage,
            IEnumerable<string> clearedStageIds,
            IReadOnlyList<StageDefinition> stages)
        {
            return IsRegionUnlocked(regions, stage.RegionId, clearedStageIds, stages);
        }

        public static string GetUnlockedRegionFromStageClear(
            IReadOnlyList<RegionDefinition> regions,
            StageDefinition stage,
            IEnumerable<string> clearedStageIdsBefore,
            IEnumerable<string> clearedStageIdsAfter,
            IReadOnlyList<StageDefinition> stages)
        {
            HashSet<string> unlockedBefore = new HashSet<string>(
                GetUnlockedRegionIds(regions, clearedStageIdsBefore, stages));
            return GetUnlockedRegionIds(regions, clearedStageIdsAfter, stages)
                .FirstOrDefault(regionId => !unlockedBefore.Contains(regionId));
        }

        public static RegionProgress GetRegionProgress(
            RegionDefinition region,
            IEnumerable<string> clearedStageIds,
            IReadOnlyList<StageDefinition> stages)
        {
            HashSet<string> clearedStages = new HashSet<string>(GetKnownClearedStageIds(clearedStageIds, stages));
            return new RegionProgress
            {
                ClearedStageCount = region.StageIds.Count(stageId => clearedStages.Contains(stageId)),
                TotalStageCount = region.StageIds.Count,
                BossCleared = clearedStages.Contains(region.BossStageId)
            };
        }

        public static int GetPlayableWaveForProgress(
            int wave,
            IEnumerable<string> clearedStageIds,
            IReadOnlyList<StageDefinition> stages,
            IReadOnlyList<RegionDefinition> regions)
        {
            int safeWave = Math.Max(1, wave);
            List<string> knownClearedStageIds = GetKnownClearedStageIds(clearedStageIds, stages);
            StageDefinition stage = StageService.GetStageForWave(stages, safeWave);

            if (IsStageUnlocked(regions, stage, knownClearedStageIds, stages))
            {
                return safeWave;
            }

            RegionDefinition region = GetRegionForStage(regions, stage);
            if (region.UnlockRequirement != null && region.UnlockRequirement.Type == "clear_boss_stage")
            {
                return GetStageStartWaveById(region.UnlockRequirement.StageId, stages);
            }

            return 1;
        }

        private static int GetStageStartWaveById(string stageId, IReadOnlyList<StageDefinition> stages)
        {
            int startWave = 1;

            foreach (StageDefinition stage in stages)
            {
                if (stage.Id == stageId)
                {
                    return startWave;
                }

                startWave += Math.Max(1, stage.MonsterCount);
            }

            return 1;
        }
    }
}
