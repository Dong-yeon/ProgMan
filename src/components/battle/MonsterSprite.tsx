import { getMonsterPixelFrame } from "../../game/data/pixelSprites";
import type { BattleActor } from "../../game/types/actor";
import { PixelSprite } from "./PixelSprite";

interface MonsterSpriteProps {
  actor: BattleActor;
}

export function MonsterSprite({ actor }: MonsterSpriteProps) {
  const hpRatio = actor.maxHp > 0 ? actor.hp / actor.maxHp : 0;

  return (
    <div
      className={`sprite monster-sprite pixel-sprite state-${actor.state}`}
      style={{
        left: `${actor.x}px`,
        top: `${actor.baseY + actor.renderOffsetY}px`,
      }}
    >
      <div className="monster-health">
        <span style={{ width: `${Math.max(0, hpRatio) * 100}%` }} />
      </div>
      <PixelSprite frame={getMonsterPixelFrame(actor.state)} label={actor.name} />
      <div className="sprite-shadow" />
    </div>
  );
}
