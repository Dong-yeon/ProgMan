import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";
import { getEffectStyle } from "./effectStyle";

interface ImpactWaveEffectProps {
  event: CombatFeedbackEvent;
}

export function ImpactWaveEffect({ event }: ImpactWaveEffectProps) {
  return (
    <div
      className="feedback-effect impact-wave-effect"
      style={getEffectStyle(event, -34)}
      aria-hidden="true"
    />
  );
}
