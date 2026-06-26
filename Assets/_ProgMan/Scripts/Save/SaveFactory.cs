using System;
using System.Collections.Generic;
using System.Linq;
using ProgMan.Core;
using ProgMan.Data;

namespace ProgMan.Save
{
    public sealed class SaveCreateOptions
    {
        public long? CreatedAtMs { get; set; }
        public long? UpdatedAtMs { get; set; }
        public long? SavedAtMs { get; set; }
        public int? Gold { get; set; }
        public OfflineRewardSaveData OfflineReward { get; set; }
        public Dictionary<string, int> StageClearCounts { get; set; }
        public CompanionSaveData Companions { get; set; }
        public EquipmentSaveData Equipment { get; set; }
        public TutorialSaveData Tutorial { get; set; }
    }

    public static class SaveFactory
    {
        public static FrogSaveData CreateFrogSaveData(FrogCharacter frog)
        {
            return new FrogSaveData
            {
                Id = string.IsNullOrEmpty(frog.Id) ? "frog-hero" : frog.Id,
                BaseName = string.IsNullOrEmpty(frog.BaseName) ? "Frog" : frog.BaseName,
                Level = Math.Max(1, frog.Level),
                Exp = Math.Max(0, frog.Exp),
                EvolutionId = FrogEvolutionIds.IsValid(frog.EvolutionId)
                    ? frog.EvolutionId
                    : FrogEvolutionIds.BaseFrog,
                BaseHp = Math.Max(1, frog.BaseHp),
                BaseAttack = Math.Max(1, frog.BaseAttack),
                BaseDefense = Math.Max(0, frog.BaseDefense),
                SkillIds = frog.SkillIds == null
                    ? new List<string> { "hop_slam" }
                    : frog.SkillIds.Where(skillId => !string.IsNullOrEmpty(skillId)).Distinct().ToList()
            };
        }

        public static LotusHeartSaveData CreateLotusHeartSaveData(LotusHeart lotusHeart)
        {
            LotusHeart normalized = LotusHeartService.NormalizeLotusHeart(lotusHeart);
            Dictionary<string, int> memoryExp = new Dictionary<string, int>();
            Dictionary<string, int> memoryLevel = new Dictionary<string, int>();

            foreach (string evolutionId in FrogEvolutionIds.All)
            {
                int exp = normalized.MemoryExp.ContainsKey(evolutionId)
                    ? Math.Max(0, normalized.MemoryExp[evolutionId])
                    : 0;
                memoryExp[evolutionId] = exp;
                memoryLevel[evolutionId] = LotusHeartService.CalculateMemoryLevel(exp);
            }

            return new LotusHeartSaveData
            {
                ReviveCount = Math.Max(0, normalized.ReviveCount),
                MemoryExp = memoryExp,
                MemoryLevel = memoryLevel,
                DefeatMemoryClaimed = normalized.DefeatMemoryClaimed.Distinct().ToList(),
                ClearMemoryClaimed = RegionService.GetKnownClearedStageIds(
                    normalized.ClearMemoryClaimed,
                    GameCatalog.Stages)
            };
        }

        public static ProgressSaveData CreateProgressSaveData(
            int wave,
            LotusHeartSaveData lotusHeart,
            Dictionary<string, int> stageClearCounts = null)
        {
            List<string> clearedStageIds = RegionService.GetKnownClearedStageIds(
                lotusHeart != null ? lotusHeart.ClearMemoryClaimed : null,
                GameCatalog.Stages);
            int safeWave = RegionService.GetPlayableWaveForProgress(
                Math.Max(1, wave),
                clearedStageIds,
                GameCatalog.Stages,
                GameCatalog.Regions);
            StageDefinition stage = StageService.GetStageForWave(GameCatalog.Stages, safeWave);
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (string stageId in clearedStageIds)
            {
                int existingCount;
                counts[stageId] = stageClearCounts != null && stageClearCounts.TryGetValue(stageId, out existingCount)
                    ? Math.Max(1, existingCount)
                    : 1;
            }

            return new ProgressSaveData
            {
                Wave = safeWave,
                CurrentStageId = stage.Id,
                ClearedStageIds = clearedStageIds,
                StageClearCounts = counts
            };
        }

        public static CurrencySaveData CreateCurrencySaveData(int gold = 0)
        {
            return new CurrencySaveData
            {
                Gold = Math.Max(0, gold)
            };
        }

        public static OfflineRewardSaveData CreateOfflineRewardSaveData(long lastOfflineRewardAtMs)
        {
            return new OfflineRewardSaveData
            {
                LastOfflineRewardAtMs = Math.Max(0L, lastOfflineRewardAtMs)
            };
        }

        public static CompanionSaveData CreateCompanionSaveData(CompanionSaveData companions)
        {
            return CompanionService.SanitizeCompanionSaveData(companions, GameCatalog.Companions);
        }

        public static EquipmentSaveData CreateEquipmentSaveData(EquipmentSaveData equipment)
        {
            return EquipmentService.SanitizeEquipmentSaveData(equipment, GameCatalog.Equipment);
        }

        public static TutorialSaveData CreateTutorialSaveData(string mode, TutorialSaveData tutorial)
        {
            if (tutorial == null)
            {
                return new TutorialSaveData
                {
                    CompletedStepIds = new List<string>(),
                    DismissedStepIds = new List<string>(),
                    Disabled = mode == GameModes.Test
                };
            }

            return new TutorialSaveData
            {
                CompletedStepIds = tutorial.CompletedStepIds == null
                    ? new List<string>()
                    : tutorial.CompletedStepIds.Where(stepId => !string.IsNullOrEmpty(stepId)).Distinct().ToList(),
                DismissedStepIds = tutorial.DismissedStepIds == null
                    ? new List<string>()
                    : tutorial.DismissedStepIds.Where(stepId => !string.IsNullOrEmpty(stepId)).Distinct().ToList(),
                Disabled = tutorial.Disabled
            };
        }

        public static FrogCharacter CreateFrogFromSaveData(
            FrogSaveData frog,
            LotusHeartSaveData lotusHeart)
        {
            LotusHeart runtimeLotusHeart = new LotusHeart
            {
                ReviveCount = lotusHeart != null ? lotusHeart.ReviveCount : 0,
                MemoryExp = lotusHeart != null && lotusHeart.MemoryExp != null
                    ? new Dictionary<string, int>(lotusHeart.MemoryExp)
                    : LotusHeartService.CreateInitialEvolutionMemory(),
                MemoryLevel = lotusHeart != null && lotusHeart.MemoryLevel != null
                    ? new Dictionary<string, int>(lotusHeart.MemoryLevel)
                    : LotusHeartService.CreateInitialEvolutionMemory(),
                DefeatMemoryClaimed = lotusHeart != null && lotusHeart.DefeatMemoryClaimed != null
                    ? new List<string>(lotusHeart.DefeatMemoryClaimed)
                    : new List<string>(),
                ClearMemoryClaimed = lotusHeart != null && lotusHeart.ClearMemoryClaimed != null
                    ? new List<string>(lotusHeart.ClearMemoryClaimed)
                    : new List<string>()
            };

            return new FrogCharacter
            {
                Id = frog.Id,
                BaseName = frog.BaseName,
                Level = frog.Level,
                Exp = frog.Exp,
                EvolutionId = frog.EvolutionId,
                LotusHeart = LotusHeartService.NormalizeLotusHeart(runtimeLotusHeart),
                BaseHp = frog.BaseHp,
                BaseAttack = frog.BaseAttack,
                BaseDefense = frog.BaseDefense,
                SkillIds = frog.SkillIds == null ? new List<string>() : new List<string>(frog.SkillIds)
            };
        }

        public static ProgManSaveData CreateSaveData(
            string mode,
            FrogCharacter frog,
            int wave,
            SaveCreateOptions options = null)
        {
            options = options ?? new SaveCreateOptions();
            long nowMs = options.SavedAtMs.HasValue ? options.SavedAtMs.Value : CurrentUnixTimeMs();
            LotusHeartSaveData lotusHeart = CreateLotusHeartSaveData(frog.LotusHeart);

            return new ProgManSaveData
            {
                Version = SaveConstants.SaveDataVersion,
                Mode = GameModes.IsValid(mode) ? mode : GameModes.Normal,
                CreatedAtMs = options.CreatedAtMs.HasValue ? options.CreatedAtMs.Value : nowMs,
                UpdatedAtMs = options.UpdatedAtMs.HasValue ? options.UpdatedAtMs.Value : nowMs,
                SavedAtMs = nowMs,
                Frog = CreateFrogSaveData(frog),
                LotusHeart = lotusHeart,
                Progress = CreateProgressSaveData(wave, lotusHeart, options.StageClearCounts),
                Currencies = CreateCurrencySaveData(options.Gold.HasValue ? options.Gold.Value : 0),
                OfflineReward = CreateOfflineRewardSaveData(
                    options.OfflineReward != null
                        ? options.OfflineReward.LastOfflineRewardAtMs
                        : nowMs),
                Companions = CreateCompanionSaveData(options.Companions),
                Equipment = CreateEquipmentSaveData(options.Equipment),
                Tutorial = CreateTutorialSaveData(mode, options.Tutorial)
            };
        }

        public static ProgManSaveData CreateDefaultSaveData(
            string mode = GameModes.Normal,
            long? nowMs = null)
        {
            long currentMs = nowMs.HasValue ? nowMs.Value : CurrentUnixTimeMs();
            FrogCharacter frog = FrogService.CreateInitialFrogCharacter(mode);

            return CreateSaveData(mode, frog, 1, new SaveCreateOptions
            {
                CreatedAtMs = currentMs,
                UpdatedAtMs = currentMs,
                SavedAtMs = currentMs
            });
        }

        private static long CurrentUnixTimeMs()
        {
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }
    }
}
