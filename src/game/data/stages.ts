import type { StageDefinition } from "../types/stage";

export const WAVES_PER_STAGE = 3;

export const STAGES: StageDefinition[] = [
  {
    id: "stage_1_rain_garden",
    stageNumber: 1,
    name: "빗방울 풀숲",
    theme: "촉촉한 풀잎과 얕은 물웅덩이가 이어지는 초반 전장",
    recommendedEvolutionId: "rain_frog",
    bonusType: "hp",
    bonusValue: 1.12,
  },
  {
    id: "stage_2_ember_field",
    stageNumber: 2,
    name: "불씨 들판",
    theme: "따뜻한 불씨가 튀는 붉은 흙길 전장",
    recommendedEvolutionId: "fire_frog",
    bonusType: "attack",
    bonusValue: 1.15,
  },
  {
    id: "stage_3_wood_hollow",
    stageNumber: 3,
    name: "나무 그늘 동굴",
    theme: "굵은 뿌리와 이끼가 방어적인 흐름을 만드는 전장",
    recommendedEvolutionId: "wood_frog",
    bonusType: "defense",
    bonusValue: 1.18,
  },
];
