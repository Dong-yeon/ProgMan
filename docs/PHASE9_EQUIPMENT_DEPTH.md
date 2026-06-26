# Phase 9 Equipment Depth

## Goal

Phase 9 deepens the Phase 8 gear shop into a real progression loop by adding
the three follow-ups left open at the end of Phase 8:

1. Equipment enhancement (spend gold to upgrade owned gear)
2. Battle equipment drops (monsters and bosses drop new gear)
3. Per-slot manual equip / swap UI

## Included

### Enhancement

- `EquipmentSaveData.EnhancementLevels` (`equipmentId -> level`), preserved
  across every `EquipmentService` mutation.
- `EquipmentService.MaxEnhancementLevel` (5) and `EnhancementFlatStepPerLevel`
  (+25% of base flat stats per level).
- `GetEnhanceCost(definition, level)` — `round(price * 0.5 * (level + 1))`.
- `Enhance(state, gold, equipmentId, ...)` — validates ownership, max level,
  and gold; increments the level and deducts gold.
- `CalculateEquipmentBonuses` scales each equipped item's flat stats by its
  enhancement level; percent stats are unchanged.

### Drops

- `EquipmentDropService.RollDrop(state, isBoss, dropRoll, pickRoll, defs)` —
  pure roll: `dropRoll`/`pickRoll` are caller-supplied `[0, 1)` values so the
  outcome is deterministic and testable.
- Drop chance: 10% per normal kill, 50% per boss kill.
- Only **unowned** items drop; if everything in the catalog is owned, nothing
  drops. A dropped item auto-equips into an empty slot.
- `BattleController` rolls a drop on every enemy defeat using
  `UnityEngine.Random`, accumulates results into the battle's equipment state,
  logs each drop, and includes the updated equipment in the stage-clear
  `afterSave`.

### Swap / Enhance UI

- The "Gear" tab is now a per-slot screen with four bottom actions:
  **Slot** (cycle weapon → armor → accessory), **Buy** (buy next in slot),
  **Swap** (cycle equipped among owned-in-slot, including unequip), and
  **Enhance** (enhance the equipped item).
- The body shows the selected slot's equipped item and level, owned items with
  levels, the next purchasable item, and the enhance cost.
- `EquipmentService.GetOwnedInSlot` backs the swap cycle.

## Excluded

- Selling / dismantling gear or dust refunds
- Materials or non-gold enhancement currency
- Enhancement failure / downgrade chance
- Per-item drop tables or rarity-weighted drops (drops are flat over unowned
  items)
- Server-authoritative drop and enhancement validation

## Save And Server Notes

No save version change (still `v5`). `enhancementLevels` is an additive field on
the existing `equipment` block, serialized as a `StringIntEntryDto` list and
null-guarded in `ApiWireMapper`, so existing saves load unchanged. Stage and
offline reward claim rebuilds already carry the whole equipment object, so
enhancement levels and dropped gear survive a claim.

## Tests

`EquipmentDepthTests` (EditMode) covers:

- enhancement raises level and deducts the scaled cost
- enhancement fails at max level and on insufficient gold
- enhancement scales the equipped flat bonus
- enhancement levels survive equip changes
- drop grants an unowned item below the chance threshold
- no drop above the chance threshold or when everything is owned
- `GetOwnedInSlot` returns owned items ordered by price

## Remaining Risks

- Drops are only persisted at stage-clear submit; gear dropped during a stage
  the player then loses is not saved. A mid-stage checkpoint would close this.
- Drops use `UnityEngine.Random` client-side; a real server must own the roll to
  be authoritative.
- Enhancement and drop balance (costs, chances, +25%/level) is a first pass and
  will need tuning against gold income once analytics exist.
