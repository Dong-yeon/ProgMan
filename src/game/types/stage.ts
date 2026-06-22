import type { FrogEvolutionId } from "./frog";

export type StageTheme = "rain_forest" | "burning_cave" | "vine_swamp";

export type StageType = "normal" | "swarm" | "boss" | "survival";

export type StageBonusType =
  | "attack_up"
  | "skill_area_up"
  | "damage_reduce"
  | "exp_up"
  | "gold_up";

export interface StageDefinition {
  id: string;
  stageNumber: number;
  name: string;
  description: string;
  theme: StageTheme;
  type: StageType;
  recommendedEvolutionId: FrogEvolutionId;
  bonusType: StageBonusType;
  bonusValue: number;
  monsterCount: number;
  monsterHpMultiplier: number;
  monsterAttackMultiplier: number;
  rewardGold: number;
  rewardExp: number;
}
