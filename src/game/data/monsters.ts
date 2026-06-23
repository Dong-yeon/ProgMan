import { getBossDefinition } from "./bosses";
import type { MonsterDefinition } from "../types/monster";
import type { StageDefinition } from "../types/stage";

export const TRAINING_MONSTER: MonsterDefinition = {
  id: "leaf_dummy",
  name: "잎새 말랑이",
  hp: 70,
  attack: 12,
  defense: 2,
  moveSpeed: 18,
  attackRange: 92,
  expReward: 34,
};

const MONSTERS: Record<string, MonsterDefinition> = {
  leaf_dummy: TRAINING_MONSTER,
};

function getBaseMonster(stage?: StageDefinition): MonsterDefinition {
  const monsterId = stage?.monsterIds[0] ?? TRAINING_MONSTER.id;

  return MONSTERS[monsterId] ?? TRAINING_MONSTER;
}

export function createMonsterForWave(
  wave: number,
  stage?: StageDefinition,
): MonsterDefinition {
  const scale = 1 + Math.max(0, wave - 1) * 0.14;
  const baseMonster = getBaseMonster(stage);
  const hpMultiplier = stage?.monsterHpMultiplier ?? 1;
  const attackMultiplier = stage?.monsterAttackMultiplier ?? 1;
  const boss = stage?.isBossStage ? getBossDefinition(stage.bossId) : null;

  if (boss) {
    return {
      ...baseMonster,
      id: `${boss.id}_${wave}`,
      name: boss.name,
      description: boss.description,
      element: boss.element,
      recommendedEvolutionId: boss.recommendedEvolutionId,
      hp: Math.round(baseMonster.hp * scale * hpMultiplier * boss.hpMultiplier),
      attack: Math.round(
        baseMonster.attack *
          (1 + Math.max(0, wave - 1) * 0.1) *
          attackMultiplier *
          boss.attackMultiplier,
      ),
      defense: Math.round(baseMonster.defense * (1 + wave * 0.04) * boss.defenseMultiplier),
      attackCooldownMs: boss.bossAttackCooldownMs,
      expReward: Math.round(baseMonster.expReward * (1 + wave * 0.08) * 1.2),
      isBoss: true,
      bossId: boss.id,
      spriteSheetId: boss.spriteSheetId,
    };
  }

  return {
    ...baseMonster,
    id: `${baseMonster.id}_${wave}`,
    name: wave % 3 === 0 ? "버섯 말랑이" : baseMonster.name,
    hp: Math.round(baseMonster.hp * scale * hpMultiplier),
    attack: Math.round(
      baseMonster.attack * (1 + Math.max(0, wave - 1) * 0.1) * attackMultiplier,
    ),
    defense: Math.round(baseMonster.defense * (1 + wave * 0.04)),
    expReward: Math.round(baseMonster.expReward * (1 + wave * 0.08)),
  };
}
