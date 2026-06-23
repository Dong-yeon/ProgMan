import { getFieldXPercent } from "../../game/rendering/fieldCoordinates";
import type { BattleActor } from "../../game/types/actor";
import type { CompanionDefinition } from "../../game/companions/companionTypes";

interface CompanionFollowerSpriteProps {
  frogActor: BattleActor;
  companion: CompanionDefinition;
}

export function CompanionFollowerSprite({
  frogActor,
  companion,
}: CompanionFollowerSpriteProps) {
  const offsetX = frogActor.direction === "left" ? 42 : -42;
  const followerX = frogActor.x + offsetX;
  const followerLabel = companion.name.slice(0, 1);

  return (
    <div
      className={`companion-follower companion-${companion.type}`}
      aria-label={companion.name}
      style={{
        left: `${getFieldXPercent(followerX)}%`,
        top: `${frogActor.baseY + frogActor.renderOffsetY + 10}px`,
      }}
    >
      <span>{followerLabel}</span>
      <div className="sprite-shadow" />
    </div>
  );
}
