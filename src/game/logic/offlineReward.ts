import { createMonsterForWave } from "../data/monsters";
import { addExperienceToFrog } from "./growthFormula";
import type { FrogCharacter } from "../types/frog";
import { MAX_OFFLINE_REWARD_MS } from "../offline/offlineRewardConfig";

interface LegacyOfflineRewardSummary {
  elapsedMs: number;
  cappedMs: number;
  expGained: number;
  levelsGained: number[];
}

export function calculateOfflineExpReward(wave: number, cappedMs: number): number {
  const safeWave = Math.max(1, Math.floor(wave));
  const monster = createMonsterForWave(safeWave);
  const expPerMinute = Math.max(8, Math.round(monster.expReward * (0.65 + safeWave * 0.025)));

  return Math.floor((cappedMs / 60000) * expPerMinute);
}

export function applyOfflineReward(
  frog: FrogCharacter,
  wave: number,
  savedAtMs: number,
  nowMs: number,
): { frog: FrogCharacter; reward: LegacyOfflineRewardSummary | null } {
  const elapsedMs = Math.max(0, nowMs - savedAtMs);
  const cappedMs = Math.min(elapsedMs, MAX_OFFLINE_REWARD_MS);
  const expGained = calculateOfflineExpReward(wave, cappedMs);

  if (expGained <= 0) {
    return { frog, reward: null };
  }

  const result = addExperienceToFrog(frog, expGained);

  return {
    frog: result.frog,
    reward: {
      elapsedMs,
      cappedMs,
      expGained,
      levelsGained: result.levelsGained,
    },
  };
}
