import type { CSSProperties } from "react";
import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";

interface BossIntroEffectProps {
  event: CombatFeedbackEvent;
}

export function BossIntroEffect({ event }: BossIntroEffectProps) {
  return (
    <div
      className="feedback-effect boss-intro-effect"
      style={{ "--effect-duration-ms": `${event.durationMs}ms` } as CSSProperties}
      aria-hidden="true"
    >
      <span>Boss Appears</span>
    </div>
  );
}
