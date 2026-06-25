using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public static class CompanionEffectTypes
    {
        public const string AttackPercent = "attack_percent";
        public const string HpPercent = "hp_percent";
        public const string DefensePercent = "defense_percent";
        public const string GoldGainPercent = "gold_gain_percent";
        public const string ExpGainPercent = "exp_gain_percent";
        public const string SkillDamagePercent = "skill_damage_percent";
        public const string OfflineRewardPercent = "offline_reward_percent";
    }

    public static class CompanionService
    {
        public const int MaxSlots = 1;

        public static AggregatedCompanionBonuses EmptyBonuses()
        {
            return new AggregatedCompanionBonuses();
        }

        public static CompanionSaveData CreateDefaultCompanionSaveData()
        {
            return new CompanionSaveData();
        }

        public static CompanionSaveData SanitizeCompanionSaveData(
            CompanionSaveData value,
            IReadOnlyDictionary<string, CompanionDefinition> definitions)
        {
            HashSet<string> knownIds = new HashSet<string>(definitions.Keys);
            List<string> unlockedCompanionIds = UniqueKnownIds(
                value != null ? value.UnlockedCompanionIds : null,
                knownIds);
            HashSet<string> unlockedSet = new HashSet<string>(unlockedCompanionIds);
            List<string> equippedCompanionIds = UniqueKnownIds(
                    value != null ? value.EquippedCompanionIds : null,
                    knownIds)
                .Where(unlockedSet.Contains)
                .Take(MaxSlots)
                .ToList();

            return new CompanionSaveData
            {
                UnlockedCompanionIds = unlockedCompanionIds,
                EquippedCompanionIds = equippedCompanionIds
            };
        }

        public static AggregatedCompanionBonuses CalculateCompanionBonuses(
            CompanionSaveData state,
            IReadOnlyDictionary<string, CompanionDefinition> definitions)
        {
            CompanionSaveData sanitized = SanitizeCompanionSaveData(state, definitions);
            AggregatedCompanionBonuses bonuses = EmptyBonuses();

            foreach (string companionId in sanitized.EquippedCompanionIds)
            {
                CompanionDefinition companion = definitions[companionId];
                foreach (CompanionEffect effect in companion.Effects)
                {
                    AddEffect(bonuses, effect.Type, effect.Value);
                }
            }

            return bonuses;
        }

        public static ResolvedFrogStats ApplyCompanionCombatBonuses(
            ResolvedFrogStats stats,
            AggregatedCompanionBonuses bonuses)
        {
            return new ResolvedFrogStats
            {
                Name = stats.Name,
                Element = stats.Element,
                MaxHp = Numeric.JsRoundToInt(stats.MaxHp * (1d + Math.Max(0d, bonuses.HpPercent))),
                Attack = Numeric.JsRoundToInt(stats.Attack * (1d + Math.Max(0d, bonuses.AttackPercent))),
                Defense = Numeric.JsRoundToInt(stats.Defense * (1d + Math.Max(0d, bonuses.DefensePercent))),
                MemoryLevel = stats.MemoryLevel,
                MemoryBonusMultiplier = stats.MemoryBonusMultiplier,
                SkillDamageMultiplier = stats.SkillDamageMultiplier * (1d + Math.Max(0d, bonuses.SkillDamagePercent)),
                DamageReduction = stats.DamageReduction,
                SkillIds = stats.SkillIds == null ? new List<string>() : new List<string>(stats.SkillIds)
            };
        }

        private static void AddEffect(
            AggregatedCompanionBonuses bonuses,
            string type,
            double value)
        {
            if (type == CompanionEffectTypes.AttackPercent)
            {
                bonuses.AttackPercent += value;
            }
            else if (type == CompanionEffectTypes.HpPercent)
            {
                bonuses.HpPercent += value;
            }
            else if (type == CompanionEffectTypes.DefensePercent)
            {
                bonuses.DefensePercent += value;
            }
            else if (type == CompanionEffectTypes.GoldGainPercent)
            {
                bonuses.GoldGainPercent += value;
            }
            else if (type == CompanionEffectTypes.ExpGainPercent)
            {
                bonuses.ExpGainPercent += value;
            }
            else if (type == CompanionEffectTypes.SkillDamagePercent)
            {
                bonuses.SkillDamagePercent += value;
            }
            else if (type == CompanionEffectTypes.OfflineRewardPercent)
            {
                bonuses.OfflineRewardPercent += value;
            }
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
