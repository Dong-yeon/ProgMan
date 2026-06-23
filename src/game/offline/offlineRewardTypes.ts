import type { CurrencySaveData } from "../save/saveTypes";
import type { FrogCharacter } from "../types/frog";

export interface OfflineRewardSaveData {
  lastOfflineRewardAtMs: number;
}

export interface OfflineRewardResult {
  elapsedMs: number;
  cappedElapsedMs: number;
  offlineMinutes: number;
  rewardGold: number;
  rewardExp: number;
  goldPerMinute: number;
  expPerMinute: number;
  baseStageId: string;
  baseStageName: string;
  baseStageNumber: number;
  cappedByMaxTime: boolean;
  calculatedAtMs: number;
}

export interface OfflineRewardClaimResult {
  frog: FrogCharacter;
  currencies: CurrencySaveData;
  offlineReward: OfflineRewardSaveData;
  levelsGained: number[];
  claimedAtMs: number;
}
