import type { BossId } from "./boss";
import type { FrogElement, FrogEvolutionId } from "./frog";

export interface MonsterDefinition {
  id: string;
  name: string;
  description?: string;
  element?: FrogElement;
  recommendedEvolutionId?: FrogEvolutionId;
  hp: number;
  attack: number;
  defense: number;
  moveSpeed: number;
  attackRange: number;
  attackCooldownMs?: number;
  expReward: number;
  isBoss?: boolean;
  bossId?: BossId;
  spriteSheetId?: string;
}
