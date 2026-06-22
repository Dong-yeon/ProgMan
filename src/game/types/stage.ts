import type { FrogEvolutionId } from "./frog";

export type StageBonusType = "hp" | "attack" | "defense";

export interface StageDefinition {
  id: string;
  stageNumber: number;
  name: string;
  theme: string;
  recommendedEvolutionId: FrogEvolutionId;
  bonusType: StageBonusType;
  bonusValue: number;
}
