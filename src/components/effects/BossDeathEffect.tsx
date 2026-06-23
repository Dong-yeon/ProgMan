import type { CSSProperties } from "react";
import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";

interface BossDeathEffectProps {
  event: CombatFeedbackEvent;
}

export function BossDeathEffect({ event }: BossDeathEffectProps) {
  return (
    <div
      className="feedback-effect boss-death-effect"
      style={{ "--effect-duration-ms": `${event.durationMs}ms` } as CSSProperties}
      aria-hidden="true"
    >
      <span>Boss Cleared</span>
    </div>
  );
}
