import { getFrogPixelFrame } from "../../game/data/pixelSprites";
import { getAnimationKeyForActorState } from "../../game/rendering/animationStateMap";
import { getFieldXPercent } from "../../game/rendering/fieldCoordinates";
import { getFrogSpriteSheet } from "../../game/rendering/spriteDefinitions";
import type { BattleActor } from "../../game/types/actor";
import type { FrogEvolution } from "../../game/types/frog";
import { SpriteAnimator } from "../sprite/SpriteAnimator";
import { PixelSprite } from "./PixelSprite";

interface FrogSpriteProps {
  actor: BattleActor;
  evolution: FrogEvolution;
}

const elementClassName: Record<FrogEvolution["element"], string> = {
  neutral: "frog-neutral",
  rain: "frog-rain",
  fire: "frog-fire",
  wood: "frog-wood",
};

export function FrogSprite({ actor, evolution }: FrogSpriteProps) {
  const fallbackFrame = getFrogPixelFrame(evolution.element, actor.state);
  const sheet = getFrogSpriteSheet(evolution.id);

  return (
    <div
      className={`sprite frog-sprite ${elementClassName[evolution.element]} state-${actor.state}`}
      style={{
        left: `${getFieldXPercent(actor.x)}%`,
        top: `${actor.baseY + actor.renderOffsetY}px`,
        transform: "translate(-50%, -100%)",
      }}
    >
      <div className="sprite-shadow" />
      <SpriteAnimator
        sheet={sheet}
        animationKey={getAnimationKeyForActorState(actor.state)}
        direction={actor.direction}
        label={actor.name}
        fallback={<PixelSprite frame={fallbackFrame} label={actor.name} />}
      />
      <div className="element-aura" />
    </div>
  );
}
