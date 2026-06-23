import type { FrogEvolutionId } from "../types/frog";

export type CombatFeedbackEventType =
  | "basic_hit"
  | "skill_hit"
  | "heal"
  | "guard"
  | "death"
  | "revive"
  | "boss_intro"
  | "boss_death";

export type DamageTextVariant =
  | "normal"
  | "skill"
  | "critical"
  | "heal"
  | "blocked"
  | "boss";

export type CombatFeedbackLayer = "behind_actor" | "front_actor" | "screen";

export type CombatFeedbackEffectId =
  | "hit_spark"
  | "impact_wave"
  | "rain_splash"
  | "fire_burst"
  | "wood_guard"
  | "heal_glow"
  | "guard_shimmer"
  | "death_poof"
  | "revive_pulse"
  | "boss_intro"
  | "boss_death";

export interface CameraShakeDefinition {
  intensity: number;
  durationMs: number;
}

export interface EffectDefinition {
  id: CombatFeedbackEffectId;
  durationMs: number;
  layer: CombatFeedbackLayer;
  shake?: CameraShakeDefinition;
  hitStopMs?: number;
  soundKey?: string;
}

export interface SkillVisualDefinition {
  skillId: string;
  effectId: CombatFeedbackEffectId;
  damageTextVariant: DamageTextVariant;
  shake?: CameraShakeDefinition;
  hitStopMs: number;
}

export interface CombatFeedbackEvent {
  id: string;
  type: CombatFeedbackEventType;
  effectId: CombatFeedbackEffectId;
  layer: CombatFeedbackLayer;
  sourceId?: string;
  targetId?: string;
  skillId?: string | null;
  evolutionId?: FrogEvolutionId;
  value?: number;
  x: number;
  y: number;
  createdAtMs: number;
  durationMs: number;
  ageMs: number;
  shake?: CameraShakeDefinition;
}

export interface ActiveCameraShake {
  intensity: number;
  durationMs: number;
  ageMs: number;
}
