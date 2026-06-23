import { getBossDefinition } from "../../game/data/bosses";
import {
  getStageBonusLabel,
  getStageClearConditionLabel,
  getStageThemeLabel,
  getStageTypeLabel,
} from "../../game/logic/stageLogic";
import { calculateStageClearReward } from "../../game/logic/stageRewardLogic";
import type { FrogEvolution } from "../../game/types/frog";
import type { RegionDefinition } from "../../game/types/region";
import type { StageDefinition } from "../../game/types/stage";

interface StagePanelProps {
  stage: StageDefinition;
  region: RegionDefinition;
  recommendedEvolution: FrogEvolution;
  currentEvolution: FrogEvolution;
  isBonusActive: boolean;
}

export function StagePanel({
  stage,
  region,
  recommendedEvolution,
  currentEvolution,
  isBonusActive,
}: StagePanelProps) {
  const bonusLabel = getStageBonusLabel(stage.bonusType, stage.bonusValue);
  const firstClearReward = calculateStageClearReward(stage, true);
  const boss = getBossDefinition(stage.bossId);

  return (
    <section
      className={`panel stage-panel stage-theme-${stage.theme} ${
        stage.isBossStage ? "stage-panel-boss" : ""
      }`}
    >
      <div className="panel-heading">
        <h2>Stage {stage.stageNumber}</h2>
        <span>{stage.isBossStage ? "보스" : getStageTypeLabel(stage.type)}</span>
      </div>

      <strong className="stage-name">{stage.name}</strong>
      <p className="stage-description">{stage.description}</p>

      <div className="stage-meta-grid">
        <div>
          <span>지역</span>
          <strong>{region.name}</strong>
        </div>
        <div>
          <span>콘셉트</span>
          <strong>{getStageThemeLabel(stage.theme)}</strong>
        </div>
        <div>
          <span>목표</span>
          <strong>{getStageClearConditionLabel(stage.clearCondition)}</strong>
        </div>
        <div>
          <span>웨이브</span>
          <strong>{stage.monsterCount}</strong>
        </div>
      </div>

      {boss ? (
        <div className="boss-stage-card">
          <span>지역 보스</span>
          <strong>{boss.name}</strong>
          <em>{boss.description}</em>
        </div>
      ) : null}

      <div
        className={`stage-recommendation stage-${recommendedEvolution.element}`}
        data-tutorial-key="stage_recommendation"
      >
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
          : "추천 진화가 아니어도 전투와 클리어는 계속 가능합니다."}
      </p>

      <div className="stage-reward-preview">
        <span>{stage.isBossStage ? "첫 격파 보상" : "첫 클리어 보상"}</span>
        <strong>
          Gold +{firstClearReward.rewardGold} / EXP +{firstClearReward.rewardExp}
        </strong>
      </div>
    </section>
  );
}
