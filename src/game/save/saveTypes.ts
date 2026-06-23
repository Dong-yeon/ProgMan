import type { CompanionSaveData } from "../companions/companionTypes";
import type { TutorialSaveData } from "../tutorial/tutorialTypes";
import type { FrogCharacter, FrogEvolutionId } from "../types/frog";
import type { GameMode } from "../types/game";
import type { OfflineRewardSaveData } from "../offline/offlineRewardTypes";

export type { OfflineRewardSaveData } from "../offline/offlineRewardTypes";
export type { CompanionSaveData } from "../companions/companionTypes";
export type { TutorialSaveData } from "../tutorial/tutorialTypes";

export const SAVE_DATA_VERSION = 5;
export const LEGACY_SAVE_KEY = "progman:v2:save";
export const ACTIVE_MODE_SAVE_KEY = "progman:save:activeMode";

export type SaveDataVersion = typeof SAVE_DATA_VERSION;
export type SaveSource = "mode" | "normal_fallback" | "legacy" | "fresh";

export interface FrogSaveData {
  id: string;
  baseName: string;
  level: number;
  exp: number;
  evolutionId: FrogEvolutionId;
  baseHp: number;
  baseAttack: number;
  baseDefense: number;
  skillIds: string[];
}

export interface LotusHeartSaveData {
  reviveCount: number;
  memoryExp: Record<FrogEvolutionId, number>;
  memoryLevel: Record<FrogEvolutionId, number>;
  defeatMemoryClaimed: string[];
  clearMemoryClaimed: string[];
}

export interface ProgressSaveData {
  wave: number;
  currentStageId: string;
  clearedStageIds: string[];
  stageClearCounts: Record<string, number>;
}

export interface CurrencySaveData {
  gold: number;
}

export interface ProgManSaveData {
  version: SaveDataVersion;
  mode: GameMode;
  createdAtMs: number;
  updatedAtMs: number;
  savedAtMs: number;
  frog: FrogSaveData;
  lotusHeart: LotusHeartSaveData;
  progress: ProgressSaveData;
  currencies: CurrencySaveData;
  offlineReward: OfflineRewardSaveData;
  companions: CompanionSaveData;
  tutorial: TutorialSaveData;
}

export interface Version4ProgManSaveData {
  version: 4;
  mode: GameMode;
  createdAtMs: number;
  updatedAtMs: number;
  savedAtMs: number;
  frog: FrogSaveData;
  lotusHeart: LotusHeartSaveData;
  progress: ProgressSaveData;
  currencies: CurrencySaveData;
  offlineReward: OfflineRewardSaveData;
  companions: CompanionSaveData;
}

export interface Version3ProgManSaveData {
  version: 3;
  mode: GameMode;
  createdAtMs: number;
  updatedAtMs: number;
  savedAtMs: number;
  frog: FrogSaveData;
  lotusHeart: LotusHeartSaveData;
  progress: ProgressSaveData;
  currencies: CurrencySaveData;
  offlineReward: OfflineRewardSaveData;
}

export interface Version2ProgManSaveData {
  version: 2;
  mode: GameMode;
  createdAtMs: number;
  updatedAtMs: number;
  savedAtMs: number;
  frog: FrogSaveData;
  lotusHeart: LotusHeartSaveData;
  progress: ProgressSaveData;
  currencies: CurrencySaveData;
}

export interface LegacyProgManSaveData {
  version: 1;
  gameMode: GameMode;
  frog: FrogCharacter;
  wave: number;
  savedAtMs: number;
}
