import { COMPANION_DEFINITIONS } from "./companionDefinitions";
import { sanitizeCompanionSaveData } from "./companionEquipLogic";
import type {
  CompanionDefinition,
  CompanionId,
  CompanionSaveData,
  CompanionUnlockCondition,
} from "./companionTypes";
import { getKnownClearedStageIds, getUnlockedRegionIds } from "../logic/regionLogic";
import { normalizeLotusHeart } from "../logic/lotusHeartLogic";
import type { FrogCharacter } from "../types/frog";

export interface CompanionUnlockRefreshResult {
  state: CompanionSaveData;
  unlockedIds: CompanionId[];
}

function isConditionMet(
  condition: CompanionUnlockCondition,
  frog: FrogCharacter,
  clearedStageIds: string[],
): boolean {
  if (condition.type === "starter") {
    return true;
  }

  if (condition.type === "clear_stage") {
    return clearedStageIds.includes(condition.stageId);
  }

  if (condition.type === "clear_region") {
    return getUnlockedRegionIds(clearedStageIds).includes(condition.regionId);
  }

  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);

  return (lotusHeart.memoryLevel[condition.evolutionId] ?? 0) >= condition.level;
}

export function isCompanionUnlocked(
  companion: CompanionDefinition,
  frog: FrogCharacter,
  clearedStageIds: string[],
): boolean {
  return isConditionMet(companion.unlockCondition, frog, clearedStageIds);
}

export function getUnlockedCompanionIds(
  frog: FrogCharacter,
  clearedStageIds: string[],
): CompanionId[] {
  const knownClearedStageIds = getKnownClearedStageIds(clearedStageIds);

  return COMPANION_DEFINITIONS
    .filter((companion) => isCompanionUnlocked(companion, frog, knownClearedStageIds))
    .map((companion) => companion.id);
}

export function refreshCompanionUnlocks(
  state: CompanionSaveData,
  frog: FrogCharacter,
  clearedStageIds: string[],
): CompanionUnlockRefreshResult {
  const sanitized = sanitizeCompanionSaveData(state);
  const existingUnlockedIds = new Set(sanitized.unlockedCompanionIds);
  const nextUnlockedIds = getUnlockedCompanionIds(frog, clearedStageIds);
  const unlockedIds = nextUnlockedIds.filter(
    (companionId) => !existingUnlockedIds.has(companionId),
  );
  const unlockedCompanionIds = Array.from(
    new Set(sanitized.unlockedCompanionIds.concat(nextUnlockedIds)),
  );

  return {
    state: sanitizeCompanionSaveData({
      unlockedCompanionIds,
      equippedCompanionIds: sanitized.equippedCompanionIds,
    }),
    unlockedIds,
  };
}
