import type { OfflineRewardResult } from "../../game/types/save";

interface OfflineRewardNoticeProps {
  reward: OfflineRewardResult | null;
  onClaim: () => void;
}

function formatDuration(ms: number): string {
  const totalMinutes = Math.max(1, Math.floor(ms / 60000));
  const hours = Math.floor(totalMinutes / 60);
  const minutes = totalMinutes % 60;

  if (hours <= 0) {
    return `${minutes}분`;
  }

  return minutes > 0 ? `${hours}시간 ${minutes}분` : `${hours}시간`;
}

export function OfflineRewardNotice({ reward, onClaim }: OfflineRewardNoticeProps) {
  if (!reward) {
    return null;
  }

  return (
    <div className="offline-notice" data-tutorial-key="offline_reward">
      <div>
        <strong>오프라인 방치 보상</strong>
        <span>
          {formatDuration(reward.cappedElapsedMs)} 누적 · Stage {reward.baseStageNumber} ·
          Gold +{reward.rewardGold} · EXP +{reward.rewardExp}
        </span>
        {reward.cappedByMaxTime ? <em>최대 4시간까지만 계산되었습니다.</em> : null}
      </div>
      <button type="button" onClick={onClaim}>
        보상 수령
      </button>
    </div>
  );
}
