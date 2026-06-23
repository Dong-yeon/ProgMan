import type {
  CombatFeedbackEvent,
  CombatFeedbackLayer as CombatFeedbackLayerName,
} from "../../game/feedback/combatFeedbackTypes";
import { BossDeathEffect } from "../effects/BossDeathEffect";
import { BossIntroEffect } from "../effects/BossIntroEffect";
import { FireSkillEffect } from "../effects/FireSkillEffect";
import { HitSparkEffect } from "../effects/HitSparkEffect";
import { ImpactWaveEffect } from "../effects/ImpactWaveEffect";
import { RainSkillEffect } from "../effects/RainSkillEffect";
import { ReviveEffect } from "../effects/ReviveEffect";
import { WoodSkillEffect } from "../effects/WoodSkillEffect";

interface CombatFeedbackLayerProps {
  events: CombatFeedbackEvent[];
  layer: CombatFeedbackLayerName;
}

function renderFeedbackEffect(event: CombatFeedbackEvent) {
  switch (event.effectId) {
    case "hit_spark":
      return <HitSparkEffect key={event.id} event={event} />;
    case "impact_wave":
      return <ImpactWaveEffect key={event.id} event={event} />;
    case "rain_splash":
    case "heal_glow":
      return <RainSkillEffect key={event.id} event={event} />;
    case "fire_burst":
      return <FireSkillEffect key={event.id} event={event} />;
    case "wood_guard":
    case "guard_shimmer":
      return <WoodSkillEffect key={event.id} event={event} />;
    case "death_poof":
      return <ImpactWaveEffect key={event.id} event={event} />;
    case "revive_pulse":
      return <ReviveEffect key={event.id} event={event} />;
    case "boss_intro":
      return <BossIntroEffect key={event.id} event={event} />;
    case "boss_death":
      return <BossDeathEffect key={event.id} event={event} />;
    default:
      return null;
  }
}

export function CombatFeedbackLayer({ events, layer }: CombatFeedbackLayerProps) {
  const visibleEvents = events.filter((event) => event.layer === layer);

  if (visibleEvents.length === 0) {
    return null;
  }

  return (
    <div className={`combat-feedback-layer feedback-layer-${layer}`} aria-hidden="true">
      {visibleEvents.map(renderFeedbackEffect)}
    </div>
  );
}
