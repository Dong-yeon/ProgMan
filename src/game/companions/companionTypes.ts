import type { FrogEvolutionId } from "../types/frog";
import type { RegionId } from "../types/region";

export type CompanionId =
  | "support_rain_frog"
  | "support_fire_frog"
  | "support_wood_frog"
  | "pet_snail"
  | "pet_firefly";

export type CompanionType = "support_frog" | "pet";

export type CompanionEffectType =
  | "attack_percent"
  | "hp_percent"
  | "defense_percent"
  | "gold_gain_percent"
  | "exp_gain_percent"
  | "skill_damage_percent"
  | "offline_reward_percent";

export interface CompanionEffect {
  type: CompanionEffectType;
  value: number;
}

export type CompanionUnlockCondition =
  | { type: "starter" }
  | {
      type: "evolution_memory_level";
      evolutionId: FrogEvolutionId;
      level: number;
    }
  | { type: "clear_stage"; stageId: string }
  | { type: "clear_region"; regionId: RegionId };

export interface CompanionDefinition {
  id: CompanionId;
  name: string;
  type: CompanionType;
  description: string;
  unlockCondition: CompanionUnlockCondition;
  effects: CompanionEffect[];
  spriteSheetId?: string;
}

export interface CompanionSaveData {
  unlockedCompanionIds: CompanionId[];
  equippedCompanionIds: CompanionId[];
}

export interface AggregatedCompanionBonuses {
  attackPercent: number;
  hpPercent: number;
  defensePercent: number;
  goldGainPercent: number;
  expGainPercent: number;
  skillDamagePercent: number;
  offlineRewardPercent: number;
}
