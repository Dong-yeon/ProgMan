import {
  getCompanionEffectsLabel,
  getCompanionTypeLabel,
  getCompanionUnlockLabel,
} from "../../game/companions/companionDefinitions";
import type {
  CompanionDefinition,
  CompanionId,
} from "../../game/companions/companionTypes";

interface CompanionCardProps {
  companion: CompanionDefinition;
  unlocked: boolean;
  equipped: boolean;
  slotFull: boolean;
  onEquip: (companionId: CompanionId) => void;
  onUnequip: (companionId: CompanionId) => void;
}

export function CompanionCard({
  companion,
  unlocked,
  equipped,
  slotFull,
  onEquip,
  onUnequip,
}: CompanionCardProps) {
  const canEquip = unlocked && !equipped && !slotFull;

  return (
    <article className={`companion-card${unlocked ? "" : " locked"}`}>
      <div>
        <span>{getCompanionTypeLabel(companion.type)}</span>
        <strong>{companion.name}</strong>
      </div>
      <p>{companion.description}</p>
      <em>{getCompanionEffectsLabel(companion.effects)}</em>
      <small>{unlocked ? "해금됨" : getCompanionUnlockLabel(companion.unlockCondition)}</small>
      {equipped ? (
        <button type="button" onClick={() => onUnequip(companion.id)}>
          해제
        </button>
      ) : (
        <button
          type="button"
          disabled={!canEquip}
          onClick={() => onEquip(companion.id)}
        >
          {slotFull && unlocked ? "슬롯 가득 참" : "장착"}
        </button>
      )}
    </article>
  );
}
