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
        public const string MaxLevel = "max_level";
    }

    public static class EquipmentService
    {
        public const int MaxEnhancementLevel = 5;

        // Each enhancement level adds this fraction of the item's base flat stats.
        public const double EnhancementFlatStepPerLevel = 0.25d;

        // Fraction of the gold invested (price + enhancement) refunded when selling.
        public const double SellRefundRatio = 0.4d;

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

            Dictionary<string, int> enhancementLevels = new Dictionary<string, int>();
            if (value != null && value.EnhancementLevels != null)
            {
                foreach (string equipmentId in ownedEquipmentIds)
                {
                    int level;
                    if (value.EnhancementLevels.TryGetValue(equipmentId, out level) && level > 0)
                    {
                        enhancementLevels[equipmentId] = Math.Min(MaxEnhancementLevel, Math.Max(0, level));
                    }
                }
            }

            return new EquipmentSaveData
            {
                OwnedEquipmentIds = ownedEquipmentIds,
                EquippedBySlot = equippedBySlot,
                EnhancementLevels = enhancementLevels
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
                int level = GetEnhancementLevel(sanitized, equipmentId);
                double flatScale = 1d + level * EnhancementFlatStepPerLevel;

                bonuses.FlatHp += Numeric.JsRoundToInt(definition.FlatHp * flatScale);
                bonuses.FlatAttack += Numeric.JsRoundToInt(definition.FlatAttack * flatScale);
                bonuses.FlatDefense += Numeric.JsRoundToInt(definition.FlatDefense * flatScale);
                bonuses.HpPercent += definition.HpPercent;
                bonuses.AttackPercent += definition.AttackPercent;
                bonuses.DefensePercent += definition.DefensePercent;
            }

            return bonuses;
        }

        public static int GetEnhancementLevel(EquipmentSaveData state, string equipmentId)
        {
            if (state == null || state.EnhancementLevels == null || string.IsNullOrEmpty(equipmentId))
            {
                return 0;
            }

            int level;
            return state.EnhancementLevels.TryGetValue(equipmentId, out level)
                ? Math.Min(MaxEnhancementLevel, Math.Max(0, level))
                : 0;
        }

        public static int GetEnhanceCost(EquipmentDefinition definition, int currentLevel)
        {
            if (definition == null)
            {
                return 0;
            }

            // Cost scales with both the item's price and its current level.
            return Numeric.JsRoundToInt(definition.Price * 0.5d * (currentLevel + 1));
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
                    EquippedBySlot = equipped,
                    EnhancementLevels = CopyLevels(sanitized.EnhancementLevels)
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
                    EquippedBySlot = equipped,
                    EnhancementLevels = CopyLevels(sanitized.EnhancementLevels)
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
                    EquippedBySlot = equipped,
                    EnhancementLevels = CopyLevels(sanitized.EnhancementLevels)
                }
            };
        }

        public static EquipmentEnhanceResult Enhance(
            EquipmentSaveData state,
            int gold,
            string equipmentId,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);

            EquipmentDefinition definition;
            if (string.IsNullOrEmpty(equipmentId) || !definitions.TryGetValue(equipmentId, out definition))
            {
                return FailEnhance(sanitized, gold, EquipmentPurchaseReasons.UnknownEquipment);
            }

            if (!sanitized.OwnedEquipmentIds.Contains(equipmentId))
            {
                return FailEnhance(sanitized, gold, EquipmentPurchaseReasons.NotOwned);
            }

            int currentLevel = GetEnhancementLevel(sanitized, equipmentId);
            if (currentLevel >= MaxEnhancementLevel)
            {
                return FailEnhance(sanitized, gold, EquipmentPurchaseReasons.MaxLevel);
            }

            int cost = GetEnhanceCost(definition, currentLevel);
            if (gold < cost)
            {
                return FailEnhance(sanitized, gold, EquipmentPurchaseReasons.NotEnoughGold);
            }

            Dictionary<string, int> levels = CopyLevels(sanitized.EnhancementLevels);
            int nextLevel = currentLevel + 1;
            levels[equipmentId] = nextLevel;

            return new EquipmentEnhanceResult
            {
                Ok = true,
                Reason = null,
                State = new EquipmentSaveData
                {
                    OwnedEquipmentIds = new List<string>(sanitized.OwnedEquipmentIds),
                    EquippedBySlot = new Dictionary<string, string>(sanitized.EquippedBySlot),
                    EnhancementLevels = levels
                },
                RemainingGold = gold - cost,
                NewLevel = nextLevel,
                Equipment = definition
            };
        }

        public static int GetTotalEnhanceCostSpent(EquipmentDefinition definition, int level)
        {
            int total = 0;
            for (int currentLevel = 0; currentLevel < level; currentLevel += 1)
            {
                total += GetEnhanceCost(definition, currentLevel);
            }

            return total;
        }

        public static int GetSellRefund(EquipmentDefinition definition, int level)
        {
            if (definition == null)
            {
                return 0;
            }

            int invested = definition.Price + GetTotalEnhanceCostSpent(definition, level);
            return Math.Max(1, Numeric.JsRoundToInt(invested * SellRefundRatio));
        }

        public static EquipmentSellResult Sell(
            EquipmentSaveData state,
            int gold,
            string equipmentId,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);

            EquipmentDefinition definition;
            if (string.IsNullOrEmpty(equipmentId) || !definitions.TryGetValue(equipmentId, out definition))
            {
                return new EquipmentSellResult
                {
                    Ok = false,
                    Reason = EquipmentPurchaseReasons.UnknownEquipment,
                    State = sanitized,
                    RemainingGold = gold
                };
            }

            if (!sanitized.OwnedEquipmentIds.Contains(equipmentId))
            {
                return new EquipmentSellResult
                {
                    Ok = false,
                    Reason = EquipmentPurchaseReasons.NotOwned,
                    State = sanitized,
                    RemainingGold = gold
                };
            }

            int level = GetEnhancementLevel(sanitized, equipmentId);
            int refund = GetSellRefund(definition, level);

            List<string> owned = new List<string>(sanitized.OwnedEquipmentIds);
            owned.Remove(equipmentId);

            Dictionary<string, string> equipped = new Dictionary<string, string>(sanitized.EquippedBySlot);
            string equippedId;
            if (equipped.TryGetValue(definition.Slot, out equippedId) && equippedId == equipmentId)
            {
                equipped.Remove(definition.Slot);
            }

            Dictionary<string, int> levels = CopyLevels(sanitized.EnhancementLevels);
            levels.Remove(equipmentId);

            EquipmentSaveData nextState = SanitizeEquipmentSaveData(
                new EquipmentSaveData
                {
                    OwnedEquipmentIds = owned,
                    EquippedBySlot = equipped,
                    EnhancementLevels = levels
                },
                definitions);

            return new EquipmentSellResult
            {
                Ok = true,
                Reason = null,
                State = nextState,
                RemainingGold = gold + refund,
                RefundGold = refund,
                Equipment = definition
            };
        }

        public static EquipmentDropResult Grant(
            EquipmentSaveData state,
            string equipmentId,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);

            EquipmentDefinition definition;
            if (string.IsNullOrEmpty(equipmentId) ||
                !definitions.TryGetValue(equipmentId, out definition) ||
                sanitized.OwnedEquipmentIds.Contains(equipmentId))
            {
                return new EquipmentDropResult
                {
                    Dropped = false,
                    Equipment = null,
                    State = sanitized,
                    Equipped = false
                };
            }

            List<string> owned = new List<string>(sanitized.OwnedEquipmentIds) { equipmentId };
            Dictionary<string, string> equipped = new Dictionary<string, string>(sanitized.EquippedBySlot);
            bool equippedNow = false;
            if (!equipped.ContainsKey(definition.Slot))
            {
                equipped[definition.Slot] = equipmentId;
                equippedNow = true;
            }

            return new EquipmentDropResult
            {
                Dropped = true,
                Equipment = definition,
                State = new EquipmentSaveData
                {
                    OwnedEquipmentIds = owned,
                    EquippedBySlot = equipped,
                    EnhancementLevels = CopyLevels(sanitized.EnhancementLevels)
                },
                Equipped = equippedNow
            };
        }

        public static List<EquipmentDefinition> GetOwnedInSlot(
            EquipmentSaveData state,
            string slot,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = SanitizeEquipmentSaveData(state, definitions);
            HashSet<string> ownedSet = new HashSet<string>(sanitized.OwnedEquipmentIds);

            return definitions.Values
                .Where(definition => definition.Slot == slot && ownedSet.Contains(definition.Id))
                .OrderBy(definition => definition.Price)
                .ThenBy(definition => definition.Id, StringComparer.Ordinal)
                .ToList();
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

        private static EquipmentEnhanceResult FailEnhance(EquipmentSaveData state, int gold, string reason)
        {
            return new EquipmentEnhanceResult
            {
                Ok = false,
                Reason = reason,
                State = state,
                RemainingGold = gold,
                NewLevel = 0,
                Equipment = null
            };
        }

        private static Dictionary<string, int> CopyLevels(Dictionary<string, int> levels)
        {
            return levels == null
                ? new Dictionary<string, int>()
                : new Dictionary<string, int>(levels);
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
