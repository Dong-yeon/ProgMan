using System;
using System.Collections.Generic;

namespace ProgMan.Core
{
    public static class MonsterService
    {
        public const string TrainingMonsterId = "leaf_dummy";

        public static MonsterDefinition CreateMonsterForWave(
            int wave,
            StageDefinition stage,
            IReadOnlyDictionary<string, MonsterDefinition> monsters,
            IReadOnlyDictionary<string, BossDefinition> bosses)
        {
            int safeWave = Math.Max(1, wave);
            double scale = 1d + Math.Max(0, safeWave - 1) * 0.14d;
            MonsterDefinition baseMonster = GetBaseMonster(stage, monsters, safeWave);
            double hpMultiplier = stage != null ? stage.MonsterHpMultiplier : 1d;
            double attackMultiplier = stage != null ? stage.MonsterAttackMultiplier : 1d;
            BossDefinition boss = null;

            if (stage != null && stage.IsBossStage && !string.IsNullOrEmpty(stage.BossId))
            {
                bosses.TryGetValue(stage.BossId, out boss);
            }

            if (boss != null)
            {
                return new MonsterDefinition
                {
                    Id = boss.Id + "_" + safeWave,
                    Name = boss.Name,
                    Description = boss.Description,
                    Element = boss.Element,
                    RecommendedEvolutionId = boss.RecommendedEvolutionId,
                    Hp = Numeric.JsRoundToInt(baseMonster.Hp * scale * hpMultiplier * boss.HpMultiplier),
                    Attack = Numeric.JsRoundToInt(
                        baseMonster.Attack *
                        (1d + Math.Max(0, safeWave - 1) * 0.1d) *
                        attackMultiplier *
                        boss.AttackMultiplier),
                    Defense = Numeric.JsRoundToInt(
                        baseMonster.Defense *
                        (1d + safeWave * 0.04d) *
                        boss.DefenseMultiplier),
                    MoveSpeed = baseMonster.MoveSpeed,
                    AttackRange = baseMonster.AttackRange,
                    AttackCooldownMs = boss.BossAttackCooldownMs,
                    ExpReward = Numeric.JsRoundToInt(baseMonster.ExpReward * (1d + safeWave * 0.08d) * 1.2d),
                    IsBoss = true,
                    BossId = boss.Id,
                    SpriteSheetId = boss.SpriteSheetId
                };
            }

            return new MonsterDefinition
            {
                Id = baseMonster.Id + "_" + safeWave,
                Name = safeWave % 3 == 0 ? "Spore Dummy" : baseMonster.Name,
                Description = baseMonster.Description,
                Element = baseMonster.Element,
                RecommendedEvolutionId = baseMonster.RecommendedEvolutionId,
                Hp = Numeric.JsRoundToInt(baseMonster.Hp * scale * hpMultiplier),
                Attack = Numeric.JsRoundToInt(
                    baseMonster.Attack *
                    (1d + Math.Max(0, safeWave - 1) * 0.1d) *
                    attackMultiplier),
                Defense = Numeric.JsRoundToInt(baseMonster.Defense * (1d + safeWave * 0.04d)),
                MoveSpeed = baseMonster.MoveSpeed,
                AttackRange = baseMonster.AttackRange,
                AttackCooldownMs = baseMonster.AttackCooldownMs,
                ExpReward = Numeric.JsRoundToInt(baseMonster.ExpReward * (1d + safeWave * 0.08d)),
                IsBoss = false,
                BossId = null,
                SpriteSheetId = baseMonster.SpriteSheetId
            };
        }

        public static string GetMonsterIdForWave(StageDefinition stage, int wave)
        {
            if (stage == null || stage.MonsterIds == null || stage.MonsterIds.Count == 0)
            {
                return TrainingMonsterId;
            }

            // Cycle through the stage's monster roster across waves for variety.
            int index = (Math.Max(1, wave) - 1) % stage.MonsterIds.Count;
            string monsterId = stage.MonsterIds[index];
            return string.IsNullOrEmpty(monsterId) ? TrainingMonsterId : monsterId;
        }

        private static MonsterDefinition GetBaseMonster(
            StageDefinition stage,
            IReadOnlyDictionary<string, MonsterDefinition> monsters,
            int wave)
        {
            string monsterId = GetMonsterIdForWave(stage, wave);

            MonsterDefinition monster;
            if (monsters != null && monsters.TryGetValue(monsterId, out monster))
            {
                return monster;
            }

            return monsters[TrainingMonsterId];
        }
    }
}
