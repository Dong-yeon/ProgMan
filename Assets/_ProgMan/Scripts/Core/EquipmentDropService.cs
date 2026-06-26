using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public static class EquipmentDropConfig
    {
        public const double NormalDropChance = 0.10d;
        public const double BossDropChance = 0.5d;
    }

    public static class EquipmentDropService
    {
        // dropRoll/pickRoll are caller-supplied values in [0, 1) so the roll stays
        // deterministic and testable; the battle scene feeds UnityEngine.Random.
        public static EquipmentDropResult RollDrop(
            EquipmentSaveData state,
            bool isBoss,
            double dropRoll,
            double pickRoll,
            IReadOnlyDictionary<string, EquipmentDefinition> definitions)
        {
            EquipmentSaveData sanitized = EquipmentService.SanitizeEquipmentSaveData(state, definitions);
            double chance = isBoss ? EquipmentDropConfig.BossDropChance : EquipmentDropConfig.NormalDropChance;

            if (dropRoll >= chance)
            {
                return NoDrop(sanitized);
            }

            HashSet<string> ownedSet = new HashSet<string>(sanitized.OwnedEquipmentIds);
            List<EquipmentDefinition> candidates = definitions.Values
                .Where(definition => !ownedSet.Contains(definition.Id))
                .OrderBy(definition => definition.Price)
                .ThenBy(definition => definition.Id, StringComparer.Ordinal)
                .ToList();

            if (candidates.Count == 0)
            {
                return NoDrop(sanitized);
            }

            int index = (int)Math.Floor(Numeric.Clamp(pickRoll, 0d, 0.9999999d) * candidates.Count);
            if (index >= candidates.Count)
            {
                index = candidates.Count - 1;
            }

            EquipmentDefinition picked = candidates[index];
            return EquipmentService.Grant(sanitized, picked.Id, definitions);
        }

        private static EquipmentDropResult NoDrop(EquipmentSaveData state)
        {
            return new EquipmentDropResult
            {
                Dropped = false,
                Equipment = null,
                State = state,
                Equipped = false
            };
        }
    }
}
