import type { FrogCharacter } from "../types/frog";
import type { GameMode } from "../types/game";
import { createInitialLotusHeart } from "../logic/lotusHeartLogic";

export function createInitialFrogCharacter(mode: GameMode = "normal"): FrogCharacter {
  const level = mode === "test" ? 10 : 1;

  return {
    id: "frog-hero",
    baseName: "개굴이",
    level,
    exp: 0,
    evolutionId: "base_frog",
    lotusHeart: createInitialLotusHeart(),
    baseHp: 120,
    baseAttack: 18,
    baseDefense: 7,
    skillIds: ["hop_slam"],
  };
}
