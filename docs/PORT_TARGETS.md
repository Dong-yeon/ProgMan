# Port Targets

## Purpose

This file lists the TypeScript modules that should be ported or reimplemented
for the Unity MVP. It is the working checklist for preventing rule drift.

## Priority Legend

- `P0`: required before Unity battle MVP can be trusted.
- `P1`: required for first playable MVP.
- `P2`: needed for broader parity.
- `P3`: later polish or developer tooling.

## P0 - Core Data Contracts

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/game/types/game.ts` | `Scripts/Core/GameMode.cs` | `normal`, `test`. |
| `src/game/types/frog.ts` | `Scripts/Frog/FrogModels.cs` | Include `FrogEvolutionId`, `LotusHeart`, `FrogCharacter`, `ResolvedFrogStats`. |
| `src/game/types/actor.ts` | `Scripts/Battle/BattleActor.cs` | Keep actor state names stable for event/UI mapping. |
| `src/game/types/battle.ts` | `Scripts/Battle/BattleState.cs` | Include cooldowns, guards, pending hits, defeat state. |
| `src/game/types/events.ts` | `Scripts/Battle/BattleEvent.cs` | Keep event-driven feedback boundary. |
| `src/game/types/stage.ts` | `Scripts/Stages/StageModels.cs` | Include region, boss, clear condition fields. |
| `src/game/save/saveTypes.ts` | `Scripts/Save/SaveDtos.cs` | Save version starts at `5`. |

## P0 - Deterministic Rules

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/game/logic/damageFormula.ts` | `Scripts/Battle/DamageFormula.cs` | Add parity tests for basic attack, defense, reduction. |
| `src/game/logic/growthFormula.ts` | `Scripts/Frog/GrowthFormula.cs` | Add level and exp threshold tests. |
| `src/game/logic/frogEvolutionLogic.ts` | `Scripts/Frog/FrogEvolutionService.cs` | Resolve stats and skill IDs from current evolution. |
| `src/game/logic/stageLogic.ts` | `Scripts/Stages/StageProgressionService.cs` | Preserve cycle and `monsterCount` wave mapping. |
| `src/game/logic/stageRewardLogic.ts` | `Scripts/Stages/StageRewardService.cs` | Include companion reward multiplier later if needed. |
| `src/game/logic/lotusHeartLogic.ts` | `Scripts/Frog/LotusHeartService.cs` | Defeat and stage-clear memory rules are parity-critical. |
| `src/game/offline/offlineRewardCalculator.ts` | `Scripts/Offline/OfflineRewardCalculator.cs` | Server time should drive final claim. |

## P0 - Catalog Data

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/game/data/frogInitialState.ts` | `Data/Catalog/frog_initial_state.json` or C# factory | Required for new saves. |
| `src/game/data/frogEvolutions.ts` | `Data/Catalog/frog_evolutions.json` | IDs: `base_frog`, `rain_frog`, `fire_frog`, `wood_frog`. |
| `src/game/data/skills.ts` | `Data/Catalog/skills.json` | IDs: `hop_slam`, `rain_splash`, `ember_hop`, `leaf_guard`. |
| `src/game/data/stages.ts` | `Data/Catalog/stages.json` | Required for wave-to-stage mapping. |
| `src/game/data/monsters.ts` | `Data/Catalog/monsters.json` | Required for battle actor creation. |

## P1 - Battle Runtime

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/game/logic/battleEngine.ts` | `Scripts/Battle/BattleSimulator.cs` | Main battle tick. Port after P0 model and formula tests. |
| `src/game/logic/movementLogic.ts` | `Scripts/Battle/MovementService.cs` | Keep simple 2D lane movement for MVP. |
| `src/game/logic/jumpMotion.ts` | `Scripts/Battle/JumpMotion.cs` | Can be presentation-only if easier. |
| `src/game/ai/frogDecisionEngine.ts` | `Scripts/Battle/FrogDecisionEngine.cs` | Auto battle decision entrypoint. |
| `src/game/ai/skillDecision.ts` | `Scripts/Battle/SkillDecisionService.cs` | Preserve skill priority behavior. |
| `src/game/ai/targetSelection.ts` | `Scripts/Battle/TargetSelectionService.cs` | MVP can support one enemy first. |
| `src/game/ai/frogAiProfiles.ts` | `Scripts/Battle/FrogAiProfiles.cs` | Keep data-driven profile shape. |

## P1 - Save And API

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/game/save/saveDefaults.ts` | `Scripts/Save/SaveFactory.cs` | Creates fresh Unity save. |
| `src/game/save/saveValidation.ts` | `Scripts/Save/SaveValidator.cs` | Validate server and local cache data. |
| `src/game/save/saveMigrations.ts` | `Scripts/Save/SaveMigrator.cs` | Required if importing old web saves. |
| `src/game/save/saveManager.ts` | `Scripts/Save/SaveSyncService.cs` | Replace `localStorage` with local cache plus API. |
| none | `Scripts/Api/ProgManApiClient.cs` | Based on `API_CONTRACT_DRAFT.md`. |
| none | `Scripts/Api/MockProgManApiClient.cs` | Required before real server is ready. |

## P1 - Unity Presentation

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/components/battle/BattleField.tsx` | `Prefabs/Battle/BattleField.prefab` and `BattleFieldPresenter.cs` | Unity scene composition, not a direct React port. |
| `src/components/battle/BattleHud.tsx` | `Prefabs/UI/BattleHud.prefab` and `BattleHudPresenter.cs` | HP, level, wave, stage, mode. |
| `src/components/battle/FrogSprite.tsx` | `Prefabs/Actors/FrogActor.prefab` | Use Unity SpriteRenderer or UI image. |
| `src/components/battle/MonsterSprite.tsx` | `Prefabs/Actors/MonsterActor.prefab` | First MVP can use placeholder sprites. |
| `src/components/battle/DamageText.tsx` | `Prefabs/Battle/DamageNumber.prefab` | Driven by damage/heal events. |
| `src/components/battle/DefeatOverlay.tsx` | `Prefabs/UI/DefeatOverlay.prefab` | Retry current stage start wave. |
| `src/components/battle/OfflineRewardNotice.tsx` | `Prefabs/UI/OfflineRewardModal.prefab` | Uses API preview/claim flow. |

## P1 - Combat Feedback

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/game/feedback/combatFeedbackMapper.ts` | `Scripts/Feedback/CombatFeedbackMapper.cs` | Must remain render-only. |
| `src/game/feedback/combatFeedbackDefinitions.ts` | `Scripts/Feedback/CombatFeedbackCatalog.cs` | Durations, layers, effect IDs. |
| `src/game/feedback/cameraShake.ts` | `Scripts/Feedback/CameraShakeService.cs` | Never pause battle simulation. |
| `src/components/effects/*` | `Prefabs/Effects/*` | Recreate as Unity animations/effects. |

## P2 - Regions, Bosses, Companions, Tutorial

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/game/types/region.ts` | `Scripts/Regions/RegionModels.cs` | Region IDs and unlock requirements. |
| `src/game/data/regions.ts` | `Data/Catalog/regions.json` | Required for broader stage map. |
| `src/game/types/boss.ts` | `Scripts/Stages/BossModels.cs` | Boss metadata. |
| `src/game/data/bosses.ts` | `Data/Catalog/bosses.json` | Boss stages and rewards. |
| `src/game/logic/regionLogic.ts` | `Scripts/Regions/RegionUnlockService.cs` | Gate playable wave/region progression. |
| `src/game/companions/*` | `Scripts/Companions/*` | Unlock, equip, aggregate bonuses. |
| `src/game/tutorial/*` | `Scripts/Tutorial/*` | Rebuild as Unity tutorial prompts. |

## P3 - Developer Tools And Polish

| Source | Unity target | Notes |
| --- | --- | --- |
| `src/components/save/SaveDebugPanel.tsx` | `Scripts/UI/Debug/SaveDebugPanel.cs` | Editor/development builds only. |
| `src/components/tutorial/HelpPanel.tsx` | `Scripts/UI/HelpPanelPresenter.cs` | Later usability layer. |
| `src/game/rendering/*` | `Scripts/Rendering/*` | Only if current sprite frame data remains useful. |
| `src/assets/sprites/**/*.svg` | `Assets/ProgMan/Art/**` | Convert to PNG/Sprite assets or replace. |

## Parity Test Candidates

- `getStageProgressForWave` for waves across the first full stage cycle.
- `applyStageBonusToStats` for all active bonus types.
- `calculateBasicAttackDamage` with defense and damage reduction.
- `resolveFrogStats` for each evolution ID.
- `recordLotusHeartDefeat` once per stage/run claim.
- `recordStageClearMemory` first clear and repeat clear.
- offline reward cap and per-minute reward values.
- `advanceBattle` smoke case: hero kills one monster, gets exp, next wave spawns.
- defeat case: hero death creates `defeatState` and clears pending hits.

## Exclusions For First Port

- Direct React component translation.
- CSS animation parity.
- Full server-authoritative combat.
- Multi-device conflict UI beyond a simple conflict error.
- Production account linking.
- In-editor catalog authoring tools.
