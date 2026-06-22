import { getStageBonusLabel } from "../../game/logic/stageLogic";
import type { FrogEvolution } from "../../game/types/frog";
import type { StageDefinition } from "../../game/types/stage";

interface StagePanelProps {
  stage: StageDefinition;
  recommendedEvolution: FrogEvolution;
  isBonusActive: boolean;
}

export function StagePanel({
  stage,
  recommendedEvolution,
  isBonusActive,
}: StagePanelProps) {
  return (
    <section className="panel stage-panel">
      <div className="panel-heading">
        <h2>Stage {stage.stageNumber}</h2>
        <span>{isBonusActive ? "보너스 적용" : "추천 진화"}</span>
      </div>
      <strong className="stage-name">{stage.name}</strong>
      <p>{stage.theme}</p>

      <div className={`stage-recommendation stage-${recommendedEvolution.element}`}>
        <span>추천 개굴이</span>
        <strong>{recommendedEvolution.name}</strong>
        <em>{getStageBonusLabel(stage.bonusType, stage.bonusValue)}</em>
      </div>
    </section>
  );
}
