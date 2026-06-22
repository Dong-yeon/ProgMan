export type FrogEvolutionId =
  | "base_frog"
  | "rain_frog"
  | "fire_frog"
  | "wood_frog";

export type FrogElement = "neutral" | "rain" | "fire" | "wood";

export type EvolutionMemory = Record<FrogEvolutionId, number>;

export interface LotusHeart {
  reviveCount: number;
  memoryExp: EvolutionMemory;
  memoryLevel: EvolutionMemory;
  defeatMemoryClaimed: string[];
  clearMemoryClaimed: string[];
}

export interface FrogCharacter {
  id: string;
  baseName: string;
  level: number;
  exp: number;
  evolutionId: FrogEvolutionId;
  lotusHeart: LotusHeart;
  baseHp: number;
  baseAttack: number;
  baseDefense: number;
  skillIds: string[];
}

export interface FrogEvolution {
  id: FrogEvolutionId;
  name: string;
  element: FrogElement;
  description: string;
  hpMultiplier: number;
  attackMultiplier: number;
  defenseMultiplier: number;
  skillIds: string[];
}

export interface ResolvedFrogStats {
  name: string;
  element: FrogElement;
  maxHp: number;
  attack: number;
  defense: number;
  memoryLevel: number;
  memoryBonusMultiplier: number;
  skillDamageMultiplier: number;
  damageReduction: number;
  skillIds: string[];
}
