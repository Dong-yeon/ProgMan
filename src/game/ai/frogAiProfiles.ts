import type { FrogEvolutionId } from "../types/frog";
import type { FrogAiProfile } from "./frogAiTypes";

export const FROG_AI_PROFILES: Record<FrogEvolutionId, FrogAiProfile> = {
  base_frog: {
    evolutionId: "base_frog",
    targetPriorities: ["nearest"],
    skillRules: [
      {
        skillId: "hop_slam",
        priority: 10,
        conditions: ["always_when_ready"],
        reason: "기본 스킬 준비",
      },
    ],
  },
  rain_frog: {
    evolutionId: "rain_frog",
    targetPriorities: ["lowest_hp", "swarm_center", "nearest"],
    preferredStageTypes: ["swarm"],
    skillRules: [
      {
        skillId: "rain_splash",
        priority: 50,
        conditions: ["stage_type_swarm"],
        reason: "무리 스테이지 광역 대응",
      },
      {
        skillId: "rain_splash",
        priority: 42,
        conditions: ["enemy_count_at_least_2"],
        reason: "다수 웨이브 처리",
      },
      {
        skillId: "rain_splash",
        priority: 18,
        conditions: ["always_when_ready"],
        reason: "빗방울 스킬 견제",
      },
    ],
  },
  fire_frog: {
    evolutionId: "fire_frog",
    targetPriorities: ["boss_first", "highest_hp", "nearest"],
    preferredStageTypes: ["boss"],
    skillRules: [
      {
        skillId: "ember_hop",
        priority: 55,
        conditions: ["stage_type_boss"],
        reason: "보스 폭딜",
      },
      {
        skillId: "ember_hop",
        priority: 44,
        conditions: ["target_hp_above_50_percent"],
        reason: "높은 체력 압박",
      },
      {
        skillId: "ember_hop",
        priority: 20,
        conditions: ["always_when_ready"],
        reason: "불씨 스킬 돌파",
      },
    ],
  },
  wood_frog: {
    evolutionId: "wood_frog",
    targetPriorities: ["highest_attack", "nearest"],
    preferredStageTypes: ["survival"],
    skillRules: [
      {
        skillId: "leaf_guard",
        priority: 60,
        conditions: ["self_hp_below_50_percent"],
        reason: "위험 체력 방어",
      },
      {
        skillId: "leaf_guard",
        priority: 44,
        conditions: ["stage_type_survival"],
        reason: "생존 스테이지 방어",
      },
      {
        skillId: "leaf_guard",
        priority: 34,
        conditions: ["target_attack_above_self_defense"],
        reason: "강한 적 방어",
      },
    ],
  },
};

export function getFrogAiProfile(evolutionId: FrogEvolutionId): FrogAiProfile {
  return FROG_AI_PROFILES[evolutionId] ?? FROG_AI_PROFILES.base_frog;
}
