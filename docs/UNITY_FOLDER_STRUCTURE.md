# Unity Folder Structure

## Root

The Unity project should live beside the existing web client:

```text
unity/
  ProgManClient/
```

The existing React/Vite project remains at the repository root for now.

## Project Layout

```text
unity/
  ProgManClient/
    Assets/
      ProgMan/
        Art/
          Frogs/
          Monsters/
          Effects/
          UI/
          Backgrounds/
        Audio/
          Music/
          Sfx/
        Data/
          Catalog/
          Mock/
        Materials/
        Prefabs/
          Actors/
          Battle/
          UI/
          Effects/
        Scenes/
          Boot.unity
          BattleMvp.unity
        Scripts/
          App/
          Api/
          Battle/
          Catalog/
          Companions/
          Core/
          Feedback/
          Frog/
          Offline/
          Regions/
          Save/
          Stages/
          Tutorial/
          UI/
          Utility/
        Settings/
        Tests/
          EditMode/
          PlayMode/
    Packages/
    ProjectSettings/
```

## Script Assemblies

Use assembly definitions to keep domain code testable.

```text
Assets/ProgMan/Scripts/Core/ProgMan.Core.asmdef
Assets/ProgMan/Scripts/Battle/ProgMan.Battle.asmdef
Assets/ProgMan/Scripts/Api/ProgMan.Api.asmdef
Assets/ProgMan/Scripts/UI/ProgMan.UI.asmdef
Assets/ProgMan/Tests/EditMode/ProgMan.EditMode.Tests.asmdef
Assets/ProgMan/Tests/PlayMode/ProgMan.PlayMode.Tests.asmdef
```

Recommended dependencies:

- `ProgMan.Core`: no Unity scene dependency.
- `ProgMan.Battle`: depends on `ProgMan.Core`.
- `ProgMan.Api`: depends on `ProgMan.Core`.
- `ProgMan.UI`: depends on `ProgMan.Core`, `ProgMan.Battle`, `ProgMan.Api`.
- Tests depend on the assemblies they verify.

## Folder Responsibilities

### `Scripts/Core`

Pure models and common types.

- IDs and enum equivalents.
- Math helpers.
- time abstractions.
- result and error types.

Examples:

- `GameMode`
- `FrogEvolutionId`
- `StageBonusType`
- `BattleEventType`

### `Scripts/Frog`

Frog state, evolution definitions, stat resolution, lotus heart rules, and
growth formula.

TypeScript sources:

- `src/game/types/frog.ts`
- `src/game/data/frogEvolutions.ts`
- `src/game/logic/frogEvolutionLogic.ts`
- `src/game/logic/lotusHeartLogic.ts`
- `src/game/logic/growthFormula.ts`

### `Scripts/Stages`

Stage definitions, stage progression, stage bonuses, and stage clear rewards.

TypeScript sources:

- `src/game/types/stage.ts`
- `src/game/data/stages.ts`
- `src/game/logic/stageLogic.ts`
- `src/game/logic/stageRewardLogic.ts`

### `Scripts/Regions`

Region definitions and region unlock logic.

TypeScript sources:

- `src/game/types/region.ts`
- `src/game/data/regions.ts`
- `src/game/logic/regionLogic.ts`

### `Scripts/Battle`

Battle actors, battle state, pending hits, cooldowns, guard state, AI decision,
movement, damage, and battle stepping.

TypeScript sources:

- `src/game/types/actor.ts`
- `src/game/types/battle.ts`
- `src/game/types/events.ts`
- `src/game/logic/battleEngine.ts`
- `src/game/logic/damageFormula.ts`
- `src/game/logic/movementLogic.ts`
- `src/game/logic/jumpMotion.ts`
- `src/game/ai/*`

### `Scripts/Feedback`

Maps battle events to Unity presentation events. This layer must not change
combat math or saved state.

TypeScript sources:

- `src/game/feedback/combatFeedbackMapper.ts`
- `src/game/feedback/combatFeedbackDefinitions.ts`
- `src/game/feedback/cameraShake.ts`
- `docs/COMBAT_FEEDBACK_SPEC.md`

### `Scripts/Save`

Save DTOs, migration, validation, local cache, and server sync coordination.

TypeScript sources:

- `src/game/save/saveTypes.ts`
- `src/game/save/saveDefaults.ts`
- `src/game/save/saveValidation.ts`
- `src/game/save/saveMigrations.ts`
- `src/game/save/saveManager.ts`

### `Scripts/Api`

HTTP client, request DTOs, response DTOs, auth token storage, retry policy, and
mock API.

Reference:

- `docs/API_CONTRACT_DRAFT.md`

### `Scripts/Offline`

Offline reward preview and claim client flow.

TypeScript sources:

- `src/game/offline/offlineRewardTypes.ts`
- `src/game/offline/offlineRewardConfig.ts`
- `src/game/offline/offlineRewardCalculator.ts`
- `src/game/offline/offlineRewardManager.ts`

### `Scripts/Companions`

Companion definitions, unlock rules, equip rules, and aggregate bonuses.

TypeScript sources:

- `src/game/companions/*`

### `Scripts/UI`

Unity UI controllers, view models, and presenters.

Recommended UI surfaces:

- boot/loading screen
- battle HUD
- stage panel
- region panel
- frog status panel
- evolution panel
- companion panel
- defeat/retry overlay
- offline reward modal
- error dialog

## Data Layout

Use JSON or ScriptableObjects for catalog data. For the first MVP, JSON is
easier to diff against the TypeScript source.

```text
Assets/ProgMan/Data/Catalog/
  frog_evolutions.json
  skills.json
  stages.json
  regions.json
  bosses.json
  monsters.json
  companions.json
```

When Unity MVP stabilizes, selected catalog files can become ScriptableObjects
if inspector editing becomes valuable.

## Scene Layout

### `Boot.unity`

- Initializes app services.
- Loads auth/session.
- Calls bootstrap API or mock bootstrap.
- Loads catalog.
- Routes to `BattleMvp`.

### `BattleMvp.unity`

- Hosts battle field.
- Hosts HUD and panels.
- Runs battle loop.
- Displays feedback generated from `BattleEvent`.
- Saves on interval, app pause, and important checkpoints.

## Prefab Layout

```text
Prefabs/
  Actors/
    FrogActor.prefab
    MonsterActor.prefab
    CompanionActor.prefab
  Battle/
    BattleField.prefab
    DamageNumber.prefab
    HpBar.prefab
  Effects/
    BasicHitEffect.prefab
    RainSplashEffect.prefab
    EmberHopEffect.prefab
    LeafGuardEffect.prefab
    BossIntroEffect.prefab
    BossDeathEffect.prefab
    ReviveEffect.prefab
  UI/
    BattleHud.prefab
    StagePanel.prefab
    EvolutionPanel.prefab
    DefeatOverlay.prefab
    OfflineRewardModal.prefab
```

## Naming Rules

- C# classes: `PascalCase`.
- Serialized fields: `camelCase`.
- DTO classes: suffix with `Dto`.
- Runtime domain classes: no `Dto` suffix.
- API requests: suffix with `Request`.
- API responses: suffix with `Response`.
- Unity presenter classes: suffix with `Presenter` or `View`.
- Avoid Korean file names in Unity assets to reduce build/path issues.

## Test Layout

### EditMode

Use EditMode tests for deterministic rules.

- damage formula
- growth formula
- stage progression
- stage bonus application
- lotus heart memory rules
- offline reward calculation
- save validation and migration

### PlayMode

Use PlayMode tests for scene-level smoke checks.

- boot to battle scene
- actor prefab spawn
- damage number appears from a damage event
- defeat overlay appears after hero death
- offline reward modal can be shown and dismissed

## Generated Files

Do not hand-edit generated C# files if a converter is added later.

Recommended generated folder:

```text
Assets/ProgMan/Scripts/Generated/
```

Generated catalog outputs should include a header comment with the source file
and generation timestamp.
