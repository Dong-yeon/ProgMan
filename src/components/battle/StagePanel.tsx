import { getBossDefinition } from "../../game/data/bosses";
import type { EvolutionAffinityResult } from "../../game/logic/recommendationLogic";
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
  regionRecommendedEvolution: FrogEvolution;
  overrideRecommendedEvolution?: FrogEvolution;
  secondaryRecommendedEvolutions: FrogEvolution[];
  currentEvolution: FrogEvolution;
  affinity: EvolutionAffinityResult;
}

function getCurrentRecommendationLabel(affinity: EvolutionAffinityResult): string {
  if (affinity.activeSource === "region") {
    return "지역 보너스 적용 중";
  }

  if (affinity.activeSource === "stage_override") {
    return "특수 추천 보너스 적용 중";
  }

  if (affinity.activeSource === "secondary") {
    return "보조 추천, 보너스 없음";
  }

  return "추천 보너스 미적용";
}

export function StagePanel({
  stage,
  region,
  regionRecommendedEvolution,
  overrideRecommendedEvolution,
  secondaryRecommendedEvolutions,
  currentEvolution,
  affinity,
}: StagePanelProps) {
  const bonusLabel = getStageBonusLabel(stage.bonusType, stage.bonusValue);
  const firstClearReward = calculateStageClearReward(stage, true);
  const boss = getBossDefinition(stage.bossId);
  const secondaryNames = secondaryRecommendedEvolutions
    .map((evolution) => evolution.name)
    .join(" / ");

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
          <span>테마</span>
          <strong>{getStageThemeLabel(stage.theme)}</strong>
        </div>
        <div>
          <span>목표</span>
          <strong>{getStageClearConditionLabel(stage.clearCondition)}</strong>
        </div>
        <div>
          <span>Wave</span>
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
        className={`stage-recommendation stage-${regionRecommendedEvolution.element} ${
          overrideRecommendedEvolution
            ? "stage-recommendation-override"
            : "stage-recommendation-region"
        }`}
        data-tutorial-key="stage_recommendation"
      >
        <span>현재 지역 추천 진화</span>
        <strong>{regionRecommendedEvolution.name}</strong>
        {overrideRecommendedEvolution ? (
          <small>특수 추천: {overrideRecommendedEvolution.name}</small>
        ) : null}
        <em>{bonusLabel}</em>
      </div>

      {secondaryNames ? (
        <p className="stage-secondary-note">
          이번 스테이지는 {secondaryNames}도 괜찮습니다. 보조 추천은 안내만 제공하고 전투 보너스는
          적용하지 않습니다.
        </p>
      ) : null}

      <div className="stage-current-row">
        <div>
          <span>현재 진화</span>
          <strong>{currentEvolution.name}</strong>
        </div>
        <em
          className={
            affinity.isCombatBonusActive ? "stage-bonus-active" : "stage-bonus-inactive"
          }
        >
          {getCurrentRecommendationLabel(affinity)}
        </em>
      </div>

      <p className="stage-bonus-note">
        {affinity.isCombatBonusActive
          ? `${bonusLabel} 효과가 현재 전투 능력치에 반영되어 있습니다.`
          : affinity.isGuideOnly
            ? "현재 진화도 보조 추천에 맞지만, 지역/특수 추천 보너스는 적용되지 않습니다."
            : "현재 진화로도 클리어할 수 있지만, 이 지역의 추천 진화가 더 유리합니다."}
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
