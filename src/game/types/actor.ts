import type { BossId } from "./boss";
import type { FrogEvolutionId } from "./frog";

export type ActorTeam = "ally" | "enemy";

export type ActorRole = "hero" | "monster" | "companion" | "pet" | "summon";

export type ActorState =
  | "idle"
  | "hop"
  | "attack"
  | "skill"
  | "hit"
  | "downed"
  | "dead";

export type ActorDirection = "left" | "right";

export interface BattleActor {
  id: string;
  name: string;
  team: ActorTeam;
  role: ActorRole;
  x: number;
  y: number;
  baseY: number;
  hp: number;
  maxHp: number;
  attack: number;
  defense: number;
  skillDamageMultiplier: number;
  damageReduction: number;
  moveSpeed: number;
  attackRange: number;
  state: ActorState;
  direction: ActorDirection;
  targetId: string | null;
  attackCooldownMs: number;
  skillCooldownMs: number;
  renderOffsetY: number;
  skillIds: string[];
  isBoss?: boolean;
  bossId?: BossId;
  description?: string;
  recommendedEvolutionId?: FrogEvolutionId;
}

export function getZeroHpActorState(actor: Pick<BattleActor, "team">): ActorState {
  return actor.team === "enemy" ? "dead" : "downed";
}

export function isActorDefeated(actor: Pick<BattleActor, "state">): boolean {
  return actor.state === "dead" || actor.state === "downed";
}
