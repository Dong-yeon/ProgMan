using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public sealed class FrogExpResult
    {
        public FrogCharacter Frog { get; set; }
        public List<int> LevelsGained { get; set; }

        public FrogExpResult()
        {
            LevelsGained = new List<int>();
        }
    }

    public static class FrogService
    {
        public static FrogCharacter CreateInitialFrogCharacter(string mode = GameModes.Normal)
        {
            int level = mode == GameModes.Test ? 10 : 1;

            return new FrogCharacter
            {
                Id = "frog-hero",
                BaseName = "Frog",
                Level = level,
                Exp = 0,
                EvolutionId = FrogEvolutionIds.BaseFrog,
                LotusHeart = LotusHeartService.CreateInitialLotusHeart(),
                BaseHp = 120,
                BaseAttack = 18,
                BaseDefense = 7,
                SkillIds = new List<string> { "hop_slam" }
            };
        }

        public static int GetExpToNextLevel(int level)
        {
            return Numeric.JsRoundToInt(34d + level * 10d + Math.Pow(level, 1.28d) * 4d);
        }

        public static FrogExpResult AddExperienceToFrog(FrogCharacter frog, int amount)
        {
            FrogCharacter nextFrog = LotusHeartService.CloneFrog(frog);
            nextFrog.Exp += amount;
            List<int> levelsGained = new List<int>();

            while (nextFrog.Exp >= GetExpToNextLevel(nextFrog.Level))
            {
                nextFrog.Exp -= GetExpToNextLevel(nextFrog.Level);
                nextFrog.Level += 1;
                nextFrog.BaseHp += 9;
                nextFrog.BaseAttack += 3;
                nextFrog.BaseDefense += 1;
                levelsGained.Add(nextFrog.Level);
            }

            return new FrogExpResult
            {
                Frog = nextFrog,
                LevelsGained = levelsGained
            };
        }

        public static FrogEvolutionDefinition GetFrogEvolution(
            IReadOnlyDictionary<string, FrogEvolutionDefinition> evolutions,
            string id)
        {
            if (evolutions == null || !evolutions.ContainsKey(id))
            {
                throw new KeyNotFoundException("Unknown frog evolution id: " + id);
            }

            return evolutions[id];
        }

        public static ResolvedFrogStats ResolveFrogStats(
            FrogCharacter frog,
            IReadOnlyDictionary<string, FrogEvolutionDefinition> evolutions,
            StageDefinition stage = null,
            AggregatedCompanionBonuses companionBonuses = null,
            AggregatedEquipmentBonuses equipmentBonuses = null)
        {
            FrogCharacter normalizedFrog = LotusHeartService.EnsureFrogLotusHeart(frog);
            FrogEvolutionDefinition evolution = GetFrogEvolution(evolutions, normalizedFrog.EvolutionId);
            int levelHpBonus = normalizedFrog.Level * 6;
            int levelAttackBonus = (int)Math.Floor(normalizedFrog.Level * 1.7d);
            int levelDefenseBonus = (int)Math.Floor(normalizedFrog.Level * 0.8d);
            int memoryLevel = normalizedFrog.LotusHeart.MemoryLevel.ContainsKey(normalizedFrog.EvolutionId)
                ? normalizedFrog.LotusHeart.MemoryLevel[normalizedFrog.EvolutionId]
                : 0;
            double memoryBonusMultiplier = LotusHeartService.GetMemoryBonusMultiplier(memoryLevel);

            ResolvedFrogStats stats = new ResolvedFrogStats
            {
                Name = evolution.Name,
                Element = evolution.Element,
                MaxHp = Numeric.JsRoundToInt(
                    (normalizedFrog.BaseHp + levelHpBonus) *
                    evolution.HpMultiplier *
                    memoryBonusMultiplier),
                Attack = Numeric.JsRoundToInt(
                    (normalizedFrog.BaseAttack + levelAttackBonus) *
                    evolution.AttackMultiplier *
                    memoryBonusMultiplier),
                Defense = Numeric.JsRoundToInt(
                    (normalizedFrog.BaseDefense + levelDefenseBonus) *
                    evolution.DefenseMultiplier *
                    memoryBonusMultiplier),
                MemoryLevel = memoryLevel,
                MemoryBonusMultiplier = memoryBonusMultiplier,
                SkillDamageMultiplier = 1d,
                DamageReduction = 0d,
                SkillIds = UniqueSkillIds(normalizedFrog.SkillIds, evolution.SkillIds)
            };

            if (companionBonuses != null)
            {
                stats = CompanionService.ApplyCompanionCombatBonuses(stats, companionBonuses);
            }

            if (equipmentBonuses != null)
            {
                stats = EquipmentService.ApplyEquipmentCombatBonuses(stats, equipmentBonuses);
            }

            return stage == null
                ? stats
                : StageService.ApplyStageBonusToStats(stats, normalizedFrog, stage);
        }

        public static bool CanFrogEvolve(FrogCharacter frog)
        {
            return frog != null &&
                frog.Level >= 10 &&
                frog.EvolutionId == FrogEvolutionIds.BaseFrog;
        }

        public static FrogCharacter EvolveFrog(
            FrogCharacter frog,
            string evolutionId,
            IReadOnlyDictionary<string, FrogEvolutionDefinition> evolutions)
        {
            FrogCharacter next = LotusHeartService.CloneFrog(frog);
            FrogEvolutionDefinition evolution = GetFrogEvolution(evolutions, evolutionId);
            next.EvolutionId = evolutionId;
            next.SkillIds = UniqueSkillIds(next.SkillIds, evolution.SkillIds);
            return next;
        }

        private static List<string> UniqueSkillIds(IEnumerable<string> first, IEnumerable<string> second)
        {
            return (first ?? Enumerable.Empty<string>())
                .Concat(second ?? Enumerable.Empty<string>())
                .Where(skillId => !string.IsNullOrEmpty(skillId))
                .Distinct()
                .ToList();
        }
    }
}
