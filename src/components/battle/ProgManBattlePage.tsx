import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { EVOLUTION_CHOICES, FROG_EVOLUTIONS } from "../../game/data/frogEvolutions";
import { SKILLS } from "../../game/data/skills";
import { advanceBattle } from "../../game/logic/battleEngine";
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
import { getStageForWave, isStageBonusActive } from "../../game/logic/stageLogic";
import {
  createBattleStateForWave,
  createInitialBattleState,
  syncBattleStateWithFrog,
} from "../../game/state/battleStore";
import { createFrogStoreState, selectFrogEvolution } from "../../game/state/frogStore";
import {
  clearProgManSave,
  loadProgManSave,
  saveProgManGame,
} from "../../game/state/saveStore";
import type { BattleState } from "../../game/types/battle";
import type {
  BattleAiDecisionEvent,
  BattleDamageEvent,
  BattleHealEvent,
  BattleLotusMemoryEvent,
} from "../../game/types/events";
import type { FrogCharacter, FrogEvolutionId } from "../../game/types/frog";
import type { GameMode } from "../../game/types/game";
import type { OfflineRewardSummary } from "../../game/types/save";
import { FrogEvolutionPanel } from "../frog/FrogEvolutionPanel";
import { FrogStatusPanel } from "../frog/FrogStatusPanel";
import { LotusHeartPanel } from "../frog/LotusHeartPanel";
import { BattleField } from "./BattleField";
import { BattleHud } from "./BattleHud";
import { BattleLogPanel, type BattleLogEntry } from "./BattleLogPanel";
import { DefeatOverlay } from "./DefeatOverlay";
import { GameControls } from "./GameControls";
import { OfflineRewardNotice } from "./OfflineRewardNotice";
import { StagePanel } from "./StagePanel";

export interface DamageTextModel {
  id: string;
  amount: number;
  kind: "damage" | "heal";
  x: number;
  y: number;
  ageMs: number;
}

const MAX_BATTLE_LOG_ENTRIES = 8;

interface GameState {
  gameMode: GameMode;
  frog: FrogCharacter;
  battle: BattleState;
  damageTexts: DamageTextModel[];
  battleLogs: BattleLogEntry[];
  offlineReward: OfflineRewardSummary | null;
}

function createNewGameState(gameMode: GameMode): GameState {
  const frog = createFrogStoreState(gameMode);

  return {
    gameMode,
    frog,
    battle: createInitialBattleState(frog),
    damageTexts: [],
    battleLogs: [],
    offlineReward: null,
  };
}

function createInitialGameState(): GameState {
  const loaded = loadProgManSave();

  if (loaded.save && loaded.frog) {
    return {
      gameMode: loaded.save.gameMode,
      frog: loaded.frog,
      battle: createBattleStateForWave(loaded.frog, loaded.save.wave),
      damageTexts: [],
      battleLogs: [],
      offlineReward: loaded.reward,
    };
  }

  return createNewGameState("normal");
}

function createLotusMemoryLogEntry(event: BattleLotusMemoryEvent): BattleLogEntry {
  const evolutionName = FROG_EVOLUTIONS[event.evolutionId]?.name ?? event.evolutionId;
  const sourceLabel: Record<BattleLotusMemoryEvent["source"], string> = {
    stage_clear: "연꽃심 기억",
    defeat: "패배 기억",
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

function createBattleLogEntry(
  event: BattleLotusMemoryEvent | BattleAiDecisionEvent,
): BattleLogEntry | null {
  if (event.type === "lotus_memory") {
    return event.amount > 0 ? createLotusMemoryLogEntry(event) : null;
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

function createDamageText(event: BattleDamageEvent | BattleHealEvent): DamageTextModel {
  return {
    id: event.id,
    amount: event.amount,
    kind: event.type === "heal" ? "heal" : "damage",
    x: event.x,
    y: event.y,
    ageMs: 0,
  };
}

export function ProgManBattlePage() {
  const [gameState, setGameState] = useState<GameState>(() => createInitialGameState());
  const animationFrameRef = useRef<number | null>(null);
  const lastFrameAtRef = useRef<number | null>(null);

  useEffect(() => {
    const tick = (now: number) => {
      const lastFrameAt = lastFrameAtRef.current ?? now;
      const deltaMs = Math.min(50, now - lastFrameAt);
      lastFrameAtRef.current = now;

      setGameState((previous) => {
        const result = advanceBattle(previous.battle, previous.frog, deltaMs);
        const currentStage = getStageForWave(result.battleState.wave);
        const battleState = syncBattleStateWithFrog(
          result.battleState,
          result.frog,
          currentStage,
        );
        const newDamageTexts = result.events
          .filter(
            (event): event is BattleDamageEvent | BattleHealEvent =>
              event.type === "damage" || event.type === "heal",
          )
          .map(createDamageText);
        const newBattleLogs = result.events
          .filter(
            (event): event is BattleLotusMemoryEvent | BattleAiDecisionEvent =>
              event.type === "lotus_memory" || event.type === "ai_decision",
          )
          .map(createBattleLogEntry)
          .filter((entry): entry is BattleLogEntry => Boolean(entry));
        const damageTexts = previous.damageTexts
          .map((text) => ({ ...text, ageMs: text.ageMs + deltaMs }))
          .filter((text) => text.ageMs < 900)
          .concat(newDamageTexts);

        return {
          ...previous,
          frog: result.frog,
          battle: battleState,
          damageTexts,
          battleLogs: appendBattleLogs(previous.battleLogs, newBattleLogs),
        };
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
    saveProgManGame(gameState.gameMode, gameState.frog, gameState.battle.wave);
  }, [gameState.gameMode, gameState.frog, gameState.battle.wave]);

  const currentStage = useMemo(
    () => getStageForWave(gameState.battle.wave),
    [gameState.battle.wave],
  );
  const frogStats = useMemo(
    () => resolveFrogStats(gameState.frog, currentStage),
    [gameState.frog, currentStage],
  );
  const currentEvolution = getFrogEvolution(gameState.frog.evolutionId);
  const recommendedEvolution = FROG_EVOLUTIONS[currentStage.recommendedEvolutionId];
  const isCurrentStageBonusActive = isStageBonusActive(gameState.frog, currentStage);
  const frogActor = gameState.battle.actors.find((actor) => actor.id === gameState.frog.id);
  const monsterActor = gameState.battle.actors.find((actor) => actor.team === "enemy");
  const expToNextLevel = getExpToNextLevel(gameState.frog.level);
  const showEvolution = canFrogEvolve(gameState.frog);
  const showDevolution = canFrogDevolve(gameState.frog);

  const resetToMode = useCallback((gameMode: GameMode) => {
    clearProgManSave();
    const nextState = createNewGameState(gameMode);
    saveProgManGame(nextState.gameMode, nextState.frog, nextState.battle.wave);
    setGameState(nextState);
    lastFrameAtRef.current = null;
  }, []);

  const handleModeChange = useCallback(
    (gameMode: GameMode) => {
      if (gameMode !== gameState.gameMode) {
        resetToMode(gameMode);
      }
    },
    [gameState.gameMode, resetToMode],
  );

  const handleReset = useCallback(() => {
    resetToMode(gameState.gameMode);
  }, [gameState.gameMode, resetToMode]);

  const handleDismissOfflineReward = useCallback(() => {
    setGameState((previous) => ({ ...previous, offlineReward: null }));
  }, []);

  const handleLotusRetry = useCallback(() => {
    setGameState((previous) => {
      const defeatState = previous.battle.defeatState;

      if (!defeatState) {
        return previous;
      }

      const frog = reviveWithLotusHeart(previous.frog);

      return {
        ...previous,
        frog,
        battle: createBattleStateForWave(frog, defeatState.retryWave),
        damageTexts: [],
      };
    });
    lastFrameAtRef.current = null;
  }, []);

  const handleEvolutionSelect = useCallback((evolutionId: FrogEvolutionId) => {
    setGameState((previous) => {
      const frog = selectFrogEvolution(previous.frog, evolutionId);
      const currentStage = getStageForWave(previous.battle.wave);
      const battle = syncBattleStateWithFrog(previous.battle, frog, currentStage);

      return {
        ...previous,
        frog,
        battle,
      };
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
      const battle = syncBattleStateWithFrog(previous.battle, frog, currentStage);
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

      return {
        ...previous,
        frog,
        battle,
        battleLogs: appendBattleLogs(previous.battleLogs, [logEntry]),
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
          <div className="wave-pill">Wave {gameState.battle.wave}</div>
        </div>
      </section>

      <OfflineRewardNotice
        reward={gameState.offlineReward}
        onDismiss={handleDismissOfflineReward}
      />

      <section className="battle-layout">
        <div className="battle-column">
          <BattleHud
            frog={gameState.frog}
            frogStats={frogStats}
            currentEvolution={currentEvolution}
            expToNextLevel={expToNextLevel}
            frogActor={frogActor}
            monsterActor={monsterActor}
          />
          <BattleField
            actors={gameState.battle.actors}
            damageTexts={gameState.damageTexts}
            frogEvolution={FROG_EVOLUTIONS[gameState.frog.evolutionId]}
          />
          <BattleLogPanel entries={gameState.battleLogs} />
        </div>

        <aside className="side-column" aria-label="Frog growth panels">
          <StagePanel
            stage={currentStage}
            recommendedEvolution={recommendedEvolution}
            currentEvolution={currentEvolution}
            isBonusActive={isCurrentStageBonusActive}
          />
          <FrogStatusPanel
            frog={gameState.frog}
            stats={frogStats}
            evolution={currentEvolution}
            skills={SKILLS}
          />
          <LotusHeartPanel frog={gameState.frog} />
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
          onRetry={handleLotusRetry}
        />
      ) : null}
    </main>
  );
}
