import { COMPANION_MAX_SLOTS } from "../../game/companions/companionConfig";
import {
  COMPANION_DEFINITIONS,
  getCompanionDefinition,
} from "../../game/companions/companionDefinitions";
import type {
  AggregatedCompanionBonuses,
  CompanionId,
  CompanionSaveData,
} from "../../game/companions/companionTypes";
import { getCompanionBonusSummary } from "../../game/companions/companionBonusCalculator";
import { CompanionCard } from "./CompanionCard";
import { CompanionSlot } from "./CompanionSlot";

interface CompanionPanelProps {
  companions: CompanionSaveData;
  bonuses: AggregatedCompanionBonuses;
  onEquip: (companionId: CompanionId) => void;
  onUnequip: (companionId: CompanionId) => void;
}

export function CompanionPanel({
  companions,
  bonuses,
  onEquip,
  onUnequip,
}: CompanionPanelProps) {
  const unlockedIds = new Set(companions.unlockedCompanionIds);
  const equippedIds = new Set(companions.equippedCompanionIds);
  const equippedCompanion = companions.equippedCompanionIds[0]
    ? getCompanionDefinition(companions.equippedCompanionIds[0])
    : null;
  const slotFull = companions.equippedCompanionIds.length >= COMPANION_MAX_SLOTS;
  const bonusSummary = getCompanionBonusSummary(bonuses);

  return (
    <section
      className="panel companion-panel"
      aria-label="Support companion panel"
      data-tutorial-key="companion_panel"
    >
      <div className="panel-heading">
        <h2>보조 동료</h2>
        <span>
          {companions.equippedCompanionIds.length}/{COMPANION_MAX_SLOTS}
        </span>
      </div>

      <CompanionSlot
        companion={equippedCompanion}
        bonusSummary={bonusSummary}
        onUnequip={onUnequip}
      />

      <div className="companion-bonus-summary">
        <span>적용 중</span>
        <strong>{bonusSummary}</strong>
      </div>

      <div className="companion-list">
        {COMPANION_DEFINITIONS.map((companion) => (
          <CompanionCard
            key={companion.id}
            companion={companion}
            unlocked={unlockedIds.has(companion.id)}
            equipped={equippedIds.has(companion.id)}
            slotFull={slotFull}
            onEquip={onEquip}
            onUnequip={onUnequip}
          />
        ))}
      </div>
    </section>
  );
}
