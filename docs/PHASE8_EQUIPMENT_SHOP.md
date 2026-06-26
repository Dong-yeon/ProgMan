# Phase 8 Equipment & Gold Shop MVP

## Goal

Phase 8 adds the first gold sink and a second growth axis to the Unity client:
a gear shop where the player spends gold on equipment that boosts combat stats.
The goal is to make the already-earned `gold` currency meaningful and to give
the frog a progression path independent of level and evolution, without adding
enhancement, rarity rolls, or drops yet.

## Included

- Equipment models (`ProgManModels`):
  - `EquipmentSlots` (`weapon`, `armor`, `accessory`)
  - `EquipmentDefinition` (slot, rarity, price, flat + percent stat bonuses)
  - `EquipmentSaveData` (`OwnedEquipmentIds`, `EquippedBySlot`)
  - `AggregatedEquipmentBonuses`
  - `EquipmentPurchaseResult` / `EquipmentEquipResult`
- Equipment catalog (`GameCatalog.Equipment`): two items per slot (common +
  rare), matching the rain / ember / vine art themes.
- Pure equipment logic (`EquipmentService`):
  - `SanitizeEquipmentSaveData` — drops unknown owned ids and unequips
    slot-mismatched or unowned gear
  - `CalculateEquipmentBonuses` — sums equipped flat + percent bonuses
  - `ApplyEquipmentCombatBonuses` — applies `(stat + flat) * (1 + percent)`
  - `Purchase` — validates gold/ownership, deducts gold, auto-equips an empty
    slot for an immediate benefit
  - `Equip` / `Unequip`
  - `GetNextPurchasableInSlot` — cheapest unowned item in a slot
- Stat-chain integration (`FrogService.ResolveFrogStats`): equipment bonuses
  apply after companion bonuses and before stage bonuses:
  base → companion → **equipment** → stage.
- Battle integration (`BattleController`): the hero actor is built with
  equipment **and** companion bonuses from the current battle save (companion
  bonuses were previously unused in battle).
- Save integration: `EquipmentSaveData` is persisted on `ProgManSaveData`,
  created in `SaveFactory`, sanitized in `SaveValidator`, and mapped through
  `ApiWireModels` for server sync.
- Shop UI (`MobileMainController` + `MainMobileSceneBuilder`): a fourth "Gear"
  tab showing equipped gear, aggregate bonuses, and per-slot "buy next" buttons
  that spend gold.

## Excluded

- Equipment enhancement / upgrade levels
- Equipment drops from battle, rarity rolls, or gacha
- Set bonuses
- Selling / refunding gear
- Per-item equip/unequip UI (only auto-equip-on-buy and slot replacement)
- New currencies
- Server-authoritative purchase validation

## Runtime Behavior

The Gear tab offers one "buy" button per slot. Each button purchases the
cheapest item the player does not yet own in that slot (common first, then
rare) and auto-equips it if the slot is empty. Buying deducts gold immediately,
persists the save, and triggers a server save when sync is enabled.

Equipped gear contributes flat and percent bonuses to HP, attack, and defense.
Bonuses are recomputed every time the hero actor stats are resolved, so they
take effect on the next wave spawn and on the growth-tab stat preview.

## Save And Server Notes

No save schema version change was made (still `v5`). The `equipment` field is
additive and optional:

- Old saves without the field deserialize to an empty `EquipmentSaveData`
  (guarded in `ApiWireMapper.ToDomain`), so existing progress is preserved.
- `EquippedBySlot` is serialized over the wire as a `StringStringEntryDto` list,
  mirroring the existing `StringIntEntryDto` map encoding.

No new API request fields were added. Gold spent on equipment flows through the
existing currency save and battle/save sync path.

## Tests

`EquipmentMvpTests` (EditMode) covers:

- every catalog item has a valid slot and a positive price
- sanitize drops unknown owned ids and slot-mismatched equips
- purchase deducts gold and auto-equips an empty slot
- purchase fails on already-owned and not-enough-gold
- aggregate bonuses sum equipped flat + percent stats
- combat bonuses apply flat then percent in the right order
- `ResolveFrogStats` reflects equipment bonuses
- `GetNextPurchasableInSlot` returns the cheapest unowned item

## Remaining Risks

- Purchases are client-authoritative; a real server must re-validate gold and
  ownership before equipment can be trusted competitively.
- The shop UI exposes only "buy next in slot"; swapping back to a cheaper owned
  item needs a future per-item equip screen.
- Equipment balance (prices vs. stage gold income) is a first pass and will need
  tuning once enhancement or drops are added.
- Companion bonuses are now applied in battle for the first time; this slightly
  changes hero stats for any save that already has a companion equipped.
