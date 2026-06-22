import type { GameMode } from "../../game/types/game";

interface GameControlsProps {
  gameMode: GameMode;
  onModeChange: (mode: GameMode) => void;
  onReset: () => void;
}

export function GameControls({ gameMode, onModeChange, onReset }: GameControlsProps) {
  return (
    <div className="game-controls" aria-label="Game mode controls">
      <div className="mode-toggle">
        <button
          className={gameMode === "normal" ? "active" : ""}
          type="button"
          onClick={() => onModeChange("normal")}
        >
          Lv.1 시작
        </button>
        <button
          className={gameMode === "test" ? "active" : ""}
          type="button"
          onClick={() => onModeChange("test")}
        >
          Lv.10 테스트
        </button>
      </div>
      <button className="reset-button" type="button" onClick={onReset}>
        새로 시작
      </button>
    </div>
  );
}
