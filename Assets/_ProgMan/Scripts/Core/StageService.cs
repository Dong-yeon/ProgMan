using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public sealed class StageProgress
    {
        public StageDefinition Stage { get; set; }
        public int StageIndex { get; set; }
        public int CycleIndex { get; set; }
        public int StageStartWave { get; set; }
        public int StageEndWave { get; set; }
        public int WaveInStage { get; set; }
    }

    public sealed class StageClearReward
    {
        public string StageId { get; set; }
        public int StageNumber { get; set; }
        public string StageName { get; set; }
        public bool IsBossStage { get; set; }
        public bool IsFirstClear { get; set; }
        public int RewardGold { get; set; }
        public int RewardExp { get; set; }
        public double RewardMultiplier { get; set; }
    }

    public static class StageService
    {
        public static int GetMonstersPerStageCycle(IReadOnlyList<StageDefinition> stages)
        {
            return stages.Sum(stage => GetMonsterCount(stage));
        }

        public static StageProgress GetStageProgressForWave(
            IReadOnlyList<StageDefinition> stages,
            int wave)
        {
            if (stages == null || stages.Count == 0)
            {
                throw new ArgumentException("At least one stage is required.", "stages");
            }

            int safeWave = Math.Max(1, wave);
            int zeroBasedWave = safeWave - 1;
            int monstersPerStageCycle = GetMonstersPerStageCycle(stages);
            int cycleIndex = zeroBasedWave / monstersPerStageCycle;
            int waveInCycle = zeroBasedWave % monstersPerStageCycle;
            int stageStartOffset = 0;

            for (int stageIndex = 0; stageIndex < stages.Count; stageIndex += 1)
            {
                StageDefinition stage = stages[stageIndex];
                int monsterCount = GetMonsterCount(stage);
                int stageEndOffset = stageStartOffset + monsterCount;

                if (waveInCycle < stageEndOffset)
                {
                    return new StageProgress
                    {
                        Stage = stage,
                        StageIndex = stageIndex,
                        CycleIndex = cycleIndex,
                        StageStartWave = cycleIndex * monstersPerStageCycle + stageStartOffset + 1,
                        StageEndWave = cycleIndex * monstersPerStageCycle + stageEndOffset,
                        WaveInStage = waveInCycle - stageStartOffset + 1
                    };
                }

                stageStartOffset = stageEndOffset;
            }

            StageDefinition fallbackStage = stages[stages.Count - 1];
            return new StageProgress
            {
                Stage = fallbackStage,
                StageIndex = stages.Count - 1,
                CycleIndex = cycleIndex,
                StageStartWave = safeWave,
                StageEndWave = safeWave,
                WaveInStage = 1
            };
        }

        public static StageDefinition GetStageForWave(
            IReadOnlyList<StageDefinition> stages,
            int wave)
        {
            return GetStageProgressForWave(stages, wave).Stage;
        }

        public static int GetStageRunIndex(IReadOnlyList<StageDefinition> stages, int wave)
        {
            StageProgress progress = GetStageProgressForWave(stages, wave);
            return progress.CycleIndex * stages.Count + progress.StageIndex;
        }

        public static int GetStageStartWave(IReadOnlyList<StageDefinition> stages, int wave)
        {
            return GetStageProgressForWave(stages, wave).StageStartWave;
        }

        public static string GetStageMemoryKey(IReadOnlyList<StageDefinition> stages, int wave)
        {
            StageDefinition stage = GetStageForWave(stages, wave);
            return stage.Id + ":run-" + (GetStageRunIndex(stages, wave) + 1);
        }

        public static bool IsStageBonusActive(FrogCharacter frog, StageDefinition stage)
        {
            return frog != null && stage != null && frog.EvolutionId == stage.RecommendedEvolutionId;
        }

        public static ResolvedFrogStats ApplyStageBonusToStats(
            ResolvedFrogStats stats,
            FrogCharacter frog,
            StageDefinition stage)
        {
            if (!IsStageBonusActive(frog, stage))
            {
                return CloneStats(stats);
            }

            ResolvedFrogStats next = CloneStats(stats);
            if (stage.BonusType == StageBonusTypes.AttackUp)
            {
                next.Attack = Numeric.JsRoundToInt(next.Attack * stage.BonusValue);
            }
            else if (stage.BonusType == StageBonusTypes.SkillAreaUp)
            {
                next.SkillDamageMultiplier *= stage.BonusValue;
            }
            else if (stage.BonusType == StageBonusTypes.DamageReduce)
            {
                next.DamageReduction = Numeric.Clamp(next.DamageReduction + stage.BonusValue, 0d, 0.75d);
            }

            return next;
        }

        public static StageClearReward CalculateStageClearReward(
            StageDefinition stage,
            bool isFirstClear,
            IReadOnlyDictionary<string, BossDefinition> bosses,
            AggregatedCompanionBonuses companionBonuses = null)
        {
            double rewardMultiplier = GetStageRewardMultiplier(stage, isFirstClear, bosses);
            double goldBonusMultiplier = 1d + Math.Max(0d, companionBonuses != null ? companionBonuses.GoldGainPercent : 0d);
            double expBonusMultiplier = 1d + Math.Max(0d, companionBonuses != null ? companionBonuses.ExpGainPercent : 0d);

            return new StageClearReward
            {
                StageId = stage.Id,
                StageNumber = stage.StageNumber,
                StageName = stage.Name,
                IsBossStage = stage.IsBossStage,
                IsFirstClear = isFirstClear,
                RewardGold = Math.Max(0, Numeric.JsRoundToInt(stage.RewardGold * rewardMultiplier * goldBonusMultiplier)),
                RewardExp = Math.Max(0, Numeric.JsRoundToInt(stage.RewardExp * rewardMultiplier * expBonusMultiplier)),
                RewardMultiplier = rewardMultiplier
            };
        }

        private static int GetMonsterCount(StageDefinition stage)
        {
            return Math.Max(1, stage != null ? stage.MonsterCount : 1);
        }

        private static double GetStageRewardMultiplier(
            StageDefinition stage,
            bool isFirstClear,
            IReadOnlyDictionary<string, BossDefinition> bosses)
        {
            if (!stage.IsBossStage)
            {
                return isFirstClear ? 1d : 0.5d;
            }

            BossDefinition boss = null;
            if (!string.IsNullOrEmpty(stage.BossId) && bosses != null)
            {
                bosses.TryGetValue(stage.BossId, out boss);
            }

            if (boss == null)
            {
                return isFirstClear ? 3d : 1.5d;
            }

            return isFirstClear
                ? boss.FirstClearRewardMultiplier
                : boss.RepeatClearRewardMultiplier;
        }

        private static ResolvedFrogStats CloneStats(ResolvedFrogStats stats)
        {
            return new ResolvedFrogStats
            {
                Name = stats.Name,
                Element = stats.Element,
                MaxHp = stats.MaxHp,
                Attack = stats.Attack,
                Defense = stats.Defense,
                MemoryLevel = stats.MemoryLevel,
                MemoryBonusMultiplier = stats.MemoryBonusMultiplier,
                SkillDamageMultiplier = stats.SkillDamageMultiplier,
                DamageReduction = stats.DamageReduction,
                SkillIds = stats.SkillIds == null ? new List<string>() : new List<string>(stats.SkillIds)
            };
        }
    }
}
