using System.Collections.Generic;
using NUnit.Framework;
using ProgMan.Core;
using ProgMan.Data;

namespace ProgMan.Tests
{
    public sealed class EquipmentMvpTests
    {
        [Test]
        public void EquipmentCatalog_HasValidSlotsAndPrices()
        {
            foreach (KeyValuePair<string, EquipmentDefinition> entry in GameCatalog.Equipment)
            {
                EquipmentDefinition definition = entry.Value;
                Assert.AreEqual(entry.Key, definition.Id, "Catalog key must match equipment id.");
                Assert.IsTrue(
                    EquipmentSlots.IsValid(definition.Slot),
                    definition.Id + " has invalid slot " + definition.Slot);
                Assert.Greater(definition.Price, 0, definition.Id + " must cost gold.");
            }
        }

        [Test]
        public void Sanitize_DropsUnknownOwnedAndSlotMismatchedEquips()
        {
            EquipmentSaveData dirty = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "ghost_item", "arm_bark_vest" },
                EquippedBySlot = new Dictionary<string, string>
                {
                    { EquipmentSlots.Weapon, "arm_bark_vest" }, // slot mismatch -> dropped
                    { EquipmentSlots.Armor, "arm_bark_vest" }   // valid
                }
            };

            EquipmentSaveData clean = EquipmentService.SanitizeEquipmentSaveData(dirty, GameCatalog.Equipment);

            CollectionAssert.AreEquivalent(new[] { "arm_bark_vest" }, clean.OwnedEquipmentIds);
            Assert.IsFalse(clean.EquippedBySlot.ContainsKey(EquipmentSlots.Weapon));
            Assert.AreEqual("arm_bark_vest", clean.EquippedBySlot[EquipmentSlots.Armor]);
        }

        [Test]
        public void Purchase_DeductsGoldAndAutoEquipsEmptySlot()
        {
            EquipmentSaveData state = EquipmentService.CreateDefaultEquipmentSaveData();

            EquipmentPurchaseResult result = EquipmentService.Purchase(
                state,
                100,
                "wpn_acorn_dagger",
                GameCatalog.Equipment);

            Assert.IsTrue(result.Ok);
            Assert.AreEqual(40, result.RemainingGold);
            Assert.IsTrue(result.Equipped);
            CollectionAssert.Contains(result.State.OwnedEquipmentIds, "wpn_acorn_dagger");
            Assert.AreEqual("wpn_acorn_dagger", result.State.EquippedBySlot[EquipmentSlots.Weapon]);
        }

        [Test]
        public void Purchase_FailsWhenAlreadyOwnedOrNotEnoughGold()
        {
            EquipmentSaveData owned = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" }
            };

            EquipmentPurchaseResult duplicate = EquipmentService.Purchase(
                owned, 1000, "wpn_acorn_dagger", GameCatalog.Equipment);
            Assert.IsFalse(duplicate.Ok);
            Assert.AreEqual(EquipmentPurchaseReasons.AlreadyOwned, duplicate.Reason);

            EquipmentPurchaseResult broke = EquipmentService.Purchase(
                EquipmentService.CreateDefaultEquipmentSaveData(),
                10,
                "wpn_thorn_spear",
                GameCatalog.Equipment);
            Assert.IsFalse(broke.Ok);
            Assert.AreEqual(EquipmentPurchaseReasons.NotEnoughGold, broke.Reason);
        }

        [Test]
        public void CalculateBonuses_SumsEquippedStats()
        {
            EquipmentSaveData state = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger", "arm_moss_plate" },
                EquippedBySlot = new Dictionary<string, string>
                {
                    { EquipmentSlots.Weapon, "wpn_acorn_dagger" },
                    { EquipmentSlots.Armor, "arm_moss_plate" }
                }
            };

            AggregatedEquipmentBonuses bonuses = EquipmentService.CalculateEquipmentBonuses(
                state,
                GameCatalog.Equipment);

            Assert.AreEqual(6, bonuses.FlatAttack);
            Assert.AreEqual(120, bonuses.FlatHp);
            Assert.AreEqual(9, bonuses.FlatDefense);
            Assert.AreEqual(0.05d, bonuses.HpPercent, 0.000001d);
        }

        [Test]
        public void ApplyCombatBonuses_AddsFlatThenPercent()
        {
            ResolvedFrogStats stats = new ResolvedFrogStats
            {
                MaxHp = 100,
                Attack = 50,
                Defense = 20
            };
            AggregatedEquipmentBonuses bonuses = new AggregatedEquipmentBonuses
            {
                FlatHp = 40,
                FlatAttack = 10,
                FlatDefense = 5,
                HpPercent = 0.1d
            };

            ResolvedFrogStats result = EquipmentService.ApplyEquipmentCombatBonuses(stats, bonuses);

            Assert.AreEqual(154, result.MaxHp); // (100 + 40) * 1.1
            Assert.AreEqual(60, result.Attack); // (50 + 10) * 1.0
            Assert.AreEqual(25, result.Defense); // (20 + 5) * 1.0
        }

        [Test]
        public void ResolveFrogStats_AppliesEquipmentBonuses()
        {
            FrogCharacter frog = FrogService.CreateInitialFrogCharacter(GameModes.Normal);

            ResolvedFrogStats baseStats = FrogService.ResolveFrogStats(frog, GameCatalog.FrogEvolutions);
            ResolvedFrogStats withEquipment = FrogService.ResolveFrogStats(
                frog,
                GameCatalog.FrogEvolutions,
                null,
                null,
                new AggregatedEquipmentBonuses { FlatAttack = 12 });

            Assert.AreEqual(baseStats.Attack + 12, withEquipment.Attack);
        }

        [Test]
        public void GetNextPurchasableInSlot_ReturnsCheapestUnowned()
        {
            EquipmentSaveData empty = EquipmentService.CreateDefaultEquipmentSaveData();
            EquipmentDefinition first = EquipmentService.GetNextPurchasableInSlot(
                empty, EquipmentSlots.Weapon, GameCatalog.Equipment);
            Assert.AreEqual("wpn_acorn_dagger", first.Id);

            EquipmentSaveData ownsCheap = new EquipmentSaveData
            {
                OwnedEquipmentIds = new List<string> { "wpn_acorn_dagger" }
            };
            EquipmentDefinition next = EquipmentService.GetNextPurchasableInSlot(
                ownsCheap, EquipmentSlots.Weapon, GameCatalog.Equipment);
            Assert.AreEqual("wpn_thorn_spear", next.Id);
        }
    }
}
