using System.Collections.Generic;
using NUnit.Framework;
using ProgMan.Core;
using ProgMan.Data;

namespace ProgMan.Tests
{
    public sealed class EquipmentDepthTests
    {
        [Test]
        public void Enhance_RaisesLevelAndDeductsScaledCost()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" }
            };

            // wpn_acorn_dagger price 60 -> level 0 cost = round(60 * 0.5 * 1) = 30
            EquipmentEnhanceResult first = EquipmentService.Enhance(
                state, 100, "wpn_acorn_dagger", GameCatalog.Equipment);
            Assert.IsTrue(first.Ok);
            Assert.AreEqual(1, first.NewLevel);
            Assert.AreEqual(70, first.RemainingGold);

            // level 1 cost = round(60 * 0.5 * 2) = 60
            EquipmentEnhanceResult second = EquipmentService.Enhance(
                first.State, first.RemainingGold, "wpn_acorn_dagger", GameCatalog.Equipment);
            Assert.IsTrue(second.Ok);
            Assert.AreEqual(2, second.NewLevel);
            Assert.AreEqual(10, second.RemainingGold);
        }

        [Test]
        public void Enhance_FailsAtMaxLevelAndOnInsufficientGold()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" },
                EnhancementLevels = new Dictionary<string, int>
                {
                    { "wpn_acorn_dagger", EquipmentService.MaxEnhancementLevel }
                }
            };

            EquipmentEnhanceResult maxed = EquipmentService.Enhance(
                state, 100000, "wpn_acorn_dagger", GameCatalog.Equipment);
            Assert.IsFalse(maxed.Ok);
            Assert.AreEqual(EquipmentPurchaseReasons.MaxLevel, maxed.Reason);

            EquipmentSaveData fresh = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" }
            };
            EquipmentEnhanceResult broke = EquipmentService.Enhance(
                fresh, 5, "wpn_acorn_dagger", GameCatalog.Equipment);
            Assert.IsFalse(broke.Ok);
            Assert.AreEqual(EquipmentPurchaseReasons.NotEnoughGold, broke.Reason);
        }

        [Test]
        public void EnhancementScalesFlatBonus()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" },
                EquippedBySlot = new Dictionary<string, string>
                {
                    { EquipmentSlots.Weapon, "wpn_acorn_dagger" }
                },
                EnhancementLevels = new Dictionary<string, int>
                {
                    { "wpn_acorn_dagger", 2 }
                }
            };

            AggregatedEquipmentBonuses bonuses = EquipmentService.CalculateEquipmentBonuses(
                state, GameCatalog.Equipment);

            // base 6 attack * (1 + 2 * 0.25) = 6 * 1.5 = 9
            Assert.AreEqual(9, bonuses.FlatAttack);
        }

        [Test]
        public void EnhancementLevelsSurviveEquipChanges()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger", "wpn_thorn_spear" },
                EnhancementLevels = new Dictionary<string, int>
                {
                    { "wpn_acorn_dagger", 3 }
                }
            };

            EquipmentEquipResult equipped = EquipmentService.Equip(
                state, "wpn_thorn_spear", GameCatalog.Equipment);

            Assert.AreEqual(3, EquipmentService.GetEnhancementLevel(equipped.State, "wpn_acorn_dagger"));
        }

        [Test]
        public void RollDrop_GrantsUnownedItemBelowChance()
        {
            EquipmentSaveData empty = EquipmentService.CreateDefaultEquipmentSaveData();

            EquipmentDropResult drop = EquipmentDropService.RollDrop(
                empty, false, 0.05d, 0.0d, GameCatalog.Equipment);

            Assert.IsTrue(drop.Dropped);
            Assert.AreEqual("wpn_acorn_dagger", drop.Equipment.Id); // cheapest candidate at pickRoll 0
            CollectionAssert.Contains(drop.State.OwnedEquipmentIds, "wpn_acorn_dagger");
            Assert.IsTrue(drop.Equipped);
        }

        [Test]
        public void RollDrop_NoDropAboveChanceOrWhenAllOwned()
        {
            EquipmentSaveData empty = EquipmentService.CreateDefaultEquipmentSaveData();
            EquipmentDropResult missed = EquipmentDropService.RollDrop(
                empty, false, 0.5d, 0.0d, GameCatalog.Equipment);
            Assert.IsFalse(missed.Dropped);

            List<string> all = new List<string>(GameCatalog.Equipment.Keys);
            EquipmentSaveData ownsEverything = new EquipmentSaveData { OwnedEquipmentIds = all };
            EquipmentDropResult nothingLeft = EquipmentDropService.RollDrop(
                ownsEverything, true, 0.0d, 0.0d, GameCatalog.Equipment);
            Assert.IsFalse(nothingLeft.Dropped);
        }

        [Test]
        public void GetOwnedInSlot_ReturnsOwnedItemsOrderedByPrice()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_thorn_spear", "wpn_acorn_dagger", "arm_bark_vest" }
            };

            List<EquipmentDefinition> weapons = EquipmentService.GetOwnedInSlot(
                state, EquipmentSlots.Weapon, GameCatalog.Equipment);

            Assert.AreEqual(2, weapons.Count);
            Assert.AreEqual("wpn_acorn_dagger", weapons[0].Id); // cheaper first
            Assert.AreEqual("wpn_thorn_spear", weapons[1].Id);
        }
    }
}
