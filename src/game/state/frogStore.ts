import { createInitialFrogCharacter } from "../data/frogInitialState";
import { evolveFrog } from "../logic/frogEvolutionLogic";
import type { FrogCharacter, FrogEvolutionId } from "../types/frog";
import type { GameMode } from "../types/game";

export function createFrogStoreState(mode: GameMode = "normal"): FrogCharacter {
  return createInitialFrogCharacter(mode);
}

export function selectFrogEvolution(
  frog: FrogCharacter,
  evolutionId: FrogEvolutionId,
): FrogCharacter {
  return evolveFrog(frog, evolutionId);
}
