import type { FrogEvolution, FrogEvolutionId } from "../types/frog";

export const FROG_EVOLUTIONS: Record<FrogEvolutionId, FrogEvolution> = {
  base_frog: {
    id: "base_frog",
    name: "개굴이",
    element: "neutral",
    description: "아직 진화하지 않은 기본 개굴이. 균형 잡힌 능력치를 가진다.",
    hpMultiplier: 1,
    attackMultiplier: 1,
    defenseMultiplier: 1,
    skillIds: ["hop_slam"],
  },
  rain_frog: {
    id: "rain_frog",
    name: "비개굴이",
    element: "rain",
    description: "빗방울을 머금은 개굴이. 체력과 안정성이 조금 높다.",
    hpMultiplier: 1.18,
    attackMultiplier: 0.96,
    defenseMultiplier: 1.08,
    skillIds: ["hop_slam", "rain_splash"],
  },
  fire_frog: {
    id: "fire_frog",
    name: "불개굴이",
    element: "fire",
    description: "불씨처럼 튀어 오르는 개굴이. 공격력이 가장 높다.",
    hpMultiplier: 0.94,
    attackMultiplier: 1.28,
    defenseMultiplier: 0.9,
    skillIds: ["hop_slam", "ember_hop"],
  },
  wood_frog: {
    id: "wood_frog",
    name: "나무개굴이",
    element: "wood",
    description: "잎과 줄기의 힘을 두른 개굴이. 방어와 체력이 좋다.",
    hpMultiplier: 1.3,
    attackMultiplier: 0.9,
    defenseMultiplier: 1.22,
    skillIds: ["hop_slam", "leaf_guard"],
  },
};

export const EVOLUTION_CHOICES: FrogEvolutionId[] = [
  "rain_frog",
  "fire_frog",
  "wood_frog",
];
