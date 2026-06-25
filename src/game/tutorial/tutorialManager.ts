import type { GameMode } from "../types/game";
import {
  getTutorialStepDefinition,
  isTutorialStepId,
} from "./tutorialDefinitions";
import type {
  TutorialContext,
  TutorialSaveData,
  TutorialSignal,
  TutorialStepDefinition,
  TutorialStepId,
} from "./tutorialTypes";

function uniqueStepIds(values: unknown): TutorialStepId[] {
  if (!Array.isArray(values)) {
    return [];
  }

  return Array.from(new Set(values.filter(isTutorialStepId)));
}

export function createDefaultTutorialSaveData(mode: GameMode): TutorialSaveData {
  return {
    completedStepIds: [],
    dismissedStepIds: [],
    disabled: mode === "test",
  };
}

export function sanitizeTutorialSaveData(
  value: unknown,
  mode: GameMode,
): TutorialSaveData {
  if (!value || typeof value !== "object" || Array.isArray(value)) {
    return createDefaultTutorialSaveData(mode);
  }

  const source = value as Partial<TutorialSaveData>;

  return {
    completedStepIds: uniqueStepIds(source.completedStepIds),
    dismissedStepIds: uniqueStepIds(source.dismissedStepIds),
    disabled: typeof source.disabled === "boolean"
      ? source.disabled
      : mode === "test",
  };
}

function hasSeenStep(state: TutorialSaveData, stepId: TutorialStepId): boolean {
  return (
    state.completedStepIds.includes(stepId) ||
    state.dismissedStepIds.includes(stepId)
  );
}

function getStepIdForSignal(
  signal: TutorialSignal,
  context: TutorialContext,
): TutorialStepId | null {
  if (signal.type === "game_start" || signal.type === "battle_started") {
    return context.wave === 1 && context.frogLevel === 1 ? "first_battle" : null;
  }

  if (signal.type === "level_up") {
    return signal.level >= 10 ? "evolution_available" : "first_level_up";
  }

  if (signal.type === "evolution_available") {
    return context.showEvolution ? "evolution_available" : null;
  }

  if (signal.type === "evolution_changed") {
    return signal.evolutionId !== "base_frog" ? "first_evolution" : null;
  }

  if (signal.type === "recommended_mismatch") {
    return context.frogEvolutionId !== "base_frog" &&
      !context.isStageBonusActive &&
      !context.isRecommendationGuideOnly
      ? "recommended_evolution"
      : null;
  }

  if (signal.type === "defeat") {
    return "first_defeat";
  }

  if (signal.type === "lotus_memory") {
    return signal.amount > 0 ? "lotus_heart_memory" : null;
  }

  if (signal.type === "devolution_available") {
    return context.showDevolution ? "first_devolution" : null;
  }

  if (signal.type === "boss_enter") {
    return context.stage.isBossStage ? "first_boss" : null;
  }

  if (signal.type === "boss_clear") {
    return "first_boss_clear";
  }

  if (signal.type === "companion_unlocked") {
    return "first_companion_unlock";
  }

  if (signal.type === "offline_reward_available") {
    return context.hasPendingOfflineReward ? "first_offline_reward" : null;
  }

  return null;
}

export function selectTutorialStep(
  state: TutorialSaveData,
  signals: TutorialSignal[],
  context: TutorialContext,
): TutorialStepDefinition | null {
  if (state.disabled || signals.length === 0) {
    return null;
  }

  const candidates = signals
    .map((signal) => getStepIdForSignal(signal, context))
    .filter((stepId): stepId is TutorialStepId => Boolean(stepId))
    .filter((stepId) => !hasSeenStep(state, stepId))
    .map(getTutorialStepDefinition)
    .filter((step): step is TutorialStepDefinition => Boolean(step));

  if (candidates.length === 0) {
    return null;
  }

  return [...candidates].sort((a, b) => b.priority - a.priority)[0];
}

export function completeTutorialStep(
  state: TutorialSaveData,
  stepId: TutorialStepId,
): TutorialSaveData {
  return {
    ...state,
    completedStepIds: Array.from(new Set([...state.completedStepIds, stepId])),
  };
}

export function dismissTutorialStep(
  state: TutorialSaveData,
  stepId: TutorialStepId,
): TutorialSaveData {
  return {
    ...state,
    dismissedStepIds: Array.from(new Set([...state.dismissedStepIds, stepId])),
  };
}

export function setTutorialDisabled(
  state: TutorialSaveData,
  disabled: boolean,
): TutorialSaveData {
  return {
    ...state,
    disabled,
  };
}

export function resetTutorialProgress(
  state: TutorialSaveData,
  mode: GameMode,
): TutorialSaveData {
  return {
    ...createDefaultTutorialSaveData(mode),
    disabled: state.disabled,
  };
}
