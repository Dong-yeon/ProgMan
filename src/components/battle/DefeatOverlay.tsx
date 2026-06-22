import type { BattleDefeatState } from "../../game/types/battle";
import type { FrogCharacter, FrogEvolution } from "../../game/types/frog";

interface DefeatOverlayProps {
  frog: FrogCharacter;
  evolution: FrogEvolution;
  defeatState: BattleDefeatState;
  onRetry: () => void;
}

export function DefeatOverlay({
  frog,
  evolution,
  defeatState,
  onRetry,
}: DefeatOverlayProps) {
  return (
    <div className="defeat-overlay" role="dialog" aria-modal="true" aria-labelledby="defeat-title">
      <div className="defeat-panel">
        <span className="lotus-kicker">연꽃심</span>
        <h2 id="defeat-title">연꽃심이 다시 뛰기 시작합니다</h2>
        <p>
          개굴이는 쓰러졌지만 연꽃심이 진화와 전투의 기억을 붙잡았습니다.
          같은 스테이지의 시작 지점에서 다시 도전할 수 있습니다.
        </p>

        <dl className="lotus-defeat-stats">
          <div>
            <dt>쓰러진 Wave</dt>
            <dd>{defeatState.wave}</dd>
          </div>
          <div>
            <dt>재도전 Wave</dt>
            <dd>{defeatState.retryWave}</dd>
          </div>
          <div>
            <dt>부활 횟수</dt>
            <dd>{frog.lotusHeart.reviveCount}</dd>
          </div>
          <div>
            <dt>{evolution.name} 기억</dt>
            <dd>Lv.{defeatState.memoryLevel} / {defeatState.memoryExp}</dd>
          </div>
        </dl>

        <div className="lotus-memory-note">
          {defeatState.memoryGranted ? (
            <span>{evolution.name} 패배 기억 +{defeatState.memoryGain}</span>
          ) : (
            <span>이 스테이지와 진화 조합의 패배 기억은 이미 기록했습니다.</span>
          )}
        </div>

        <button className="lotus-retry-button" type="button" onClick={onRetry}>
          연꽃심으로 재도전
        </button>
      </div>
    </div>
  );
}
