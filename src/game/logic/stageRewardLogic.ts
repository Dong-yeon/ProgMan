import { getBossDefinition } from "../data/bosses";
import type { AggregatedCompanionBonuses } from "../companions/companionTypes";
import type { StageDefinition } from "../types/stage";

export interface StageClearReward {
  stageId: string;
  stageNumber: number;
  stageName: string;
  isBossStage: boolean;
  isFirstClear: boolean;
  rewardGold: number;
  rewardExp: number;
  rewardMultiplier: number;
}

function getStageRewardMultiplier(
  stage: StageDefinition,
  isFirstClear: boolean,
): number {
  if (!stage.isBossStage) {
    return isFirstClear ? 1 : 0.5;
  }

  const boss = getBossDefinition(stage.bossId);

  if (!boss) {
    return isFirstClear ? 3 : 1.5;
  }

  return isFirstClear
    ? boss.firstClearRewardMultiplier
    : boss.repeatClearRewardMultiplier;
}

export function calculateStageClearReward(
  stage: StageDefinition,
  isFirstClear: boolean,
  companionBonuses?: AggregatedCompanionBonuses,
): StageClearReward {
  const rewardMultiplier = getStageRewardMultiplier(stage, isFirstClear);
  const goldBonusMultiplier = 1 + Math.max(0, companionBonuses?.goldGainPercent ?? 0);
  const expBonusMultiplier = 1 + Math.max(0, companionBonuses?.expGainPercent ?? 0);

  return {
    stageId: stage.id,
    stageNumber: stage.stageNumber,
    stageName: stage.name,
    isBossStage: stage.isBossStage,
    isFirstClear,
    rewardGold: Math.max(
      0,
      Math.round(stage.rewardGold * rewardMultiplier * goldBonusMultiplier),
    ),
    rewardExp: Math.max(
      0,
      Math.round(stage.rewardExp * rewardMultiplier * expBonusMultiplier),
    ),
    rewardMultiplier,
  };
}
