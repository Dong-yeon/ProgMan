import { FROG_EVOLUTIONS } from "../data/frogEvolutions";
import type { BattleState } from "../types/battle";
import type {
  FrogCharacter,
  FrogEvolution,
  FrogEvolutionId,
  ResolvedFrogStats,
} from "../types/frog";
import type { StageDefinition } from "../types/stage";
import { applyStageBonusToStats } from "./stageLogic";

export function getFrogEvolution(id: FrogEvolutionId): FrogEvolution {
  return FROG_EVOLUTIONS[id];
}

export function resolveFrogStats(
  frog: FrogCharacter,
  stage?: StageDefinition,
): ResolvedFrogStats {
  const evolution = getFrogEvolution(frog.evolutionId);
  const levelHpBonus = frog.level * 6;
  const levelAttackBonus = Math.floor(frog.level * 1.7);
  const levelDefenseBonus = Math.floor(frog.level * 0.8);

  const stats = {
    name: evolution.name,
    element: evolution.element,
    maxHp: Math.round((frog.baseHp + levelHpBonus) * evolution.hpMultiplier),
    attack: Math.round((frog.baseAttack + levelAttackBonus) * evolution.attackMultiplier),
    defense: Math.round((frog.baseDefense + levelDefenseBonus) * evolution.defenseMultiplier),
    skillIds: [...new Set([...frog.skillIds, ...evolution.skillIds])],
  };

  return stage ? applyStageBonusToStats(stats, frog, stage) : stats;
}

export function canFrogEvolve(frog: FrogCharacter): boolean {
  return frog.level >= 10 && frog.evolutionId === "base_frog";
}

export function evolveFrog(
  frog: FrogCharacter,
  evolutionId: FrogEvolutionId,
): FrogCharacter {
  const evolution = getFrogEvolution(evolutionId);

  return {
    ...frog,
    evolutionId,
    skillIds: [...new Set([...frog.skillIds, ...evolution.skillIds])],
  };
}

export function syncFrogActorStats(
  battleState: BattleState,
  frog: FrogCharacter,
  stage?: StageDefinition,
): BattleState {
  const stats = resolveFrogStats(frog, stage);

  return {
    ...battleState,
    actors: battleState.actors.map((actor) => {
      if (actor.id !== frog.id) {
        return actor;
      }

      const hpRatio = actor.maxHp > 0 ? actor.hp / actor.maxHp : 1;

      return {
        ...actor,
        name: stats.name,
        maxHp: stats.maxHp,
        hp: actor.state === "dead" ? 0 : Math.max(1, Math.round(stats.maxHp * hpRatio)),
        attack: stats.attack,
        defense: stats.defense,
        skillIds: stats.skillIds,
      };
    }),
  };
}
