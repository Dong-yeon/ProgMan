import { isActorDefeated, type ActorState } from "../types/actor";

export function getHopRenderOffsetY(elapsedMs: number, state: ActorState): number {
  if (isActorDefeated({ state }) || state === "idle") {
    return 0;
  }

  if (state === "attack" || state === "skill") {
    const attackPhase = (elapsedMs % 360) / 360;
    return -Math.sin(attackPhase * Math.PI) * 22;
  }

  const phase = (elapsedMs % 460) / 460;
  return -Math.sin(phase * Math.PI) * 18;
}
