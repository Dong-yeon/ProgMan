import type { BattleActor } from "../../game/types/actor";
import type { FrogCharacter, FrogEvolution, ResolvedFrogStats } from "../../game/types/frog";

interface BattleHudProps {
  frog: FrogCharacter;
  frogStats: ResolvedFrogStats;
  currentEvolution: FrogEvolution;
  expToNextLevel: number;
  frogActor?: BattleActor;
  monsterActor?: BattleActor;
}

function formatHp(actor?: BattleActor): string {
  if (!actor) {
    return "-";
  }

  return `${actor.hp} / ${actor.maxHp}`;
}

export function BattleHud({
  frog,
  frogStats,
  currentEvolution,
  expToNextLevel,
  frogActor,
  monsterActor,
}: BattleHudProps) {
  const expRatio = Math.min(1, frog.exp / expToNextLevel);
  const frogHpRatio = frogActor ? frogActor.hp / frogActor.maxHp : 0;
  const monsterHpRatio = monsterActor ? monsterActor.hp / monsterActor.maxHp : 0;

  return (
    <div className="battle-hud">
      <div className="hud-block hero-hud">
        <div className="hud-title-row">
          <strong>{frogStats.name}</strong>
          <span>Lv.{frog.level}</span>
        </div>
        <div className="hud-subtitle">{currentEvolution.element} / ATK {frogStats.attack}</div>
        <div className="meter hp-meter">
          <span style={{ width: `${Math.max(0, frogHpRatio) * 100}%` }} />
        </div>
        <div className="hud-meter-label">HP {formatHp(frogActor)}</div>
        <div className="meter exp-meter">
          <span style={{ width: `${expRatio * 100}%` }} />
        </div>
        <div className="hud-meter-label">EXP {frog.exp} / {expToNextLevel}</div>
      </div>

      <div className="hud-block monster-hud">
        <div className="hud-title-row">
          <strong>{monsterActor?.name ?? "다음 몬스터"}</strong>
          <span>{monsterActor?.state ?? "spawn"}</span>
        </div>
        <div className="hud-subtitle">자동 타깃 / 거리 기반 접근</div>
        <div className="meter monster-meter">
          <span style={{ width: `${Math.max(0, monsterHpRatio) * 100}%` }} />
        </div>
        <div className="hud-meter-label">HP {formatHp(monsterActor)}</div>
      </div>
    </div>
  );
}
