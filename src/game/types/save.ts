import type { FrogCharacter } from "./frog";
import type { GameMode } from "./game";

export interface ProgManSaveData {
  version: 1;
  gameMode: GameMode;
  frog: FrogCharacter;
  wave: number;
  savedAtMs: number;
}

export interface OfflineRewardSummary {
  elapsedMs: number;
  cappedMs: number;
  expGained: number;
  levelsGained: number[];
}
