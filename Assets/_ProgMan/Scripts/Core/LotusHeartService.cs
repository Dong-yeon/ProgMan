using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public class LotusMemoryResult
    {
        public FrogCharacter Frog { get; set; }
        public string EvolutionId { get; set; }
        public int MemoryGain { get; set; }
        public int MemoryExp { get; set; }
        public int MemoryLevel { get; set; }
        public int MemoryLevelBefore { get; set; }
    }

    public sealed class LotusHeartDefeatResult : LotusMemoryResult
    {
        public bool MemoryGranted { get; set; }
        public string ClaimKey { get; set; }
    }

    public sealed class LotusHeartClearResult : LotusMemoryResult
    {
        public bool IsFirstClear { get; set; }
        public int RecommendedBonus { get; set; }
        public int BossBonus { get; set; }
        public string StageId { get; set; }
    }

    public sealed class LotusHeartDevolutionResult : LotusMemoryResult
    {
        public bool CanDevolve { get; set; }
    }

    public static class LotusHeartService
    {
        public const int MemoryExpPerLevel = 10;
        public const int MemoryMaxLevel = 5;
        public const double MemoryMaxMultiplier = 1.15d;
        public const int FirstClearMemoryGain = 10;
        public const int RepeatClearMemoryGain = 4;
        public const int RecommendedClearMemoryGain = 3;
        public const int BossRecommendedClearMemoryGain = 5;
        public const int BossClearMemoryGain = 2;
        public const int DefeatMemoryGain = 1;
        public const int DevolutionMemoryGain = 3;
        public const int DevolutionMinLevel = 15;
        public const int DevolutionTargetLevel = 10;

        public static Dictionary<string, int> CreateInitialEvolutionMemory()
        {
            return FrogEvolutionIds.All.ToDictionary(evolutionId => evolutionId, evolutionId => 0);
        }

        public static int CalculateMemoryLevel(int memoryExp)
        {
            return Math.Min(MemoryMaxLevel, Math.Max(0, memoryExp) / MemoryExpPerLevel);
        }

        public static double GetMemoryBonusMultiplier(int memoryLevel)
        {
            return Math.Min(MemoryMaxMultiplier, 1d + Math.Max(0, memoryLevel) * 0.03d);
        }

        public static LotusHeart CreateInitialLotusHeart()
        {
            Dictionary<string, int> memoryExp = CreateInitialEvolutionMemory();
            return new LotusHeart
            {
                ReviveCount = 0,
                MemoryExp = new Dictionary<string, int>(memoryExp),
                MemoryLevel = CalculateMemoryLevels(memoryExp),
                DefeatMemoryClaimed = new List<string>(),
                ClearMemoryClaimed = new List<string>()
            };
        }

        public static LotusHeart NormalizeLotusHeart(LotusHeart value)
        {
            if (value == null)
            {
                return CreateInitialLotusHeart();
            }

            Dictionary<string, int> memoryExp = CreateInitialEvolutionMemory();
            foreach (string evolutionId in FrogEvolutionIds.All)
            {
                int current;
                if (value.MemoryExp != null && value.MemoryExp.TryGetValue(evolutionId, out current))
                {
                    memoryExp[evolutionId] = Math.Max(0, current);
                }
            }

            return new LotusHeart
            {
                ReviveCount = Math.Max(0, value.ReviveCount),
                MemoryExp = memoryExp,
                MemoryLevel = CalculateMemoryLevels(memoryExp),
                DefeatMemoryClaimed = UniqueStrings(value.DefeatMemoryClaimed),
                ClearMemoryClaimed = UniqueStrings(value.ClearMemoryClaimed)
            };
        }

        public static FrogCharacter EnsureFrogLotusHeart(FrogCharacter frog)
        {
            FrogCharacter next = CloneFrog(frog);
            next.LotusHeart = NormalizeLotusHeart(frog != null ? frog.LotusHeart : null);
            return next;
        }

        public static LotusMemoryResult AddLotusMemory(
            FrogCharacter frog,
            string evolutionId,
            int amount)
        {
            FrogCharacter nextFrog = EnsureFrogLotusHeart(frog);
            LotusHeart lotusHeart = nextFrog.LotusHeart;
            int memoryGain = Math.Max(0, amount);
            int currentMemoryExp = lotusHeart.MemoryExp.ContainsKey(evolutionId)
                ? lotusHeart.MemoryExp[evolutionId]
                : 0;
            int memoryLevelBefore = lotusHeart.MemoryLevel.ContainsKey(evolutionId)
                ? lotusHeart.MemoryLevel[evolutionId]
                : 0;
            int memoryExp = currentMemoryExp + memoryGain;
            int memoryLevel = CalculateMemoryLevel(memoryExp);

            lotusHeart.MemoryExp[evolutionId] = memoryExp;
            lotusHeart.MemoryLevel[evolutionId] = memoryLevel;

            return new LotusMemoryResult
            {
                Frog = nextFrog,
                EvolutionId = evolutionId,
                MemoryGain = memoryGain,
                MemoryExp = memoryExp,
                MemoryLevel = memoryLevel,
                MemoryLevelBefore = memoryLevelBefore
            };
        }

        public static LotusHeartClearResult RecordStageClearMemory(
            FrogCharacter frog,
            StageDefinition stage)
        {
            FrogCharacter normalizedFrog = EnsureFrogLotusHeart(frog);
            LotusHeart lotusHeart = normalizedFrog.LotusHeart;
            bool isFirstClear = !lotusHeart.ClearMemoryClaimed.Contains(stage.Id);
            int baseGain = isFirstClear ? FirstClearMemoryGain : RepeatClearMemoryGain;
            int recommendedBonus = StageService.IsStageBonusActive(normalizedFrog, stage)
                ? stage.IsBossStage ? BossRecommendedClearMemoryGain : RecommendedClearMemoryGain
                : 0;
            int bossBonus = stage.IsBossStage ? BossClearMemoryGain : 0;

            LotusMemoryResult result = AddLotusMemory(
                normalizedFrog,
                normalizedFrog.EvolutionId,
                baseGain + recommendedBonus + bossBonus);

            if (isFirstClear)
            {
                result.Frog.LotusHeart.ClearMemoryClaimed.Add(stage.Id);
            }

            return new LotusHeartClearResult
            {
                Frog = result.Frog,
                EvolutionId = result.EvolutionId,
                MemoryGain = result.MemoryGain,
                MemoryExp = result.MemoryExp,
                MemoryLevel = result.MemoryLevel,
                MemoryLevelBefore = result.MemoryLevelBefore,
                IsFirstClear = isFirstClear,
                RecommendedBonus = recommendedBonus,
                BossBonus = bossBonus,
                StageId = stage.Id
            };
        }

        public static LotusHeartDefeatResult RecordLotusHeartDefeat(
            FrogCharacter frog,
            StageDefinition stage)
        {
            FrogCharacter normalizedFrog = EnsureFrogLotusHeart(frog);
            LotusHeart lotusHeart = normalizedFrog.LotusHeart;
            string claimKey = stage.Id + ":" + normalizedFrog.EvolutionId;
            bool alreadyGranted = lotusHeart.DefeatMemoryClaimed.Contains(claimKey);

            if (alreadyGranted)
            {
                int memoryExp = lotusHeart.MemoryExp.ContainsKey(normalizedFrog.EvolutionId)
                    ? lotusHeart.MemoryExp[normalizedFrog.EvolutionId]
                    : 0;
                int memoryLevel = lotusHeart.MemoryLevel.ContainsKey(normalizedFrog.EvolutionId)
                    ? lotusHeart.MemoryLevel[normalizedFrog.EvolutionId]
                    : 0;

                return new LotusHeartDefeatResult
                {
                    Frog = normalizedFrog,
                    EvolutionId = normalizedFrog.EvolutionId,
                    MemoryGranted = false,
                    MemoryGain = 0,
                    MemoryExp = memoryExp,
                    MemoryLevel = memoryLevel,
                    MemoryLevelBefore = memoryLevel,
                    ClaimKey = claimKey
                };
            }

            LotusMemoryResult result = AddLotusMemory(
                normalizedFrog,
                normalizedFrog.EvolutionId,
                DefeatMemoryGain);
            result.Frog.LotusHeart.DefeatMemoryClaimed.Add(claimKey);

            return new LotusHeartDefeatResult
            {
                Frog = result.Frog,
                EvolutionId = result.EvolutionId,
                MemoryGranted = true,
                MemoryGain = result.MemoryGain,
                MemoryExp = result.MemoryExp,
                MemoryLevel = result.MemoryLevel,
                MemoryLevelBefore = result.MemoryLevelBefore,
                ClaimKey = claimKey
            };
        }

        public static bool CanFrogDevolve(FrogCharacter frog)
        {
            return frog != null &&
                frog.EvolutionId != FrogEvolutionIds.BaseFrog &&
                frog.Level >= DevolutionMinLevel;
        }

        public static LotusHeartDevolutionResult DevolveFrog(
            FrogCharacter frog,
            IReadOnlyDictionary<string, FrogEvolutionDefinition> evolutions)
        {
            if (!CanFrogDevolve(frog))
            {
                FrogCharacter normalized = EnsureFrogLotusHeart(frog);
                string evolutionId = normalized.EvolutionId;
                int memoryExp = normalized.LotusHeart.MemoryExp.ContainsKey(evolutionId)
                    ? normalized.LotusHeart.MemoryExp[evolutionId]
                    : 0;
                int memoryLevel = normalized.LotusHeart.MemoryLevel.ContainsKey(evolutionId)
                    ? normalized.LotusHeart.MemoryLevel[evolutionId]
                    : 0;

                return new LotusHeartDevolutionResult
                {
                    Frog = normalized,
                    EvolutionId = evolutionId,
                    CanDevolve = false,
                    MemoryGain = 0,
                    MemoryExp = memoryExp,
                    MemoryLevel = memoryLevel,
                    MemoryLevelBefore = memoryLevel
                };
            }

            string previousEvolutionId = frog.EvolutionId;
            LotusMemoryResult result = AddLotusMemory(frog, previousEvolutionId, DevolutionMemoryGain);
            FrogEvolutionDefinition baseEvolution = evolutions[FrogEvolutionIds.BaseFrog];
            result.Frog.EvolutionId = FrogEvolutionIds.BaseFrog;
            result.Frog.Level = DevolutionTargetLevel;
            result.Frog.Exp = 0;
            result.Frog.SkillIds = new List<string>(baseEvolution.SkillIds);

            return new LotusHeartDevolutionResult
            {
                Frog = result.Frog,
                EvolutionId = previousEvolutionId,
                CanDevolve = true,
                MemoryGain = result.MemoryGain,
                MemoryExp = result.MemoryExp,
                MemoryLevel = result.MemoryLevel,
                MemoryLevelBefore = result.MemoryLevelBefore
            };
        }

        public static FrogCharacter ReviveWithLotusHeart(FrogCharacter frog)
        {
            FrogCharacter next = EnsureFrogLotusHeart(frog);
            next.LotusHeart.ReviveCount += 1;
            return next;
        }

        private static Dictionary<string, int> CalculateMemoryLevels(Dictionary<string, int> memoryExp)
        {
            return FrogEvolutionIds.All.ToDictionary(
                evolutionId => evolutionId,
                evolutionId => CalculateMemoryLevel(memoryExp.ContainsKey(evolutionId) ? memoryExp[evolutionId] : 0));
        }

        private static List<string> UniqueStrings(IEnumerable<string> values)
        {
            return values == null
                ? new List<string>()
                : values.Where(value => !string.IsNullOrEmpty(value)).Distinct().ToList();
        }

        internal static FrogCharacter CloneFrog(FrogCharacter frog)
        {
            if (frog == null)
            {
                frog = FrogService.CreateInitialFrogCharacter(GameModes.Normal);
            }

            return new FrogCharacter
            {
                Id = frog.Id,
                BaseName = frog.BaseName,
                Level = frog.Level,
                Exp = frog.Exp,
                EvolutionId = frog.EvolutionId,
                LotusHeart = NormalizeLotusHeart(frog.LotusHeart),
                BaseHp = frog.BaseHp,
                BaseAttack = frog.BaseAttack,
                BaseDefense = frog.BaseDefense,
                SkillIds = frog.SkillIds == null ? new List<string>() : new List<string>(frog.SkillIds)
            };
        }
    }
}
