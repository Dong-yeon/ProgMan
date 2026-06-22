import { STAGES, WAVES_PER_STAGE } from "../data/stages";
import type { FrogCharacter, ResolvedFrogStats } from "../types/frog";
import type { StageBonusType, StageDefinition } from "../types/stage";

export function getStageForWave(wave: number): StageDefinition {
  const safeWave = Math.max(1, Math.floor(wave));
  const stageIndex = Math.floor((safeWave - 1) / WAVES_PER_STAGE) % STAGES.length;
  return STAGES[stageIndex];
}

export function getStageRunIndex(wave: number): number {
  const safeWave = Math.max(1, Math.floor(wave));
  return Math.floor((safeWave - 1) / WAVES_PER_STAGE);
}

export function getStageStartWave(wave: number): number {
  return getStageRunIndex(wave) * WAVES_PER_STAGE + 1;
}

export function getStageMemoryKey(wave: number): string {
  const stage = getStageForWave(wave);
  return `${stage.id}:run-${getStageRunIndex(wave) + 1}`;
}

export function isStageBonusActive(
  frog: FrogCharacter,
  stage: StageDefinition,
): boolean {
  return frog.evolutionId === stage.recommendedEvolutionId;
}

export function applyStageBonusToStats(
  stats: ResolvedFrogStats,
  frog: FrogCharacter,
  stage: StageDefinition,
): ResolvedFrogStats {
  if (!isStageBonusActive(frog, stage)) {
    return stats;
  }

  if (stage.bonusType === "hp") {
    return { ...stats, maxHp: Math.round(stats.maxHp * stage.bonusValue) };
  }

  if (stage.bonusType === "attack") {
    return { ...stats, attack: Math.round(stats.attack * stage.bonusValue) };
  }

  return { ...stats, defense: Math.round(stats.defense * stage.bonusValue) };
}

export function getStageBonusLabel(
  bonusType: StageBonusType,
  bonusValue: number,
): string {
  const typeLabel: Record<StageBonusType, string> = {
    hp: "HP",
    attack: "ATK",
    defense: "DEF",
  };

  return `${typeLabel[bonusType]} x${bonusValue}`;
}
