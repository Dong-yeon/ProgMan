import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";
import { getEffectStyle } from "./effectStyle";

interface HitSparkEffectProps {
  event: CombatFeedbackEvent;
}

export function HitSparkEffect({ event }: HitSparkEffectProps) {
  return (
    <div
      className="feedback-effect hit-spark-effect"
      style={getEffectStyle(event, -46)}
      aria-hidden="true"
    >
      <span />
      <span />
      <span />
    </div>
  );
}
