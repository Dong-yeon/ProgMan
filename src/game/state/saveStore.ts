import {
  loadActiveOrCreate,
  resetModeSave,
  saveProgManGame as saveWithManager,
} from "../save/saveManager";
import { createSaveData as createV7SaveData } from "../save/saveDefaults";
import type { FrogCharacter } from "../types/frog";
import type { GameMode } from "../types/game";
import type { OfflineRewardResult, ProgManSaveData } from "../types/save";

interface LoadSaveResult {
  save: ProgManSaveData | null;
  frog: FrogCharacter | null;
  pendingOfflineReward: OfflineRewardResult | null;
}

export function createSaveData(
  gameMode: GameMode,
  frog: FrogCharacter,
  wave: number,
  savedAtMs = Date.now(),
): ProgManSaveData {
  return createV7SaveData(gameMode, frog, wave, {
    createdAtMs: savedAtMs,
    updatedAtMs: savedAtMs,
    savedAtMs,
  });
}

export function loadProgManSave(nowMs = Date.now()): LoadSaveResult {
  const loaded = loadActiveOrCreate(nowMs);

  return {
    save: loaded.save,
    frog: loaded.frog,
    pendingOfflineReward: loaded.pendingOfflineReward,
  };
}

export function saveProgManGame(gameMode: GameMode, frog: FrogCharacter, wave: number): void {
  saveWithManager(gameMode, frog, wave);
}

export function clearProgManSave(gameMode: GameMode = "normal"): void {
  resetModeSave(gameMode);
}
