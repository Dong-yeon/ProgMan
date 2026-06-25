import { REGIONS_BY_ID } from "../data/regions";
import type { FrogCharacter, FrogEvolutionId } from "../types/frog";
import type { RegionDefinition } from "../types/region";
import type { StageDefinition } from "../types/stage";

export type EvolutionAffinitySource =
  | "region"
  | "stage_override"
  | "secondary"
  | "none";

export interface StageRecommendationContext {
  region: RegionDefinition;
  regionRecommendedEvolutionId: FrogEvolutionId;
  effectiveRecommendedEvolutionId: FrogEvolutionId;
  overrideRecommendedEvolutionId?: FrogEvolutionId;
  secondaryRecommendedEvolutionIds: FrogEvolutionId[];
  isOverride: boolean;
}

export interface EvolutionAffinityResult extends StageRecommendationContext {
  currentEvolutionId: FrogEvolutionId;
  activeSource: EvolutionAffinitySource;
  isRegionMatch: boolean;
  isOverrideMatch: boolean;
  isSecondaryMatch: boolean;
  isCombatBonusActive: boolean;
  isGuideOnly: boolean;
}

function uniqueEvolutionIds(ids: FrogEvolutionId[]): FrogEvolutionId[] {
  return Array.from(new Set(ids));
}

export function getStageRecommendationContext(
  stage: StageDefinition,
): StageRecommendationContext {
  const region = REGIONS_BY_ID[stage.regionId];
  const regionRecommendedEvolutionId = region.recommendedEvolutionId;
  const overrideRecommendedEvolutionId = stage.recommendedEvolutionOverride;
  const secondarySource =
    stage.secondaryRecommendedEvolutionIds ??
    region.secondaryRecommendedEvolutionIds ??
    [];
  const secondaryRecommendedEvolutionIds = uniqueEvolutionIds(secondarySource).filter(
    (evolutionId) =>
      evolutionId !== regionRecommendedEvolutionId &&
      evolutionId !== overrideRecommendedEvolutionId,
  );

  return {
    region,
    regionRecommendedEvolutionId,
    effectiveRecommendedEvolutionId:
      overrideRecommendedEvolutionId ?? regionRecommendedEvolutionId,
    overrideRecommendedEvolutionId,
    secondaryRecommendedEvolutionIds,
    isOverride: Boolean(overrideRecommendedEvolutionId),
  };
}

export function getStageRecommendedEvolutionId(
  stage: StageDefinition,
): FrogEvolutionId {
  return getStageRecommendationContext(stage).effectiveRecommendedEvolutionId;
}

export function getStageSecondaryRecommendedEvolutionIds(
  stage: StageDefinition,
): FrogEvolutionId[] {
  return getStageRecommendationContext(stage).secondaryRecommendedEvolutionIds;
}

export function isStageRecommendationOverride(stage: StageDefinition): boolean {
  return getStageRecommendationContext(stage).isOverride;
}

export function getEvolutionAffinity(
  frog: FrogCharacter,
  stage: StageDefinition,
): EvolutionAffinityResult {
  const context = getStageRecommendationContext(stage);
  const currentEvolutionId = frog.evolutionId;
  const isRegionMatch = currentEvolutionId === context.regionRecommendedEvolutionId;
  const isOverrideMatch =
    Boolean(context.overrideRecommendedEvolutionId) &&
    currentEvolutionId === context.overrideRecommendedEvolutionId;
  const isSecondaryMatch =
    !isRegionMatch &&
    !isOverrideMatch &&
    context.secondaryRecommendedEvolutionIds.includes(currentEvolutionId);
  const activeSource: EvolutionAffinitySource = isOverrideMatch
    ? "stage_override"
    : isRegionMatch
      ? "region"
      : isSecondaryMatch
        ? "secondary"
        : "none";

  return {
    ...context,
    currentEvolutionId,
    activeSource,
    isRegionMatch,
    isOverrideMatch,
    isSecondaryMatch,
    isCombatBonusActive: isRegionMatch || isOverrideMatch,
    isGuideOnly: isSecondaryMatch,
  };
}

export function isRecommendedEvolutionActive(
  frog: FrogCharacter,
  stage: StageDefinition,
): boolean {
  return getEvolutionAffinity(frog, stage).isCombatBonusActive;
}
