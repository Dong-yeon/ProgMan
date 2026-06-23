import { SKILLS } from "../data/skills";
import type { BattleActor } from "../types/actor";
import type { BattleEvent, BattleDamageEvent, BattleHealEvent } from "../types/events";
import {
  getDamageTextVariantForSkill,
  getFeedbackEffectDefinition,
  getSkillVisualDefinition,
} from "./combatFeedbackDefinitions";
import type {
  CombatFeedbackEffectId,
  CombatFeedbackEvent,
  CombatFeedbackEventType,
  DamageTextVariant,
} from "./combatFeedbackTypes";

function getActor(actors: BattleActor[], actorId: string): BattleActor | null {
  return actors.find((actor) => actor.id === actorId) ?? null;
}

function createFeedbackEvent({
  id,
  type,
  effectId,
  sourceId,
  targetId,
  skillId,
  value,
  x,
  y,
  createdAtMs,
}: {
  id: string;
  type: CombatFeedbackEventType;
  effectId: CombatFeedbackEffectId;
  sourceId?: string;
  targetId?: string;
  skillId?: string | null;
  value?: number;
  x: number;
  y: number;
  createdAtMs: number;
}): CombatFeedbackEvent {
  const definition = getFeedbackEffectDefinition(effectId);

  return {
    id,
    type,
    effectId,
    layer: definition.layer,
    sourceId,
    targetId,
    skillId,
    value,
    x,
    y,
    createdAtMs,
    durationMs: definition.durationMs,
    ageMs: 0,
    shake: definition.shake,
  };
}

function mapDamageEvent(
  event: BattleDamageEvent,
  actors: BattleActor[],
  createdAtMs: number,
): CombatFeedbackEvent[] {
  const skillVisual = getSkillVisualDefinition(event.skillId);
  const skill = event.skillId ? SKILLS[event.skillId] : null;
  const effectId = skillVisual?.effectId ?? (event.skillId ? "impact_wave" : "hit_spark");
  const feedback: CombatFeedbackEvent[] = [
    createFeedbackEvent({
      id: `${event.id}-impact`,
      type: event.skillId ? "skill_hit" : "basic_hit",
      effectId,
      sourceId: event.sourceId,
      targetId: event.targetId,
      skillId: event.skillId,
      value: event.amount,
      x: event.x,
      y: event.y,
      createdAtMs,
    }),
  ];

  if (event.skillId === "leaf_guard" || skill?.effectType === "guard_attack") {
    const source = getActor(actors, event.sourceId);

    feedback.push(
      createFeedbackEvent({
        id: `${event.id}-guard`,
        type: "guard",
        effectId: "guard_shimmer",
        sourceId: event.sourceId,
        targetId: event.sourceId,
        skillId: event.skillId,
        x: source?.x ?? event.x,
        y: source?.baseY ?? event.y,
        createdAtMs,
      }),
    );
  }

  return feedback;
}

function mapHealEvent(
  event: BattleHealEvent,
  createdAtMs: number,
): CombatFeedbackEvent {
  return createFeedbackEvent({
    id: `${event.id}-heal`,
    type: "heal",
    effectId: "heal_glow",
    sourceId: event.sourceId,
    targetId: event.targetId,
    value: event.amount,
    x: event.x,
    y: event.y,
    createdAtMs,
  });
}

export function createCombatFeedbackEvents(
  battleEvents: BattleEvent[],
  actors: BattleActor[],
  createdAtMs: number,
): CombatFeedbackEvent[] {
  return battleEvents.flatMap((event) => {
    if (event.type === "damage") {
      return mapDamageEvent(event, actors, createdAtMs);
    }

    if (event.type === "heal") {
      return [mapHealEvent(event, createdAtMs)];
    }

    if (event.type === "death") {
      const actor = getActor(actors, event.actorId);

      if (!actor) {
        return [];
      }

      return [
        createFeedbackEvent({
          id: `${event.id}-${actor.isBoss ? "boss-death" : "death"}`,
          type: actor.isBoss ? "boss_death" : "death",
          effectId: actor.isBoss ? "boss_death" : "death_poof",
          targetId: actor.id,
          x: actor.x,
          y: actor.baseY,
          createdAtMs,
        }),
      ];
    }

    if (event.type === "spawn") {
      const actor = getActor(actors, event.actorId);

      if (!actor?.isBoss) {
        return [];
      }

      return [
        createFeedbackEvent({
          id: `${event.id}-boss-intro`,
          type: "boss_intro",
          effectId: "boss_intro",
          targetId: actor.id,
          x: actor.x,
          y: actor.baseY,
          createdAtMs,
        }),
      ];
    }

    return [];
  });
}

export function createReviveFeedbackEvent(
  actor: BattleActor,
  createdAtMs: number,
): CombatFeedbackEvent {
  return createFeedbackEvent({
    id: `revive-${actor.id}-${Math.round(createdAtMs)}`,
    type: "revive",
    effectId: "revive_pulse",
    targetId: actor.id,
    x: actor.x,
    y: actor.baseY,
    createdAtMs,
  });
}

export function getDamageTextVariantForBattleEvent(
  event: BattleDamageEvent | BattleHealEvent,
  actors: BattleActor[],
): DamageTextVariant {
  if (event.type === "heal") {
    return "heal";
  }

  const target = getActor(actors, event.targetId);

  if (target?.isBoss) {
    return "boss";
  }

  if (!event.skillId) {
    return "normal";
  }

  return getDamageTextVariantForSkill(event.skillId);
}
