import { addGold } from "../logic/currencyLogic";
import { addExperienceToFrog } from "../logic/growthFormula";
import type { ProgManSaveData } from "../save/saveTypes";
import type { FrogCharacter } from "../types/frog";
import { calculateOfflineReward } from "./offlineRewardCalculator";
import type {
  OfflineRewardClaimResult,
  OfflineRewardResult,
} from "./offlineRewardTypes";

export function calculatePendingOfflineReward(
  save: ProgManSaveData,
  nowMs = Date.now(),
): OfflineRewardResult | null {
  return calculateOfflineReward(save, nowMs);
}

export function claimOfflineReward(
  frog: FrogCharacter,
  currencies: ProgManSaveData["currencies"],
  reward: OfflineRewardResult,
  claimedAtMs = Date.now(),
): OfflineRewardClaimResult {
  const expResult = addExperienceToFrog(frog, reward.rewardExp);
  const safeClaimedAtMs = Math.max(
    reward.calculatedAtMs,
    Math.floor(Number.isFinite(claimedAtMs) ? claimedAtMs : reward.calculatedAtMs),
  );

  return {
    frog: expResult.frog,
    currencies: addGold(currencies, reward.rewardGold),
    offlineReward: {
      lastOfflineRewardAtMs: safeClaimedAtMs,
    },
    levelsGained: expResult.levelsGained,
    claimedAtMs: safeClaimedAtMs,
  };
}
