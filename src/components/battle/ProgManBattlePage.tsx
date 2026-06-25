import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { EVOLUTION_CHOICES, FROG_EVOLUTIONS } from "../../game/data/frogEvolutions";
import { SKILLS } from "../../game/data/skills";
import {
  calculateCompanionBonuses,
  getCompanionBonusSummary,
} from "../../game/companions/companionBonusCalculator";
import {
  getCompanionDefinition,
} from "../../game/companions/companionDefinitions";
import {
  equipCompanion,
  unequipCompanion,
} from "../../game/companions/companionEquipLogic";
import { refreshCompanionUnlocks } from "../../game/companions/companionUnlockLogic";
import type {
  CompanionId,
  CompanionSaveData,
} from "../../game/companions/companionTypes";
import {
  createCombatFeedbackEvents,
  createReviveFeedbackEvent,
  getDamageTextVariantForBattleEvent,
} from "../../game/feedback/combatFeedbackMapper";
import type {
  CombatFeedbackEvent,
  DamageTextVariant,
} from "../../game/feedback/combatFeedbackTypes";
import { advanceBattle } from "../../game/logic/battleEngine";
import { addGold } from "../../game/logic/currencyLogic";
import {
  canFrogEvolve,
  getFrogEvolution,
  resolveFrogStats,
} from "../../game/logic/frogEvolutionLogic";
import { getExpToNextLevel } from "../../game/logic/growthFormula";
import {
  canFrogDevolve,
  devolveFrog,
  reviveWithLotusHeart,
} from "../../game/logic/lotusHeartLogic";
import { claimOfflineReward } from "../../game/offline/offlineRewardManager";
import {
  getKnownClearedStageIds,
  getRegionForStage,
} from "../../game/logic/regionLogic";
import {
  getEvolutionAffinity,
  getStageRecommendationContext,
} from "../../game/logic/recommendationLogic";
import { getStageForWave } from "../../game/logic/stageLogic";
import { SAVE_DATA_VERSION } from "../../game/save/saveTypes";
import { getTutorialStepDefinition } from "../../game/tutorial/tutorialDefinitions";
import {
  completeTutorialStep,
  dismissTutorialStep,
  resetTutorialProgress,
  selectTutorialStep,
  setTutorialDisabled,
} from "../../game/tutorial/tutorialManager";
import { createTutorialContext } from "../../game/tutorial/tutorialSelectors";
import type {
  TutorialSaveData,
  TutorialSignal,
  TutorialStepId,
} from "../../game/tutorial/tutorialTypes";
import {
  createBattleStateForWave,
  syncBattleStateWithFrog,
} from "../../game/state/battleStore";
import { selectFrogEvolution } from "../../game/state/frogStore";
import {
  getSaveKey,
  loadActiveOrCreate,
  loadModeOrCreate,
  resetModeSave,
  saveProgManGame,
  type LoadProgManSaveResult,
} from "../../game/save/saveManager";
import type { BattleState } from "../../game/types/battle";
import type {
  BattleAiDecisionEvent,
  BattleDamageEvent,
  BattleHealEvent,
  BattleLevelUpEvent,
  BattleLotusMemoryEvent,
  BattleStageClearEvent,
  BattleStageRewardEvent,
} from "../../game/types/events";
import type { FrogCharacter, FrogEvolutionId } from "../../game/types/frog";
import type { GameMode } from "../../game/types/game";
import type {
  CurrencySaveData,
  OfflineRewardResult,
  OfflineRewardSaveData,
} from "../../game/types/save";
import { FrogEvolutionPanel } from "../frog/FrogEvolutionPanel";
import { FrogStatusPanel } from "../frog/FrogStatusPanel";
import { LotusHeartPanel } from "../frog/LotusHeartPanel";
import { SaveDebugPanel } from "../save/SaveDebugPanel";
import { ArtReviewPanel } from "../art/ArtReviewPanel";
import { CompanionPanel } from "../companions/CompanionPanel";
import { CoachMessage } from "../tutorial/CoachMessage";
import { HelpPanel } from "../tutorial/HelpPanel";
import { BattleField } from "./BattleField";
import { BattleHud } from "./BattleHud";
import { BattleLogPanel, type BattleLogEntry } from "./BattleLogPanel";
import { DefeatOverlay } from "./DefeatOverlay";
import { GameControls } from "./GameControls";
import { OfflineRewardNotice } from "./OfflineRewardNotice";
import { RegionPanel } from "./RegionPanel";
import { StagePanel } from "./StagePanel";

export interface DamageTextModel {
  id: string;
  amount: number;
  kind: "damage" | "heal";
  variant: DamageTextVariant;
  lane: number;
  sourceSkillId?: string | null;
  x: number;
  y: number;
  ageMs: number;
}

const MAX_BATTLE_LOG_ENTRIES = 12;
const MAX_DAMAGE_TEXTS = 10;
const MAX_FEEDBACK_EVENTS = 16;

interface GameState {
  gameMode: GameMode;
  frog: FrogCharacter;
  battle: BattleState;
  currencies: CurrencySaveData;
  offlineRewardState: OfflineRewardSaveData;
  companions: CompanionSaveData;
  tutorial: TutorialSaveData;
  activeTutorialStepId: TutorialStepId | null;
  pendingOfflineReward: OfflineRewardResult | null;
  feedbackEvents: CombatFeedbackEvent[];
  damageTexts: DamageTextModel[];
  battleLogs: BattleLogEntry[];
}

function createGameStateFromLoad(loaded: LoadProgManSaveResult): GameState {
  const companionRefresh = refreshCompanionUnlocks(
    loaded.save.companions,
    loaded.frog,
    loaded.save.progress.clearedStageIds,
  );
  const companionBonuses = calculateCompanionBonuses(companionRefresh.state);

  return {
    gameMode: loaded.save.mode,
    frog: loaded.frog,
    battle: createBattleStateForWave(
      loaded.frog,
      loaded.save.progress.wave,
      companionBonuses,
    ),
    currencies: loaded.save.currencies,
    offlineRewardState: loaded.save.offlineReward,
    companions: companionRefresh.state,
    tutorial: loaded.save.tutorial,
    activeTutorialStepId: null,
    pendingOfflineReward: loaded.pendingOfflineReward,
    feedbackEvents: [],
    damageTexts: [],
    battleLogs: [],
  };
}

function createInitialGameState(): GameState {
  return createGameStateFromLoad(loadActiveOrCreate());
}

function createLotusMemoryLogEntry(event: BattleLotusMemoryEvent): BattleLogEntry {
  const evolutionName = FROG_EVOLUTIONS[event.evolutionId]?.name ?? event.evolutionId;
  const sourceLabel: Record<BattleLotusMemoryEvent["source"], string> = {
    stage_clear: "연꽃심 기억",
    defeat: "쓰러짐 기억",
    devolution: "퇴화 기억",
  };

  return {
    id: event.id,
    tone: "lotus",
    text: `${evolutionName} ${sourceLabel[event.source]} +${event.amount}`,
  };
}

function createAiDecisionLogEntry(event: BattleAiDecisionEvent): BattleLogEntry | null {
  if (event.action !== "use_skill" || !event.skillId) {
    return null;
  }

  const evolutionName = FROG_EVOLUTIONS[event.evolutionId]?.name ?? event.evolutionId;
  const skillName = SKILLS[event.skillId]?.name ?? event.skillId;

  return {
    id: event.id,
    tone: "ai",
    text: `${evolutionName} AI: ${skillName} - ${event.reason}`,
  };
}

function createStageClearLogEntry(event: BattleStageClearEvent): BattleLogEntry {
  const clearLabel = event.isFirstClear ? "첫 클리어" : "클리어";
  const bossLabel = event.isBossStage ? "보스 격파" : clearLabel;
  const unlockLabel = event.unlockedRegionId ? " / 다음 지역 해금" : "";

  return {
    id: event.id,
    tone: "stage",
    text: `Stage ${event.stageNumber} ${bossLabel}: ${event.stageName}${unlockLabel}`,
  };
}

function createStageRewardLogEntry(event: BattleStageRewardEvent): BattleLogEntry {
  const rewardLabel = event.isBossStage ? "보스 보상" : "클리어 보상";

  return {
    id: event.id,
    tone: "stage",
    text: `${rewardLabel}: Gold +${event.rewardGold} / EXP +${event.rewardExp}`,
  };
}

function createLevelUpLogEntry(event: BattleLevelUpEvent): BattleLogEntry {
  const suffix = event.level >= 10 ? " - 진화 가능" : "";

  return {
    id: event.id,
    tone: "growth",
    text: `Lv.${event.level} 달성${suffix}`,
  };
}

function createCompanionUnlockLogEntry(
  companionId: CompanionId,
  timestampMs: number,
): BattleLogEntry {
  const companion = getCompanionDefinition(companionId);

  return {
    id: `companion-${companionId}-${Math.round(timestampMs)}`,
    tone: "companion",
    text: `${companion.name} 해금`,
  };
}

function createBattleLogEntry(
  event:
    | BattleLotusMemoryEvent
    | BattleAiDecisionEvent
    | BattleLevelUpEvent
    | BattleStageClearEvent
    | BattleStageRewardEvent,
): BattleLogEntry | null {
  if (event.type === "lotus_memory") {
    return event.amount > 0 ? createLotusMemoryLogEntry(event) : null;
  }

  if (event.type === "stage_clear") {
    return createStageClearLogEntry(event);
  }

  if (event.type === "stage_reward") {
    return createStageRewardLogEntry(event);
  }

  if (event.type === "level_up") {
    return createLevelUpLogEntry(event);
  }

  return createAiDecisionLogEntry(event);
}

function appendBattleLogs(
  currentLogs: BattleLogEntry[],
  nextLogs: BattleLogEntry[],
): BattleLogEntry[] {
  if (nextLogs.length === 0) {
    return currentLogs;
  }

  return currentLogs.concat(nextLogs).slice(-MAX_BATTLE_LOG_ENTRIES);
}

function createDamageText(
  event: BattleDamageEvent | BattleHealEvent,
  actors: BattleState["actors"],
  lane: number,
): DamageTextModel {
  return {
    id: event.id,
    amount: event.amount,
    kind: event.type === "heal" ? "heal" : "damage",
    variant: getDamageTextVariantForBattleEvent(event, actors),
    lane,
    sourceSkillId: event.type === "damage" ? event.skillId : null,
    x: event.x,
    y: event.y,
    ageMs: 0,
  };
}

function createTutorialContextForGameState(gameState: GameState) {
  const stage = getStageForWave(gameState.battle.wave);
  const affinity = getEvolutionAffinity(gameState.frog, stage);

  return createTutorialContext({
    mode: gameState.gameMode,
    frog: gameState.frog,
    wave: gameState.battle.wave,
    stage,
    showEvolution: canFrogEvolve(gameState.frog),
    showDevolution: canFrogDevolve(gameState.frog),
    isStageBonusActive: affinity.isCombatBonusActive,
    isRecommendationGuideOnly: affinity.isGuideOnly,
    hasPendingOfflineReward: Boolean(gameState.pendingOfflineReward),
  });
}

function queueTutorialStep(
  gameState: GameState,
  signals: TutorialSignal[],
): GameState {
  if (gameState.activeTutorialStepId || signals.length === 0) {
    return gameState;
  }

  const step = selectTutorialStep(
    gameState.tutorial,
    signals,
    createTutorialContextForGameState(gameState),
  );

  return step ? { ...gameState, activeTutorialStepId: step.id } : gameState;
}

export function ProgManBattlePage() {
  const [gameState, setGameState] = useState<GameState>(() => createInitialGameState());
  const animationFrameRef = useRef<number | null>(null);
  const lastFrameAtRef = useRef<number | null>(null);
  const autosaveTimeoutRef = useRef<number | null>(null);
  const latestGameStateRef = useRef<GameState>(gameState);

  useEffect(() => {
    latestGameStateRef.current = gameState;
  }, [gameState]);

  const flushCurrentSave = useCallback(() => {
    if (autosaveTimeoutRef.current !== null) {
      window.clearTimeout(autosaveTimeoutRef.current);
      autosaveTimeoutRef.current = null;
    }

    const latestGameState = latestGameStateRef.current;
    saveProgManGame(
      latestGameState.gameMode,
      latestGameState.frog,
      latestGameState.battle.wave,
      {
        currencies: latestGameState.currencies,
        offlineReward: latestGameState.offlineRewardState,
        companions: latestGameState.companions,
        tutorial: latestGameState.tutorial,
      },
    );
  }, []);

  useEffect(() => {
    const tick = (now: number) => {
      const lastFrameAt = lastFrameAtRef.current ?? now;
      const deltaMs = Math.min(50, now - lastFrameAt);
      lastFrameAtRef.current = now;

      setGameState((previous) => {
        const companionBonuses = calculateCompanionBonuses(previous.companions);
        const result = advanceBattle(
          previous.battle,
          previous.frog,
          deltaMs,
          companionBonuses,
        );
        const previousStage = getStageForWave(previous.battle.wave);
        const currentStage = getStageForWave(result.battleState.wave);
        const companionRefresh = refreshCompanionUnlocks(
          previous.companions,
          result.frog,
          result.frog.lotusHeart.clearMemoryClaimed,
        );
        const nextCompanionBonuses = calculateCompanionBonuses(companionRefresh.state);
        const battleState = syncBattleStateWithFrog(
          result.battleState,
          result.frog,
          currentStage,
          nextCompanionBonuses,
        );
        const damageEvents = result.events
          .filter(
            (event): event is BattleDamageEvent | BattleHealEvent =>
              event.type === "damage" || event.type === "heal",
          );
        const newDamageTexts = damageEvents.map((event, index) =>
          createDamageText(
            event,
            battleState.actors,
            (previous.damageTexts.length + index) % 4,
          ),
        );
        const newFeedbackEvents = createCombatFeedbackEvents(
          result.events,
          battleState.actors,
          battleState.elapsedMs,
        );
        const newBattleLogs = result.events
          .filter(
            (
              event,
            ): event is
              | BattleLotusMemoryEvent
              | BattleAiDecisionEvent
              | BattleLevelUpEvent
              | BattleStageClearEvent
              | BattleStageRewardEvent =>
              event.type === "lotus_memory" ||
              event.type === "ai_decision" ||
              event.type === "level_up" ||
              event.type === "stage_clear" ||
              event.type === "stage_reward",
          )
          .map(createBattleLogEntry)
          .filter((entry): entry is BattleLogEntry => Boolean(entry));
        const companionUnlockLogs = companionRefresh.unlockedIds.map((companionId) =>
          createCompanionUnlockLogEntry(companionId, result.battleState.elapsedMs),
        );
        const rewardGold = result.events
          .filter((event): event is BattleStageRewardEvent => event.type === "stage_reward")
          .reduce((total, event) => total + event.rewardGold, 0);
        const currencies = rewardGold > 0
          ? addGold(previous.currencies, rewardGold)
          : previous.currencies;
        const damageTexts = previous.damageTexts
          .map((text) => ({ ...text, ageMs: text.ageMs + deltaMs }))
          .filter((text) => text.ageMs < 900)
          .concat(newDamageTexts)
          .slice(-MAX_DAMAGE_TEXTS);
        const feedbackEvents = previous.feedbackEvents
          .map((event) => ({ ...event, ageMs: event.ageMs + deltaMs }))
          .filter((event) => event.ageMs < event.durationMs)
          .concat(newFeedbackEvents)
          .slice(-MAX_FEEDBACK_EVENTS);
        const tutorialSignals: TutorialSignal[] = [];

        result.events.forEach((event) => {
          if (event.type === "level_up") {
            tutorialSignals.push({ type: "level_up", level: event.level });
          }

          if (event.type === "lotus_memory") {
            tutorialSignals.push({
              type: "lotus_memory",
              amount: event.amount,
              source: event.source,
            });
          }

          if (event.type === "stage_clear" && event.isBossStage) {
            tutorialSignals.push({ type: "boss_clear", stageId: event.stageId });
          }
        });

        if (canFrogEvolve(result.frog) && !canFrogEvolve(previous.frog)) {
          tutorialSignals.push({ type: "evolution_available" });
        }

        if (canFrogDevolve(result.frog)) {
          tutorialSignals.push({ type: "devolution_available" });
        }

        if (currentStage.isBossStage && previousStage.id !== currentStage.id) {
          tutorialSignals.push({ type: "boss_enter", stageId: currentStage.id });
        }

        if (battleState.defeatState && !previous.battle.defeatState) {
          tutorialSignals.push({
            type: "defeat",
            stageId: currentStage.id,
            evolutionId: result.frog.evolutionId,
          });
        }

        companionRefresh.unlockedIds.forEach((companionId) => {
          tutorialSignals.push({ type: "companion_unlocked", companionId });
        });

        const nextState: GameState = {
          ...previous,
          frog: result.frog,
          battle: battleState,
          currencies,
          companions: companionRefresh.state,
          feedbackEvents,
          damageTexts,
          battleLogs: appendBattleLogs(
            previous.battleLogs,
            newBattleLogs.concat(companionUnlockLogs),
          ),
        };

        return queueTutorialStep(nextState, tutorialSignals);
      });

      animationFrameRef.current = window.requestAnimationFrame(tick);
    };

    animationFrameRef.current = window.requestAnimationFrame(tick);

    return () => {
      if (animationFrameRef.current !== null) {
        window.cancelAnimationFrame(animationFrameRef.current);
      }
    };
  }, []);

  useEffect(() => {
    if (autosaveTimeoutRef.current !== null) {
      window.clearTimeout(autosaveTimeoutRef.current);
    }

    autosaveTimeoutRef.current = window.setTimeout(() => {
      saveProgManGame(gameState.gameMode, gameState.frog, gameState.battle.wave, {
        currencies: gameState.currencies,
        offlineReward: gameState.offlineRewardState,
        companions: gameState.companions,
        tutorial: gameState.tutorial,
      });
      autosaveTimeoutRef.current = null;
    }, 500);

    return () => {
      if (autosaveTimeoutRef.current !== null) {
        window.clearTimeout(autosaveTimeoutRef.current);
        autosaveTimeoutRef.current = null;
      }
    };
  }, [
    gameState.gameMode,
    gameState.frog,
    gameState.battle.wave,
    gameState.currencies,
    gameState.offlineRewardState,
    gameState.companions,
    gameState.tutorial,
  ]);

  useEffect(() => {
    const handleVisibilityChange = () => {
      if (document.visibilityState === "hidden") {
        flushCurrentSave();
      }
    };

    window.addEventListener("pagehide", flushCurrentSave);
    document.addEventListener("visibilitychange", handleVisibilityChange);

    return () => {
      window.removeEventListener("pagehide", flushCurrentSave);
      document.removeEventListener("visibilitychange", handleVisibilityChange);
    };
  }, [flushCurrentSave]);

  useEffect(() => {
    setGameState((previous) => {
      const stage = getStageForWave(previous.battle.wave);
      const signals: TutorialSignal[] = [
        { type: "game_start" },
        { type: "battle_started" },
      ];

      if (canFrogEvolve(previous.frog)) {
        signals.push({ type: "evolution_available" });
      }

      if (canFrogDevolve(previous.frog)) {
        signals.push({ type: "devolution_available" });
      }

      if (stage.isBossStage) {
        signals.push({ type: "boss_enter", stageId: stage.id });
      }

      if (previous.pendingOfflineReward) {
        signals.push({ type: "offline_reward_available" });
      }

      const affinity = getEvolutionAffinity(previous.frog, stage);

      if (
        previous.frog.evolutionId !== "base_frog" &&
        !affinity.isCombatBonusActive &&
        !affinity.isGuideOnly
      ) {
        signals.push({ type: "recommended_mismatch", stageId: stage.id });
      }

      return queueTutorialStep(previous, signals);
    });
  }, [
    gameState.gameMode,
    gameState.battle.wave,
    gameState.frog.level,
    gameState.frog.evolutionId,
    gameState.pendingOfflineReward,
    gameState.tutorial,
    gameState.activeTutorialStepId,
  ]);

  const currentStage = useMemo(
    () => getStageForWave(gameState.battle.wave),
    [gameState.battle.wave],
  );
  const companionBonuses = useMemo(
    () => calculateCompanionBonuses(gameState.companions),
    [gameState.companions],
  );
  const companionBonusSummary = useMemo(
    () => getCompanionBonusSummary(companionBonuses),
    [companionBonuses],
  );
  const equippedCompanionDefinitions = useMemo(
    () =>
      gameState.companions.equippedCompanionIds.map((companionId) =>
        getCompanionDefinition(companionId),
      ),
    [gameState.companions.equippedCompanionIds],
  );
  const equippedCompanionName = equippedCompanionDefinitions[0]?.name ?? null;
  const currentRegion = useMemo(() => getRegionForStage(currentStage), [currentStage]);
  const clearedStageIds = useMemo(
    () => getKnownClearedStageIds(gameState.frog.lotusHeart.clearMemoryClaimed),
    [gameState.frog.lotusHeart.clearMemoryClaimed],
  );
  const frogStats = useMemo(
    () => resolveFrogStats(gameState.frog, currentStage, companionBonuses),
    [gameState.frog, currentStage, companionBonuses],
  );
  const currentEvolution = getFrogEvolution(gameState.frog.evolutionId);
  const recommendationContext = useMemo(
    () => getStageRecommendationContext(currentStage),
    [currentStage],
  );
  const evolutionAffinity = useMemo(
    () => getEvolutionAffinity(gameState.frog, currentStage),
    [gameState.frog, currentStage],
  );
  const regionRecommendedEvolution =
    FROG_EVOLUTIONS[recommendationContext.regionRecommendedEvolutionId];
  const overrideRecommendedEvolution = recommendationContext.overrideRecommendedEvolutionId
    ? FROG_EVOLUTIONS[recommendationContext.overrideRecommendedEvolutionId]
    : undefined;
  const secondaryRecommendedEvolutions =
    recommendationContext.secondaryRecommendedEvolutionIds.map(
      (evolutionId) => FROG_EVOLUTIONS[evolutionId],
    );
  const frogActor = gameState.battle.actors.find((actor) => actor.id === gameState.frog.id);
  const monsterActor = gameState.battle.actors.find((actor) => actor.team === "enemy");
  const expToNextLevel = getExpToNextLevel(gameState.frog.level);
  const showEvolution = canFrogEvolve(gameState.frog);
  const showDevolution = canFrogDevolve(gameState.frog);
  const activeTutorialStep = getTutorialStepDefinition(gameState.activeTutorialStepId);
  const coachTutorialStep = activeTutorialStep?.displayType === "coach_message"
    ? activeTutorialStep
    : null;
  const defeatTutorialStep = activeTutorialStep?.displayType === "inline_overlay_note"
    ? activeTutorialStep
    : null;

  const loadModeState = useCallback((gameMode: GameMode) => {
    const loaded = loadModeOrCreate(gameMode);

    setGameState(createGameStateFromLoad(loaded));
    lastFrameAtRef.current = null;
  }, []);

  const resetToMode = useCallback((gameMode: GameMode) => {
    resetModeSave(gameMode);
    loadModeState(gameMode);
  }, [loadModeState]);

  const handleModeChange = useCallback(
    (gameMode: GameMode) => {
      if (gameMode !== gameState.gameMode) {
        flushCurrentSave();
        loadModeState(gameMode);
      }
    },
    [flushCurrentSave, gameState.gameMode, loadModeState],
  );

  const handleReset = useCallback(() => {
    resetToMode(gameState.gameMode);
  }, [gameState.gameMode, resetToMode]);

  const handleClaimOfflineReward = useCallback(() => {
    const currentState = latestGameStateRef.current;

    if (!currentState.pendingOfflineReward) {
      return;
    }

    const claimResult = claimOfflineReward(
      currentState.frog,
      currentState.currencies,
      currentState.pendingOfflineReward,
    );
    const currentStage = getStageForWave(currentState.battle.wave);
    const companionBonuses = calculateCompanionBonuses(currentState.companions);
    const battle = syncBattleStateWithFrog(
      currentState.battle,
      claimResult.frog,
      currentStage,
      companionBonuses,
    );
    const nextState: GameState = {
      ...currentState,
      frog: claimResult.frog,
      battle,
      currencies: claimResult.currencies,
      offlineRewardState: claimResult.offlineReward,
      pendingOfflineReward: null,
    };

    latestGameStateRef.current = nextState;
    setGameState(nextState);
    saveProgManGame(nextState.gameMode, nextState.frog, nextState.battle.wave, {
      currencies: nextState.currencies,
      offlineReward: nextState.offlineRewardState,
      companions: nextState.companions,
      tutorial: nextState.tutorial,
      nowMs: claimResult.claimedAtMs,
    });
  }, []);

  const handleTutorialComplete = useCallback(() => {
    setGameState((previous) => {
      if (!previous.activeTutorialStepId) {
        return previous;
      }

      return {
        ...previous,
        tutorial: completeTutorialStep(
          previous.tutorial,
          previous.activeTutorialStepId,
        ),
        activeTutorialStepId: null,
      };
    });
  }, []);

  const handleTutorialDismiss = useCallback(() => {
    setGameState((previous) => {
      if (!previous.activeTutorialStepId) {
        return previous;
      }

      return {
        ...previous,
        tutorial: dismissTutorialStep(
          previous.tutorial,
          previous.activeTutorialStepId,
        ),
        activeTutorialStepId: null,
      };
    });
  }, []);

  const handleTutorialReset = useCallback(() => {
    setGameState((previous) => ({
      ...previous,
      tutorial: resetTutorialProgress(previous.tutorial, previous.gameMode),
      activeTutorialStepId: null,
    }));
  }, []);

  const handleTutorialToggle = useCallback(() => {
    setGameState((previous) => ({
      ...previous,
      tutorial: setTutorialDisabled(previous.tutorial, !previous.tutorial.disabled),
      activeTutorialStepId: null,
    }));
  }, []);

  const handleManualSave = useCallback(() => {
    flushCurrentSave();
  }, [flushCurrentSave]);

  const handleReloadSave = useCallback(() => {
    loadModeState(gameState.gameMode);
  }, [gameState.gameMode, loadModeState]);

  const handleLotusRetry = useCallback(() => {
    setGameState((previous) => {
      const defeatState = previous.battle.defeatState;

      if (!defeatState) {
        return previous;
      }

      const frog = reviveWithLotusHeart(previous.frog);
      const companionBonuses = calculateCompanionBonuses(previous.companions);
      const battle = {
        ...createBattleStateForWave(
          frog,
          defeatState.retryWave,
          companionBonuses,
        ),
        nextEventId: previous.battle.nextEventId,
      };
      const hero = battle.actors.find((actor) => actor.id === frog.id);
      const reviveFeedback = hero
        ? [createReviveFeedbackEvent(hero, previous.battle.elapsedMs)]
        : [];

      return {
        ...previous,
        frog,
        battle,
        feedbackEvents: reviveFeedback,
        damageTexts: [],
      };
    });
    lastFrameAtRef.current = null;
  }, []);

  const handleEvolutionSelect = useCallback((evolutionId: FrogEvolutionId) => {
    setGameState((previous) => {
      const frog = selectFrogEvolution(previous.frog, evolutionId);
      const currentStage = getStageForWave(previous.battle.wave);
      const companionBonuses = calculateCompanionBonuses(previous.companions);
      const battle = syncBattleStateWithFrog(
        previous.battle,
        frog,
        currentStage,
        companionBonuses,
      );

      const nextState: GameState = {
        ...previous,
        frog,
        battle,
      };

      return queueTutorialStep(nextState, [
        { type: "evolution_changed", evolutionId },
        { type: "recommended_mismatch", stageId: currentStage.id },
      ]);
    });
  }, []);

  const handleDevolve = useCallback(() => {
    setGameState((previous) => {
      const devolutionResult = devolveFrog(previous.frog);

      if (!devolutionResult.canDevolve) {
        return previous;
      }

      const frog = devolutionResult.frog;
      const currentStage = getStageForWave(previous.battle.wave);
      const companionRefresh = refreshCompanionUnlocks(
        previous.companions,
        frog,
        frog.lotusHeart.clearMemoryClaimed,
      );
      const companionBonuses = calculateCompanionBonuses(companionRefresh.state);
      const battle = syncBattleStateWithFrog(
        previous.battle,
        frog,
        currentStage,
        companionBonuses,
      );
      const logEntry = createLotusMemoryLogEntry({
        id: `lotus-devolution-${previous.battle.nextEventId}-${Math.round(previous.battle.elapsedMs)}`,
        type: "lotus_memory",
        timestampMs: previous.battle.elapsedMs,
        actorId: frog.id,
        evolutionId: devolutionResult.evolutionId,
        amount: devolutionResult.memoryGain,
        memoryExp: devolutionResult.memoryExp,
        memoryLevel: devolutionResult.memoryLevel,
        source: "devolution",
      });
      const companionUnlockLogs = companionRefresh.unlockedIds.map((companionId) =>
        createCompanionUnlockLogEntry(companionId, previous.battle.elapsedMs),
      );

      const nextState: GameState = {
        ...previous,
        frog,
        battle,
        companions: companionRefresh.state,
        battleLogs: appendBattleLogs(
          previous.battleLogs,
          [logEntry].concat(companionUnlockLogs),
        ),
      };

      return queueTutorialStep(nextState, [
        {
          type: "lotus_memory",
          amount: devolutionResult.memoryGain,
          source: "devolution",
        },
        ...companionRefresh.unlockedIds.map((companionId): TutorialSignal => ({
          type: "companion_unlocked",
          companionId,
        })),
      ]);
    });
  }, []);

  const handleEquipCompanion = useCallback((companionId: CompanionId) => {
    setGameState((previous) => {
      const equipResult = equipCompanion(previous.companions, companionId);

      if (!equipResult.changed) {
        return previous;
      }

      const companionBonuses = calculateCompanionBonuses(equipResult.state);
      const currentStage = getStageForWave(previous.battle.wave);
      const battle = syncBattleStateWithFrog(
        previous.battle,
        previous.frog,
        currentStage,
        companionBonuses,
      );

      return {
        ...previous,
        companions: equipResult.state,
        battle,
      };
    });
  }, []);

  const handleUnequipCompanion = useCallback((companionId: CompanionId) => {
    setGameState((previous) => {
      const unequipResult = unequipCompanion(previous.companions, companionId);

      if (!unequipResult.changed) {
        return previous;
      }

      const companionBonuses = calculateCompanionBonuses(unequipResult.state);
      const currentStage = getStageForWave(previous.battle.wave);
      const battle = syncBattleStateWithFrog(
        previous.battle,
        previous.frog,
        currentStage,
        companionBonuses,
      );

      return {
        ...previous,
        companions: unequipResult.state,
        battle,
      };
    });
  }, []);

  return (
    <main className="progman-shell">
      <section className="game-header" aria-label="ProgMan battle overview">
        <div>
          <h1>ProgMan</h1>
          <p>개굴이 1인 자동전투 MVP</p>
        </div>
        <div className="header-actions">
          <GameControls
            gameMode={gameState.gameMode}
            onModeChange={handleModeChange}
            onReset={handleReset}
          />
          <div className="wave-pill">Gold {gameState.currencies.gold}</div>
          <div className="wave-pill">Wave {gameState.battle.wave}</div>
        </div>
      </section>

      <OfflineRewardNotice
        reward={gameState.pendingOfflineReward}
        onClaim={handleClaimOfflineReward}
      />

      <CoachMessage
        step={coachTutorialStep}
        onComplete={handleTutorialComplete}
        onDismiss={handleTutorialDismiss}
      />

      {showEvolution || currentStage.isBossStage ? (
        <section className="v11-flow-alerts" aria-label="Current progression guidance">
          {showEvolution ? (
            <div className="flow-alert evolution-alert">
              <strong>진화 가능</strong>
              <span>Lv.10에 도달했습니다. 지역 추천 진화를 보고 첫 보스전에 대비하세요.</span>
            </div>
          ) : null}
          {currentStage.isBossStage ? (
            <div className="flow-alert boss-alert">
              <strong>보스전 진입</strong>
              <span>
                {currentStage.name} · 지역 추천 진화 {regionRecommendedEvolution.name} · 클리어 시 다음 지역이 해금됩니다.
              </span>
            </div>
          ) : null}
        </section>
      ) : null}

      <section className="battle-layout">
        <div className="battle-column">
          <BattleHud
            frog={gameState.frog}
            frogStats={frogStats}
            currentEvolution={currentEvolution}
            stage={currentStage}
            recommendedEvolution={regionRecommendedEvolution}
            companionName={equippedCompanionName}
            companionBonusSummary={companionBonusSummary}
            expToNextLevel={expToNextLevel}
            frogActor={frogActor}
            monsterActor={monsterActor}
          />
          <BattleField
            actors={gameState.battle.actors}
            damageTexts={gameState.damageTexts}
            feedbackEvents={gameState.feedbackEvents}
            frogEvolution={FROG_EVOLUTIONS[gameState.frog.evolutionId]}
            equippedCompanions={equippedCompanionDefinitions}
          />
          <BattleLogPanel entries={gameState.battleLogs} />
        </div>

        <aside className="side-column" aria-label="Frog growth panels">
          <RegionPanel
            currentRegion={currentRegion}
            currentStage={currentStage}
            clearedStageIds={clearedStageIds}
          />
          <StagePanel
            stage={currentStage}
            region={currentRegion}
            regionRecommendedEvolution={regionRecommendedEvolution}
            overrideRecommendedEvolution={overrideRecommendedEvolution}
            secondaryRecommendedEvolutions={secondaryRecommendedEvolutions}
            currentEvolution={currentEvolution}
            affinity={evolutionAffinity}
          />
          <ArtReviewPanel />
          <FrogStatusPanel
            frog={gameState.frog}
            stats={frogStats}
            evolution={currentEvolution}
            skills={SKILLS}
          />
          <LotusHeartPanel frog={gameState.frog} />
          <CompanionPanel
            companions={gameState.companions}
            bonuses={companionBonuses}
            onEquip={handleEquipCompanion}
            onUnequip={handleUnequipCompanion}
          />
          <HelpPanel
            tutorial={gameState.tutorial}
            activeStepId={gameState.activeTutorialStepId}
            onReset={handleTutorialReset}
          />
          <SaveDebugPanel
            mode={gameState.gameMode}
            saveKey={getSaveKey(gameState.gameMode)}
            version={SAVE_DATA_VERSION}
            wave={gameState.battle.wave}
            currentStageId={currentStage.id}
            gold={gameState.currencies.gold}
            unlockedCompanionCount={gameState.companions.unlockedCompanionIds.length}
            equippedCompanionCount={gameState.companions.equippedCompanionIds.length}
            lastOfflineRewardAtMs={gameState.offlineRewardState.lastOfflineRewardAtMs}
            tutorialCompletedCount={gameState.tutorial.completedStepIds.length}
            tutorialDismissedCount={gameState.tutorial.dismissedStepIds.length}
            tutorialDisabled={gameState.tutorial.disabled}
            onManualSave={handleManualSave}
            onReload={handleReloadSave}
            onReset={() => resetToMode(gameState.gameMode)}
            onToggleTutorial={handleTutorialToggle}
            onResetTutorial={handleTutorialReset}
          />
          {showEvolution ? (
            <FrogEvolutionPanel
              choices={EVOLUTION_CHOICES.map((id) => FROG_EVOLUTIONS[id])}
              onSelect={handleEvolutionSelect}
            />
          ) : showDevolution ? (
            <div className="evolution-locked devolution-panel">
              <strong>퇴화 가능</strong>
              <span>
                현재 진화의 연꽃심 기억을 얻고 기본 개굴이 Lv.10으로 돌아갑니다.
              </span>
              <button className="devolution-button" type="button" onClick={handleDevolve}>
                기본 개굴이로 퇴화
              </button>
            </div>
          ) : (
            <div className="evolution-locked">
              <strong>{currentEvolution.name}</strong>
              <span>현재 진화가 전투 능력치와 스킬 목록에 반영되어 있습니다.</span>
            </div>
          )}
        </aside>
      </section>

      {gameState.battle.defeatState ? (
        <DefeatOverlay
          frog={gameState.frog}
          evolution={currentEvolution}
          defeatState={gameState.battle.defeatState}
          tutorialStep={defeatTutorialStep}
          onTutorialComplete={handleTutorialComplete}
          onTutorialDismiss={handleTutorialDismiss}
          onRetry={handleLotusRetry}
        />
      ) : null}
    </main>
  );
}
