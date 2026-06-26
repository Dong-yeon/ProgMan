# Phase 10 Combat & Gear Depth

## Goal

Phase 10 closes the remaining equipment gaps and adds the first combat-depth
systems flagged in the project analysis:

1. Mid-stage drop checkpoint (dropped gear is no longer lost on a mid-stage
   defeat or app kill)
2. Equipment dismantle / sell for a gold refund
3. Elemental advantage (the type triangle now affects damage)
4. Multi-monster wave variety (stages draw from a roster instead of one monster)

## Included

### Mid-stage drop checkpoint

- `BattleController.CheckpointBattleEquipment()` persists the battle's equipment
  through `serverSync.SaveAsync` immediately after each drop.
- Both `SaveAsync` and the stage-clear `SubmitBattleResultAsync` use the
  service's internal `CurrentRevision` as `expectedRevision`, so the checkpoint
  bumps the revision and the later submit reads the bumped value — no conflict.

### Equipment sell / dismantle

- `EquipmentService.Sell(state, gold, equipmentId, defs)` removes the item from
  owned, enhancement, and equipped slot, and refunds gold.
- Refund = `round((price + invested enhancement) * SellRefundRatio)`
  (`SellRefundRatio` = 0.4). `GetSellRefund` / `GetTotalEnhanceCostSpent` expose
  the math.
- Gear tab gains a fifth action, **Sell** (sells the equipped item in the
  selected slot).

### Elemental advantage

- `ElementService.GetAdvantageMultiplier(attacker, defender)` implements the
  triangle **rain > fire > wood > rain**: 1.25 on advantage, 0.8 on
  disadvantage, 1.0 otherwise. The neutral element is always 1.0.
- `BattleActor.Element` is set from resolved frog stats and the monster
  definition. The multiplier applies to both basic attacks (`DamageFormula` via
  the existing `damageMultiplier`) and skills (`SkillService.ResolveSkillUse`
  gained an `elementMultiplier` parameter).

### Multi-monster wave variety

- `MonsterService.GetMonsterIdForWave(stage, wave)` cycles through
  `stage.MonsterIds` across waves; `CreateMonsterForWave` now uses it instead of
  always taking index 0.
- Three element-typed monsters were added (`rain_sprite`, `ember_imp`,
  `vine_crawler`); `leaf_dummy` gained the wood element.
- Non-boss stages now carry region-themed two-monster rosters, giving each stage
  two elements so the player's evolution choice has a per-wave advantage swing.
  Boss stages are unchanged (the boss path overrides the roster).

## Excluded

- Simultaneous multi-enemy battles (the loop is still one active enemy at a
  time; "multi-monster" means per-wave variety, not concurrent enemies)
- Materials / non-gold sell or enhancement currency
- Elemental status effects beyond the flat damage multiplier
- Server-authoritative checkpoint, sell, drop, and damage validation

## Save And Server Notes

No save version change (still `v5`). No new persisted fields — sell/checkpoint
reuse the existing equipment block and save path; elements and monster rosters
are catalog-only.

## Tests

Run with a standalone `dotnet test` project that compiles the engine-free
`ProgMan.Core` / `ProgMan.Data` / `ProgMan.Save` assemblies plus the pure
EditMode tests (no Unity Editor is installed in this environment, so the
Unity-dependent `SaveSyncStabilityTests` / `AndroidRcStabilityTests` are not
run). **35 / 35 pure tests pass.**

`CombatGearDepthTests` (new) covers:

- the elemental advantage triangle, disadvantage, and neutral cases
- sell refund for unenhanced and enhanced items, and the unowned failure
- monster roster cycling across waves and the resulting element per wave

`CoreParityTests.MonsterFactory_*` was updated to reflect the new stage_1 roster
(wave 1 now spawns `rain_sprite`), and still asserts the wave-scaling math.

## Remaining Risks

- The checkpoint, sell, drops, and elemental damage are all client-authoritative
  and must be re-validated by a real server before competitive play.
- Stage rosters and the +1.25 / -0.8 element swing are a first balance pass.
- Per-wave variety reuses the single-enemy loop; true multi-enemy encounters
  remain a larger future change.
