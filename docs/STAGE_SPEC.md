# ProgMan Stage Spec

## v16 Region Recommendation Policy

v16 keeps recommendation ownership at the region level so the player does not
feel pushed to evolve, devolve, and re-evolve on every stage.

- `RegionDefinition.recommendedEvolutionId` is the primary recommendation for the region.
- `RegionDefinition.secondaryRecommendedEvolutionIds` is optional guide-only context.
- `StageDefinition.recommendedEvolutionOverride` is reserved for special stages.
- `StageDefinition.secondaryRecommendedEvolutionIds` can override the region secondary list for a stage.
- Combat bonus and lotus recommended-clear memory use the evolution affinity helper, not direct stage or boss fields.

Current region defaults:

- `rain_forest`: `rain_frog`
- `ember_cave`: `fire_frog`
- `vine_swamp`: `wood_frog`

Current stage overrides:

- `stage_6_root_guardian`: `rain_frog`
- `stage_11_dry_wood_prison`: `fire_frog`

Current stage secondary recommendations:

- `stage_3_vine_swamp`: `wood_frog`

## Stage Data

`StageDefinition` contains the battle, reward, and optional recommendation
metadata for a stage:

- `id`
- `stageNumber`
- `regionId`
- `name`
- `description`
- `theme`
- `type`
- `recommendedEvolutionOverride` optional
- `secondaryRecommendedEvolutionIds` optional
- `bonusType`
- `bonusValue`
- `monsterIds`
- `isBossStage`
- `clearCondition`
- `bossId` optional
- `monsterCount`
- `monsterHpMultiplier`
- `monsterAttackMultiplier`
- `rewardGold`
- `rewardExp`

`monsterCount` is the number of waves consumed by the stage in the current
cycle. Boss stages use `monsterCount: 1`.

## Affinity And Bonus

The effective v16 rule is:

- Region match: combat bonus active.
- Stage override match: combat bonus active.
- Secondary match: guide-only, combat bonus inactive.
- No match: combat bonus inactive.

The combat bonus is still the stage's existing `bonusType` and `bonusValue`.
v16 does not add a new +10%, +5%, or +3% multiplier on top of these values.

Supported stage bonuses:

- `attack_up`: multiplies frog attack.
- `skill_area_up`: multiplies skill damage.
- `damage_reduce`: adds damage reduction up to the existing cap.
- `exp_up` and `gold_up`: reserved values, not used by the current 12-stage data.

## UI Expectations

Stage UI must present the region recommendation as the primary signal.

- Show the current region recommended evolution first.
- Show a special recommendation badge only when `recommendedEvolutionOverride` exists.
- Show secondary recommendations as guide-only text.
- If the current evolution is secondary, do not show the mismatch tutorial.
- If the current evolution is not recommended, make clear that the stage remains clearable.

## Save And Progress

Recommendation data is not stored in save data. It is derived from region and
stage definitions at runtime. Save version does not need to change for v16.
