import type { CSSProperties } from "react";
import { getFieldXPercent } from "../../game/rendering/fieldCoordinates";
import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";

type EffectStyle = CSSProperties & {
  "--effect-duration-ms"?: string;
};

export function getEffectStyle(
  event: CombatFeedbackEvent,
  yOffset = 0,
): EffectStyle {
  return {
    left: `${getFieldXPercent(event.x)}%`,
    top: `${event.y + yOffset}px`,
    "--effect-duration-ms": `${event.durationMs}ms`,
  };
}
