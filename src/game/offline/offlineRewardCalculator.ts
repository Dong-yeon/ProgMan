import { STAGES } from "../data/stages";
import { calculateCompanionBonuses } from "../companions/companionBonusCalculator";
import { getKnownClearedStageIds, isStageUnlocked } from "../logic/regionLogic";
import type { ProgManSaveData } from "../save/saveTypes";
import type { StageDefinition } from "../types/stage";
import {
  MAX_OFFLINE_REWARD_MS,
  MIN_OFFLINE_REWARD_MS,
  OFFLINE_EXP_PER_MINUTE_MULTIPLIER,
  OFFLINE_GOLD_PER_MINUTE_MULTIPLIER,
} from "./offlineRewardConfig";
import type { OfflineRewardResult } from "./offlineRewardTypes";

function getHighestClearedStage(clearedStageIds: string[]): StageDefinition | null {
  const knownClearedStageIds = getKnownClearedStageIds(clearedStageIds);
  const clearedIds = new Set(knownClearedStageIds);

  return STAGES.reduce<StageDefinition | null>((highestStage, stage) => {
    if (!clearedIds.has(stage.id) || !isStageUnlocked(stage, knownClearedStageIds)) {
      return highestStage;
    }

    if (!highestStage || stage.stageNumber > highestStage.stageNumber) {
      return stage;
    }

    return highestStage;
  }, null);
}

export function getOfflineRewardBaseStage(save: ProgManSaveData): StageDefinition {
  return getHighestClearedStage(save.progress.clearedStageIds) ?? STAGES[0];
}

export function calculateOfflineReward(
  save: ProgManSaveData,
  nowMs = Date.now(),
): OfflineRewardResult | null {
  const lastOfflineRewardAtMs = Math.max(
    0,
    Math.floor(save.offlineReward.lastOfflineRewardAtMs),
  );
  const elapsedMs = Math.max(0, Math.floor(nowMs - lastOfflineRewardAtMs));

  if (elapsedMs < MIN_OFFLINE_REWARD_MS) {
    return null;
  }

  const cappedElapsedMs = Math.min(elapsedMs, MAX_OFFLINE_REWARD_MS);
  const offlineMinutes = Math.floor(cappedElapsedMs / 60000);

  if (offlineMinutes <= 0) {
    return null;
  }

  const baseStage = getOfflineRewardBaseStage(save);
  const companionBonuses = calculateCompanionBonuses(save.companions);
  const offlineRewardMultiplier =
    1 + Math.max(0, companionBonuses.offlineRewardPercent);
  const goldPerMinute = Math.max(
    1,
    Math.round(
      baseStage.rewardGold *
        OFFLINE_GOLD_PER_MINUTE_MULTIPLIER *
        offlineRewardMultiplier,
    ),
  );
  const expPerMinute = Math.max(
    4,
    Math.round(
      baseStage.rewardExp *
        OFFLINE_EXP_PER_MINUTE_MULTIPLIER *
        offlineRewardMultiplier,
    ),
  );

  return {
    elapsedMs,
    cappedElapsedMs,
    offlineMinutes,
    rewardGold: goldPerMinute * offlineMinutes,
    rewardExp: expPerMinute * offlineMinutes,
    goldPerMinute,
    expPerMinute,
    baseStageId: baseStage.id,
    baseStageName: baseStage.name,
    baseStageNumber: baseStage.stageNumber,
    cappedByMaxTime: elapsedMs > MAX_OFFLINE_REWARD_MS,
    calculatedAtMs: Math.floor(nowMs),
  };
}
