import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";
import { getEffectStyle } from "./effectStyle";

interface FireSkillEffectProps {
  event: CombatFeedbackEvent;
}

export function FireSkillEffect({ event }: FireSkillEffectProps) {
  return (
    <div
      className="feedback-effect fire-skill-effect"
      style={getEffectStyle(event, -50)}
      aria-hidden="true"
    >
      <span className="fire-core" />
      <span className="fire-ring" />
    </div>
  );
}
