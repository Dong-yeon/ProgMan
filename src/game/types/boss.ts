import type { FrogElement, FrogEvolutionId } from "./frog";

export type BossId = "cloud_toad" | "volcanic_lizard" | "thornroot_golem";

export interface BossDefinition {
  id: BossId;
  name: string;
  description: string;
  element: FrogElement;
  recommendedEvolutionId: FrogEvolutionId;
  hpMultiplier: number;
  attackMultiplier: number;
  defenseMultiplier: number;
  bossAttackCooldownMs: number;
  firstClearRewardMultiplier: number;
  repeatClearRewardMultiplier: number;
  spriteSheetId?: string;
}
