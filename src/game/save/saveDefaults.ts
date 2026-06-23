import { createInitialFrogCharacter } from "../data/frogInitialState";
import {
  createDefaultCompanionSaveData,
  sanitizeCompanionSaveData,
} from "../companions/companionEquipLogic";
import type { CompanionSaveData } from "../companions/companionTypes";
import {
  calculateMemoryLevel,
  createInitialEvolutionMemory,
  normalizeLotusHeart,
} from "../logic/lotusHeartLogic";
import {
  getKnownClearedStageIds,
  getPlayableWaveForProgress,
} from "../logic/regionLogic";
import {
  createDefaultTutorialSaveData,
  sanitizeTutorialSaveData,
} from "../tutorial/tutorialManager";
import type { TutorialSaveData } from "../tutorial/tutorialTypes";
import { getStageForWave } from "../logic/stageLogic";
import type { OfflineRewardSaveData } from "../offline/offlineRewardTypes";
import type { FrogCharacter, FrogEvolutionId, LotusHeart } from "../types/frog";
import type { GameMode } from "../types/game";
import {
  SAVE_DATA_VERSION,
  type CurrencySaveData,
  type FrogSaveData,
  type LotusHeartSaveData,
  type ProgManSaveData,
  type ProgressSaveData,
} from "./saveTypes";

const FROG_EVOLUTION_IDS: FrogEvolutionId[] = [
  "base_frog",
  "rain_frog",
  "fire_frog",
  "wood_frog",
];

interface CreateSaveOptions {
  createdAtMs?: number;
  updatedAtMs?: number;
  savedAtMs?: number;
  gold?: number;
  offlineReward?: OfflineRewardSaveData;
  stageClearCounts?: Record<string, number>;
  companions?: CompanionSaveData;
  tutorial?: TutorialSaveData;
}

function toSafeWave(wave: number): number {
  return Math.max(1, Math.floor(Number.isFinite(wave) ? wave : 1));
}

function createStageClearCounts(
  clearedStageIds: string[],
  existingCounts: Record<string, number> = {},
): Record<string, number> {
  return clearedStageIds.reduce<Record<string, number>>((counts, stageId) => {
    counts[stageId] = Math.max(1, Math.floor(existingCounts[stageId] ?? 1));
    return counts;
  }, {});
}

export function createFrogSaveData(frog: FrogCharacter): FrogSaveData {
  return {
    id: frog.id,
    baseName: frog.baseName,
    level: Math.max(1, Math.floor(frog.level)),
    exp: Math.max(0, Math.floor(frog.exp)),
    evolutionId: frog.evolutionId,
    baseHp: Math.max(1, Math.floor(frog.baseHp)),
    baseAttack: Math.max(1, Math.floor(frog.baseAttack)),
    baseDefense: Math.max(0, Math.floor(frog.baseDefense)),
    skillIds: frog.skillIds.filter((skillId): skillId is string => typeof skillId === "string"),
  };
}

export function createLotusHeartSaveData(lotusHeart: LotusHeart): LotusHeartSaveData {
  const normalized = normalizeLotusHeart(lotusHeart);
  const memoryExp = FROG_EVOLUTION_IDS.reduce<Record<FrogEvolutionId, number>>(
    (memory, evolutionId) => {
      memory[evolutionId] = Math.max(0, Math.floor(normalized.memoryExp[evolutionId] ?? 0));
      return memory;
    },
    createInitialEvolutionMemory(),
  );
  const memoryLevel = FROG_EVOLUTION_IDS.reduce<Record<FrogEvolutionId, number>>(
    (levels, evolutionId) => {
      levels[evolutionId] = calculateMemoryLevel(memoryExp[evolutionId]);
      return levels;
    },
    createInitialEvolutionMemory(),
  );

  return {
    reviveCount: Math.max(0, Math.floor(normalized.reviveCount)),
    memoryExp,
    memoryLevel,
    defeatMemoryClaimed: [...normalized.defeatMemoryClaimed],
    clearMemoryClaimed: getKnownClearedStageIds(normalized.clearMemoryClaimed),
  };
}

export function createProgressSaveData(
  wave: number,
  lotusHeart: LotusHeart,
  stageClearCounts?: Record<string, number>,
): ProgressSaveData {
  const clearedStageIds = getKnownClearedStageIds(
    normalizeLotusHeart(lotusHeart).clearMemoryClaimed,
  );
  const safeWave = getPlayableWaveForProgress(toSafeWave(wave), clearedStageIds);
  const stage = getStageForWave(safeWave);

  return {
    wave: safeWave,
    currentStageId: stage.id,
    clearedStageIds,
    stageClearCounts: createStageClearCounts(clearedStageIds, stageClearCounts),
  };
}

export function createCurrencySaveData(gold = 0): CurrencySaveData {
  return {
    gold: Math.max(0, Math.floor(Number.isFinite(gold) ? gold : 0)),
  };
}

export function createOfflineRewardSaveData(
  lastOfflineRewardAtMs = Date.now(),
): OfflineRewardSaveData {
  return {
    lastOfflineRewardAtMs: Math.max(
      0,
      Math.floor(Number.isFinite(lastOfflineRewardAtMs) ? lastOfflineRewardAtMs : 0),
    ),
  };
}

export function createCompanionSaveData(
  companions: CompanionSaveData | null | undefined,
): CompanionSaveData {
  return sanitizeCompanionSaveData(companions ?? createDefaultCompanionSaveData());
}

export function createTutorialSaveData(
  mode: GameMode,
  tutorial: TutorialSaveData | null | undefined,
): TutorialSaveData {
  return sanitizeTutorialSaveData(
    tutorial ?? createDefaultTutorialSaveData(mode),
    mode,
  );
}

export function createFrogFromSaveData(
  frog: FrogSaveData,
  lotusHeart: LotusHeartSaveData,
): FrogCharacter {
  return {
    id: frog.id,
    baseName: frog.baseName,
    level: frog.level,
    exp: frog.exp,
    evolutionId: frog.evolutionId,
    lotusHeart: normalizeLotusHeart(lotusHeart),
    baseHp: frog.baseHp,
    baseAttack: frog.baseAttack,
    baseDefense: frog.baseDefense,
    skillIds: [...frog.skillIds],
  };
}

export function createSaveData(
  mode: GameMode,
  frog: FrogCharacter,
  wave: number,
  options: CreateSaveOptions = {},
): ProgManSaveData {
  const nowMs = options.savedAtMs ?? Date.now();
  const lotusHeart = createLotusHeartSaveData(frog.lotusHeart);

  return {
    version: SAVE_DATA_VERSION,
    mode,
    createdAtMs: options.createdAtMs ?? nowMs,
    updatedAtMs: options.updatedAtMs ?? nowMs,
    savedAtMs: nowMs,
    frog: createFrogSaveData({ ...frog, lotusHeart: normalizeLotusHeart(lotusHeart) }),
    lotusHeart,
    progress: createProgressSaveData(wave, lotusHeart, options.stageClearCounts),
    currencies: createCurrencySaveData(options.gold),
    offlineReward: createOfflineRewardSaveData(
      options.offlineReward?.lastOfflineRewardAtMs ?? nowMs,
    ),
    companions: createCompanionSaveData(options.companions),
    tutorial: createTutorialSaveData(mode, options.tutorial),
  };
}

export function createDefaultSaveData(
  mode: GameMode = "normal",
  nowMs = Date.now(),
): ProgManSaveData {
  const frog = createInitialFrogCharacter(mode);

  return createSaveData(mode, frog, 1, {
    createdAtMs: nowMs,
    updatedAtMs: nowMs,
    savedAtMs: nowMs,
  });
}
