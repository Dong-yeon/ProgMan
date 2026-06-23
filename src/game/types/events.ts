import type { ActorState } from "./actor";
import type { FrogEvolutionId } from "./frog";
import type { RegionId } from "./region";

export type BattleEventType =
  | "damage"
  | "heal"
  | "death"
  | "revive"
  | "spawn"
  | "level_up"
  | "exp"
  | "evolve"
  | "stage_clear"
  | "stage_reward"
  | "lotus_memory"
  | "ai_decision"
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

export interface BattleStageClearEvent extends BattleEventBase {
  type: "stage_clear";
  actorId: string;
  stageId: string;
  stageNumber: number;
  stageName: string;
  isFirstClear: boolean;
  regionId: RegionId;
  isBossStage: boolean;
  unlockedRegionId: RegionId | null;
}

export interface BattleStageRewardEvent extends BattleEventBase {
  type: "stage_reward";
  actorId: string;
  stageId: string;
  stageNumber: number;
  stageName: string;
  regionId: RegionId;
  isBossStage: boolean;
  isFirstClear: boolean;
  rewardGold: number;
  rewardExp: number;
  rewardMultiplier: number;
}

export interface BattleLotusMemoryEvent extends BattleEventBase {
  type: "lotus_memory";
  actorId: string;
  evolutionId: FrogEvolutionId;
  amount: number;
  memoryExp: number;
  memoryLevel: number;
  source: "stage_clear" | "defeat" | "devolution";
}

export interface BattleAiDecisionEvent extends BattleEventBase {
  type: "ai_decision";
  actorId: string;
  evolutionId: FrogEvolutionId;
  action: "move" | "basic_attack" | "use_skill" | "idle";
  skillId: string | null;
  targetId: string | null;
  reason: string;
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
  | BattleStageClearEvent
  | BattleStageRewardEvent
  | BattleLotusMemoryEvent
  | BattleAiDecisionEvent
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
  | Omit<BattleStageClearEvent, "id" | "timestampMs">
  | Omit<BattleStageRewardEvent, "id" | "timestampMs">
  | Omit<BattleLotusMemoryEvent, "id" | "timestampMs">
  | Omit<BattleAiDecisionEvent, "id" | "timestampMs">
  | Omit<BattleStateEvent, "id" | "timestampMs">;
