import type { BattleActor } from "../types/actor";
import { getHopRenderOffsetY } from "./jumpMotion";

export function getActorDistance(a: BattleActor, b: BattleActor): number {
  return Math.abs(a.x - b.x);
}

export function moveActorTowardTarget(
  actor: BattleActor,
  target: BattleActor,
  deltaMs: number,
  elapsedMs: number,
): BattleActor {
  const distance = getActorDistance(actor, target);
  const safeDistance = Math.max(0, distance - actor.attackRange);

  if (safeDistance <= 0) {
    return {
      ...actor,
      state: "idle",
      renderOffsetY: getHopRenderOffsetY(elapsedMs, "idle"),
    };
  }

  const direction = target.x >= actor.x ? "right" : "left";
  const directionSign = direction === "right" ? 1 : -1;
  const movement = Math.min(safeDistance, actor.moveSpeed * (deltaMs / 1000));
  const nextState = "hop";

  return {
    ...actor,
    x: actor.x + movement * directionSign,
    state: nextState,
    direction,
    renderOffsetY: getHopRenderOffsetY(elapsedMs, nextState),
  };
}
