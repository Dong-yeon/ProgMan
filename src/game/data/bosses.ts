import type { BossDefinition, BossId } from "../types/boss";

export const BOSSES: Record<BossId, BossDefinition> = {
  cloud_toad: {
    id: "cloud_toad",
    name: "먹구름 두꺼비",
    description: "빗물 숲의 연못을 짙은 구름으로 덮는 거대한 물의 보스입니다.",
    element: "rain",
    recommendedEvolutionId: "rain_frog",
    hpMultiplier: 2.7,
    attackMultiplier: 1.22,
    defenseMultiplier: 1.18,
    bossAttackCooldownMs: 1900,
    firstClearRewardMultiplier: 3,
    repeatClearRewardMultiplier: 1.5,
    spriteSheetId: "leaf_dummy",
  },
  volcanic_lizard: {
    id: "volcanic_lizard",
    name: "화산 도마뱀",
    description: "불씨 동굴의 심장부에서 달궈진 바위를 지키는 단일 강적입니다.",
    element: "fire",
    recommendedEvolutionId: "fire_frog",
    hpMultiplier: 3,
    attackMultiplier: 1.34,
    defenseMultiplier: 1.12,
    bossAttackCooldownMs: 1750,
    firstClearRewardMultiplier: 3,
    repeatClearRewardMultiplier: 1.5,
    spriteSheetId: "leaf_dummy",
  },
  thornroot_golem: {
    id: "thornroot_golem",
    name: "가시뿌리 골렘",
    description: "덩굴 습지의 오래된 심장에 뿌리내린 방어형 보스입니다.",
    element: "wood",
    recommendedEvolutionId: "wood_frog",
    hpMultiplier: 3.2,
    attackMultiplier: 1.28,
    defenseMultiplier: 1.28,
    bossAttackCooldownMs: 2050,
    firstClearRewardMultiplier: 3,
    repeatClearRewardMultiplier: 1.5,
    spriteSheetId: "leaf_dummy",
  },
};

export function getBossDefinition(bossId: BossId | undefined): BossDefinition | null {
  return bossId ? BOSSES[bossId] ?? null : null;
}
