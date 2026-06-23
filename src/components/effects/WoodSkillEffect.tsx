import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";
import { getEffectStyle } from "./effectStyle";

interface WoodSkillEffectProps {
  event: CombatFeedbackEvent;
}

export function WoodSkillEffect({ event }: WoodSkillEffectProps) {
  return (
    <div
      className="feedback-effect wood-skill-effect"
      style={getEffectStyle(event, -50)}
      aria-hidden="true"
    >
      <span className="leaf leaf-a" />
      <span className="leaf leaf-b" />
      <span className="leaf leaf-c" />
    </div>
  );
}
