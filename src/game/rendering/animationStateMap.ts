import type { ActorState } from "../types/actor";
import type { AnimationKey, SpriteAnimationClip, SpriteSheetDefinition } from "./spriteTypes";

export function getAnimationKeyForActorState(state: ActorState): AnimationKey {
  if (state === "downed") {
    return "dead";
  }

  return state;
}

export function getAnimationClip(
  sheet: SpriteSheetDefinition,
  animationKey: AnimationKey,
): SpriteAnimationClip | null {
  return (
    sheet.animations[animationKey] ??
    sheet.animations.idle ??
    null
  );
}
