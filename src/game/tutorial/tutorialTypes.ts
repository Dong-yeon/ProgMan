import type { CompanionId } from "../companions/companionTypes";
import type { FrogEvolutionId } from "../types/frog";
import type { GameMode } from "../types/game";
import type { StageDefinition } from "../types/stage";

export type TutorialStepId =
  | "first_battle"
  | "first_level_up"
  | "evolution_available"
  | "first_evolution"
  | "recommended_evolution"
  | "first_defeat"
  | "lotus_heart_memory"
  | "first_devolution"
  | "first_boss"
  | "first_boss_clear"
  | "first_companion_unlock"
  | "first_offline_reward";

export type TutorialDisplayType = "coach_message" | "inline_overlay_note";

export type TutorialTargetUiKey =
  | "battle_hud"
  | "stage_recommendation"
  | "evolution_panel"
  | "lotus_heart_panel"
  | "defeat_overlay"
  | "companion_panel"
  | "offline_reward"
  | "boss_hud";

export interface TutorialStepDefinition {
  id: TutorialStepId;
  title: string;
  message: string;
  displayType: TutorialDisplayType;
  targetUiKey?: TutorialTargetUiKey;
  priority: number;
  once: true;
}

export interface TutorialSaveData {
  completedStepIds: TutorialStepId[];
  dismissedStepIds: TutorialStepId[];
  disabled: boolean;
}

export type TutorialSignal =
  | { type: "game_start" }
  | { type: "battle_started" }
  | { type: "level_up"; level: number }
  | { type: "evolution_available" }
  | { type: "evolution_changed"; evolutionId: FrogEvolutionId }
  | { type: "recommended_mismatch"; stageId: string }
  | { type: "defeat"; stageId: string; evolutionId: FrogEvolutionId }
  | { type: "lotus_memory"; amount: number; source: string }
  | { type: "devolution_available" }
  | { type: "boss_enter"; stageId: string }
  | { type: "boss_clear"; stageId: string }
  | { type: "companion_unlocked"; companionId: CompanionId }
  | { type: "offline_reward_available" };

export interface TutorialContext {
  mode: GameMode;
  frogLevel: number;
  frogEvolutionId: FrogEvolutionId;
  wave: number;
  stage: StageDefinition;
  showEvolution: boolean;
  showDevolution: boolean;
  isStageBonusActive: boolean;
  isRecommendationGuideOnly: boolean;
  hasPendingOfflineReward: boolean;
}
