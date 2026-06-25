import { FROG_EVOLUTIONS } from "../data/frogEvolutions";
import type {
  EvolutionMemory,
  FrogCharacter,
  FrogEvolutionId,
  LotusHeart,
} from "../types/frog";
import type { StageDefinition } from "../types/stage";
import { getEvolutionAffinity } from "./recommendationLogic";

export const LOTUS_MEMORY_EXP_PER_LEVEL = 10;
export const LOTUS_MEMORY_MAX_LEVEL = 5;
export const LOTUS_MEMORY_MAX_MULTIPLIER = 1.15;
export const LOTUS_FIRST_CLEAR_MEMORY_GAIN = 10;
export const LOTUS_REPEAT_CLEAR_MEMORY_GAIN = 4;
export const LOTUS_RECOMMENDED_CLEAR_MEMORY_GAIN = 3;
export const LOTUS_BOSS_RECOMMENDED_CLEAR_MEMORY_GAIN = 5;
export const LOTUS_BOSS_CLEAR_MEMORY_GAIN = 2;
export const LOTUS_DEFEAT_MEMORY_GAIN = 1;
export const LOTUS_DEVOLUTION_MEMORY_GAIN = 3;
export const DEVOLUTION_MIN_LEVEL = 15;
export const DEVOLUTION_TARGET_LEVEL = 10;

const FROG_EVOLUTION_IDS: FrogEvolutionId[] = [
  "base_frog",
  "rain_frog",
  "fire_frog",
  "wood_frog",
];

export interface LotusMemoryResult {
  frog: FrogCharacter;
  evolutionId: FrogEvolutionId;
  memoryGain: number;
  memoryExp: number;
  memoryLevel: number;
  memoryLevelBefore: number;
}

export interface LotusHeartDefeatResult extends LotusMemoryResult {
  memoryGranted: boolean;
  claimKey: string;
}

export interface LotusHeartClearResult extends LotusMemoryResult {
  isFirstClear: boolean;
  recommendedBonus: number;
  bossBonus: number;
  stageId: string;
}

export interface LotusHeartDevolutionResult extends LotusMemoryResult {
  canDevolve: boolean;
}

function toFiniteNumber(value: unknown): number {
  return typeof value === "number" && Number.isFinite(value) ? Math.max(0, value) : 0;
}

function toMemoryExp(value: unknown, isLegacyMemory: boolean): number {
  const safeValue = toFiniteNumber(value);

  if (!isLegacyMemory) {
    return Math.floor(safeValue);
  }

  if (safeValue > 0 && safeValue < 1) {
    return Math.max(1, Math.round(safeValue * 20));
  }

  return Math.floor(safeValue);
}

function toStringArray(value: unknown): string[] {
  return Array.isArray(value)
    ? value.filter((key): key is string => typeof key === "string")
    : [];
}

export function createInitialEvolutionMemory(): EvolutionMemory {
  return {
    base_frog: 0,
    rain_frog: 0,
    fire_frog: 0,
    wood_frog: 0,
  };
}

export function calculateMemoryLevel(memoryExp: number): number {
  return Math.min(
    LOTUS_MEMORY_MAX_LEVEL,
    Math.floor(Math.max(0, memoryExp) / LOTUS_MEMORY_EXP_PER_LEVEL),
  );
}

export function getMemoryBonusMultiplier(memoryLevel: number): number {
  return Math.min(
    LOTUS_MEMORY_MAX_MULTIPLIER,
    1 + Math.max(0, memoryLevel) * 0.03,
  );
}

function calculateMemoryLevels(memoryExp: EvolutionMemory): EvolutionMemory {
  return FROG_EVOLUTION_IDS.reduce<EvolutionMemory>((levels, evolutionId) => {
    levels[evolutionId] = calculateMemoryLevel(memoryExp[evolutionId]);
    return levels;
  }, createInitialEvolutionMemory());
}

export function createInitialLotusHeart(): LotusHeart {
  const memoryExp = createInitialEvolutionMemory();

  return {
    reviveCount: 0,
    memoryExp,
    memoryLevel: calculateMemoryLevels(memoryExp),
    defeatMemoryClaimed: [],
    clearMemoryClaimed: [],
  };
}

export function normalizeLotusHeart(value: unknown): LotusHeart {
  if (!value || typeof value !== "object") {
    return createInitialLotusHeart();
  }

  const candidate = value as Partial<
    LotusHeart & {
      evolutionMemory: EvolutionMemory;
      defeatMemoryStageKeys: string[];
    }
  >;
  const hasMemoryExp = Boolean(candidate.memoryExp && typeof candidate.memoryExp === "object");
  const rawMemory =
    hasMemoryExp
      ? candidate.memoryExp
      : candidate.evolutionMemory && typeof candidate.evolutionMemory === "object"
        ? candidate.evolutionMemory
        : {};

  const memoryExp = FROG_EVOLUTION_IDS.reduce<EvolutionMemory>((memory, evolutionId) => {
    memory[evolutionId] = toMemoryExp(
      (rawMemory as Partial<Record<FrogEvolutionId, number>>)[evolutionId],
      !hasMemoryExp,
    );
    return memory;
  }, createInitialEvolutionMemory());

  return {
    reviveCount: Math.floor(toFiniteNumber(candidate.reviveCount)),
    memoryExp,
    memoryLevel: calculateMemoryLevels(memoryExp),
    defeatMemoryClaimed: [
      ...toStringArray(candidate.defeatMemoryClaimed),
      ...toStringArray(candidate.defeatMemoryStageKeys),
    ],
    clearMemoryClaimed: toStringArray(candidate.clearMemoryClaimed),
  };
}

export function ensureFrogLotusHeart(frog: FrogCharacter): FrogCharacter {
  return {
    ...frog,
    lotusHeart: normalizeLotusHeart(frog.lotusHeart),
  };
}

export function addLotusMemory(
  frog: FrogCharacter,
  evolutionId: FrogEvolutionId,
  amount: number,
): LotusMemoryResult {
  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);
  const memoryGain = Math.max(0, Math.floor(amount));
  const currentMemoryExp = lotusHeart.memoryExp[evolutionId] ?? 0;
  const memoryLevelBefore = lotusHeart.memoryLevel[evolutionId] ?? 0;
  const memoryExp = currentMemoryExp + memoryGain;
  const memoryLevel = calculateMemoryLevel(memoryExp);
  const nextMemoryExp = {
    ...lotusHeart.memoryExp,
    [evolutionId]: memoryExp,
  };

  return {
    frog: {
      ...frog,
      lotusHeart: {
        ...lotusHeart,
        memoryExp: nextMemoryExp,
        memoryLevel: {
          ...lotusHeart.memoryLevel,
          [evolutionId]: memoryLevel,
        },
      },
    },
    evolutionId,
    memoryGain,
    memoryExp,
    memoryLevel,
    memoryLevelBefore,
  };
}

export function recordStageClearMemory(
  frog: FrogCharacter,
  stage: StageDefinition,
): LotusHeartClearResult {
  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);
  const isFirstClear = !lotusHeart.clearMemoryClaimed.includes(stage.id);
  const baseGain = isFirstClear
    ? LOTUS_FIRST_CLEAR_MEMORY_GAIN
    : LOTUS_REPEAT_CLEAR_MEMORY_GAIN;
  const affinity = getEvolutionAffinity(frog, stage);
  const recommendedBonus = affinity.isCombatBonusActive
    ? stage.isBossStage
      ? LOTUS_BOSS_RECOMMENDED_CLEAR_MEMORY_GAIN
      : LOTUS_RECOMMENDED_CLEAR_MEMORY_GAIN
    : 0;
  const bossBonus = stage.isBossStage ? LOTUS_BOSS_CLEAR_MEMORY_GAIN : 0;
  const result = addLotusMemory(
    { ...frog, lotusHeart },
    frog.evolutionId,
    baseGain + recommendedBonus + bossBonus,
  );
  const normalizedNextLotusHeart = normalizeLotusHeart(result.frog.lotusHeart);

  return {
    ...result,
    frog: {
      ...result.frog,
      lotusHeart: {
        ...normalizedNextLotusHeart,
        clearMemoryClaimed: isFirstClear
          ? [...normalizedNextLotusHeart.clearMemoryClaimed, stage.id]
          : normalizedNextLotusHeart.clearMemoryClaimed,
      },
    },
    isFirstClear,
    recommendedBonus,
    bossBonus,
    stageId: stage.id,
  };
}

export function recordLotusHeartDefeat(
  frog: FrogCharacter,
  stage: StageDefinition,
): LotusHeartDefeatResult {
  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);
  const claimKey = `${stage.id}:${frog.evolutionId}`;
  const wasAlreadyGranted = lotusHeart.defeatMemoryClaimed.includes(claimKey);

  if (wasAlreadyGranted) {
    return {
      frog: { ...frog, lotusHeart },
      evolutionId: frog.evolutionId,
      memoryGranted: false,
      memoryGain: 0,
      memoryExp: lotusHeart.memoryExp[frog.evolutionId] ?? 0,
      memoryLevel: lotusHeart.memoryLevel[frog.evolutionId] ?? 0,
      memoryLevelBefore: lotusHeart.memoryLevel[frog.evolutionId] ?? 0,
      claimKey,
    };
  }

  const result = addLotusMemory(
    { ...frog, lotusHeart },
    frog.evolutionId,
    LOTUS_DEFEAT_MEMORY_GAIN,
  );
  const normalizedNextLotusHeart = normalizeLotusHeart(result.frog.lotusHeart);

  return {
    ...result,
    frog: {
      ...result.frog,
      lotusHeart: {
        ...normalizedNextLotusHeart,
        defeatMemoryClaimed: [...normalizedNextLotusHeart.defeatMemoryClaimed, claimKey],
      },
    },
    memoryGranted: true,
    claimKey,
  };
}

export function canFrogDevolve(frog: FrogCharacter): boolean {
  return frog.evolutionId !== "base_frog" && frog.level >= DEVOLUTION_MIN_LEVEL;
}

export function devolveFrog(frog: FrogCharacter): LotusHeartDevolutionResult {
  if (!canFrogDevolve(frog)) {
    const lotusHeart = normalizeLotusHeart(frog.lotusHeart);

    return {
      frog: { ...frog, lotusHeart },
      evolutionId: frog.evolutionId,
      canDevolve: false,
      memoryGain: 0,
      memoryExp: lotusHeart.memoryExp[frog.evolutionId] ?? 0,
      memoryLevel: lotusHeart.memoryLevel[frog.evolutionId] ?? 0,
      memoryLevelBefore: lotusHeart.memoryLevel[frog.evolutionId] ?? 0,
    };
  }

  const previousEvolutionId = frog.evolutionId;
  const result = addLotusMemory(frog, previousEvolutionId, LOTUS_DEVOLUTION_MEMORY_GAIN);
  const baseEvolution = FROG_EVOLUTIONS.base_frog;

  return {
    ...result,
    frog: {
      ...result.frog,
      evolutionId: "base_frog",
      level: DEVOLUTION_TARGET_LEVEL,
      exp: 0,
      skillIds: [...baseEvolution.skillIds],
    },
    evolutionId: previousEvolutionId,
    canDevolve: true,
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
