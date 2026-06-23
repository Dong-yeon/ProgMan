import type { ActiveCameraShake, CombatFeedbackEvent } from "./combatFeedbackTypes";

export function getActiveCameraShake(
  feedbackEvents: CombatFeedbackEvent[],
): ActiveCameraShake | null {
  const activeShakes = feedbackEvents
    .filter((event) => event.shake && event.ageMs <= event.shake.durationMs)
    .map((event) => ({
      intensity: event.shake?.intensity ?? 0,
      durationMs: event.shake?.durationMs ?? 0,
      ageMs: event.ageMs,
    }))
    .filter((shake) => shake.intensity > 0 && shake.durationMs > 0);

  if (activeShakes.length === 0) {
    return null;
  }

  return activeShakes.sort((a, b) => b.intensity - a.intensity)[0];
}

export function getCameraShakeTransform(shake: ActiveCameraShake | null): string {
  if (!shake) {
    return "translate3d(0, 0, 0)";
  }

  const progress = Math.min(1, Math.max(0, shake.ageMs / shake.durationMs));
  const falloff = 1 - progress;
  const x = Math.sin(shake.ageMs * 0.12) * shake.intensity * falloff;
  const y = Math.cos(shake.ageMs * 0.16) * shake.intensity * 0.65 * falloff;

  return `translate3d(${x.toFixed(2)}px, ${y.toFixed(2)}px, 0)`;
}
