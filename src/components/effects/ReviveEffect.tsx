import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";
import { getEffectStyle } from "./effectStyle";

interface ReviveEffectProps {
  event: CombatFeedbackEvent;
}

export function ReviveEffect({ event }: ReviveEffectProps) {
  return (
    <div
      className="feedback-effect revive-effect"
      style={getEffectStyle(event, -62)}
      aria-hidden="true"
    >
      <span className="revive-ring" />
      <span className="revive-heart">+</span>
    </div>
  );
}
