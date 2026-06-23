import { createMonsterActor } from "../logic/battleEngine";
import { resolveFrogStats, syncFrogActorStats } from "../logic/frogEvolutionLogic";
import { getStageForWave } from "../logic/stageLogic";
import type { AggregatedCompanionBonuses } from "../companions/companionTypes";
import type { BattleActor } from "../types/actor";
import type { BattleState } from "../types/battle";
import type { FrogCharacter } from "../types/frog";
import type { StageDefinition } from "../types/stage";

export function createFrogBattleActor(
  frog: FrogCharacter,
  stage?: StageDefinition,
  companionBonuses?: AggregatedCompanionBonuses,
): BattleActor {
  const stats = resolveFrogStats(frog, stage, companionBonuses);

  return {
    id: frog.id,
    name: stats.name,
    team: "ally",
    role: "hero",
    x: 110,
    y: 0,
    baseY: 230,
    hp: stats.maxHp,
    maxHp: stats.maxHp,
    attack: stats.attack,
    defense: stats.defense,
    skillDamageMultiplier: stats.skillDamageMultiplier,
    damageReduction: stats.damageReduction,
    moveSpeed: 110,
    attackRange: 82,
    state: "idle",
    direction: "right",
    targetId: "monster-1",
    attackCooldownMs: 820,
    skillCooldownMs: 3200,
    renderOffsetY: 0,
    skillIds: stats.skillIds,
  };
}

export function createInitialBattleState(frog: FrogCharacter): BattleState {
  const hero = createFrogBattleActor(frog, getStageForWave(1));
  const monster = createMonsterActor(1);

  return {
    actors: [hero, monster],
    cooldowns: {
      [hero.id]: { attackRemainingMs: 0, skillRemainingMs: 0 },
      [monster.id]: { attackRemainingMs: 0, skillRemainingMs: 0 },
    },
    guards: {},
    pendingHits: [],
    events: [],
    elapsedMs: 0,
    wave: 1,
    nextEventId: 1,
    spawnDelayMs: 0,
    defeatState: null,
  };
}

export function createBattleStateForWave(
  frog: FrogCharacter,
  wave: number,
  companionBonuses?: AggregatedCompanionBonuses,
): BattleState {
  const safeWave = Math.max(1, Math.floor(wave));
  const stage = getStageForWave(safeWave);
  const hero = createFrogBattleActor(frog, stage, companionBonuses);
  const monster = createMonsterActor(safeWave);

  return {
    actors: [hero, monster],
    cooldowns: {
      [hero.id]: { attackRemainingMs: 0, skillRemainingMs: 0 },
      [monster.id]: { attackRemainingMs: 0, skillRemainingMs: 0 },
    },
    guards: {},
    pendingHits: [],
    events: [],
    elapsedMs: 0,
    wave: safeWave,
    nextEventId: 1,
    spawnDelayMs: 0,
    defeatState: null,
  };
}

export function syncBattleStateWithFrog(
  battleState: BattleState,
  frog: FrogCharacter,
  stage?: StageDefinition,
  companionBonuses?: AggregatedCompanionBonuses,
): BattleState {
  return syncFrogActorStats(battleState, frog, stage, companionBonuses);
}
