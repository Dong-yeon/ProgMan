import type { DamageTextModel } from "./ProgManBattlePage";
import { getFieldXPercent } from "../../game/rendering/fieldCoordinates";

interface DamageTextProps {
  text: DamageTextModel;
}

export function DamageText({ text }: DamageTextProps) {
  const progress = text.ageMs / 900;
  const laneOffset = (text.lane - 1.5) * 14;
  const isHeal = text.kind === "heal";
  const verticalOffset = text.variant === "boss" ? 58 : 78;
  const lift = text.variant === "skill" || text.variant === "boss" ? 40 : 34;

  return (
    <div
      className={`damage-text damage-text-${text.kind} damage-text-${text.variant}`}
      style={{
        left: `calc(${getFieldXPercent(text.x)}% + ${laneOffset}px)`,
        top: `${text.y - verticalOffset - progress * lift}px`,
        opacity: Math.max(0, 1 - progress),
      }}
    >
      {isHeal ? "+" : "-"}
      {text.amount}
    </div>
  );
}
