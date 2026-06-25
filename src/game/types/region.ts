import type { FrogEvolutionId } from "./frog";
import type { StageTheme } from "./stage";

export type RegionId = "rain_forest" | "ember_cave" | "vine_swamp";

export interface RegionUnlockRequirement {
  type: "clear_boss_stage";
  stageId: string;
}

export interface RegionDefinition {
  id: RegionId;
  name: string;
  description: string;
  theme: StageTheme;
  recommendedEvolutionId: FrogEvolutionId;
  secondaryRecommendedEvolutionIds?: FrogEvolutionId[];
  stageIds: string[];
  bossStageId: string;
  unlockRequirement?: RegionUnlockRequirement;
  backgroundKey?: string;
}
