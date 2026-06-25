import type { BattleActor } from "../../game/types/actor";
import type { CompanionDefinition } from "../../game/companions/companionTypes";
import { getActiveCameraShake } from "../../game/feedback/cameraShake";
import type { CombatFeedbackEvent } from "../../game/feedback/combatFeedbackTypes";
import type { FrogEvolution } from "../../game/types/frog";
import type { DamageTextModel } from "./ProgManBattlePage";
import { CameraShakeContainer } from "./CameraShakeContainer";
import { CombatFeedbackLayer } from "./CombatFeedbackLayer";
import { CompanionFollowerSprite } from "./CompanionFollowerSprite";
import { DamageText } from "./DamageText";
import { FrogSprite } from "./FrogSprite";
import { MonsterSprite } from "./MonsterSprite";

interface BattleFieldProps {
  actors: BattleActor[];
  damageTexts: DamageTextModel[];
  feedbackEvents: CombatFeedbackEvent[];
  frogEvolution: FrogEvolution;
  equippedCompanions?: CompanionDefinition[];
}

export function BattleField({
  actors,
  damageTexts,
  feedbackEvents,
  frogEvolution,
  equippedCompanions = [],
}: BattleFieldProps) {
  const frog = actors.find((actor) => actor.team === "ally" && actor.role === "hero");
  const monster = actors.find((actor) => actor.team === "enemy");
  const shake = getActiveCameraShake(feedbackEvents);

  return (
    <div className="battle-field" aria-label="ProgMan auto battle field">
      <CameraShakeContainer shake={shake}>
        <div className="field-sky" />
        <div className="field-hills field-hills-back" />
        <div className="field-hills field-hills-front" />
        <div className="field-ground" />

        <CombatFeedbackLayer events={feedbackEvents} layer="behind_actor" />

        {frog
          ? equippedCompanions.map((companion) => (
              <CompanionFollowerSprite
                key={companion.id}
                frogActor={frog}
                companion={companion}
              />
            ))
          : null}
        {frog ? <FrogSprite actor={frog} evolution={frogEvolution} /> : null}
        {monster ? <MonsterSprite actor={monster} /> : null}

        <CombatFeedbackLayer events={feedbackEvents} layer="front_actor" />

        {damageTexts.map((text, index) => (
          <DamageText key={`${text.id}-${index}`} text={text} />
        ))}

        <CombatFeedbackLayer events={feedbackEvents} layer="screen" />
      </CameraShakeContainer>
    </div>
  );
}
