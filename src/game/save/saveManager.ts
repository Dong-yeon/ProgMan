import { calculatePendingOfflineReward } from "../offline/offlineRewardManager";
import type {
  OfflineRewardResult,
  OfflineRewardSaveData,
} from "../offline/offlineRewardTypes";
import type { CompanionSaveData } from "../companions/companionTypes";
import type { TutorialSaveData } from "../tutorial/tutorialTypes";
import type { FrogCharacter } from "../types/frog";
import type { GameMode } from "../types/game";
import {
  createDefaultSaveData,
  createFrogFromSaveData,
  createSaveData,
} from "./saveDefaults";
import { migrateLegacySaveData, migrateStoredSaveData } from "./saveMigrations";
import {
  ACTIVE_MODE_SAVE_KEY,
  LEGACY_SAVE_KEY,
  type CurrencySaveData,
  type ProgManSaveData,
  type SaveSource,
} from "./saveTypes";
import { validateSaveData } from "./saveValidation";

export interface LoadProgManSaveResult {
  save: ProgManSaveData;
  frog: FrogCharacter;
  pendingOfflineReward: OfflineRewardResult | null;
  source: SaveSource;
  reason?: string;
}

export interface SaveProgManGameOptions {
  currencies?: CurrencySaveData;
  offlineReward?: OfflineRewardSaveData;
  companions?: CompanionSaveData;
  tutorial?: TutorialSaveData;
  nowMs?: number;
}

export interface SaveDebugSnapshot {
  key: string;
  mode: GameMode;
  exists: boolean;
  version: number | null;
  savedAtMs: number | null;
  lastOfflineRewardAtMs: number | null;
  gold: number | null;
  unlockedCompanionCount: number | null;
  equippedCompanionCount: number | null;
  tutorialCompletedCount: number | null;
  tutorialDismissedCount: number | null;
  tutorialDisabled: boolean | null;
  validationReason: string | null;
}

export function getSaveKey(mode: GameMode): string {
  return `progman:save:${mode}`;
}

function isGameMode(value: unknown): value is GameMode {
  return value === "normal" || value === "test";
}

function readStorage(key: string): string | null {
  try {
    return window.localStorage.getItem(key);
  } catch {
    return null;
  }
}

function writeStorage(key: string, value: string): boolean {
  try {
    window.localStorage.setItem(key, value);
    return true;
  } catch {
    return false;
  }
}

function removeStorage(key: string): void {
  try {
    window.localStorage.removeItem(key);
  } catch {
    // Storage failures should never interrupt the combat loop.
  }
}

function parseJson(raw: string | null): unknown {
  if (!raw) {
    return null;
  }

  try {
    return JSON.parse(raw) as unknown;
  } catch {
    return null;
  }
}

export function getActiveSaveMode(): GameMode | null {
  const raw = readStorage(ACTIVE_MODE_SAVE_KEY);

  return isGameMode(raw) ? raw : null;
}

export function setActiveSaveMode(mode: GameMode): void {
  writeStorage(ACTIVE_MODE_SAVE_KEY, mode);
}

function readValidatedModeSave(
  mode: GameMode,
  nowMs: number,
): ProgManSaveData | null {
  const parsed = parseJson(readStorage(getSaveKey(mode)));
  const validation = validateSaveData(parsed, nowMs);

  if (validation.ok && validation.save.mode === mode) {
    return validation.save;
  }

  const migration = migrateStoredSaveData(parsed);

  if (migration.ok && migration.save.mode === mode) {
    writeSaveData(migration.save);
    return migration.save;
  }

  return null;
}

function writeSaveData(save: ProgManSaveData): boolean {
  const wroteSave = writeStorage(getSaveKey(save.mode), JSON.stringify(save));

  if (wroteSave) {
    setActiveSaveMode(save.mode);
  }

  return wroteSave;
}

function toLoadedResult(
  save: ProgManSaveData,
  source: SaveSource,
  nowMs: number,
  reason?: string,
): LoadProgManSaveResult {
  const frog = createFrogFromSaveData(save.frog, save.lotusHeart);

  return {
    save,
    frog,
    pendingOfflineReward: calculatePendingOfflineReward(save, nowMs),
    source,
    reason,
  };
}

function loadModeSave(
  mode: GameMode,
  nowMs: number,
  source: SaveSource = "mode",
): LoadProgManSaveResult | null {
  const save = readValidatedModeSave(mode, nowMs);

  if (!save) {
    return null;
  }

  setActiveSaveMode(mode);
  return toLoadedResult(save, source, nowMs);
}

function createFreshSaveResult(
  mode: GameMode,
  nowMs: number,
  reason?: string,
): LoadProgManSaveResult {
  const save = createDefaultSaveData(mode, nowMs);
  const frog = createFrogFromSaveData(save.frog, save.lotusHeart);

  writeSaveData(save);

  return {
    save,
    frog,
    pendingOfflineReward: null,
    source: "fresh",
    reason,
  };
}

function tryLoadLegacySave(nowMs: number): LoadProgManSaveResult | null {
  const parsed = parseJson(readStorage(LEGACY_SAVE_KEY));
  const migration = migrateLegacySaveData(parsed);

  if (!migration.ok) {
    return null;
  }

  writeSaveData(migration.save);
  return toLoadedResult(migration.save, "legacy", nowMs);
}

export function loadActiveOrCreate(nowMs = Date.now()): LoadProgManSaveResult {
  const activeMode = getActiveSaveMode();

  if (activeMode) {
    const activeSave = loadModeSave(activeMode, nowMs, "mode");

    if (activeSave) {
      return activeSave;
    }
  }

  const normalSave = loadModeSave("normal", nowMs, "normal_fallback");

  if (normalSave) {
    return normalSave;
  }

  const legacySave = tryLoadLegacySave(nowMs);

  if (legacySave) {
    return legacySave;
  }

  return createFreshSaveResult("normal", nowMs, "No valid save data found.");
}

export function loadModeOrCreate(
  mode: GameMode,
  nowMs = Date.now(),
): LoadProgManSaveResult {
  return loadModeSave(mode, nowMs, "mode") ?? createFreshSaveResult(mode, nowMs);
}

export function saveProgManGame(
  mode: GameMode,
  frog: FrogCharacter,
  wave: number,
  options: SaveProgManGameOptions | number = {},
): ProgManSaveData | null {
  const saveOptions = typeof options === "number" ? { nowMs: options } : options;
  const nowMs = saveOptions.nowMs ?? Date.now();
  const previousSave = readValidatedModeSave(mode, nowMs);
  const nextSave = createSaveData(mode, frog, wave, {
    createdAtMs: previousSave?.createdAtMs ?? nowMs,
    updatedAtMs: nowMs,
    savedAtMs: nowMs,
    gold: saveOptions.currencies?.gold ?? previousSave?.currencies.gold ?? 0,
    offlineReward: saveOptions.offlineReward ??
      previousSave?.offlineReward ?? { lastOfflineRewardAtMs: nowMs },
    stageClearCounts: previousSave?.progress.stageClearCounts,
    companions: saveOptions.companions ?? previousSave?.companions,
    tutorial: saveOptions.tutorial ?? previousSave?.tutorial,
  });

  return writeSaveData(nextSave) ? nextSave : null;
}

export function resetModeSave(mode: GameMode): void {
  removeStorage(getSaveKey(mode));

  if (getActiveSaveMode() === mode) {
    removeStorage(ACTIVE_MODE_SAVE_KEY);
  }
}

export function getSaveDebugSnapshot(mode: GameMode, nowMs = Date.now()): SaveDebugSnapshot {
  const key = getSaveKey(mode);
  const raw = readStorage(key);

  if (!raw) {
    return {
      key,
      mode,
      exists: false,
      version: null,
      savedAtMs: null,
      lastOfflineRewardAtMs: null,
      gold: null,
      unlockedCompanionCount: null,
      equippedCompanionCount: null,
      tutorialCompletedCount: null,
      tutorialDismissedCount: null,
      tutorialDisabled: null,
      validationReason: null,
    };
  }

  const parsed = parseJson(raw);
  const validation = validateSaveData(parsed, nowMs);

  if (!validation.ok) {
    return {
      key,
      mode,
      exists: true,
      version: typeof (parsed as { version?: unknown } | null)?.version === "number"
        ? (parsed as { version: number }).version
        : null,
      savedAtMs: null,
      lastOfflineRewardAtMs: null,
      gold: null,
      unlockedCompanionCount: null,
      equippedCompanionCount: null,
      tutorialCompletedCount: null,
      tutorialDismissedCount: null,
      tutorialDisabled: null,
      validationReason: validation.reason,
    };
  }

  return {
    key,
    mode,
    exists: true,
    version: validation.save.version,
    savedAtMs: validation.save.savedAtMs,
    lastOfflineRewardAtMs: validation.save.offlineReward.lastOfflineRewardAtMs,
    gold: validation.save.currencies.gold,
    unlockedCompanionCount: validation.save.companions.unlockedCompanionIds.length,
    equippedCompanionCount: validation.save.companions.equippedCompanionIds.length,
    tutorialCompletedCount: validation.save.tutorial.completedStepIds.length,
    tutorialDismissedCount: validation.save.tutorial.dismissedStepIds.length,
    tutorialDisabled: validation.save.tutorial.disabled,
    validationReason: null,
  };
}
