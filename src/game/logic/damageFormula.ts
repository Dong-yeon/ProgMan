import type { BattleActor } from "../types/actor";

export function calculateBasicAttackDamage(
  attacker: BattleActor,
  defender: BattleActor,
  damageMultiplier = 1,
  damageReduction = 0,
): number {
  const rawDamage = attacker.attack * damageMultiplier - defender.defense * 0.55;
  const reducedDamage = rawDamage * Math.max(0, 1 - damageReduction);
  return Math.max(1, Math.round(reducedDamage));
}
