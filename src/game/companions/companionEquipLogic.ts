import { COMPANION_MAX_SLOTS } from "./companionConfig";
import { isCompanionId } from "./companionDefinitions";
import type { CompanionId, CompanionSaveData } from "./companionTypes";

interface CompanionSaveDataLike {
  unlockedCompanionIds?: unknown[];
  equippedCompanionIds?: unknown[];
}

export interface CompanionEquipResult {
  state: CompanionSaveData;
  changed: boolean;
  reason?: string;
}

export function createDefaultCompanionSaveData(): CompanionSaveData {
  return {
    unlockedCompanionIds: [],
    equippedCompanionIds: [],
  };
}

function uniqueKnownCompanionIds(values: unknown[]): CompanionId[] {
  return Array.from(
    new Set(values.filter((value): value is CompanionId => isCompanionId(value))),
  );
}

export function sanitizeCompanionSaveData(
  value: CompanionSaveDataLike | null | undefined,
): CompanionSaveData {
  const unlockedCompanionIds = uniqueKnownCompanionIds(
    Array.isArray(value?.unlockedCompanionIds) ? value.unlockedCompanionIds : [],
  );
  const unlockedSet = new Set(unlockedCompanionIds);
  const equippedCompanionIds = uniqueKnownCompanionIds(
    Array.isArray(value?.equippedCompanionIds) ? value.equippedCompanionIds : [],
  )
    .filter((companionId) => unlockedSet.has(companionId))
    .slice(0, COMPANION_MAX_SLOTS);

  return {
    unlockedCompanionIds,
    equippedCompanionIds,
  };
}

export function equipCompanion(
  state: CompanionSaveData,
  companionId: CompanionId,
): CompanionEquipResult {
  const sanitized = sanitizeCompanionSaveData(state);

  if (!sanitized.unlockedCompanionIds.includes(companionId)) {
    return {
      state: sanitized,
      changed: false,
      reason: "locked",
    };
  }

  if (sanitized.equippedCompanionIds.includes(companionId)) {
    return {
      state: sanitized,
      changed: false,
      reason: "already_equipped",
    };
  }

  if (sanitized.equippedCompanionIds.length >= COMPANION_MAX_SLOTS) {
    return {
      state: sanitized,
      changed: false,
      reason: "slot_full",
    };
  }

  return {
    state: {
      ...sanitized,
      equippedCompanionIds: sanitized.equippedCompanionIds.concat(companionId),
    },
    changed: true,
  };
}

export function unequipCompanion(
  state: CompanionSaveData,
  companionId: CompanionId,
): CompanionEquipResult {
  const sanitized = sanitizeCompanionSaveData(state);
  const equippedCompanionIds = sanitized.equippedCompanionIds.filter(
    (equippedId) => equippedId !== companionId,
  );

  if (equippedCompanionIds.length === sanitized.equippedCompanionIds.length) {
    return {
      state: sanitized,
      changed: false,
      reason: "not_equipped",
    };
  }

  return {
    state: {
      ...sanitized,
      equippedCompanionIds,
    },
    changed: true,
  };
}
