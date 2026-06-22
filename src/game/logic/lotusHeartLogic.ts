import type { FrogCharacter, FrogEvolutionId, LotusHeart } from "../types/frog";

export const LOTUS_DEFEAT_MEMORY_GAIN = 0.05;

const FROG_EVOLUTION_IDS: FrogEvolutionId[] = [
  "base_frog",
  "rain_frog",
  "fire_frog",
  "wood_frog",
];

export interface LotusHeartDefeatResult {
  frog: FrogCharacter;
  memoryGranted: boolean;
  memoryGain: number;
}

function toFiniteMemoryValue(value: unknown): number {
  return typeof value === "number" && Number.isFinite(value) ? Math.max(0, value) : 0;
}

export function createInitialEvolutionMemory(): Record<FrogEvolutionId, number> {
  return {
    base_frog: 0,
    rain_frog: 0,
    fire_frog: 0,
    wood_frog: 0,
  };
}

export function createInitialLotusHeart(): LotusHeart {
  return {
    reviveCount: 0,
    evolutionMemory: createInitialEvolutionMemory(),
    defeatMemoryStageKeys: [],
  };
}

export function normalizeLotusHeart(value: unknown): LotusHeart {
  if (!value || typeof value !== "object") {
    return createInitialLotusHeart();
  }

  const candidate = value as Partial<LotusHeart>;
  const rawMemory =
    candidate.evolutionMemory && typeof candidate.evolutionMemory === "object"
      ? candidate.evolutionMemory
      : {};

  const evolutionMemory = FROG_EVOLUTION_IDS.reduce<Record<FrogEvolutionId, number>>(
    (memory, evolutionId) => {
      memory[evolutionId] = toFiniteMemoryValue(
        (rawMemory as Partial<Record<FrogEvolutionId, number>>)[evolutionId],
      );
      return memory;
    },
    createInitialEvolutionMemory(),
  );

  return {
    reviveCount: toFiniteMemoryValue(candidate.reviveCount),
    evolutionMemory,
    defeatMemoryStageKeys: Array.isArray(candidate.defeatMemoryStageKeys)
      ? candidate.defeatMemoryStageKeys.filter((key): key is string => typeof key === "string")
      : [],
  };
}

export function ensureFrogLotusHeart(frog: FrogCharacter): FrogCharacter {
  return {
    ...frog,
    lotusHeart: normalizeLotusHeart(frog.lotusHeart),
  };
}

export function recordLotusHeartDefeat(
  frog: FrogCharacter,
  stageMemoryKey: string,
): LotusHeartDefeatResult {
  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);
  const wasAlreadyGranted = lotusHeart.defeatMemoryStageKeys.includes(stageMemoryKey);

  if (wasAlreadyGranted) {
    return {
      frog: { ...frog, lotusHeart },
      memoryGranted: false,
      memoryGain: 0,
    };
  }

  const currentMemory = lotusHeart.evolutionMemory[frog.evolutionId] ?? 0;

  return {
    frog: {
      ...frog,
      lotusHeart: {
        ...lotusHeart,
        evolutionMemory: {
          ...lotusHeart.evolutionMemory,
          [frog.evolutionId]: Number((currentMemory + LOTUS_DEFEAT_MEMORY_GAIN).toFixed(2)),
        },
        defeatMemoryStageKeys: [...lotusHeart.defeatMemoryStageKeys, stageMemoryKey],
      },
    },
    memoryGranted: true,
    memoryGain: LOTUS_DEFEAT_MEMORY_GAIN,
  };
}

export function reviveWithLotusHeart(frog: FrogCharacter): FrogCharacter {
  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);

  return {
    ...frog,
    lotusHeart: {
      ...lotusHeart,
      reviveCount: lotusHeart.reviveCount + 1,
    },
  };
}
