import type {
  CombatFeedbackEffectId,
  DamageTextVariant,
  EffectDefinition,
  SkillVisualDefinition,
} from "./combatFeedbackTypes";

export const FEEDBACK_EFFECT_DEFINITIONS: Record<CombatFeedbackEffectId, EffectDefinition> = {
  hit_spark: {
    id: "hit_spark",
    durationMs: 260,
    layer: "front_actor",
    shake: { intensity: 0.8, durationMs: 70 },
  },
  impact_wave: {
    id: "impact_wave",
    durationMs: 460,
    layer: "front_actor",
    shake: { intensity: 2, durationMs: 120 },
    hitStopMs: 40,
  },
  rain_splash: {
    id: "rain_splash",
    durationMs: 560,
    layer: "front_actor",
    shake: { intensity: 1.7, durationMs: 110 },
    hitStopMs: 30,
  },
  fire_burst: {
    id: "fire_burst",
    durationMs: 520,
    layer: "front_actor",
    shake: { intensity: 3, durationMs: 140 },
    hitStopMs: 50,
  },
  wood_guard: {
    id: "wood_guard",
    durationMs: 620,
    layer: "front_actor",
    shake: { intensity: 1.5, durationMs: 100 },
    hitStopMs: 30,
  },
  heal_glow: {
    id: "heal_glow",
    durationMs: 520,
    layer: "front_actor",
  },
  guard_shimmer: {
    id: "guard_shimmer",
    durationMs: 820,
    layer: "front_actor",
  },
  death_poof: {
    id: "death_poof",
    durationMs: 520,
    layer: "front_actor",
    shake: { intensity: 1.6, durationMs: 110 },
  },
  revive_pulse: {
    id: "revive_pulse",
    durationMs: 1050,
    layer: "front_actor",
    shake: { intensity: 1.4, durationMs: 140 },
  },
  boss_intro: {
    id: "boss_intro",
    durationMs: 1000,
    layer: "screen",
    shake: { intensity: 2.6, durationMs: 220 },
  },
  boss_death: {
    id: "boss_death",
    durationMs: 1200,
    layer: "screen",
    shake: { intensity: 4, durationMs: 260 },
    hitStopMs: 70,
  },
};

export const SKILL_VISUAL_DEFINITIONS: Record<string, SkillVisualDefinition> = {
  hop_slam: {
    skillId: "hop_slam",
    effectId: "impact_wave",
    damageTextVariant: "skill",
    shake: { intensity: 2, durationMs: 120 },
    hitStopMs: 40,
  },
  rain_splash: {
    skillId: "rain_splash",
    effectId: "rain_splash",
    damageTextVariant: "skill",
    shake: { intensity: 1.7, durationMs: 110 },
    hitStopMs: 30,
  },
  ember_hop: {
    skillId: "ember_hop",
    effectId: "fire_burst",
    damageTextVariant: "skill",
    shake: { intensity: 3, durationMs: 140 },
    hitStopMs: 50,
  },
  leaf_guard: {
    skillId: "leaf_guard",
    effectId: "wood_guard",
    damageTextVariant: "skill",
    shake: { intensity: 1.5, durationMs: 100 },
    hitStopMs: 30,
  },
};

export function getFeedbackEffectDefinition(
  effectId: CombatFeedbackEffectId,
): EffectDefinition {
  return FEEDBACK_EFFECT_DEFINITIONS[effectId];
}

export function getSkillVisualDefinition(
  skillId: string | null | undefined,
): SkillVisualDefinition | null {
  return skillId ? SKILL_VISUAL_DEFINITIONS[skillId] ?? null : null;
}

export function getDamageTextVariantForSkill(
  skillId: string | null | undefined,
): DamageTextVariant {
  return getSkillVisualDefinition(skillId)?.damageTextVariant ?? "skill";
}
