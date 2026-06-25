import type { BossId } from "./boss";
import type { FrogEvolutionId } from "./frog";
import type { RegionId } from "./region";

export type StageTheme = "rain_forest" | "burning_cave" | "vine_swamp";

export type StageType = "normal" | "swarm" | "boss" | "survival";

export type StageClearCondition = "kill_all" | "kill_boss" | "survive";

export type StageBonusType =
  | "attack_up"
  | "skill_area_up"
  | "damage_reduce"
  | "exp_up"
  | "gold_up";

export interface StageDefinition {
  id: string;
  stageNumber: number;
  regionId: RegionId;
  name: string;
  description: string;
  theme: StageTheme;
  type: StageType;
  recommendedEvolutionOverride?: FrogEvolutionId;
  secondaryRecommendedEvolutionIds?: FrogEvolutionId[];
  bonusType: StageBonusType;
  bonusValue: number;
  monsterIds: string[];
  isBossStage: boolean;
  clearCondition: StageClearCondition;
  bossId?: BossId;
  monsterCount: number;
  monsterHpMultiplier: number;
  monsterAttackMultiplier: number;
  rewardGold: number;
  rewardExp: number;
}
