import { getFrogPixelFrame } from "../../game/data/pixelSprites";
import type { BattleActor } from "../../game/types/actor";
import type { FrogEvolution } from "../../game/types/frog";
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
  const directionScale = actor.direction === "left" ? -1 : 1;

  return (
    <div
      className={`sprite frog-sprite pixel-sprite ${elementClassName[evolution.element]} state-${actor.state}`}
      style={{
        left: `${actor.x}px`,
        top: `${actor.baseY + actor.renderOffsetY}px`,
        transform: `translate(-50%, -100%) scaleX(${directionScale})`,
      }}
    >
      <div className="sprite-shadow" />
      <PixelSprite frame={getFrogPixelFrame(evolution.element, actor.state)} label={actor.name} />
      <div className="element-aura" />
    </div>
  );
}
