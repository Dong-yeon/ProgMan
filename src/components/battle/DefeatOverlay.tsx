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
  const currentMemory = frog.lotusHeart.evolutionMemory[frog.evolutionId] ?? 0;

  return (
    <div className="defeat-overlay" role="dialog" aria-modal="true" aria-labelledby="defeat-title">
      <div className="defeat-panel">
        <span className="lotus-kicker">연꽃심</span>
        <h2 id="defeat-title">연꽃심이 빛납니다</h2>
        <p>
          개굴이는 쓰러졌지만 몸속 연꽃심이 진화와 전투의 기억을 붙잡고 있습니다.
          다시 일어나 같은 스테이지에 도전할 수 있습니다.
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
            <dd>{currentMemory.toFixed(2)}</dd>
          </div>
        </dl>

        <div className="lotus-memory-note">
          {defeatState.memoryGranted ? (
            <span>이번 스테이지 패배 기억 +{defeatState.memoryGain.toFixed(2)}</span>
          ) : (
            <span>이 스테이지의 패배 기억 보상은 이미 기록되었습니다.</span>
          )}
        </div>

        <button className="lotus-retry-button" type="button" onClick={onRetry}>
          연꽃심으로 재도전
        </button>
      </div>
    </div>
  );
}
