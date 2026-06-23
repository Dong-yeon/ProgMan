import { getMonsterPixelFrame } from "../../game/data/pixelSprites";
import { getAnimationKeyForActorState } from "../../game/rendering/animationStateMap";
import { getFieldXPercent } from "../../game/rendering/fieldCoordinates";
import { getMonsterSpriteSheet } from "../../game/rendering/spriteDefinitions";
import type { BattleActor } from "../../game/types/actor";
import { SpriteAnimator } from "../sprite/SpriteAnimator";
import { PixelSprite } from "./PixelSprite";

interface MonsterSpriteProps {
  actor: BattleActor;
}

export function MonsterSprite({ actor }: MonsterSpriteProps) {
  const hpRatio = actor.maxHp > 0 ? actor.hp / actor.maxHp : 0;
  const fallbackFrame = getMonsterPixelFrame(actor.state);
  const sheet = getMonsterSpriteSheet();

  return (
    <div
      className={`sprite monster-sprite pixel-sprite state-${actor.state}${
        actor.isBoss ? " boss-monster-sprite" : ""
      }`}
      style={{
        left: `${getFieldXPercent(actor.x)}%`,
        top: `${actor.baseY + actor.renderOffsetY}px`,
      }}
    >
      <div className="monster-health">
        <span style={{ width: `${Math.max(0, hpRatio) * 100}%` }} />
      </div>
      <SpriteAnimator
        sheet={sheet}
        animationKey={getAnimationKeyForActorState(actor.state)}
        direction={actor.direction}
        label={actor.name}
        fallback={<PixelSprite frame={fallbackFrame} label={actor.name} />}
      />
      <div className="sprite-shadow" />
    </div>
  );
}
