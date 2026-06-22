import {
  getStageBonusLabel,
  getStageThemeLabel,
  getStageTypeLabel,
} from "../../game/logic/stageLogic";
import type { FrogEvolution } from "../../game/types/frog";
import type { StageDefinition } from "../../game/types/stage";

interface StagePanelProps {
  stage: StageDefinition;
  recommendedEvolution: FrogEvolution;
  currentEvolution: FrogEvolution;
  isBonusActive: boolean;
}

export function StagePanel({
  stage,
  recommendedEvolution,
  currentEvolution,
  isBonusActive,
}: StagePanelProps) {
  const bonusLabel = getStageBonusLabel(stage.bonusType, stage.bonusValue);

  return (
    <section className={`panel stage-panel stage-theme-${stage.theme}`}>
      <div className="panel-heading">
        <h2>Stage {stage.stageNumber}</h2>
        <span>{getStageTypeLabel(stage.type)}</span>
      </div>

      <strong className="stage-name">{stage.name}</strong>
      <p className="stage-description">{stage.description}</p>

      <div className="stage-meta-grid">
        <div>
          <span>콘셉트</span>
          <strong>{getStageThemeLabel(stage.theme)}</strong>
        </div>
        <div>
          <span>몬스터</span>
          <strong>{stage.monsterCount}</strong>
        </div>
      </div>

      <div className={`stage-recommendation stage-${recommendedEvolution.element}`}>
        <span>추천 진화</span>
        <strong>{recommendedEvolution.name}</strong>
        <em>{bonusLabel}</em>
      </div>

      <div className="stage-current-row">
        <div>
          <span>현재 진화</span>
          <strong>{currentEvolution.name}</strong>
        </div>
        <em className={isBonusActive ? "stage-bonus-active" : "stage-bonus-inactive"}>
          {isBonusActive ? "보너스 적용 중" : "보너스 미적용"}
        </em>
      </div>

      <p className="stage-bonus-note">
        {isBonusActive
          ? `${bonusLabel} 효과가 현재 전투 능력치에 반영되었습니다.`
          : "추천 진화가 아니어도 전투는 계속 진행됩니다."}
      </p>
    </section>
  );
}
