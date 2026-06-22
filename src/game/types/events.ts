import type { ActorState } from "./actor";

export type BattleEventType =
  | "damage"
  | "heal"
  | "death"
  | "revive"
  | "spawn"
  | "level_up"
  | "exp"
  | "evolve"
  | "state";

export interface BattleEventBase {
  id: string;
  type: BattleEventType;
  timestampMs: number;
}

export interface BattleDamageEvent extends BattleEventBase {
  type: "damage";
  sourceId: string;
  targetId: string;
  amount: number;
  skillId: string | null;
  x: number;
  y: number;
}

export interface BattleHealEvent extends BattleEventBase {
  type: "heal";
  sourceId: string;
  targetId: string;
  amount: number;
  x: number;
  y: number;
}

export interface BattleDeathEvent extends BattleEventBase {
  type: "death";
  actorId: string;
}

export interface BattleReviveEvent extends BattleEventBase {
  type: "revive";
  actorId: string;
}

export interface BattleSpawnEvent extends BattleEventBase {
  type: "spawn";
  actorId: string;
}

export interface BattleLevelUpEvent extends BattleEventBase {
  type: "level_up";
  actorId: string;
  level: number;
}

export interface BattleExpEvent extends BattleEventBase {
  type: "exp";
  actorId: string;
  amount: number;
}

export interface BattleEvolveEvent extends BattleEventBase {
  type: "evolve";
  actorId: string;
  evolutionId: string;
}

export interface BattleStateEvent extends BattleEventBase {
  type: "state";
  actorId: string;
  state: ActorState;
}

export type BattleEvent =
  | BattleDamageEvent
  | BattleHealEvent
  | BattleDeathEvent
  | BattleReviveEvent
  | BattleSpawnEvent
  | BattleLevelUpEvent
  | BattleExpEvent
  | BattleEvolveEvent
  | BattleStateEvent;

export type BattleEventPayload =
  | Omit<BattleDamageEvent, "id" | "timestampMs">
  | Omit<BattleHealEvent, "id" | "timestampMs">
  | Omit<BattleDeathEvent, "id" | "timestampMs">
  | Omit<BattleReviveEvent, "id" | "timestampMs">
  | Omit<BattleSpawnEvent, "id" | "timestampMs">
  | Omit<BattleLevelUpEvent, "id" | "timestampMs">
  | Omit<BattleExpEvent, "id" | "timestampMs">
  | Omit<BattleEvolveEvent, "id" | "timestampMs">
  | Omit<BattleStateEvent, "id" | "timestampMs">;
