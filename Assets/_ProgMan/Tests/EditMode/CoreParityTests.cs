using System.Collections.Generic;
using NUnit.Framework;
using ProgMan.Core;
using ProgMan.Data;
using ProgMan.Save;

namespace ProgMan.Tests
{
    public sealed class CoreParityTests
    {
        [Test]
        public void DamageFormula_MatchesTypeScriptFormula()
        {
            BattleActor attacker = new BattleActor
            {
                Attack = 18
            };
            BattleActor defender = new BattleActor
            {
                Defense = 7
            };

            Assert.AreEqual(14, DamageFormula.CalculateBasicAttackDamage(attacker, defender));
            Assert.AreEqual(7, DamageFormula.CalculateBasicAttackDamage(attacker, defender, 1d, 0.5d));
        }

        [Test]
        public void GrowthFormula_LevelsUpAndIncrementsBaseStats()
        {
            FrogCharacter frog = FrogService.CreateInitialFrogCharacter(GameModes.Normal);

            Assert.AreEqual(48, FrogService.GetExpToNextLevel(1));

            FrogExpResult result = FrogService.AddExperienceToFrog(frog, 48);

            Assert.AreEqual(2, result.Frog.Level);
            Assert.AreEqual(0, result.Frog.Exp);
            Assert.AreEqual(129, result.Frog.BaseHp);
            Assert.AreEqual(21, result.Frog.BaseAttack);
            Assert.AreEqual(8, result.Frog.BaseDefense);
            CollectionAssert.AreEqual(new[] { 2 }, result.LevelsGained);
        }

        [Test]
        public void FrogStats_ResolveBaseAndStageBonus()
        {
            FrogCharacter frog = FrogService.CreateInitialFrogCharacter(GameModes.Normal);
            StageDefinition stage = GameCatalog.Stages[0];

            ResolvedFrogStats baseStats = FrogService.ResolveFrogStats(
                frog,
                GameCatalog.FrogEvolutions);

            Assert.AreEqual(126, baseStats.MaxHp);
            Assert.AreEqual(19, baseStats.Attack);
            Assert.AreEqual(7, baseStats.Defense);
            Assert.AreEqual(1d, baseStats.SkillDamageMultiplier);

            FrogCharacter rainFrog = FrogService.EvolveFrog(
                frog,
                FrogEvolutionIds.RainFrog,
                GameCatalog.FrogEvolutions);
            ResolvedFrogStats rainStats = FrogService.ResolveFrogStats(
                rainFrog,
                GameCatalog.FrogEvolutions,
                stage);

            Assert.AreEqual(FrogElements.Rain, rainStats.Element);
            Assert.AreEqual(1.18d, rainStats.SkillDamageMultiplier, 0.000001d);
            CollectionAssert.Contains(rainStats.SkillIds, "rain_splash");
        }

        [Test]
        public void StageProgression_UsesMonsterCountsAndCycles()
        {
            StageProgress wave1 = StageService.GetStageProgressForWave(GameCatalog.Stages, 1);
            StageProgress wave4 = StageService.GetStageProgressForWave(GameCatalog.Stages, 4);
            StageProgress wave8 = StageService.GetStageProgressForWave(GameCatalog.Stages, 8);
            StageProgress wave37 = StageService.GetStageProgressForWave(GameCatalog.Stages, 37);

            Assert.AreEqual("stage_1_rain_forest", wave1.Stage.Id);
            Assert.AreEqual(1, wave1.StageStartWave);
            Assert.AreEqual(3, wave1.StageEndWave);
            Assert.AreEqual(1, wave1.WaveInStage);

            Assert.AreEqual("stage_2_burning_cave", wave4.Stage.Id);
            Assert.AreEqual(4, wave4.StageStartWave);
            Assert.AreEqual(7, wave4.StageEndWave);

            Assert.AreEqual("stage_3_vine_swamp", wave8.Stage.Id);
            Assert.AreEqual(8, wave8.StageStartWave);
            Assert.AreEqual(12, wave8.StageEndWave);

            Assert.AreEqual(36, StageService.GetMonstersPerStageCycle(GameCatalog.Stages));
            Assert.AreEqual("stage_1_rain_forest", wave37.Stage.Id);
            Assert.AreEqual(1, wave37.CycleIndex);
            Assert.AreEqual(37, wave37.StageStartWave);
        }

        [Test]
        public void MonsterFactory_UsesStageRosterAndScalesWaveOne()
        {
            // stage_1 roster cycles [rain_sprite, vine_crawler]; wave 1 -> rain_sprite.
            MonsterDefinition monster = MonsterService.CreateMonsterForWave(
                1,
                GameCatalog.Stages[0],
                GameCatalog.Monsters,
                GameCatalog.Bosses);

            Assert.AreEqual("rain_sprite_1", monster.Id);
            Assert.AreEqual(FrogElements.Rain, monster.Element);
            Assert.AreEqual(64, monster.Hp);
            Assert.AreEqual(13, monster.Attack);
            Assert.AreEqual(2, monster.Defense);
            Assert.AreEqual(39, monster.ExpReward);
            Assert.IsFalse(monster.IsBoss);
        }

        [Test]
        public void LotusHeart_StageClearMemoryRewardsFirstAndRepeatClears()
        {
            FrogCharacter frog = FrogService.CreateInitialFrogCharacter(GameModes.Test);
            frog = FrogService.EvolveFrog(
                frog,
                FrogEvolutionIds.RainFrog,
                GameCatalog.FrogEvolutions);
            StageDefinition stage = GameCatalog.Stages[0];

            LotusHeartClearResult firstClear = LotusHeartService.RecordStageClearMemory(frog, stage);

            Assert.IsTrue(firstClear.IsFirstClear);
            Assert.AreEqual(13, firstClear.MemoryGain);
            Assert.AreEqual(13, firstClear.MemoryExp);
            Assert.AreEqual(1, firstClear.MemoryLevel);
            CollectionAssert.Contains(firstClear.Frog.LotusHeart.ClearMemoryClaimed, stage.Id);

            LotusHeartClearResult repeatClear = LotusHeartService.RecordStageClearMemory(
                firstClear.Frog,
                stage);

            Assert.IsFalse(repeatClear.IsFirstClear);
            Assert.AreEqual(7, repeatClear.MemoryGain);
            Assert.AreEqual(20, repeatClear.MemoryExp);
            Assert.AreEqual(2, repeatClear.MemoryLevel);
        }

        [Test]
        public void OfflineReward_UsesBaseStageAndCapsByMinute()
        {
            OfflineRewardResult reward = OfflineRewardCalculator.CalculateOfflineReward(
                0L,
                60L * 60L * 1000L,
                GameCatalog.Stages,
                GameCatalog.Regions,
                new List<string>(),
                CompanionService.EmptyBonuses());

            Assert.IsNotNull(reward);
            Assert.AreEqual("stage_1_rain_forest", reward.BaseStageId);
            Assert.AreEqual(60, reward.OfflineMinutes);
            Assert.AreEqual(10, reward.GoldPerMinute);
            Assert.AreEqual(41, reward.ExpPerMinute);
            Assert.AreEqual(600, reward.RewardGold);
            Assert.AreEqual(2460, reward.RewardExp);
        }

        [Test]
        public void SaveFactory_CreatesVersionFiveDefaultSave()
        {
            ProgManSaveData save = SaveFactory.CreateDefaultSaveData(
                GameModes.Normal,
                1000L);

            Assert.AreEqual(5, save.Version);
            Assert.AreEqual(GameModes.Normal, save.Mode);
            Assert.AreEqual(1000L, save.CreatedAtMs);
            Assert.AreEqual(1000L, save.SavedAtMs);
            Assert.AreEqual("frog-hero", save.Frog.Id);
            Assert.AreEqual("stage_1_rain_forest", save.Progress.CurrentStageId);
            Assert.AreEqual(1, save.Progress.Wave);
            Assert.IsFalse(save.Tutorial.Disabled);
        }

        [Test]
        public void SaveValidator_SanitizesProgressAndRejectsWrongVersion()
        {
            ProgManSaveData save = SaveFactory.CreateDefaultSaveData(
                GameModes.Test,
                1000L);
            save.Progress.Wave = 20;
            save.Progress.ClearedStageIds = new List<string>();

            SaveValidationResult valid = SaveValidator.ValidateSaveData(save, 2000L);

            Assert.IsTrue(valid.Ok);
            Assert.AreEqual(GameModes.Test, valid.Save.Mode);
            Assert.AreEqual(13, valid.Save.Progress.Wave);
            Assert.AreEqual("stage_4_deep_rain_forest", valid.Save.Progress.CurrentStageId);

            save.Version = 6;
            SaveValidationResult invalid = SaveValidator.ValidateSaveData(save, 2000L);

            Assert.IsFalse(invalid.Ok);
            Assert.AreEqual("Save data version is newer than this client.", invalid.Reason);
        }
    }
}
