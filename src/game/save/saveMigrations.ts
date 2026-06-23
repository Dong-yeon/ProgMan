import { ensureFrogLotusHeart } from "../logic/lotusHeartLogic";
import type { FrogCharacter, FrogEvolutionId } from "../types/frog";
import type { GameMode } from "../types/game";
import { createFrogFromSaveData, createSaveData } from "./saveDefaults";
import type {
  FrogSaveData,
  LegacyProgManSaveData,
  LotusHeartSaveData,
  ProgManSaveData,
  ProgressSaveData,
  Version4ProgManSaveData,
  Version2ProgManSaveData,
  Version3ProgManSaveData,
} from "./saveTypes";

type UnknownRecord = Record<string, unknown>;

export type SaveMigrationResult =
  | { ok: true; save: ProgManSaveData }
  | { ok: false; reason: string };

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

function isStringArray(value: unknown): value is string[] {
  return Array.isArray(value) && value.every((item) => typeof item === "string");
}

function isNumberRecord(value: unknown): value is Record<string, number> {
  return (
    isRecord(value) &&
    Object.values(value).every((item) => typeof item === "number")
  );
}

function isLegacyFrogCharacter(value: unknown): value is FrogCharacter {
  if (!isRecord(value)) {
    return false;
  }

  return (
    typeof value.id === "string" &&
    typeof value.baseName === "string" &&
    typeof value.level === "number" &&
    typeof value.exp === "number" &&
    isFrogEvolutionId(value.evolutionId) &&
    typeof value.baseHp === "number" &&
    typeof value.baseAttack === "number" &&
    typeof value.baseDefense === "number" &&
    Array.isArray(value.skillIds)
  );
}

function isLegacySaveData(value: unknown): value is LegacyProgManSaveData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    value.version === 1 &&
    isGameMode(value.gameMode) &&
    isLegacyFrogCharacter(value.frog) &&
    typeof value.wave === "number" &&
    typeof value.savedAtMs === "number"
  );
}

function isFrogSaveData(value: unknown): value is FrogSaveData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    typeof value.id === "string" &&
    typeof value.baseName === "string" &&
    typeof value.level === "number" &&
    typeof value.exp === "number" &&
    isFrogEvolutionId(value.evolutionId) &&
    typeof value.baseHp === "number" &&
    typeof value.baseAttack === "number" &&
    typeof value.baseDefense === "number" &&
    isStringArray(value.skillIds)
  );
}

function isLotusHeartSaveData(value: unknown): value is LotusHeartSaveData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    typeof value.reviveCount === "number" &&
    isRecord(value.memoryExp) &&
    isRecord(value.memoryLevel) &&
    isStringArray(value.defeatMemoryClaimed) &&
    isStringArray(value.clearMemoryClaimed)
  );
}

function isProgressSaveData(value: unknown): value is ProgressSaveData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    typeof value.wave === "number" &&
    typeof value.currentStageId === "string" &&
    isStringArray(value.clearedStageIds) &&
    isNumberRecord(value.stageClearCounts)
  );
}

function isVersion2SaveData(value: unknown): value is Version2ProgManSaveData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    value.version === 2 &&
    isGameMode(value.mode) &&
    typeof value.createdAtMs === "number" &&
    typeof value.updatedAtMs === "number" &&
    typeof value.savedAtMs === "number" &&
    isFrogSaveData(value.frog) &&
    isLotusHeartSaveData(value.lotusHeart) &&
    isProgressSaveData(value.progress) &&
    isRecord(value.currencies) &&
    typeof value.currencies.gold === "number"
  );
}

function isVersion3SaveData(value: unknown): value is Version3ProgManSaveData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    value.version === 3 &&
    isGameMode(value.mode) &&
    typeof value.createdAtMs === "number" &&
    typeof value.updatedAtMs === "number" &&
    typeof value.savedAtMs === "number" &&
    isFrogSaveData(value.frog) &&
    isLotusHeartSaveData(value.lotusHeart) &&
    isProgressSaveData(value.progress) &&
    isRecord(value.currencies) &&
    typeof value.currencies.gold === "number" &&
    isRecord(value.offlineReward) &&
    typeof value.offlineReward.lastOfflineRewardAtMs === "number"
  );
}

function isVersion4SaveData(value: unknown): value is Version4ProgManSaveData {
  if (!isRecord(value)) {
    return false;
  }

  return (
    value.version === 4 &&
    isGameMode(value.mode) &&
    typeof value.createdAtMs === "number" &&
    typeof value.updatedAtMs === "number" &&
    typeof value.savedAtMs === "number" &&
    isFrogSaveData(value.frog) &&
    isLotusHeartSaveData(value.lotusHeart) &&
    isProgressSaveData(value.progress) &&
    isRecord(value.currencies) &&
    typeof value.currencies.gold === "number" &&
    isRecord(value.offlineReward) &&
    typeof value.offlineReward.lastOfflineRewardAtMs === "number" &&
    isRecord(value.companions) &&
    isStringArray(value.companions.unlockedCompanionIds) &&
    isStringArray(value.companions.equippedCompanionIds)
  );
}

export function migrateVersion4SaveData(value: unknown): SaveMigrationResult {
  if (!isVersion4SaveData(value)) {
    return { ok: false, reason: "Version 4 save data is not compatible." };
  }

  const savedAtMs = Math.max(1, Math.floor(value.savedAtMs));
  const clearMemoryClaimed = Array.from(
    new Set([
      ...value.lotusHeart.clearMemoryClaimed,
      ...value.progress.clearedStageIds,
    ]),
  );
  const lotusHeart = {
    ...value.lotusHeart,
    clearMemoryClaimed,
  };
  const frog = createFrogFromSaveData(value.frog, lotusHeart);

  return {
    ok: true,
    save: createSaveData(value.mode, frog, value.progress.wave, {
      createdAtMs: Math.max(1, Math.floor(value.createdAtMs)),
      updatedAtMs: Math.max(1, Math.floor(value.updatedAtMs)),
      savedAtMs,
      gold: value.currencies.gold,
      stageClearCounts: value.progress.stageClearCounts,
      offlineReward: value.offlineReward,
      companions: value.companions,
    }),
  };
}

export function migrateVersion3SaveData(value: unknown): SaveMigrationResult {
  if (!isVersion3SaveData(value)) {
    return { ok: false, reason: "Version 3 save data is not compatible." };
  }

  const savedAtMs = Math.max(1, Math.floor(value.savedAtMs));
  const clearMemoryClaimed = Array.from(
    new Set([
      ...value.lotusHeart.clearMemoryClaimed,
      ...value.progress.clearedStageIds,
    ]),
  );
  const lotusHeart = {
    ...value.lotusHeart,
    clearMemoryClaimed,
  };
  const frog = createFrogFromSaveData(value.frog, lotusHeart);

  return {
    ok: true,
    save: createSaveData(value.mode, frog, value.progress.wave, {
      createdAtMs: Math.max(1, Math.floor(value.createdAtMs)),
      updatedAtMs: Math.max(1, Math.floor(value.updatedAtMs)),
      savedAtMs,
      gold: value.currencies.gold,
      stageClearCounts: value.progress.stageClearCounts,
      offlineReward: value.offlineReward,
    }),
  };
}

export function migrateVersion2SaveData(value: unknown): SaveMigrationResult {
  if (!isVersion2SaveData(value)) {
    return { ok: false, reason: "Version 2 save data is not compatible." };
  }

  const savedAtMs = Math.max(1, Math.floor(value.savedAtMs));
  const clearMemoryClaimed = Array.from(
    new Set([
      ...value.lotusHeart.clearMemoryClaimed,
      ...value.progress.clearedStageIds,
    ]),
  );
  const lotusHeart = {
    ...value.lotusHeart,
    clearMemoryClaimed,
  };
  const frog = createFrogFromSaveData(value.frog, lotusHeart);

  return {
    ok: true,
    save: createSaveData(value.mode, frog, value.progress.wave, {
      createdAtMs: Math.max(1, Math.floor(value.createdAtMs)),
      updatedAtMs: Math.max(1, Math.floor(value.updatedAtMs)),
      savedAtMs,
      gold: value.currencies.gold,
      stageClearCounts: value.progress.stageClearCounts,
      offlineReward: { lastOfflineRewardAtMs: savedAtMs },
    }),
  };
}

export function migrateLegacySaveData(value: unknown): SaveMigrationResult {
  if (!isLegacySaveData(value)) {
    return { ok: false, reason: "Legacy save data is not compatible." };
  }

  const frog = ensureFrogLotusHeart(value.frog);
  const savedAtMs = Math.max(1, Math.floor(value.savedAtMs));

  return {
    ok: true,
    save: createSaveData(value.gameMode, frog, value.wave, {
      createdAtMs: savedAtMs,
      updatedAtMs: savedAtMs,
      savedAtMs,
      offlineReward: { lastOfflineRewardAtMs: savedAtMs },
    }),
  };
}

export function migrateStoredSaveData(value: unknown): SaveMigrationResult {
  const version4Migration = migrateVersion4SaveData(value);

  if (version4Migration.ok) {
    return version4Migration;
  }

  const version3Migration = migrateVersion3SaveData(value);

  if (version3Migration.ok) {
    return version3Migration;
  }

  const version2Migration = migrateVersion2SaveData(value);

  if (version2Migration.ok) {
    return version2Migration;
  }

  return migrateLegacySaveData(value);
}
