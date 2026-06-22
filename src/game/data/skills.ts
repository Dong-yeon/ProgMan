export interface SkillDefinition {
  id: string;
  name: string;
  description: string;
  cooldownMs: number;
  damageMultiplier: number;
  targetTeam: "enemy" | "ally" | "self";
  priority: number;
  effectType: "damage" | "sustain_attack" | "burst_attack" | "guard_attack";
  hitDelayMs: number;
  selfHealRatio?: number;
  guardDurationMs?: number;
  guardDamageReduction?: number;
}

export const SKILLS: Record<string, SkillDefinition> = {
  hop_slam: {
    id: "hop_slam",
    name: "폴짝 내려찍기",
    description: "높게 뛰어올라 목표를 향해 내려찍는 개굴이의 기본 기술.",
    cooldownMs: 3200,
    damageMultiplier: 1.35,
    targetTeam: "enemy",
    priority: 1,
    effectType: "damage",
    hitDelayMs: 210,
  },
  rain_splash: {
    id: "rain_splash",
    name: "빗방울 튀기기",
    description: "비 속성으로 젖은 충격을 남기는 진화 스킬 후보.",
    cooldownMs: 4200,
    damageMultiplier: 0.95,
    targetTeam: "enemy",
    priority: 20,
    effectType: "sustain_attack",
    hitDelayMs: 230,
    selfHealRatio: 0.35,
  },
  ember_hop: {
    id: "ember_hop",
    name: "불씨 폴짝",
    description: "짧은 도약 뒤 뜨거운 불씨를 터뜨리는 진화 스킬 후보.",
    cooldownMs: 3800,
    damageMultiplier: 1.75,
    targetTeam: "enemy",
    priority: 30,
    effectType: "burst_attack",
    hitDelayMs: 190,
  },
  leaf_guard: {
    id: "leaf_guard",
    name: "잎새 가드",
    description: "나뭇잎의 탄성으로 버티며 반격을 준비하는 진화 스킬 후보.",
    cooldownMs: 5000,
    damageMultiplier: 1.05,
    targetTeam: "enemy",
    priority: 25,
    effectType: "guard_attack",
    hitDelayMs: 220,
    guardDurationMs: 2600,
    guardDamageReduction: 0.35,
  },
};
