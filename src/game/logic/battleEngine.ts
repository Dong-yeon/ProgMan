import { createMonsterForWave } from "../data/monsters";
import { SKILLS, type SkillDefinition } from "../data/skills";
import type { BattleActor } from "../types/actor";
import type {
  ActorGuardState,
  BattleDefeatState,
  BattlePendingHit,
  BattleState,
} from "../types/battle";
import type { BattleEvent, BattleEventPayload } from "../types/events";
import type { FrogCharacter } from "../types/frog";
import { calculateBasicAttackDamage } from "./damageFormula";
import { addExperienceToFrog } from "./growthFormula";
import { getHopRenderOffsetY } from "./jumpMotion";
import { recordLotusHeartDefeat } from "./lotusHeartLogic";
import { getActorDistance, moveActorTowardTarget } from "./movementLogic";
import { getStageMemoryKey, getStageStartWave } from "./stageLogic";

const HIT_DELAY_MS = 180;
const MONSTER_SPAWN_DELAY_MS = 650;
const BASIC_ATTACK_MULTIPLIER = 1;

interface EventContext {
  events: BattleEvent[];
  nextEventId: number;
  timestampMs: number;
}

function pushEvent(
  context: EventContext,
  event: BattleEventPayload,
): void {
  context.events.push({
    ...event,
    id: `event-${context.nextEventId}`,
    timestampMs: context.timestampMs,
  } as BattleEvent);
  context.nextEventId += 1;
}

export function createMonsterActor(wave: number): BattleActor {
  const monster = createMonsterForWave(wave);

  return {
    id: `monster-${wave}`,
    name: monster.name,
    team: "enemy",
    role: "monster",
    x: 640,
    y: 0,
    baseY: 230,
    hp: monster.hp,
    maxHp: monster.hp,
    attack: monster.attack,
    defense: monster.defense,
    moveSpeed: monster.moveSpeed,
    attackRange: Math.max(92, monster.attackRange),
    state: "idle",
    direction: "left",
    targetId: "frog-hero",
    attackCooldownMs: 1600,
    skillCooldownMs: 5000,
    renderOffsetY: 0,
    skillIds: [],
  };
}

function getActorGuardReduction(battleState: BattleState, actorId: string): number {
  return battleState.guards[actorId]?.damageReduction ?? 0;
}

function getBestReadyHeroSkill(
  hero: BattleActor,
  cooldownRemainingMs: number,
): SkillDefinition | null {
  if (cooldownRemainingMs > 0) {
    return null;
  }

  return hero.skillIds
    .map((skillId) => SKILLS[skillId])
    .filter((skill): skill is SkillDefinition => Boolean(skill))
    .filter((skill) => skill.id !== "hop_slam")
    .filter((skill) => skill.targetTeam === "enemy")
    .sort((a, b) => b.priority - a.priority)[0] ?? null;
}

function createPendingHit(
  context: EventContext,
  attacker: BattleActor,
  target: BattleActor,
  skill: SkillDefinition | null,
): BattlePendingHit {
  return {
    id: `hit-${context.nextEventId}`,
    attackerId: attacker.id,
    targetId: target.id,
    remainingMs: skill?.hitDelayMs ?? HIT_DELAY_MS,
    damageMultiplier: skill?.damageMultiplier ?? BASIC_ATTACK_MULTIPLIER,
    skillId: skill?.id ?? null,
    effectType: skill?.effectType ?? "basic_attack",
  };
}

function getOpposingTarget(actor: BattleActor, actors: BattleActor[]): BattleActor | undefined {
  return actors.find((target) => target.team !== actor.team && target.state !== "dead");
}

export function advanceBattle(
  battleState: BattleState,
  frog: FrogCharacter,
  deltaMs: number,
): { battleState: BattleState; frog: FrogCharacter; events: BattleEvent[] } {
  const elapsedMs = battleState.elapsedMs + deltaMs;
  const context: EventContext = {
    events: [],
    nextEventId: battleState.nextEventId,
    timestampMs: elapsedMs,
  };

  if (battleState.defeatState) {
    return {
      frog,
      events: [],
      battleState: {
        ...battleState,
        events: [],
        elapsedMs,
      },
    };
  }

  let nextFrog = frog;
  let actors = battleState.actors.map((actor) => ({ ...actor }));
  let cooldowns = Object.fromEntries(
    Object.entries(battleState.cooldowns).map(([actorId, cooldown]) => [
      actorId,
      {
        attackRemainingMs: Math.max(0, cooldown.attackRemainingMs - deltaMs),
        skillRemainingMs: Math.max(0, cooldown.skillRemainingMs - deltaMs),
      },
    ]),
  );
  let guards = Object.entries(battleState.guards).reduce<Record<string, ActorGuardState>>(
    (nextGuards, [actorId, guard]) => {
      const remainingMs = Math.max(0, guard.remainingMs - deltaMs);

      if (remainingMs > 0) {
        nextGuards[actorId] = { ...guard, remainingMs };
      }

      return nextGuards;
    },
    {},
  );
  let pendingHits = battleState.pendingHits.map((hit) => ({
    ...hit,
    remainingMs: hit.remainingMs - deltaMs,
  }));
  let spawnDelayMs = battleState.spawnDelayMs;
  let defeatState: BattleDefeatState | null = battleState.defeatState;
  let wave = battleState.wave;

  const readyHits = pendingHits.filter((hit) => hit.remainingMs <= 0);
  pendingHits = pendingHits.filter((hit) => hit.remainingMs > 0);

  for (const hit of readyHits) {
    const attacker = actors.find((actor) => actor.id === hit.attackerId);
    const target = actors.find((actor) => actor.id === hit.targetId);

    if (!attacker || !target || attacker.state === "dead" || target.state === "dead") {
      continue;
    }

    const damageReduction = guards[target.id]?.damageReduction ?? 0;
    const damage = calculateBasicAttackDamage(
      attacker,
      target,
      hit.damageMultiplier,
      damageReduction,
    );
    actors = actors.map((actor) => {
      if (actor.id !== target.id) {
        return actor;
      }

      return {
        ...actor,
        hp: Math.max(0, actor.hp - damage),
        state: actor.hp - damage <= 0 ? "dead" : "hit",
        renderOffsetY: actor.hp - damage <= 0 ? 0 : actor.renderOffsetY,
      };
    });

    pushEvent(context, {
      type: "damage",
      sourceId: attacker.id,
      targetId: target.id,
      amount: damage,
      skillId: hit.skillId,
      x: target.x,
      y: target.baseY,
    });

    if (hit.effectType === "sustain_attack" && attacker.team === "ally") {
      const healAmount = Math.max(1, Math.round(damage * (SKILLS[hit.skillId ?? ""]?.selfHealRatio ?? 0)));
      actors = actors.map((actor) => {
        if (actor.id !== attacker.id || actor.state === "dead") {
          return actor;
        }

        return {
          ...actor,
          hp: Math.min(actor.maxHp, actor.hp + healAmount),
        };
      });
      pushEvent(context, {
        type: "heal",
        sourceId: attacker.id,
        targetId: attacker.id,
        amount: healAmount,
        x: attacker.x,
        y: attacker.baseY,
      });
    }

    if (hit.effectType === "guard_attack" && attacker.team === "ally") {
      const skill = SKILLS[hit.skillId ?? ""];
      guards = {
        ...guards,
        [attacker.id]: {
          remainingMs: skill?.guardDurationMs ?? 2200,
          damageReduction: skill?.guardDamageReduction ?? 0.25,
        },
      };
    }

    const updatedTarget = actors.find((actor) => actor.id === target.id);
    if (updatedTarget?.state === "dead") {
      pushEvent(context, { type: "death", actorId: updatedTarget.id });

      if (updatedTarget.team === "enemy") {
        const monsterDef = createMonsterForWave(wave);
        const expResult = addExperienceToFrog(nextFrog, monsterDef.expReward);
        nextFrog = expResult.frog;

        pushEvent(context, {
          type: "exp",
          actorId: nextFrog.id,
          amount: monsterDef.expReward,
        });

        for (const level of expResult.levelsGained) {
          pushEvent(context, {
            type: "level_up",
            actorId: nextFrog.id,
            level,
          });
        }

        spawnDelayMs = MONSTER_SPAWN_DELAY_MS;
      } else if (updatedTarget.team === "ally") {
        const stageMemoryKey = getStageMemoryKey(wave);
        const retryWave = getStageStartWave(wave);
        const lotusResult = recordLotusHeartDefeat(nextFrog, stageMemoryKey);

        nextFrog = lotusResult.frog;
        defeatState = {
          actorId: updatedTarget.id,
          wave,
          retryWave,
          stageMemoryKey,
          memoryGranted: lotusResult.memoryGranted,
          memoryGain: lotusResult.memoryGain,
        };
        pendingHits = pendingHits.filter(
          (pendingHit) =>
            pendingHit.targetId !== updatedTarget.id && pendingHit.attackerId !== updatedTarget.id,
        );
        guards = {};
        spawnDelayMs = 0;
      }
    }

    if (defeatState) {
      break;
    }
  }

  const hero = actors.find((actor) => actor.team === "ally" && actor.role === "hero");
  const monster = actors.find((actor) => actor.team === "enemy" && actor.state !== "dead");

  if (hero && hero.state !== "dead" && monster && !defeatState) {
    const heroIndex = actors.findIndex((actor) => actor.id === hero.id);
    const distance = getActorDistance(hero, monster);
    const hasPendingHeroHit = pendingHits.some((hit) => hit.attackerId === hero.id);
    const pendingHeroHit = pendingHits.find((hit) => hit.attackerId === hero.id);
    const heroCooldown = cooldowns[hero.id] ?? {
      attackRemainingMs: 0,
      skillRemainingMs: 0,
    };

    if (distance > hero.attackRange) {
      actors[heroIndex] = {
        ...moveActorTowardTarget(hero, monster, deltaMs, elapsedMs),
        targetId: monster.id,
      };
    } else if (!hasPendingHeroHit) {
      const skill = getBestReadyHeroSkill(hero, heroCooldown.skillRemainingMs);
      const canBasicAttack = heroCooldown.attackRemainingMs <= 0;

      if (!skill && !canBasicAttack) {
        actors[heroIndex] = {
          ...hero,
          state: "idle",
          direction: monster.x >= hero.x ? "right" : "left",
          targetId: monster.id,
          renderOffsetY: getHopRenderOffsetY(elapsedMs, "idle"),
        };
      } else {
        const pendingHit = createPendingHit(context, hero, monster, skill);
        const nextState = skill ? "skill" : "attack";

        pendingHits = [...pendingHits, pendingHit];
        cooldowns = {
          ...cooldowns,
          [hero.id]: {
            attackRemainingMs: skill ? heroCooldown.attackRemainingMs : hero.attackCooldownMs,
            skillRemainingMs: skill ? skill.cooldownMs : heroCooldown.skillRemainingMs,
          },
        };
        actors[heroIndex] = {
          ...hero,
          state: nextState,
          direction: monster.x >= hero.x ? "right" : "left",
          targetId: monster.id,
          renderOffsetY: getHopRenderOffsetY(elapsedMs, nextState),
        };
        pushEvent(context, { type: "state", actorId: hero.id, state: nextState });
      }
    } else {
      const pendingState = pendingHeroHit?.skillId ? "skill" : "attack";

      actors[heroIndex] = {
        ...hero,
        state: hasPendingHeroHit ? pendingState : "idle",
        direction: monster.x >= hero.x ? "right" : "left",
        targetId: monster.id,
        renderOffsetY: getHopRenderOffsetY(
          elapsedMs,
          hasPendingHeroHit ? pendingState : "idle",
        ),
      };
    }
  }

  const activeActors = actors.filter((actor) => actor.state !== "dead");
  for (const actor of activeActors) {
    if (actor.team !== "enemy" || defeatState) {
      continue;
    }

    const target = getOpposingTarget(actor, actors);
    const actorIndex = actors.findIndex((candidate) => candidate.id === actor.id);
    const actorCooldown = cooldowns[actor.id] ?? {
      attackRemainingMs: 0,
      skillRemainingMs: 0,
    };
    const hasPendingHit = pendingHits.some((hit) => hit.attackerId === actor.id);

    if (!target || actorIndex < 0) {
      continue;
    }

    const distance = getActorDistance(actor, target);

    if (distance <= actor.attackRange && actorCooldown.attackRemainingMs <= 0 && !hasPendingHit) {
      const pendingHit = createPendingHit(context, actor, target, null);

      pendingHits = [...pendingHits, pendingHit];
      cooldowns = {
        ...cooldowns,
        [actor.id]: {
          attackRemainingMs: actor.attackCooldownMs,
          skillRemainingMs: actorCooldown.skillRemainingMs,
        },
      };
      actors[actorIndex] = {
        ...actor,
        state: "attack",
        direction: target.x >= actor.x ? "right" : "left",
        targetId: target.id,
      };
      pushEvent(context, { type: "state", actorId: actor.id, state: "attack" });
    }
  }

  if (!monster && spawnDelayMs > 0 && !defeatState) {
    spawnDelayMs = Math.max(0, spawnDelayMs - deltaMs);
  }

  if (!monster && spawnDelayMs <= 0 && !defeatState) {
    wave += 1;
    const newMonster = createMonsterActor(wave);
    actors = actors.filter((actor) => actor.team !== "enemy").concat(newMonster);
    cooldowns = {
      ...cooldowns,
      [newMonster.id]: {
        attackRemainingMs: 0,
        skillRemainingMs: 0,
      },
    };
    pushEvent(context, { type: "spawn", actorId: newMonster.id });
  }

  return {
    frog: nextFrog,
    events: context.events,
    battleState: {
      ...battleState,
      actors,
      cooldowns,
      guards,
      pendingHits,
      events: context.events,
      elapsedMs,
      wave,
      nextEventId: context.nextEventId,
      spawnDelayMs,
      defeatState,
    },
  };
}
