# Unity Port Plan

## Purpose

ProgMan should move to Unity as a new client, not as an in-place rewrite of the
current React/Vite prototype. The existing web version remains the reference for
game rules, data contracts, and fast design checks while the Unity client is
built in parallel.

## Direction

- Keep the current TypeScript project as the canonical prototype until Unity
  reaches MVP parity.
- Port game rules into Unity C# as pure domain code first.
- Build Unity presentation, input, scene flow, and API integration around that
  domain layer.
- Let the server own identity, save persistence, sync rules, and abuse checks.
- Keep visual combat feedback derived from battle events, not from combat math.

## Current Source Of Truth

- Web app stack: React 19, TypeScript, Vite.
- Save schema: `SAVE_DATA_VERSION = 5`.
- Current save roots: `frog`, `lotusHeart`, `progress`, `currencies`,
  `offlineReward`, `companions`, `tutorial`.
- Main gameplay modules:
  - `src/game/logic/battleEngine.ts`
  - `src/game/logic/damageFormula.ts`
  - `src/game/logic/growthFormula.ts`
  - `src/game/logic/stageLogic.ts`
  - `src/game/logic/stageRewardLogic.ts`
  - `src/game/logic/frogEvolutionLogic.ts`
  - `src/game/logic/lotusHeartLogic.ts`
  - `src/game/offline/offlineRewardManager.ts`
  - `src/game/feedback/combatFeedbackMapper.ts`
- Main data modules:
  - `src/game/data/stages.ts`
  - `src/game/data/regions.ts`
  - `src/game/data/bosses.ts`
  - `src/game/data/monsters.ts`
  - `src/game/data/skills.ts`
  - `src/game/data/frogEvolutions.ts`
  - `src/game/companions/companionDefinitions.ts`

## Port Strategy

### Phase 0 - Planning And Contract Freeze

- Create Unity transition docs.
- Decide the first Unity target platform: Windows editor first, then Android.
- Freeze the first server API draft enough for client stubs.
- Identify rule parity tests from the TypeScript implementation.

### Phase 1 - Unity Project Skeleton

- Create `unity/ProgManClient`.
- Add Unity folders, assembly definitions, and test folders.
- Add a local mock API layer so Unity can run without a real server.
- Add JSON DTOs matching the current save and catalog contracts.

### Phase 2 - Pure Logic Port

- Port domain models:
  - frog, evolution, lotus heart
  - actor, battle state, battle events
  - stage, region, boss, monster
  - save data, offline reward, companions
- Port deterministic rules:
  - damage formula
  - growth formula
  - stage progression
  - stage reward calculation
  - evolution stat resolution
  - battle step simulation
- Add EditMode tests for parity-critical calculations.

### Phase 3 - Vertical Slice Scene

- Build one battle scene.
- Render the hero frog, one monster, HP bars, wave/stage HUD, and damage text.
- Map `BattleEvent` to Unity VFX/SFX hooks.
- Add save load, save write, and offline reward claim through a mock API.

### Phase 4 - Server Integration

- Replace mock API with HTTP client calls.
- Add auth/session handling.
- Add save conflict policy.
- Add idempotency keys for reward claims and battle result submissions.
- Add server validation errors to the Unity UI.

### Phase 5 - MVP Hardening

- Add real asset pipeline.
- Add region, boss, companion, tutorial, and defeat/retry UI.
- Add device safe area handling.
- Add build profile for Android or Windows.
- Run PlayMode smoke tests and device/manual checks.

## Architectural Boundaries

### Unity Owns

- Rendering and animation.
- Scene navigation.
- Touch/mouse input.
- HUD and panels.
- Client prediction for idle combat.
- Local mock mode for development.

### Shared Or Ported Domain Owns

- Damage calculation.
- Stage progression.
- Evolution stat resolution.
- Lotus heart memory rules.
- Offline reward calculation.
- Battle event generation.

### Server Owns

- Account identity.
- Save persistence.
- Time authority for offline reward.
- Reward claim validation.
- Optional authoritative battle validation.
- Version compatibility and migration policy.

## Recommended Server Authority Model

Use a hybrid model for MVP:

- Unity simulates combat locally for responsiveness.
- Unity periodically saves snapshots.
- Server validates save shape, timestamps, claimed rewards, and major progress
  jumps.
- Server calculates or validates offline reward using server time.
- Full server-authoritative combat can wait unless competitive features appear.

## Do Not Port Directly

- React components should not be translated one-to-one.
- CSS effects should be reimplemented as Unity animations or particle/VFX hooks.
- Browser `localStorage` should not be treated as the long-term Unity save
  backend.
- Debug panels can be rebuilt later as Unity developer tools, not MVP UI.

## Main Risks

- Rule drift between TypeScript and C#.
- Save schema drift between server, web, and Unity.
- Unity UI scope growing beyond the vertical slice.
- Asset preparation taking longer than logic porting.
- Server authority being decided too late.

## Risk Controls

- Keep file-by-file port targets in `PORT_TARGETS.md`.
- Keep server payloads in `API_CONTRACT_DRAFT.md`.
- Add C# EditMode tests before presentation polish.
- Keep web as a reference until Unity MVP passes parity checks.
- Use mock API responses before the real server is ready.

## MVP Exit Criteria

- Unity opens to a playable battle scene.
- A frog can fight monsters through multiple waves.
- Stage progress, recommended evolution bonus, damage, exp, level-up, defeat,
  retry, and offline reward behavior match the web reference for agreed cases.
- Save data can load and persist through mock API or real API.
- Combat feedback is generated from battle events.
- No React source code is required to run the Unity client.
