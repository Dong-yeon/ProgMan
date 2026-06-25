import { decideFrogBattleAction } from "../ai/frogDecisionEngine";
import { createMonsterForWave } from "../data/monsters";
import { SKILLS, type SkillDefinition } from "../data/skills";
import { EMPTY_COMPANION_BONUSES } from "../companions/companionConfig";
import type { AggregatedCompanionBonuses } from "../companions/companionTypes";
import {
  getZeroHpActorState,
  isActorDefeated,
  type BattleActor,
} from "../types/actor";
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
import {
  recordLotusHeartDefeat,
  recordStageClearMemory,
} from "./lotusHeartLogic";
import { getActorDistance, moveActorTowardTarget } from "./movementLogic";
import { getUnlockedRegionFromStageClear } from "./regionLogic";
import {
  getStageForWave,
  getStageProgressForWave,
  getStageStartWave,
} from "./stageLogic";
import { calculateStageClearReward } from "./stageRewardLogic";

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
  const stage = getStageForWave(wave);
  const monster = createMonsterForWave(wave, stage);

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
    skillDamageMultiplier: 1,
    damageReduction: 0,
    moveSpeed: monster.moveSpeed,
    attackRange: Math.max(92, monster.attackRange),
    state: "idle",
    direction: "left",
    targetId: "frog-hero",
    attackCooldownMs: monster.attackCooldownMs ?? 1600,
    skillCooldownMs: 5000,
    renderOffsetY: 0,
    skillIds: [],
    isBoss: monster.isBoss,
    bossId: monster.bossId,
    description: monster.description,
    recommendedEvolutionId: monster.recommendedEvolutionId,
  };
}

function getActorGuardReduction(battleState: BattleState, actorId: string): number {
  return battleState.guards[actorId]?.damageReduction ?? 0;
}

function createPendingHit(
  context: EventContext,
  attacker: BattleActor,
  target: BattleActor,
  skill: SkillDefinition | null,
): BattlePendingHit {
  const skillDamageMultiplier = skill ? Math.max(0, attacker.skillDamageMultiplier) : 1;

  return {
    id: `hit-${context.nextEventId}`,
    attackerId: attacker.id,
    targetId: target.id,
    remainingMs: skill?.hitDelayMs ?? HIT_DELAY_MS,
    damageMultiplier: (skill?.damageMultiplier ?? BASIC_ATTACK_MULTIPLIER) * skillDamageMultiplier,
    skillId: skill?.id ?? null,
    effectType: skill?.effectType ?? "basic_attack",
  };
}

function getOpposingTarget(actor: BattleActor, actors: BattleActor[]): BattleActor | undefined {
  return actors.find((target) => target.team !== actor.team && !isActorDefeated(target));
}

function combineDamageReductions(actorReduction: number, guardReduction: number): number {
  const safeActorReduction = Math.min(0.75, Math.max(0, actorReduction));
  const safeGuardReduction = Math.min(0.75, Math.max(0, guardReduction));
  const combined = 1 - (1 - safeActorReduction) * (1 - safeGuardReduction);

  return Math.min(0.85, combined);
}

export function advanceBattle(
  battleState: BattleState,
  frog: FrogCharacter,
  deltaMs: number,
  companionBonuses: AggregatedCompanionBonuses = EMPTY_COMPANION_BONUSES,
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

    if (!attacker || !target || isActorDefeated(attacker) || isActorDefeated(target)) {
      continue;
    }

    const damageReduction = combineDamageReductions(
      target.damageReduction,
      guards[target.id]?.damageReduction ?? 0,
    );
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
        state: actor.hp - damage <= 0 ? getZeroHpActorState(actor) : "hit",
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
        if (actor.id !== attacker.id || isActorDefeated(actor)) {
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
    if (updatedTarget && isActorDefeated(updatedTarget)) {
      if (updatedTarget.team === "enemy") {
        pushEvent(context, { type: "death", actorId: updatedTarget.id });

        const stageProgress = getStageProgressForWave(wave);
        const currentStage = stageProgress.stage;
        const monsterDef = createMonsterForWave(wave, currentStage);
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

        if (wave === stageProgress.stageEndWave) {
          const clearedStageIdsBefore = [...nextFrog.lotusHeart.clearMemoryClaimed];
          const lotusResult = recordStageClearMemory(nextFrog, currentStage);
          nextFrog = lotusResult.frog;
          const clearedStageIdsAfter = [...nextFrog.lotusHeart.clearMemoryClaimed];
          const unlockedRegionId = currentStage.isBossStage
            ? getUnlockedRegionFromStageClear(
                currentStage,
                clearedStageIdsBefore,
                clearedStageIdsAfter,
              )
            : null;
          const stageReward = calculateStageClearReward(
            currentStage,
            lotusResult.isFirstClear,
            companionBonuses,
          );
          const stageExpResult = addExperienceToFrog(nextFrog, stageReward.rewardExp);
          nextFrog = stageExpResult.frog;

          pushEvent(context, {
            type: "stage_clear",
            actorId: nextFrog.id,
            stageId: currentStage.id,
            stageNumber: currentStage.stageNumber,
            stageName: currentStage.name,
            isFirstClear: lotusResult.isFirstClear,
            regionId: currentStage.regionId,
            isBossStage: currentStage.isBossStage,
            unlockedRegionId,
          });
          pushEvent(context, {
            type: "lotus_memory",
            actorId: nextFrog.id,
            evolutionId: lotusResult.evolutionId,
            amount: lotusResult.memoryGain,
            memoryExp: lotusResult.memoryExp,
            memoryLevel: lotusResult.memoryLevel,
            source: "stage_clear",
          });
          pushEvent(context, {
            type: "stage_reward",
            actorId: nextFrog.id,
            stageId: currentStage.id,
            stageNumber: currentStage.stageNumber,
            stageName: currentStage.name,
            regionId: currentStage.regionId,
            isBossStage: currentStage.isBossStage,
            isFirstClear: lotusResult.isFirstClear,
            rewardGold: stageReward.rewardGold,
            rewardExp: stageReward.rewardExp,
            rewardMultiplier: stageReward.rewardMultiplier,
          });

          for (const level of stageExpResult.levelsGained) {
            pushEvent(context, {
              type: "level_up",
              actorId: nextFrog.id,
              level,
            });
          }
        }

        spawnDelayMs = MONSTER_SPAWN_DELAY_MS;
      } else if (updatedTarget.team === "ally") {
        const currentStage = getStageForWave(wave);
        const retryWave = getStageStartWave(wave);
        const lotusResult = recordLotusHeartDefeat(nextFrog, currentStage);

        nextFrog = lotusResult.frog;
        if (lotusResult.memoryGranted) {
          pushEvent(context, {
            type: "lotus_memory",
            actorId: nextFrog.id,
            evolutionId: lotusResult.evolutionId,
            amount: lotusResult.memoryGain,
            memoryExp: lotusResult.memoryExp,
            memoryLevel: lotusResult.memoryLevel,
            source: "defeat",
          });
        }
        defeatState = {
          actorId: updatedTarget.id,
          wave,
          retryWave,
          stageId: currentStage.id,
          evolutionId: lotusResult.evolutionId,
          memoryGranted: lotusResult.memoryGranted,
          memoryGain: lotusResult.memoryGain,
          memoryExp: lotusResult.memoryExp,
          memoryLevel: lotusResult.memoryLevel,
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
  const activeEnemies = actors.filter(
    (actor) => actor.team === "enemy" && !isActorDefeated(actor),
  );
  const monster = activeEnemies[0];

  if (hero && !isActorDefeated(hero) && monster && !defeatState) {
    const heroIndex = actors.findIndex((actor) => actor.id === hero.id);
    const hasPendingHeroHit = pendingHits.some((hit) => hit.attackerId === hero.id);
    const pendingHeroHit = pendingHits.find((hit) => hit.attackerId === hero.id);

    if (!hasPendingHeroHit) {
      const currentStage = getStageForWave(wave);
      const action = decideFrogBattleAction({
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
        frog: nextFrog,
        hero,
        stage: currentStage,
      });
      const target = action.targetId
        ? actors.find(
            (actor) => actor.id === action.targetId && !isActorDefeated(actor),
          )
        : undefined;
      const heroCooldown = cooldowns[hero.id] ?? {
        attackRemainingMs: 0,
        skillRemainingMs: 0,
      };

      if (action.type === "move" && target) {
        actors[heroIndex] = {
          ...moveActorTowardTarget(hero, target, deltaMs, elapsedMs),
          targetId: target.id,
        };
      } else if (action.type === "use_skill" && target) {
        const skill = SKILLS[action.skillId];

        if (skill) {
          const pendingHit = createPendingHit(context, hero, target, skill);

          pendingHits = [...pendingHits, pendingHit];
          cooldowns = {
            ...cooldowns,
            [hero.id]: {
              attackRemainingMs: heroCooldown.attackRemainingMs,
              skillRemainingMs: skill.cooldownMs,
            },
          };
          actors[heroIndex] = {
            ...hero,
            state: "skill",
            direction: target.x >= hero.x ? "right" : "left",
            targetId: target.id,
            renderOffsetY: getHopRenderOffsetY(elapsedMs, "skill"),
          };
          pushEvent(context, {
            type: "ai_decision",
            actorId: hero.id,
            evolutionId: nextFrog.evolutionId,
            action: action.type,
            skillId: skill.id,
            targetId: target.id,
            reason: action.reason,
          });
          pushEvent(context, { type: "state", actorId: hero.id, state: "skill" });
        }
      } else if (action.type === "basic_attack" && target) {
        const pendingHit = createPendingHit(context, hero, target, null);

        pendingHits = [...pendingHits, pendingHit];
        cooldowns = {
          ...cooldowns,
          [hero.id]: {
            attackRemainingMs: hero.attackCooldownMs,
            skillRemainingMs: heroCooldown.skillRemainingMs,
          },
        };
        actors[heroIndex] = {
          ...hero,
          state: "attack",
          direction: target.x >= hero.x ? "right" : "left",
          targetId: target.id,
          renderOffsetY: getHopRenderOffsetY(elapsedMs, "attack"),
        };
        pushEvent(context, { type: "state", actorId: hero.id, state: "attack" });
      } else {
        const idleTarget = target ?? monster;

        actors[heroIndex] = {
          ...hero,
          state: "idle",
          direction: idleTarget.x >= hero.x ? "right" : "left",
          targetId: idleTarget.id,
          renderOffsetY: getHopRenderOffsetY(elapsedMs, "idle"),
        };
      }
    } else {
      const pendingTarget =
        actors.find(
          (actor) =>
            actor.id === pendingHeroHit?.targetId && !isActorDefeated(actor),
        ) ?? monster;
      const pendingState = pendingHeroHit?.skillId ? "skill" : "attack";

      actors[heroIndex] = {
        ...hero,
        state: pendingState,
        direction: pendingTarget.x >= hero.x ? "right" : "left",
        targetId: pendingTarget.id,
        renderOffsetY: getHopRenderOffsetY(elapsedMs, pendingState),
      };
    }
  }

  const activeActors = actors.filter((actor) => !isActorDefeated(actor));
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
