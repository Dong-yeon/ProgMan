import type { GameMode } from "../../game/types/game";

interface SaveDebugPanelProps {
  mode: GameMode;
  saveKey: string;
  version: number;
  wave: number;
  currentStageId: string;
  gold: number;
  unlockedCompanionCount: number;
  equippedCompanionCount: number;
  lastOfflineRewardAtMs: number;
  tutorialCompletedCount: number;
  tutorialDismissedCount: number;
  tutorialDisabled: boolean;
  onManualSave: () => void;
  onReload: () => void;
  onReset: () => void;
  onToggleTutorial: () => void;
  onResetTutorial: () => void;
}

function formatTimestamp(timestampMs: number): string {
  if (timestampMs <= 0) {
    return "-";
  }

  return new Date(timestampMs).toLocaleString();
}

export function SaveDebugPanel({
  mode,
  saveKey,
  version,
  wave,
  currentStageId,
  gold,
  unlockedCompanionCount,
  equippedCompanionCount,
  lastOfflineRewardAtMs,
  tutorialCompletedCount,
  tutorialDismissedCount,
  tutorialDisabled,
  onManualSave,
  onReload,
  onReset,
  onToggleTutorial,
  onResetTutorial,
}: SaveDebugPanelProps) {
  return (
    <section className="panel save-debug-panel" aria-label="Save debug panel">
      <div className="panel-heading">
        <h2>Save Debug</h2>
        <span>v{version}</span>
      </div>
      <dl className="save-debug-grid">
        <div>
          <dt>Mode</dt>
          <dd>{mode}</dd>
        </div>
        <div>
          <dt>Wave</dt>
          <dd>{wave}</dd>
        </div>
        <div>
          <dt>Stage</dt>
          <dd>{currentStageId}</dd>
        </div>
        <div>
          <dt>Gold</dt>
          <dd>{gold}</dd>
        </div>
        <div>
          <dt>Companions</dt>
          <dd>
            {equippedCompanionCount}/{unlockedCompanionCount}
          </dd>
        </div>
        <div>
          <dt>Offline</dt>
          <dd>{formatTimestamp(lastOfflineRewardAtMs)}</dd>
        </div>
        <div>
          <dt>Tutorial</dt>
          <dd>
            {tutorialDisabled ? "off" : "on"} / C{tutorialCompletedCount} D{tutorialDismissedCount}
          </dd>
        </div>
        <div>
          <dt>Key</dt>
          <dd>{saveKey}</dd>
        </div>
      </dl>
      <div className="save-debug-actions">
        <button type="button" onClick={onManualSave}>
          Save
        </button>
        <button type="button" onClick={onReload}>
          Load
        </button>
        <button type="button" onClick={onReset}>
          Reset
        </button>
        <button type="button" onClick={onToggleTutorial}>
          {tutorialDisabled ? "Tut On" : "Tut Off"}
        </button>
        <button type="button" onClick={onResetTutorial}>
          Tut Reset
        </button>
      </div>
    </section>
  );
}
