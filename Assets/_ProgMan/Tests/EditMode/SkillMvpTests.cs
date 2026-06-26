using NUnit.Framework;
using ProgMan.Core;
using ProgMan.Data;

namespace ProgMan.Tests
{
    public sealed class SkillMvpTests
    {
        [Test]
        public void SkillCatalog_CoversEveryFrogEvolutionSkillId()
        {
            foreach (FrogEvolutionDefinition evolution in GameCatalog.FrogEvolutions.Values)
            {
                foreach (string skillId in evolution.SkillIds)
                {
                    Assert.IsTrue(
                        GameCatalog.Skills.ContainsKey(skillId),
                        evolution.Id + " references missing skill " + skillId);
                }
            }
        }

        [Test]
        public void SkillService_SelectsHighestPriorityOwnedEnemySkill()
        {
            FrogCharacter frog = FrogService.CreateInitialFrogCharacter(GameModes.Normal);
            FrogCharacter rainFrog = FrogService.EvolveFrog(
                frog,
                FrogEvolutionIds.RainFrog,
                GameCatalog.FrogEvolutions);
            ResolvedFrogStats stats = FrogService.ResolveFrogStats(
                rainFrog,
                GameCatalog.FrogEvolutions,
                GameCatalog.Stages[0]);
            BattleActor actor = CreateActor(stats);

            SkillDefinition selected = SkillService.SelectSkill(actor, GameCatalog.Skills);

            Assert.IsNotNull(selected);
            Assert.AreEqual("rain_splash", selected.Id);
        }

        [Test]
        public void SkillService_RainSplashDealsDamageAndSelfHeal()
        {
            BattleActor attacker = new BattleActor
            {
                Attack = 30,
                SkillDamageMultiplier = 1.18d,
                SkillIds = { "hop_slam", "rain_splash" }
            };
            BattleActor defender = new BattleActor
            {
                Defense = 2,
                DamageReduction = 0d
            };
            SkillDefinition skill = GameCatalog.Skills["rain_splash"];

            SkillUseResult result = SkillService.ResolveSkillUse(attacker, defender, skill);

            Assert.IsTrue(result.Applied);
            Assert.Greater(result.Damage, 0);
            Assert.Greater(result.SelfHeal, 0);
            Assert.AreEqual(0, result.GuardDurationMs);
        }

        [Test]
        public void SkillService_LeafGuardReturnsTemporaryGuard()
        {
            BattleActor attacker = new BattleActor
            {
                Attack = 24,
                SkillDamageMultiplier = 1d,
                SkillIds = { "hop_slam", "leaf_guard" }
            };
            BattleActor defender = new BattleActor
            {
                Defense = 4,
                DamageReduction = 0d
            };
            SkillDefinition skill = GameCatalog.Skills["leaf_guard"];

            SkillUseResult result = SkillService.ResolveSkillUse(attacker, defender, skill);

            Assert.IsTrue(result.Applied);
            Assert.Greater(result.Damage, 0);
            Assert.AreEqual(0, result.SelfHeal);
            Assert.AreEqual(2600, result.GuardDurationMs);
            Assert.AreEqual(0.35d, result.GuardDamageReduction, 0.000001d);
        }

        private static BattleActor CreateActor(ResolvedFrogStats stats)
        {
            return new BattleActor
            {
                Id = "frog-hero",
                Team = "ally",
                Role = "hero",
                Hp = stats.MaxHp,
                MaxHp = stats.MaxHp,
                Attack = stats.Attack,
                Defense = stats.Defense,
                SkillDamageMultiplier = stats.SkillDamageMultiplier,
                DamageReduction = stats.DamageReduction,
                SkillIds = stats.SkillIds
            };
        }
    }
}
