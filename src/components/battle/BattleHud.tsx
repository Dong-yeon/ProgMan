import type { BattleActor } from "../../game/types/actor";
import type { FrogCharacter, FrogEvolution, ResolvedFrogStats } from "../../game/types/frog";
import type { StageDefinition } from "../../game/types/stage";

interface BattleHudProps {
  frog: FrogCharacter;
  frogStats: ResolvedFrogStats;
  currentEvolution: FrogEvolution;
  stage: StageDefinition;
  recommendedEvolution: FrogEvolution;
  companionName?: string | null;
  companionBonusSummary?: string;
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
  stage,
  recommendedEvolution,
  companionName,
  companionBonusSummary,
  expToNextLevel,
  frogActor,
  monsterActor,
}: BattleHudProps) {
  const expRatio = Math.min(1, frog.exp / expToNextLevel);
  const frogHpRatio = frogActor ? frogActor.hp / frogActor.maxHp : 0;
  const monsterHpRatio = monsterActor ? monsterActor.hp / monsterActor.maxHp : 0;
  const isBoss = Boolean(monsterActor?.isBoss || stage.isBossStage);
  const monsterName = monsterActor?.name ?? "다음 몬스터";
  const monsterState = monsterActor?.state ?? "spawn";
  const monsterSubtitle = isBoss
    ? `보스 / 추천 ${recommendedEvolution.name} / 느린 강공격`
    : "자동 타깃 / 거리 기반 접근";

  return (
    <div className="battle-hud" data-tutorial-key="battle_hud">
      <div className="hud-block hero-hud">
        <div className="hud-title-row">
          <strong>{frogStats.name}</strong>
          <span>Lv.{frog.level}</span>
        </div>
        <div className="hud-subtitle">{currentEvolution.element} / ATK {frogStats.attack}</div>
        {companionName ? (
          <div className="hud-companion-note">
            {companionName} / {companionBonusSummary}
          </div>
        ) : null}
        <div className="meter hp-meter">
          <span style={{ width: `${Math.max(0, frogHpRatio) * 100}%` }} />
        </div>
        <div className="hud-meter-label">HP {formatHp(frogActor)}</div>
        <div className="meter exp-meter">
          <span style={{ width: `${expRatio * 100}%` }} />
        </div>
        <div className="hud-meter-label">EXP {frog.exp} / {expToNextLevel}</div>
      </div>

      <div
        className={`hud-block monster-hud${isBoss ? " boss-hud" : ""}`}
        data-tutorial-key={isBoss ? "boss_hud" : undefined}
      >
        <div className="hud-title-row">
          <strong>{monsterName}</strong>
          <span>{isBoss ? "BOSS" : monsterState}</span>
        </div>
        <div className="hud-subtitle">{monsterSubtitle}</div>
        {isBoss && monsterActor?.description ? (
          <div className="boss-hud-note">{monsterActor.description}</div>
        ) : null}
        <div className="meter monster-meter">
          <span style={{ width: `${Math.max(0, monsterHpRatio) * 100}%` }} />
        </div>
        <div className="hud-meter-label">HP {formatHp(monsterActor)}</div>
      </div>
    </div>
  );
}
