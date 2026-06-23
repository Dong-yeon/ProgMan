import { EMPTY_COMPANION_BONUSES } from "./companionConfig";
import { getCompanionDefinition } from "./companionDefinitions";
import { sanitizeCompanionSaveData } from "./companionEquipLogic";
import type {
  AggregatedCompanionBonuses,
  CompanionEffectType,
  CompanionSaveData,
} from "./companionTypes";
import type { ResolvedFrogStats } from "../types/frog";

function addEffect(
  bonuses: AggregatedCompanionBonuses,
  type: CompanionEffectType,
  value: number,
): void {
  if (type === "attack_percent") {
    bonuses.attackPercent += value;
  } else if (type === "hp_percent") {
    bonuses.hpPercent += value;
  } else if (type === "defense_percent") {
    bonuses.defensePercent += value;
  } else if (type === "gold_gain_percent") {
    bonuses.goldGainPercent += value;
  } else if (type === "exp_gain_percent") {
    bonuses.expGainPercent += value;
  } else if (type === "skill_damage_percent") {
    bonuses.skillDamagePercent += value;
  } else if (type === "offline_reward_percent") {
    bonuses.offlineRewardPercent += value;
  }
}

export function calculateCompanionBonuses(
  state: CompanionSaveData | null | undefined,
): AggregatedCompanionBonuses {
  const sanitized = sanitizeCompanionSaveData(state);
  const bonuses = { ...EMPTY_COMPANION_BONUSES };

  for (const companionId of sanitized.equippedCompanionIds) {
    const companion = getCompanionDefinition(companionId);

    for (const effect of companion.effects) {
      addEffect(bonuses, effect.type, effect.value);
    }
  }

  return bonuses;
}

export function applyCompanionCombatBonuses(
  stats: ResolvedFrogStats,
  bonuses: AggregatedCompanionBonuses = EMPTY_COMPANION_BONUSES,
): ResolvedFrogStats {
  return {
    ...stats,
    maxHp: Math.round(stats.maxHp * (1 + Math.max(0, bonuses.hpPercent))),
    attack: Math.round(stats.attack * (1 + Math.max(0, bonuses.attackPercent))),
    defense: Math.round(stats.defense * (1 + Math.max(0, bonuses.defensePercent))),
    skillDamageMultiplier:
      stats.skillDamageMultiplier * (1 + Math.max(0, bonuses.skillDamagePercent)),
  };
}

function formatPercent(value: number): string {
  return `${Math.round(value * 100)}%`;
}

export function getCompanionBonusSummary(
  bonuses: AggregatedCompanionBonuses,
): string {
  const labels: string[] = [];

  if (bonuses.attackPercent > 0) {
    labels.push(`공격 +${formatPercent(bonuses.attackPercent)}`);
  }

  if (bonuses.hpPercent > 0) {
    labels.push(`HP +${formatPercent(bonuses.hpPercent)}`);
  }

  if (bonuses.defensePercent > 0) {
    labels.push(`방어 +${formatPercent(bonuses.defensePercent)}`);
  }

  if (bonuses.skillDamagePercent > 0) {
    labels.push(`스킬 +${formatPercent(bonuses.skillDamagePercent)}`);
  }

  if (bonuses.goldGainPercent > 0) {
    labels.push(`골드 +${formatPercent(bonuses.goldGainPercent)}`);
  }

  if (bonuses.expGainPercent > 0) {
    labels.push(`EXP +${formatPercent(bonuses.expGainPercent)}`);
  }

  if (bonuses.offlineRewardPercent > 0) {
    labels.push(`오프라인 +${formatPercent(bonuses.offlineRewardPercent)}`);
  }

  return labels.length > 0 ? labels.join(" / ") : "보조 보너스 없음";
}
