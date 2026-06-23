import {
  calculateMemoryLevel,
  createInitialEvolutionMemory,
} from "../logic/lotusHeartLogic";
import { sanitizeCompanionSaveData } from "../companions/companionEquipLogic";
import type { CompanionSaveData } from "../companions/companionTypes";
import {
  getKnownClearedStageIds,
  getPlayableWaveForProgress,
} from "../logic/regionLogic";
import { getStageForWave } from "../logic/stageLogic";
import { sanitizeTutorialSaveData } from "../tutorial/tutorialManager";
import type { TutorialSaveData } from "../tutorial/tutorialTypes";
import type { FrogEvolutionId } from "../types/frog";
import type { GameMode } from "../types/game";
import {
  SAVE_DATA_VERSION,
  type CurrencySaveData,
  type FrogSaveData,
  type LotusHeartSaveData,
  type OfflineRewardSaveData,
  type ProgManSaveData,
  type ProgressSaveData,
} from "./saveTypes";

type UnknownRecord = Record<string, unknown>;

export type SaveValidationResult =
  | { ok: true; save: ProgManSaveData }
  | { ok: false; reason: string };

const FROG_EVOLUTION_IDS: FrogEvolutionId[] = [
  "base_frog",
  "rain_frog",
  "fire_frog",
  "wood_frog",
];

function isRecord(value: unknown): value is UnknownRecord {
  return Boolean(value) && typeof value === "object" && !Array.isArray(value);
}

function isGameMode(value: unknown): value is GameMode {
  return value === "normal" || value === "test";
}

function isFrogEvolutionId(value: unknown): value is FrogEvolutionId {
  return (
    value === "base_frog" ||
    value === "rain_frog" ||
    value === "fire_frog" ||
    value === "wood_frog"
  );
}

function toString(value: unknown, fallback: string): string {
  return typeof value === "string" && value.trim().length > 0 ? value : fallback;
}

function toNonNegativeInteger(value: unknown, fallback = 0): number {
  return typeof value === "number" && Number.isFinite(value)
    ? Math.max(0, Math.floor(value))
    : fallback;
}

function toPositiveInteger(value: unknown, fallback = 1): number {
  return Math.max(1, toNonNegativeInteger(value, fallback));
}

function toTimestamp(value: unknown, fallback: number): number {
  return typeof value === "number" && Number.isFinite(value) && value > 0
    ? Math.floor(value)
    : fallback;
}

function toStringArray(value: unknown): string[] {
  return Array.isArray(value)
    ? value.filter((item): item is string => typeof item === "string")
    : [];
}

function normalizeMemoryExp(value: unknown): Record<FrogEvolutionId, number> {
  const source = isRecord(value) ? value : {};

  return FROG_EVOLUTION_IDS.reduce<Record<FrogEvolutionId, number>>(
    (memory, evolutionId) => {
      memory[evolutionId] = toNonNegativeInteger(source[evolutionId]);
      return memory;
    },
    createInitialEvolutionMemory(),
  );
}

function normalizeMemoryLevel(
  memoryExp: Record<FrogEvolutionId, number>,
): Record<FrogEvolutionId, number> {
  return FROG_EVOLUTION_IDS.reduce<Record<FrogEvolutionId, number>>(
    (levels, evolutionId) => {
      levels[evolutionId] = calculateMemoryLevel(memoryExp[evolutionId]);
      return levels;
    },
    createInitialEvolutionMemory(),
  );
}

function validateFrogSaveData(value: unknown): FrogSaveData | null {
  if (!isRecord(value)) {
    return null;
  }

  if (!isFrogEvolutionId(value.evolutionId)) {
    return null;
  }

  return {
    id: toString(value.id, "frog-hero"),
    baseName: toString(value.baseName, "Frog"),
    level: toPositiveInteger(value.level),
    exp: toNonNegativeInteger(value.exp),
    evolutionId: value.evolutionId,
    baseHp: toPositiveInteger(value.baseHp, 120),
    baseAttack: toPositiveInteger(value.baseAttack, 18),
    baseDefense: toNonNegativeInteger(value.baseDefense, 7),
    skillIds: toStringArray(value.skillIds).length > 0
      ? toStringArray(value.skillIds)
      : ["hop_slam"],
  };
}

function validateLotusHeartSaveData(value: unknown): LotusHeartSaveData | null {
  if (!isRecord(value)) {
    return null;
  }

  const memoryExp = normalizeMemoryExp(value.memoryExp);

  return {
    reviveCount: toNonNegativeInteger(value.reviveCount),
    memoryExp,
    memoryLevel: normalizeMemoryLevel(memoryExp),
    defeatMemoryClaimed: toStringArray(value.defeatMemoryClaimed),
    clearMemoryClaimed: getKnownClearedStageIds(toStringArray(value.clearMemoryClaimed)),
  };
}

function validateCurrencySaveData(value: unknown): CurrencySaveData {
  if (!isRecord(value)) {
    return { gold: 0 };
  }

  return {
    gold: toNonNegativeInteger(value.gold),
  };
}

function validateOfflineRewardSaveData(
  value: unknown,
  fallbackMs: number,
): OfflineRewardSaveData {
  if (!isRecord(value)) {
    return { lastOfflineRewardAtMs: fallbackMs };
  }

  return {
    lastOfflineRewardAtMs: toTimestamp(value.lastOfflineRewardAtMs, fallbackMs),
  };
}

function validateCompanionSaveData(value: unknown): CompanionSaveData {
  if (!isRecord(value)) {
    return sanitizeCompanionSaveData(null);
  }

  return sanitizeCompanionSaveData({
    unlockedCompanionIds: toStringArray(value.unlockedCompanionIds),
    equippedCompanionIds: toStringArray(value.equippedCompanionIds),
  });
}

function validateTutorialSaveData(value: unknown, mode: GameMode): TutorialSaveData {
  return sanitizeTutorialSaveData(value, mode);
}

function validateProgressSaveData(
  value: unknown,
  lotusHeart: LotusHeartSaveData,
): ProgressSaveData | null {
  if (!isRecord(value)) {
    return null;
  }

  const rawClearedStageIds = toStringArray(value.clearedStageIds).length > 0
    ? toStringArray(value.clearedStageIds)
    : [...lotusHeart.clearMemoryClaimed];
  const clearedStageIds = getKnownClearedStageIds(rawClearedStageIds);
  const wave = getPlayableWaveForProgress(toPositiveInteger(value.wave), clearedStageIds);
  const stage = getStageForWave(wave);
  const rawCounts = isRecord(value.stageClearCounts) ? value.stageClearCounts : {};
  const stageClearCounts = clearedStageIds.reduce<Record<string, number>>(
    (counts, stageId) => {
      counts[stageId] = Math.max(1, toNonNegativeInteger(rawCounts[stageId], 1));
      return counts;
    },
    {},
  );

  return {
    wave,
    currentStageId: stage.id,
    clearedStageIds,
    stageClearCounts,
  };
}

export function validateSaveData(
  value: unknown,
  nowMs = Date.now(),
): SaveValidationResult {
  if (!isRecord(value)) {
    return { ok: false, reason: "Save data is not an object." };
  }

  if (typeof value.version === "number" && value.version > SAVE_DATA_VERSION) {
    return { ok: false, reason: "Save data version is newer than this client." };
  }

  if (value.version !== SAVE_DATA_VERSION) {
    return { ok: false, reason: "Save data version is not v5." };
  }

  if (!isGameMode(value.mode)) {
    return { ok: false, reason: "Save data has an invalid mode." };
  }

  const frog = validateFrogSaveData(value.frog);

  if (!frog) {
    return { ok: false, reason: "Save data has invalid frog data." };
  }

  const lotusHeart = validateLotusHeartSaveData(value.lotusHeart);

  if (!lotusHeart) {
    return { ok: false, reason: "Save data has invalid lotus heart data." };
  }

  const progress = validateProgressSaveData(value.progress, lotusHeart);

  if (!progress) {
    return { ok: false, reason: "Save data has invalid progress data." };
  }

  const savedAtMs = toTimestamp(value.savedAtMs, nowMs);
  const createdAtMs = toTimestamp(value.createdAtMs, savedAtMs);
  const updatedAtMs = toTimestamp(value.updatedAtMs, savedAtMs);
  const offlineReward = validateOfflineRewardSaveData(value.offlineReward, savedAtMs);

  return {
    ok: true,
    save: {
      version: SAVE_DATA_VERSION,
      mode: value.mode,
      createdAtMs,
      updatedAtMs,
      savedAtMs,
      frog,
      lotusHeart,
      progress,
      currencies: validateCurrencySaveData(value.currencies),
      offlineReward,
      companions: validateCompanionSaveData(value.companions),
      tutorial: validateTutorialSaveData(value.tutorial, value.mode),
    },
  };
}
