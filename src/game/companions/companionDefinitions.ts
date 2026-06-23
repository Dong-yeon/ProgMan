import type {
  CompanionDefinition,
  CompanionEffect,
  CompanionId,
  CompanionType,
  CompanionUnlockCondition,
} from "./companionTypes";

export const COMPANION_DEFINITIONS: CompanionDefinition[] = [
  {
    id: "support_rain_frog",
    name: "비개굴이의 메아리",
    type: "support_frog",
    description: "비개굴이가 남긴 전투 기억이 스킬 피해를 살짝 밀어줍니다.",
    unlockCondition: {
      type: "evolution_memory_level",
      evolutionId: "rain_frog",
      level: 1,
    },
    effects: [{ type: "skill_damage_percent", value: 0.03 }],
  },
  {
    id: "support_fire_frog",
    name: "불개굴이의 불씨",
    type: "support_frog",
    description: "뜨거운 불씨가 메인 개굴이의 공격력을 보조합니다.",
    unlockCondition: {
      type: "evolution_memory_level",
      evolutionId: "fire_frog",
      level: 1,
    },
    effects: [{ type: "attack_percent", value: 0.05 }],
  },
  {
    id: "support_wood_frog",
    name: "나무개굴이의 잎사귀",
    type: "support_frog",
    description: "튼튼한 잎사귀가 최대 체력을 조금 올려줍니다.",
    unlockCondition: {
      type: "evolution_memory_level",
      evolutionId: "wood_frog",
      level: 1,
    },
    effects: [{ type: "hp_percent", value: 0.05 }],
  },
  {
    id: "pet_snail",
    name: "달팽이 펫",
    type: "pet",
    description: "느긋하지만 꼼꼼한 달팽이가 클리어 골드를 조금 더 챙깁니다.",
    unlockCondition: { type: "clear_stage", stageId: "stage_1_rain_forest" },
    effects: [{ type: "gold_gain_percent", value: 0.03 }],
  },
  {
    id: "pet_firefly",
    name: "반딧불이 펫",
    type: "pet",
    description: "작은 빛이 전투 경험을 더 또렷하게 남깁니다.",
    unlockCondition: { type: "clear_stage", stageId: "stage_3_vine_swamp" },
    effects: [{ type: "exp_gain_percent", value: 0.03 }],
  },
];

export const COMPANION_IDS = COMPANION_DEFINITIONS.map(
  (companion) => companion.id,
);

export const COMPANIONS_BY_ID = COMPANION_DEFINITIONS.reduce<
  Record<CompanionId, CompanionDefinition>
>((companions, companion) => {
  companions[companion.id] = companion;
  return companions;
}, {} as Record<CompanionId, CompanionDefinition>);

const COMPANION_TYPE_LABELS: Record<CompanionType, string> = {
  support_frog: "보조 개굴이",
  pet: "펫",
};

export function getCompanionDefinition(
  companionId: CompanionId,
): CompanionDefinition {
  return COMPANIONS_BY_ID[companionId];
}

export function isCompanionId(value: unknown): value is CompanionId {
  return (
    typeof value === "string" &&
    COMPANION_IDS.includes(value as CompanionId)
  );
}

export function getCompanionTypeLabel(type: CompanionType): string {
  return COMPANION_TYPE_LABELS[type];
}

function formatPercent(value: number): string {
  return `${Math.round(value * 100)}%`;
}

export function getCompanionEffectLabel(effect: CompanionEffect): string {
  const value = formatPercent(effect.value);

  if (effect.type === "attack_percent") {
    return `공격력 +${value}`;
  }

  if (effect.type === "hp_percent") {
    return `최대 HP +${value}`;
  }

  if (effect.type === "defense_percent") {
    return `방어력 +${value}`;
  }

  if (effect.type === "gold_gain_percent") {
    return `클리어 골드 +${value}`;
  }

  if (effect.type === "exp_gain_percent") {
    return `클리어 EXP +${value}`;
  }

  if (effect.type === "skill_damage_percent") {
    return `스킬 피해 +${value}`;
  }

  return `오프라인 보상 +${value}`;
}

export function getCompanionEffectsLabel(
  effects: CompanionEffect[],
): string {
  return effects.map(getCompanionEffectLabel).join(" / ");
}

export function getCompanionUnlockLabel(
  condition: CompanionUnlockCondition,
): string {
  if (condition.type === "starter") {
    return "처음부터 해금";
  }

  if (condition.type === "clear_stage") {
    const stageNumber = condition.stageId.match(/stage_(\d+)/)?.[1];
    return stageNumber ? `Stage ${stageNumber} 클리어` : `${condition.stageId} 클리어`;
  }

  if (condition.type === "clear_region") {
    return `${condition.regionId} 지역 클리어`;
  }

  const evolutionLabel: Record<typeof condition.evolutionId, string> = {
    base_frog: "개굴이",
    rain_frog: "비개굴이",
    fire_frog: "불개굴이",
    wood_frog: "나무개굴이",
  };

  return `${evolutionLabel[condition.evolutionId]} 기억 Lv.${condition.level}`;
}
