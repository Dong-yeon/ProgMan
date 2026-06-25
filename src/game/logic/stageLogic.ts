import { STAGES } from "../data/stages";
import type { FrogCharacter, ResolvedFrogStats } from "../types/frog";
import { isRecommendedEvolutionActive } from "./recommendationLogic";
import type {
  StageBonusType,
  StageClearCondition,
  StageDefinition,
  StageTheme,
  StageType,
} from "../types/stage";

export interface StageProgress {
  stage: StageDefinition;
  stageIndex: number;
  cycleIndex: number;
  stageStartWave: number;
  stageEndWave: number;
  waveInStage: number;
}

function getMonsterCount(stage: StageDefinition): number {
  return Math.max(1, Math.floor(stage.monsterCount));
}

function clamp(value: number, min: number, max: number): number {
  return Math.min(max, Math.max(min, value));
}

export const MONSTERS_PER_STAGE_CYCLE = STAGES.reduce(
  (total, stage) => total + getMonsterCount(stage),
  0,
);

export function getStageProgressForWave(wave: number): StageProgress {
  const safeWave = Math.max(1, Math.floor(wave));
  const zeroBasedWave = safeWave - 1;
  const cycleIndex = Math.floor(zeroBasedWave / MONSTERS_PER_STAGE_CYCLE);
  const waveInCycle = zeroBasedWave % MONSTERS_PER_STAGE_CYCLE;

  let stageStartOffset = 0;

  for (let stageIndex = 0; stageIndex < STAGES.length; stageIndex += 1) {
    const stage = STAGES[stageIndex];
    const monsterCount = getMonsterCount(stage);
    const stageEndOffset = stageStartOffset + monsterCount;

    if (waveInCycle < stageEndOffset) {
      return {
        stage,
        stageIndex,
        cycleIndex,
        stageStartWave: cycleIndex * MONSTERS_PER_STAGE_CYCLE + stageStartOffset + 1,
        stageEndWave: cycleIndex * MONSTERS_PER_STAGE_CYCLE + stageEndOffset,
        waveInStage: waveInCycle - stageStartOffset + 1,
      };
    }

    stageStartOffset = stageEndOffset;
  }

  const fallbackStage = STAGES[STAGES.length - 1];

  return {
    stage: fallbackStage,
    stageIndex: STAGES.length - 1,
    cycleIndex,
    stageStartWave: safeWave,
    stageEndWave: safeWave,
    waveInStage: 1,
  };
}

export function getStageForWave(wave: number): StageDefinition {
  return getStageProgressForWave(wave).stage;
}

export function getStageRunIndex(wave: number): number {
  const progress = getStageProgressForWave(wave);
  return progress.cycleIndex * STAGES.length + progress.stageIndex;
}

export function getStageStartWave(wave: number): number {
  return getStageProgressForWave(wave).stageStartWave;
}

export function getStageMemoryKey(wave: number): string {
  const stage = getStageForWave(wave);
  return `${stage.id}:run-${getStageRunIndex(wave) + 1}`;
}

export function isStageBonusActive(
  frog: FrogCharacter,
  stage: StageDefinition,
): boolean {
  return isRecommendedEvolutionActive(frog, stage);
}

export function applyStageBonusToStats(
  stats: ResolvedFrogStats,
  frog: FrogCharacter,
  stage: StageDefinition,
): ResolvedFrogStats {
  if (!isStageBonusActive(frog, stage)) {
    return stats;
  }

  if (stage.bonusType === "attack_up") {
    return { ...stats, attack: Math.round(stats.attack * stage.bonusValue) };
  }

  if (stage.bonusType === "skill_area_up") {
    return {
      ...stats,
      skillDamageMultiplier: stats.skillDamageMultiplier * stage.bonusValue,
    };
  }

  if (stage.bonusType === "damage_reduce") {
    return {
      ...stats,
      damageReduction: clamp(stats.damageReduction + stage.bonusValue, 0, 0.75),
    };
  }

  return stats;
}

function formatMultiplier(value: number): string {
  return value.toFixed(2).replace(/\.?0+$/, "");
}

export function getStageBonusLabel(
  bonusType: StageBonusType,
  bonusValue: number,
): string {
  if (bonusType === "damage_reduce") {
    return `받는 피해 -${Math.round(bonusValue * 100)}%`;
  }

  const typeLabel: Record<Exclude<StageBonusType, "damage_reduce">, string> = {
    attack_up: "공격",
    skill_area_up: "스킬 피해",
    exp_up: "EXP",
    gold_up: "Gold",
  };

  return `${typeLabel[bonusType]} x${formatMultiplier(bonusValue)}`;
}

export function getStageThemeLabel(theme: StageTheme): string {
  const labels: Record<StageTheme, string> = {
    rain_forest: "빗물 숲",
    burning_cave: "불씨 동굴",
    vine_swamp: "덩굴 습지",
  };

  return labels[theme];
}

export function getStageTypeLabel(type: StageType): string {
  const labels: Record<StageType, string> = {
    normal: "일반",
    swarm: "무리",
    boss: "보스",
    survival: "생존",
  };

  return labels[type];
}

export function getStageClearConditionLabel(condition: StageClearCondition): string {
  const labels: Record<StageClearCondition, string> = {
    kill_all: "모든 몬스터 처치",
    kill_boss: "보스 처치",
    survive: "지정 wave 생존",
  };

  return labels[condition];
}
