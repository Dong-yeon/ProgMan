import type { MonsterDefinition } from "../types/monster";

export const TRAINING_MONSTER: MonsterDefinition = {
  id: "leaf_dummy",
  name: "풀잎 말랑이",
  hp: 70,
  attack: 12,
  defense: 2,
  moveSpeed: 18,
  attackRange: 92,
  expReward: 34,
};

export function createMonsterForWave(wave: number): MonsterDefinition {
  const scale = 1 + Math.max(0, wave - 1) * 0.14;

  return {
    ...TRAINING_MONSTER,
    id: `${TRAINING_MONSTER.id}_${wave}`,
    name: wave % 3 === 0 ? "버섯 말랑이" : TRAINING_MONSTER.name,
    hp: Math.round(TRAINING_MONSTER.hp * scale),
    attack: Math.round(TRAINING_MONSTER.attack * (1 + Math.max(0, wave - 1) * 0.1)),
    defense: Math.round(TRAINING_MONSTER.defense * (1 + wave * 0.04)),
    expReward: Math.round(TRAINING_MONSTER.expReward * (1 + wave * 0.08)),
  };
}
