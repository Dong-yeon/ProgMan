import { REGIONS, REGIONS_BY_ID } from "../data/regions";
import { STAGES } from "../data/stages";
import type { RegionDefinition, RegionId } from "../types/region";
import type { StageDefinition } from "../types/stage";
import { getStageForWave } from "./stageLogic";

const KNOWN_STAGE_IDS = new Set(STAGES.map((stage) => stage.id));

function getClearedStageSet(clearedStageIds: string[]): Set<string> {
  return new Set(clearedStageIds.filter((stageId) => KNOWN_STAGE_IDS.has(stageId)));
}

function getStageStartWaveById(stageId: string): number {
  let startWave = 1;

  for (const stage of STAGES) {
    if (stage.id === stageId) {
      return startWave;
    }

    startWave += Math.max(1, Math.floor(stage.monsterCount));
  }

  return 1;
}

export function getKnownClearedStageIds(clearedStageIds: string[]): string[] {
  return Array.from(getClearedStageSet(clearedStageIds));
}

export function getRegionById(regionId: RegionId): RegionDefinition {
  return REGIONS_BY_ID[regionId];
}

export function getRegionForStage(stage: StageDefinition): RegionDefinition {
  return getRegionById(stage.regionId);
}

export function getRegionForStageId(stageId: string): RegionDefinition | null {
  const stage = STAGES.find((candidate) => candidate.id === stageId);

  return stage ? getRegionForStage(stage) : null;
}

export function getUnlockedRegionIds(clearedStageIds: string[]): RegionId[] {
  const clearedStages = getClearedStageSet(clearedStageIds);

  return REGIONS
    .filter((region) => {
      if (!region.unlockRequirement) {
        return true;
      }

      return clearedStages.has(region.unlockRequirement.stageId);
    })
    .map((region) => region.id);
}

export function isRegionUnlocked(
  regionId: RegionId,
  clearedStageIds: string[],
): boolean {
  return getUnlockedRegionIds(clearedStageIds).includes(regionId);
}

export function isStageUnlocked(
  stage: StageDefinition,
  clearedStageIds: string[],
): boolean {
  return isRegionUnlocked(stage.regionId, clearedStageIds);
}

export function getUnlockedRegionFromStageClear(
  stage: StageDefinition,
  clearedStageIdsBefore: string[],
  clearedStageIdsAfter: string[],
): RegionId | null {
  const unlockedBefore = new Set(getUnlockedRegionIds(clearedStageIdsBefore));
  const unlockedAfter = getUnlockedRegionIds(clearedStageIdsAfter);

  return unlockedAfter.find((regionId) => !unlockedBefore.has(regionId)) ?? null;
}

export function getCurrentRegionForWave(wave: number): RegionDefinition {
  return getRegionForStage(getStageForWave(wave));
}

export function getRegionProgress(
  region: RegionDefinition,
  clearedStageIds: string[],
): { clearedStageCount: number; totalStageCount: number; bossCleared: boolean } {
  const clearedStages = getClearedStageSet(clearedStageIds);

  return {
    clearedStageCount: region.stageIds.filter((stageId) => clearedStages.has(stageId)).length,
    totalStageCount: region.stageIds.length,
    bossCleared: clearedStages.has(region.bossStageId),
  };
}

export function getPlayableWaveForProgress(
  wave: number,
  clearedStageIds: string[],
): number {
  const safeWave = Math.max(1, Math.floor(Number.isFinite(wave) ? wave : 1));
  const stage = getStageForWave(safeWave);

  if (isStageUnlocked(stage, clearedStageIds)) {
    return safeWave;
  }

  const region = getRegionForStage(stage);

  if (region.unlockRequirement?.type === "clear_boss_stage") {
    return getStageStartWaveById(region.unlockRequirement.stageId);
  }

  return 1;
}
