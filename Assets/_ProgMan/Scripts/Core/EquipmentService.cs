using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public static class EquipmentPurchaseReasons
    {
        public const string UnknownEquipment = "unknown_equipment";
        public const string AlreadyOwned = "already_owned";
        public const string NotEnoughGold = "not_enough_gold";
        public const string NotOwned = "not_owned";
    }

    public static class EquipmentService
    {
        public static AggregatedEquipmentBonuses EmptyBonuses()
        {
            return new AggregatedEquipmentBonuses();
        }

        public static EquipmentSaveData CreateDefaultEquipmentSaveData()
        {
            return new EquipmentSaveData();
        }

        public static EquipmentSaveData SanitizeEquipmentSaveData(
            EquipmentSaveData value,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            HashSet<string> knownIds = new HashSet<string>(definitions.Keys);
            List<string> ownedEquipmentIds = UniqueKnownIds(
                value != null ? value.OwnedEquipmentIds : null,
                knownIds);
            HashSet<string> ownedSet = new HashSet<string>(ownedEquipmentIds);

            Dictionary<string, string> equippedBySlot = new Dictionary<string, string>();
            if (value != null && value.EquippedBySlot != null)
            {
                foreach (string slot in EquipmentSlots.All)
                {
                    string equipmentId;
                    if (!value.EquippedBySlot.TryGetValue(slot, out equipmentId))
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(equipmentId) || !ownedSet.Contains(equipmentId))
                    {
                        continue;
                    }

                    EquipmentDefinition definition = definitions[equipmentId];
                    if (definition.Slot == slot)
                    {
                        equippedBySlot[slot] = equipmentId;
                    }
                }
            }

            return new EquipmentSaveData
            {
                OwnedEquipmentIds = ownedEquipmentIds,
                EquippedBySlot = equippedBySlot
            };
        }

        public static AggregatedEquipmentBonuses CalculateEquipmentBonuses(
            EquipmentSaveData state,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);
            AggregatedEquipmentBonuses bonuses = EmptyBonuses();

            foreach (string slot in EquipmentSlots.All)
            {
                string equipmentId;
                if (!sanitized.EquippedBySlot.TryGetValue(slot, out equipmentId))
                {
                    continue;
                }

                EquipmentDefinition definition = definitions[equipmentId];
                bonuses.FlatHp += definition.FlatHp;
                bonuses.FlatAttack += definition.FlatAttack;
                bonuses.FlatDefense += definition.FlatDefense;
                bonuses.HpPercent += definition.HpPercent;
                bonuses.AttackPercent += definition.AttackPercent;
                bonuses.DefensePercent += definition.DefensePercent;
            }

            return bonuses;
        }

        public static ResolvedFrogStats ApplyEquipmentCombatBonuses(
            ResolvedFrogStats stats,
            AggregatedEquipmentBonuses bonuses)
        {
            return new ResolvedFrogStats
            {
                Name = stats.Name,
                Element = stats.Element,
                MaxHp = Numeric.JsRoundToInt(
                    (stats.MaxHp + Math.Max(0, bonuses.FlatHp)) *
                    (1d + Math.Max(0d, bonuses.HpPercent))),
                Attack = Numeric.JsRoundToInt(
                    (stats.Attack + Math.Max(0, bonuses.FlatAttack)) *
                    (1d + Math.Max(0d, bonuses.AttackPercent))),
                Defense = Numeric.JsRoundToInt(
                    (stats.Defense + Math.Max(0, bonuses.FlatDefense)) *
                    (1d + Math.Max(0d, bonuses.DefensePercent))),
                MemoryLevel = stats.MemoryLevel,
                MemoryBonusMultiplier = stats.MemoryBonusMultiplier,
                SkillDamageMultiplier = stats.SkillDamageMultiplier,
                DamageReduction = stats.DamageReduction,
                SkillIds = stats.SkillIds == null ? new List<string>() : new List<string>(stats.SkillIds)
            };
        }

        public static EquipmentPurchaseResult Purchase(
            EquipmentSaveData state,
            int gold,
            string equipmentId,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);

            EquipmentDefinition definition;
            if (string.IsNullOrEmpty(equipmentId) || !definitions.TryGetValue(equipmentId, out definition))
            {
                return Fail(sanitized, gold, EquipmentPurchaseReasons.UnknownEquipment);
            }

            if (sanitized.OwnedEquipmentIds.Contains(equipmentId))
            {
                return Fail(sanitized, gold, EquipmentPurchaseReasons.AlreadyOwned);
            }

            if (gold < definition.Price)
            {
                return Fail(sanitized, gold, EquipmentPurchaseReasons.NotEnoughGold);
            }

            List<string> owned = new List<string>(sanitized.OwnedEquipmentIds) { equipmentId };
            Dictionary<string, string> equipped = new Dictionary<string, string>(sanitized.EquippedBySlot);

            // Auto-equip into an empty slot so the purchase grants an immediate stat benefit.
            bool equippedNow = false;
            if (!equipped.ContainsKey(definition.Slot))
            {
                equipped[definition.Slot] = equipmentId;
                equippedNow = true;
            }

            return new EquipmentPurchaseResult
            {
                Ok = true,
                Reason = null,
                State = new EquipmentSaveData
                {
                    OwnedEquipmentIds = owned,
                    EquippedBySlot = equipped
                },
                RemainingGold = gold - definition.Price,
                Equipment = definition,
                Equipped = equippedNow
            };
        }

        public static EquipmentEquipResult Equip(
            EquipmentSaveData state,
            string equipmentId,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);

            EquipmentDefinition definition;
            if (string.IsNullOrEmpty(equipmentId) || !definitions.TryGetValue(equipmentId, out definition))
            {
                return new EquipmentEquipResult
                {
                    Ok = false,
                    Reason = EquipmentPurchaseReasons.UnknownEquipment,
                    State = sanitized
                };
            }

            if (!sanitized.OwnedEquipmentIds.Contains(equipmentId))
            {
                return new EquipmentEquipResult
                {
                    Ok = false,
                    Reason = EquipmentPurchaseReasons.NotOwned,
                    State = sanitized
                };
            }

            Dictionary<string, string> equipped = new Dictionary<string, string>(sanitized.EquippedBySlot);
            equipped[definition.Slot] = equipmentId;

            return new EquipmentEquipResult
            {
                Ok = true,
                Reason = null,
                State = new EquipmentSaveData
                {
                    OwnedEquipmentIds = new List<string>(sanitized.OwnedEquipmentIds),
                    EquippedBySlot = equipped
                }
            };
        }

        public static EquipmentEquipResult Unequip(
            EquipmentSaveData state,
            string slot,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);
            Dictionary<string, string> equipped = new Dictionary<string, string>(sanitized.EquippedBySlot);
            if (!string.IsNullOrEmpty(slot) && equipped.ContainsKey(slot))
            {
                equipped.Remove(slot);
            }

            return new EquipmentEquipResult
            {
                Ok = true,
                Reason = null,
                State = new EquipmentSaveData
                {
                    OwnedEquipmentIds = new List<string>(sanitized.OwnedEquipmentIds),
                    EquippedBySlot = equipped
                }
            };
        }

        public static EquipmentDefinition GetNextPurchasableInSlot(
            EquipmentSaveData state,
            string slot,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);
            HashSet<string> ownedSet = new HashSet<string>(sanitized.OwnedEquipmentIds);

            return definitions.Values
                .Where(definition => definition.Slot == slot && !ownedSet.Contains(definition.Id))
                .OrderBy(definition => definition.Price)
                .ThenBy(definition => definition.Id, StringComparer.Ordinal)
                .FirstOrDefault();
        }

        public static string GetEquippedId(
            EquipmentSaveData state,
            string slot,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);
            string equipmentId;
            return sanitized.EquippedBySlot.TryGetValue(slot, out equipmentId) ? equipmentId : null;
        }

        private static EquipmentPurchaseResult Fail(EquipmentSaveData state, int gold, string reason)
        {
            return new EquipmentPurchaseResult
            {
                Ok = false,
                Reason = reason,
                State = state,
                RemainingGold = gold,
                Equipment = null,
                Equipped = false
            };
        }

        private static List<string> UniqueKnownIds(IEnumerable<string> values, HashSet<string> knownIds)
        {
            return (values ?? Enumerable.Empty<string>())
                .Where(value => !string.IsNullOrEmpty(value) && knownIds.Contains(value))
                .Distinct()
                .ToList();
        }
    }
}
