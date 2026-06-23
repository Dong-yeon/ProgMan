import type { FrogCharacter } from "../types/frog";

export function getExpToNextLevel(level: number): number {
  return Math.round(34 + level * 10 + Math.pow(level, 1.28) * 4);
}

export interface FrogExpResult {
  frog: FrogCharacter;
  levelsGained: number[];
}

export function addExperienceToFrog(
  frog: FrogCharacter,
  amount: number,
): FrogExpResult {
  let nextFrog = { ...frog, exp: frog.exp + amount };
  const levelsGained: number[] = [];

  while (nextFrog.exp >= getExpToNextLevel(nextFrog.level)) {
    nextFrog = {
      ...nextFrog,
      exp: nextFrog.exp - getExpToNextLevel(nextFrog.level),
      level: nextFrog.level + 1,
      baseHp: nextFrog.baseHp + 9,
      baseAttack: nextFrog.baseAttack + 3,
      baseDefense: nextFrog.baseDefense + 1,
    };
    levelsGained.push(nextFrog.level);
  }

  return { frog: nextFrog, levelsGained };
}
