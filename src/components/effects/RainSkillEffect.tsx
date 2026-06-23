import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";
import { getEffectStyle } from "./effectStyle";

interface RainSkillEffectProps {
  event: CombatFeedbackEvent;
}

export function RainSkillEffect({ event }: RainSkillEffectProps) {
  return (
    <div
      className="feedback-effect rain-skill-effect"
      style={getEffectStyle(event, -58)}
      aria-hidden="true"
    >
      <span className="rain-drop rain-drop-a" />
      <span className="rain-drop rain-drop-b" />
      <span className="rain-drop rain-drop-c" />
    </div>
  );
}
