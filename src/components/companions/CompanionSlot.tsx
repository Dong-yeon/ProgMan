import {
  getCompanionEffectsLabel,
  getCompanionTypeLabel,
} from "../../game/companions/companionDefinitions";
import type { CompanionDefinition } from "../../game/companions/companionTypes";

interface CompanionSlotProps {
  companion: CompanionDefinition | null;
  bonusSummary: string;
  onUnequip: (companionId: CompanionDefinition["id"]) => void;
}

export function CompanionSlot({
  companion,
  bonusSummary,
  onUnequip,
}: CompanionSlotProps) {
  return (
    <div className="companion-slot">
      <span>장착 슬롯 1</span>
      {companion ? (
        <>
          <strong>{companion.name}</strong>
          <em>{getCompanionTypeLabel(companion.type)}</em>
          <p>{getCompanionEffectsLabel(companion.effects)}</p>
          <button type="button" onClick={() => onUnequip(companion.id)}>
            해제
          </button>
        </>
      ) : (
        <>
          <strong>비어 있음</strong>
          <em>{bonusSummary}</em>
        </>
      )}
    </div>
  );
}
