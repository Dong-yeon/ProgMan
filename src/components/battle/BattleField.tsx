import type { BattleActor } from "../../game/types/actor";
import type { FrogEvolution } from "../../game/types/frog";
import type { DamageTextModel } from "./ProgManBattlePage";
import { DamageText } from "./DamageText";
import { FrogSprite } from "./FrogSprite";
import { MonsterSprite } from "./MonsterSprite";

interface BattleFieldProps {
  actors: BattleActor[];
  damageTexts: DamageTextModel[];
  frogEvolution: FrogEvolution;
}

export function BattleField({ actors, damageTexts, frogEvolution }: BattleFieldProps) {
  const frog = actors.find((actor) => actor.team === "ally" && actor.role === "hero");
  const monster = actors.find((actor) => actor.team === "enemy");

  return (
    <div className="battle-field" aria-label="ProgMan auto battle field">
      <div className="field-sky" />
      <div className="field-hills field-hills-back" />
      <div className="field-hills field-hills-front" />
      <div className="field-ground" />

      {frog ? <FrogSprite actor={frog} evolution={frogEvolution} /> : null}
      {monster ? <MonsterSprite actor={monster} /> : null}

      {damageTexts.map((text) => (
        <DamageText key={text.id} text={text} />
      ))}
    </div>
  );
}
