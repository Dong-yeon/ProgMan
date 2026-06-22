import type { BattleActor } from "../types/actor";
import type {
  ActorCooldownState,
  BattlePendingHit,
  BattleState,
} from "../types/battle";
import type { FrogCharacter, FrogEvolutionId } from "../types/frog";
import type { StageDefinition, StageType } from "../types/stage";

export type TargetPriority =
  | "nearest"
  | "lowest_hp"
  | "highest_hp"
  | "boss_first"
  | "swarm_center"
  | "highest_attack";

export type SkillCondition =
  | "always_when_ready"
  | "enemy_count_at_least_2"
  | "target_is_boss"
  | "target_hp_above_50_percent"
  | "self_hp_below_50_percent"
  | "stage_type_swarm"
  | "stage_type_boss"
  | "stage_type_survival"
  | "target_attack_above_self_defense";

export type SkillConditionMode = "all" | "any";

export interface SkillUseRule {
  skillId: string;
  priority: number;
  conditions: SkillCondition[];
  conditionMode?: SkillConditionMode;
  reason: string;
}

export interface FrogAiProfile {
  evolutionId: FrogEvolutionId;
  targetPriorities: TargetPriority[];
  skillRules: SkillUseRule[];
  preferredStageTypes?: StageType[];
}

export interface FrogDecisionContext {
  battleState: BattleState;
  frog: FrogCharacter;
  hero: BattleActor;
  stage: StageDefinition;
}

export interface FrogDecisionSnapshot {
  activeEnemies: BattleActor[];
  heroCooldown: ActorCooldownState;
  pendingHeroHits: BattlePendingHit[];
}

export type FrogBattleAction =
  | { type: "move"; targetId: string; reason: string }
  | { type: "basic_attack"; targetId: string; reason: string }
  | { type: "use_skill"; skillId: string; targetId: string; reason: string }
  | { type: "idle"; targetId?: string; reason: string };
