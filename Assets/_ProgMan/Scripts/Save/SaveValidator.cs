using System;
using System.Collections.Generic;
using System.Linq;
using ProgMan.Core;
using ProgMan.Data;

namespace ProgMan.Save
{
    public sealed class SaveValidationResult
    {
        public bool Ok { get; private set; }
        public ProgManSaveData Save { get; private set; }
        public string Reason { get; private set; }

        public static SaveValidationResult Success(ProgManSaveData save)
        {
            return new SaveValidationResult
            {
                Ok = true,
                Save = save,
                Reason = null
            };
        }

        public static SaveValidationResult Failure(string reason)
        {
            return new SaveValidationResult
            {
                Ok = false,
                Save = null,
                Reason = reason
            };
        }
    }

    public static class SaveValidator
    {
        public static SaveValidationResult ValidateSaveData(
            ProgManSaveData value,
            long nowMs)
        {
            if (value == null)
            {
                return SaveValidationResult.Failure("Save data is null.");
            }

            if (value.Version > SaveConstants.SaveDataVersion)
            {
                return SaveValidationResult.Failure("Save data version is newer than this client.");
            }

            if (value.Version != SaveConstants.SaveDataVersion)
            {
                return SaveValidationResult.Failure("Save data version is not v5.");
            }

            if (!GameModes.IsValid(value.Mode))
            {
                return SaveValidationResult.Failure("Save data has an invalid mode.");
            }

            FrogSaveData frog = ValidateFrogSaveData(value.Frog);
            if (frog == null)
            {
                return SaveValidationResult.Failure("Save data has invalid frog data.");
            }

            LotusHeartSaveData lotusHeart = ValidateLotusHeartSaveData(value.LotusHeart);
            if (lotusHeart == null)
            {
                return SaveValidationResult.Failure("Save data has invalid lotus heart data.");
            }

            ProgressSaveData progress = ValidateProgressSaveData(value.Progress, lotusHeart);
            if (progress == null)
            {
                return SaveValidationResult.Failure("Save data has invalid progress data.");
            }

            long savedAtMs = ToTimestamp(value.SavedAtMs, nowMs);

            return SaveValidationResult.Success(new ProgManSaveData
            {
                Version = SaveConstants.SaveDataVersion,
                Mode = value.Mode,
                CreatedAtMs = ToTimestamp(value.CreatedAtMs, savedAtMs),
                UpdatedAtMs = ToTimestamp(value.UpdatedAtMs, savedAtMs),
                SavedAtMs = savedAtMs,
                Frog = frog,
                LotusHeart = lotusHeart,
                Progress = progress,
                Currencies = ValidateCurrencySaveData(value.Currencies),
                OfflineReward = ValidateOfflineRewardSaveData(value.OfflineReward, savedAtMs),
                Companions = CompanionService.SanitizeCompanionSaveData(value.Companions, GameCatalog.Companions),
                Equipment = EquipmentService.SanitizeEquipmentSaveData(value.Equipment, GameCatalog.Equipment),
                Tutorial = ValidateTutorialSaveData(value.Tutorial, value.Mode)
            });
        }

        private static FrogSaveData ValidateFrogSaveData(FrogSaveData value)
        {
            if (value == null || !FrogEvolutionIds.IsValid(value.EvolutionId))
            {
                return null;
            }

            List<string> skillIds = value.SkillIds == null
                ? new List<string>()
                : value.SkillIds.Where(skillId => !string.IsNullOrEmpty(skillId)).Distinct().ToList();
            if (skillIds.Count == 0)
            {
                skillIds.Add("hop_slam");
            }

            return new FrogSaveData
            {
                Id = string.IsNullOrEmpty(value.Id) ? "frog-hero" : value.Id,
                BaseName = string.IsNullOrEmpty(value.BaseName) ? "Frog" : value.BaseName,
                Level = Math.Max(1, value.Level),
                Exp = Math.Max(0, value.Exp),
                EvolutionId = value.EvolutionId,
                BaseHp = Math.Max(1, value.BaseHp),
                BaseAttack = Math.Max(1, value.BaseAttack),
                BaseDefense = Math.Max(0, value.BaseDefense),
                SkillIds = skillIds
            };
        }

        private static LotusHeartSaveData ValidateLotusHeartSaveData(LotusHeartSaveData value)
        {
            if (value == null)
            {
                return null;
            }

            Dictionary<string, int> memoryExp = LotusHeartService.CreateInitialEvolutionMemory();
            Dictionary<string, int> memoryLevel = LotusHeartService.CreateInitialEvolutionMemory();

            foreach (string evolutionId in FrogEvolutionIds.All)
            {
                int exp;
                memoryExp[evolutionId] = value.MemoryExp != null && value.MemoryExp.TryGetValue(evolutionId, out exp)
                    ? Math.Max(0, exp)
                    : 0;
                memoryLevel[evolutionId] = LotusHeartService.CalculateMemoryLevel(memoryExp[evolutionId]);
            }

            return new LotusHeartSaveData
            {
                ReviveCount = Math.Max(0, value.ReviveCount),
                MemoryExp = memoryExp,
                MemoryLevel = memoryLevel,
                DefeatMemoryClaimed = CleanStringList(value.DefeatMemoryClaimed),
                ClearMemoryClaimed = RegionService.GetKnownClearedStageIds(
                    CleanStringList(value.ClearMemoryClaimed),
                    GameCatalog.Stages)
            };
        }

        private static ProgressSaveData ValidateProgressSaveData(
            ProgressSaveData value,
            LotusHeartSaveData lotusHeart)
        {
            if (value == null)
            {
                return null;
            }

            List<string> rawClearedStageIds = value.ClearedStageIds != null && value.ClearedStageIds.Count > 0
                ? value.ClearedStageIds
                : lotusHeart.ClearMemoryClaimed;
            List<string> clearedStageIds = RegionService.GetKnownClearedStageIds(
                rawClearedStageIds,
                GameCatalog.Stages);
            int wave = RegionService.GetPlayableWaveForProgress(
                Math.Max(1, value.Wave),
                clearedStageIds,
                GameCatalog.Stages,
                GameCatalog.Regions);
            StageDefinition stage = StageService.GetStageForWave(GameCatalog.Stages, wave);
            Dictionary<string, int> stageClearCounts = new Dictionary<string, int>();

            foreach (string stageId in clearedStageIds)
            {
                int count;
                stageClearCounts[stageId] = value.StageClearCounts != null &&
                    value.StageClearCounts.TryGetValue(stageId, out count)
                    ? Math.Max(1, count)
                    : 1;
            }

            return new ProgressSaveData
            {
                Wave = wave,
                CurrentStageId = stage.Id,
                ClearedStageIds = clearedStageIds,
                StageClearCounts = stageClearCounts
            };
        }

        private static CurrencySaveData ValidateCurrencySaveData(CurrencySaveData value)
        {
            return new CurrencySaveData
            {
                Gold = Math.Max(0, value != null ? value.Gold : 0)
            };
        }

        private static OfflineRewardSaveData ValidateOfflineRewardSaveData(
            OfflineRewardSaveData value,
            long fallbackMs)
        {
            return new OfflineRewardSaveData
            {
                LastOfflineRewardAtMs = ToTimestamp(
                    value != null ? value.LastOfflineRewardAtMs : 0L,
                    fallbackMs)
            };
        }

        private static TutorialSaveData ValidateTutorialSaveData(
            TutorialSaveData value,
            string mode)
        {
            if (value == null)
            {
                return new TutorialSaveData
                {
                    Disabled = mode == GameModes.Test
                };
            }

            return new TutorialSaveData
            {
                CompletedStepIds = CleanStringList(value.CompletedStepIds),
                DismissedStepIds = CleanStringList(value.DismissedStepIds),
                Disabled = value.Disabled
            };
        }

        private static List<string> CleanStringList(IEnumerable<string> values)
        {
            return (values ?? Enumerable.Empty<string>())
                .Where(value => !string.IsNullOrEmpty(value))
                .Distinct()
                .ToList();
        }

        private static long ToTimestamp(long value, long fallback)
        {
            return value > 0L ? value : fallback;
        }
    }
}
