import type { BattleActor } from "./actor";
import type { BattleEvent } from "./events";
import type { FrogEvolutionId } from "./frog";

export interface BattlePendingHit {
  id: string;
  attackerId: string;
  targetId: string;
  remainingMs: number;
  damageMultiplier: number;
  skillId: string | null;
  effectType: "basic_attack" | "damage" | "sustain_attack" | "burst_attack" | "guard_attack";
}

export interface ActorCooldownState {
  attackRemainingMs: number;
  skillRemainingMs: number;
}

export interface ActorGuardState {
  remainingMs: number;
  damageReduction: number;
}

export interface BattleDefeatState {
  actorId: string;
  wave: number;
  retryWave: number;
  stageId: string;
  evolutionId: FrogEvolutionId;
  memoryGranted: boolean;
  memoryGain: number;
  memoryExp: number;
  memoryLevel: number;
}

export interface BattleState {
  actors: BattleActor[];
  cooldowns: Record<string, ActorCooldownState>;
  guards: Record<string, ActorGuardState>;
  pendingHits: BattlePendingHit[];
  events: BattleEvent[];
  elapsedMs: number;
  wave: number;
  nextEventId: number;
  spawnDelayMs: number;
  defeatState: BattleDefeatState | null;
}

export interface BattleStepResult {
  battleState: BattleState;
  events: BattleEvent[];
}
