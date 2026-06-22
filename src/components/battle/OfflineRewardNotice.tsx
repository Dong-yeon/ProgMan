import type { OfflineRewardSummary } from "../../game/types/save";

interface OfflineRewardNoticeProps {
  reward: OfflineRewardSummary | null;
  onDismiss: () => void;
}

function formatMinutes(ms: number): number {
  return Math.max(1, Math.floor(ms / 60000));
}

export function OfflineRewardNotice({ reward, onDismiss }: OfflineRewardNoticeProps) {
  if (!reward) {
    return null;
  }

  return (
    <div className="offline-notice">
      <div>
        <strong>오프라인 보상</strong>
        <span>
          {formatMinutes(reward.cappedMs)}분 누적 / EXP +{reward.expGained}
        </span>
      </div>
      <button type="button" onClick={onDismiss} aria-label="오프라인 보상 닫기">
        x
      </button>
    </div>
  );
}
