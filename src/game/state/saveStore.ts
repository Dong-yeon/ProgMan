import { applyOfflineReward } from "../logic/offlineReward";
import { ensureFrogLotusHeart } from "../logic/lotusHeartLogic";
import type { FrogCharacter } from "../types/frog";
import type { GameMode } from "../types/game";
import type { OfflineRewardSummary, ProgManSaveData } from "../types/save";

const SAVE_KEY = "progman:v2:save";
const SAVE_VERSION = 1;

interface LoadSaveResult {
  save: ProgManSaveData | null;
  frog: FrogCharacter | null;
  reward: OfflineRewardSummary | null;
}

function isFrogCharacter(value: unknown): value is FrogCharacter {
  if (!value || typeof value !== "object") {
    return false;
  }

  const frog = value as Partial<FrogCharacter>;
  return (
    typeof frog.id === "string" &&
    typeof frog.baseName === "string" &&
    typeof frog.level === "number" &&
    typeof frog.exp === "number" &&
    typeof frog.evolutionId === "string" &&
    typeof frog.baseHp === "number" &&
    typeof frog.baseAttack === "number" &&
    typeof frog.baseDefense === "number" &&
    Array.isArray(frog.skillIds)
  );
}

function isSaveData(value: unknown): value is ProgManSaveData {
  if (!value || typeof value !== "object") {
    return false;
  }

  const save = value as Partial<ProgManSaveData>;
  return (
    save.version === SAVE_VERSION &&
    (save.gameMode === "normal" || save.gameMode === "test") &&
    isFrogCharacter(save.frog) &&
    typeof save.wave === "number" &&
    typeof save.savedAtMs === "number"
  );
}

export function createSaveData(
  gameMode: GameMode,
  frog: FrogCharacter,
  wave: number,
  savedAtMs = Date.now(),
): ProgManSaveData {
  return {
    version: SAVE_VERSION,
    gameMode,
    frog: ensureFrogLotusHeart(frog),
    wave: Math.max(1, Math.floor(wave)),
    savedAtMs,
  };
}

export function loadProgManSave(nowMs = Date.now()): LoadSaveResult {
  try {
    const raw = window.localStorage.getItem(SAVE_KEY);

    if (!raw) {
      return { save: null, frog: null, reward: null };
    }

    const parsed = JSON.parse(raw) as unknown;

    if (!isSaveData(parsed)) {
      return { save: null, frog: null, reward: null };
    }

    const frog = ensureFrogLotusHeart(parsed.frog);
    const offlineResult = applyOfflineReward(
      frog,
      parsed.wave,
      parsed.savedAtMs,
      nowMs,
    );

    return {
      save: { ...parsed, frog: offlineResult.frog },
      frog: offlineResult.frog,
      reward: offlineResult.reward,
    };
  } catch {
    return { save: null, frog: null, reward: null };
  }
}

export function saveProgManGame(gameMode: GameMode, frog: FrogCharacter, wave: number): void {
  try {
    window.localStorage.setItem(
      SAVE_KEY,
      JSON.stringify(createSaveData(gameMode, frog, wave)),
    );
  } catch {
    // Saving should never interrupt the combat loop.
  }
}

export function clearProgManSave(): void {
  try {
    window.localStorage.removeItem(SAVE_KEY);
  } catch {
    // Reset remains valid even when storage is unavailable.
  }
}
