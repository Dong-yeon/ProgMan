import type { FrogCharacter } from "../types/frog";
import type { GameMode } from "../types/game";
import type { StageDefinition } from "../types/stage";
import type { TutorialContext } from "./tutorialTypes";

export interface CreateTutorialContextInput {
  mode: GameMode;
  frog: FrogCharacter;
  wave: number;
  stage: StageDefinition;
  showEvolution: boolean;
  showDevolution: boolean;
  isStageBonusActive: boolean;
  isRecommendationGuideOnly: boolean;
  hasPendingOfflineReward: boolean;
}

export function createTutorialContext({
  mode,
  frog,
  wave,
  stage,
  showEvolution,
  showDevolution,
  isStageBonusActive,
  isRecommendationGuideOnly,
  hasPendingOfflineReward,
}: CreateTutorialContextInput): TutorialContext {
  return {
    mode,
    frogLevel: frog.level,
    frogEvolutionId: frog.evolutionId,
    wave,
    stage,
    showEvolution,
    showDevolution,
    isStageBonusActive,
    isRecommendationGuideOnly,
    hasPendingOfflineReward,
  };
}
