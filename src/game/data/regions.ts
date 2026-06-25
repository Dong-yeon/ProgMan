import type { RegionDefinition, RegionId } from "../types/region";

export const REGIONS: RegionDefinition[] = [
  {
    id: "rain_forest",
    name: "빗물 숲",
    description: "비개굴이의 물결 스킬이 다수 몬스터를 정리하기 좋은 첫 지역입니다.",
    theme: "rain_forest",
    recommendedEvolutionId: "rain_frog",
    secondaryRecommendedEvolutionIds: ["wood_frog"],
    stageIds: [
      "stage_1_rain_forest",
      "stage_2_burning_cave",
      "stage_3_vine_swamp",
      "stage_4_deep_rain_forest",
    ],
    bossStageId: "stage_4_deep_rain_forest",
    backgroundKey: "rain_forest",
  },
  {
    id: "ember_cave",
    name: "불씨 동굴",
    description: "불개굴이가 높은 HP의 강적을 빠르게 무너뜨리기 좋은 화염 지역입니다.",
    theme: "burning_cave",
    recommendedEvolutionId: "fire_frog",
    secondaryRecommendedEvolutionIds: ["rain_frog"],
    stageIds: [
      "stage_5_ember_bridge",
      "stage_6_root_guardian",
      "stage_7_rain_mirror_grove",
      "stage_8_molten_den",
    ],
    bossStageId: "stage_8_molten_den",
    unlockRequirement: {
      type: "clear_boss_stage",
      stageId: "stage_4_deep_rain_forest",
    },
    backgroundKey: "ember_cave",
  },
  {
    id: "vine_swamp",
    name: "덩굴 습지",
    description: "나무개굴이의 방어와 회복 성향이 긴 생존전에 빛나는 습지 지역입니다.",
    theme: "vine_swamp",
    recommendedEvolutionId: "wood_frog",
    secondaryRecommendedEvolutionIds: ["fire_frog"],
    stageIds: [
      "stage_9_ancient_vine_core",
      "stage_10_thorn_pond",
      "stage_11_dry_wood_prison",
      "stage_12_oldwood_heart",
    ],
    bossStageId: "stage_12_oldwood_heart",
    unlockRequirement: {
      type: "clear_boss_stage",
      stageId: "stage_8_molten_den",
    },
    backgroundKey: "vine_swamp",
  },
];

export const REGIONS_BY_ID: Record<RegionId, RegionDefinition> = REGIONS.reduce(
  (regionsById, region) => {
    regionsById[region.id] = region;
    return regionsById;
  },
  {} as Record<RegionId, RegionDefinition>,
);
