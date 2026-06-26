using System.Collections.Generic;
using NUnit.Framework;
using ProgMan.Core;
using ProgMan.Data;

namespace ProgMan.Tests
{
    public sealed class CombatGearDepthTests
    {
        [Test]
        public void Element_AdvantageTriangle()
        {
            Assert.AreEqual(ElementService.AdvantageMultiplier,
                ElementService.GetAdvantageMultiplier(FrogElements.Rain, FrogElements.Fire), 0.000001d);
            Assert.AreEqual(ElementService.AdvantageMultiplier,
                ElementService.GetAdvantageMultiplier(FrogElements.Fire, FrogElements.Wood), 0.000001d);
            Assert.AreEqual(ElementService.AdvantageMultiplier,
                ElementService.GetAdvantageMultiplier(FrogElements.Wood, FrogElements.Rain), 0.000001d);
        }

        [Test]
        public void Element_DisadvantageAndNeutral()
        {
            Assert.AreEqual(ElementService.DisadvantageMultiplier,
                ElementService.GetAdvantageMultiplier(FrogElements.Fire, FrogElements.Rain), 0.000001d);
            Assert.AreEqual(1d,
                ElementService.GetAdvantageMultiplier(FrogElements.Rain, FrogElements.Rain), 0.000001d);
            Assert.AreEqual(1d,
                ElementService.GetAdvantageMultiplier(FrogElements.Neutral, FrogElements.Fire), 0.000001d);
            Assert.AreEqual(1d,
                ElementService.GetAdvantageMultiplier(FrogElements.Fire, FrogElements.Neutral), 0.000001d);
            Assert.AreEqual(1d,
                ElementService.GetAdvantageMultiplier(null, FrogElements.Fire), 0.000001d);
        }

        [Test]
        public void Sell_UnenhancedRefundsFractionOfPrice()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" },
                EquippedBySlot = new Dictionary<string, string>
                {
                    { EquipmentSlots.Weapon, "wpn_acorn_dagger" }
                }
            };

            // price 60 * 0.4 = 24
            EquipmentSellResult result = EquipmentService.Sell(
                state, 0, "wpn_acorn_dagger", GameCatalog.Equipment);

            Assert.IsTrue(result.Ok);
            Assert.AreEqual(24, result.RefundGold);
            Assert.AreEqual(24, result.RemainingGold);
            CollectionAssert.DoesNotContain(result.State.OwnedEquipmentIds, "wpn_acorn_dagger");
            Assert.IsFalse(result.State.EquippedBySlot.ContainsKey(EquipmentSlots.Weapon));
        }

        [Test]
        public void Sell_IncludesEnhancementInvestmentInRefund()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" },
                EnhancementLevels = new Dictionary<string, int>
                {
                    { "wpn_acorn_dagger", 2 }
                }
            };

            // invested = 60 + (cost@0 30 + cost@1 60) = 150; refund = round(150 * 0.4) = 60
            EquipmentSellResult result = EquipmentService.Sell(
                state, 10, "wpn_acorn_dagger", GameCatalog.Equipment);

            Assert.IsTrue(result.Ok);
            Assert.AreEqual(60, result.RefundGold);
            Assert.AreEqual(70, result.RemainingGold);
            Assert.IsFalse(result.State.EnhancementLevels.ContainsKey("wpn_acorn_dagger"));
        }

        [Test]
        public void Sell_FailsForUnownedItem()
        {
            EquipmentSellResult result = EquipmentService.Sell(
                EquipmentService.CreateDefaultEquipmentSaveData(),
                100,
                "wpn_acorn_dagger",
                GameCatalog.Equipment);

            Assert.IsFalse(result.Ok);
            Assert.AreEqual(EquipmentPurchaseReasons.NotOwned, result.Reason);
            Assert.AreEqual(100, result.RemainingGold);
        }

        [Test]
        public void MonsterRoster_CyclesAcrossWaves()
        {
            StageDefinition stage = GameCatalog.Stages[0]; // [rain_sprite, vine_crawler]

            Assert.AreEqual("rain_sprite", MonsterService.GetMonsterIdForWave(stage, 1));
            Assert.AreEqual("vine_crawler", MonsterService.GetMonsterIdForWave(stage, 2));
            Assert.AreEqual("rain_sprite", MonsterService.GetMonsterIdForWave(stage, 3));
        }

        [Test]
        public void MonsterFactory_PicksRosterElementByWave()
        {
            StageDefinition stage = GameCatalog.Stages[0];

            MonsterDefinition waveTwo = MonsterService.CreateMonsterForWave(
                2, stage, GameCatalog.Monsters, GameCatalog.Bosses);

            Assert.AreEqual("vine_crawler_2", waveTwo.Id);
            Assert.AreEqual(FrogElements.Wood, waveTwo.Element);
        }
    }
}
