import { isActorDefeated, type BattleActor } from "../types/actor";
import type { FrogDecisionContext, FrogAiProfile, TargetPriority } from "./frogAiTypes";

function getDistance(a: BattleActor, b: BattleActor): number {
  return Math.abs(a.x - b.x);
}

function selectByLowestHp(enemies: BattleActor[]): BattleActor | null {
  return enemies.reduce<BattleActor | null>((best, enemy) => {
    if (!best || enemy.hp < best.hp) {
      return enemy;
    }

    return best;
  }, null);
}

function selectByHighestHp(enemies: BattleActor[]): BattleActor | null {
  return enemies.reduce<BattleActor | null>((best, enemy) => {
    if (!best || enemy.hp > best.hp) {
      return enemy;
    }

    return best;
  }, null);
}

function selectByHighestAttack(enemies: BattleActor[]): BattleActor | null {
  return enemies.reduce<BattleActor | null>((best, enemy) => {
    if (!best || enemy.attack > best.attack) {
      return enemy;
    }

    return best;
  }, null);
}

function selectNearest(hero: BattleActor, enemies: BattleActor[]): BattleActor | null {
  return enemies.reduce<BattleActor | null>((best, enemy) => {
    if (!best || getDistance(hero, enemy) < getDistance(hero, best)) {
      return enemy;
    }

    return best;
  }, null);
}

function selectSwarmCenter(enemies: BattleActor[]): BattleActor | null {
  if (enemies.length === 0) {
    return null;
  }

  const centerX = enemies.reduce((total, enemy) => total + enemy.x, 0) / enemies.length;

  return enemies.reduce<BattleActor | null>((best, enemy) => {
    if (!best || Math.abs(enemy.x - centerX) < Math.abs(best.x - centerX)) {
      return enemy;
    }

    return best;
  }, null);
}

function selectByPriority(
  context: FrogDecisionContext,
  enemies: BattleActor[],
  priority: TargetPriority,
): BattleActor | null {
  if (priority === "nearest") {
    return selectNearest(context.hero, enemies);
  }

  if (priority === "lowest_hp") {
    return selectByLowestHp(enemies);
  }

  if (priority === "highest_hp") {
    return selectByHighestHp(enemies);
  }

  if (priority === "highest_attack") {
    return selectByHighestAttack(enemies);
  }

  if (priority === "boss_first") {
    return context.stage.type === "boss" ? selectByHighestHp(enemies) : null;
  }

  if (priority === "swarm_center") {
    return context.stage.type === "swarm" ? selectSwarmCenter(enemies) : null;
  }

  return null;
}

export function getActiveEnemies(context: FrogDecisionContext): BattleActor[] {
  return context.battleState.actors.filter(
    (actor) => actor.team === "enemy" && !isActorDefeated(actor),
  );
}

export function selectTarget(
  context: FrogDecisionContext,
  profile: FrogAiProfile,
): BattleActor | null {
  const enemies = getActiveEnemies(context);

  for (const priority of profile.targetPriorities) {
    const target = selectByPriority(context, enemies, priority);

    if (target) {
      return target;
    }
  }

  return selectNearest(context.hero, enemies);
}
