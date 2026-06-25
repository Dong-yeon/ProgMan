import { FROG_EVOLUTIONS } from "../../game/data/frogEvolutions";
import { REGIONS } from "../../game/data/regions";
import { STAGES } from "../../game/data/stages";
import {
  getRegionProgress,
  isRegionUnlocked,
} from "../../game/logic/regionLogic";
import type { RegionDefinition } from "../../game/types/region";
import type { StageDefinition } from "../../game/types/stage";

interface RegionPanelProps {
  currentRegion: RegionDefinition;
  currentStage: StageDefinition;
  clearedStageIds: string[];
}

function getStageName(stageId: string): string {
  return STAGES.find((stage) => stage.id === stageId)?.name ?? stageId;
}

function getRemainingStagesToBoss(
  region: RegionDefinition,
  currentStage: StageDefinition,
): number {
  const currentStageIndex = region.stageIds.indexOf(currentStage.id);
  const bossStageIndex = region.stageIds.indexOf(region.bossStageId);

  if (currentStageIndex < 0 || bossStageIndex < 0) {
    return 0;
  }

  return Math.max(0, bossStageIndex - currentStageIndex);
}

export function RegionPanel({
  currentRegion,
  currentStage,
  clearedStageIds,
}: RegionPanelProps) {
  const progress = getRegionProgress(currentRegion, clearedStageIds);
  const remainingStagesToBoss = getRemainingStagesToBoss(currentRegion, currentStage);
  const recommendedName =
    FROG_EVOLUTIONS[currentRegion.recommendedEvolutionId]?.name ??
    currentRegion.recommendedEvolutionId;
  const secondaryNames = (currentRegion.secondaryRecommendedEvolutionIds ?? [])
    .map((evolutionId) => FROG_EVOLUTIONS[evolutionId]?.name ?? evolutionId)
    .join(" / ");

  return (
    <section className={`panel region-panel region-${currentRegion.id}`}>
      <div className="panel-heading">
        <h2>{currentRegion.name}</h2>
        <span>
          {progress.clearedStageCount}/{progress.totalStageCount}
        </span>
      </div>

      <p>{currentRegion.description}</p>

      <div className="region-progress-bar" aria-label="Region progress">
        <span
          style={{
            width: `${Math.min(
              100,
              (progress.clearedStageCount / progress.totalStageCount) * 100,
            )}%`,
          }}
        />
      </div>

      <div className="region-meta-grid">
        <div className="region-recommendation-cell">
          <span>지역 추천 진화</span>
          <strong>{recommendedName}</strong>
          {secondaryNames ? <em>보조 선택: {secondaryNames}</em> : null}
        </div>
        <div>
          <span>지역 보스</span>
          <strong>{getStageName(currentRegion.bossStageId)}</strong>
        </div>
        <div>
          <span>보스까지</span>
          <strong>{remainingStagesToBoss === 0 ? "현재" : `${remainingStagesToBoss} stage`}</strong>
        </div>
        <div>
          <span>진행 상태</span>
          <strong>{progress.bossCleared ? "지역 클리어" : "진행 중"}</strong>
        </div>
      </div>

      <ol className="region-unlock-list">
        {REGIONS.map((region) => {
          const unlocked = isRegionUnlocked(region.id, clearedStageIds);
          return (
            <li key={region.id} className={unlocked ? "unlocked" : "locked"}>
              <span>{region.name}</span>
              <em>{unlocked ? "해금" : "잠김"}</em>
            </li>
          );
        })}
      </ol>
    </section>
  );
}
