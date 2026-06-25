# Unity MVP Scope

## Goal

Build a Unity client that proves ProgMan can run as a real 2D game client while
preserving the current web prototype's core rules.

The MVP should be a vertical slice, not a full content migration.

## Target Player Experience

- Launch Unity client.
- Load or create a save.
- See the frog fighting monsters automatically.
- Watch HP, damage numbers, skill effects, wave, and stage progress update.
- Receive exp, level-ups, stage clear rewards, lotus memory, and offline reward.
- Retry after defeat.
- Persist progress through mock API or real server API.

## Included

### Core Loop

- Auto battle.
- One hero frog.
- One active enemy at a time for the first slice.
- Wave progression.
- Stage progression.
- Stage clear reward.
- Defeat and retry from stage start.
- Offline reward preview and claim.

### Frog Systems

- `base_frog`
- `rain_frog`
- `fire_frog`
- `wood_frog`
- evolution stat multipliers
- skill lists by evolution
- lotus heart memory exp and level
- level and exp growth

### Skills

- `hop_slam`
- `rain_splash`
- `ember_hop`
- `leaf_guard`

Each skill needs enough visual identity to verify event mapping, but final art
quality is not required for MVP.

### Stage Systems

- Stage lookup by wave.
- `recommendedEvolutionId` bonus.
- `attack_up`
- `skill_area_up`
- `damage_reduce`
- first clear and repeat clear behavior.

### Save And Sync

- Save version `5`.
- Load bootstrap save.
- Local cache for editor/offline development.
- Mock API mode.
- Real API adapter shape.
- Auto save on checkpoint or app pause.
- Offline reward uses server time when connected.

### UI

- Boot/loading screen.
- Battle HUD.
- Stage summary.
- Frog status.
- Evolution selection/status.
- Defeat/retry overlay.
- Offline reward modal.
- Basic network/error dialog.

### Feedback

- Damage number.
- Heal number.
- Basic hit spark.
- Skill hit effect.
- Rain heal/splash effect.
- Fire burst effect.
- Wood guard effect.
- Boss intro/death hooks can exist as placeholders.
- Camera shake as render-only feedback.

## Excluded

- Full React UI parity.
- Final production art.
- Final sound design.
- Full account system.
- Store/IAP.
- PvP, ranking, guild, chat, or competitive systems.
- Fully server-authoritative combat.
- Advanced anti-cheat.
- Multi-save slot UI.
- Complex conflict resolution UI.
- Full tutorial polish.
- Content authoring tools.

## MVP Scenes

### `Boot`

- Initialize services.
- Authenticate with device login or mock login.
- Fetch bootstrap data.
- Load local fallback if mock mode is enabled.
- Route to battle scene.

### `BattleMvp`

- Run battle loop.
- Render frog and monster.
- Render battle HUD.
- Render event-based feedback.
- Save checkpoints.
- Open panels and modals.

## Minimum Server API

Unity MVP can start with mock API, but real server integration needs:

- `POST /api/v1/auth/device-login`
- `GET /api/v1/game/bootstrap`
- `GET /api/v1/save`
- `PUT /api/v1/save`
- `POST /api/v1/rewards/offline/preview`
- `POST /api/v1/rewards/offline/claim`
- `POST /api/v1/battle/checkpoint`

See `API_CONTRACT_DRAFT.md`.

## Acceptance Criteria

- Unity project opens without compile errors.
- EditMode tests pass for P0 deterministic rules.
- Battle scene runs for at least 5 minutes without exceptions.
- Hero and monster can damage each other.
- Monster death advances wave after spawn delay.
- Stage clear emits stage clear and reward events.
- Hero death creates defeat state and retry UI.
- Offline reward preview and claim update save data.
- Save can be loaded after restarting the Unity client.
- Combat feedback is derived from battle events.
- No visual feedback code changes battle math.

## First Playable Checklist

- Boot scene loads.
- Mock login succeeds.
- Default save is created.
- Battle scene starts at wave 1.
- Frog actor appears.
- Monster actor appears.
- HP bars update.
- Damage numbers appear.
- At least one skill is used automatically.
- Monster death advances to the next wave.
- Auto save writes a save snapshot.

## MVP QA Checklist

- Start a fresh normal save.
- Start a fresh test save if test mode is kept in Unity.
- Clear the first stage.
- Verify recommended evolution bonus changes stats only when evolution matches.
- Force hero death and retry.
- Claim offline reward after simulated elapsed time.
- Restart Unity and verify save restore.
- Disable network/mock server and verify readable error handling.
- Run battle for 5 minutes and check active feedback objects do not grow
  without bound.

## Deferred Until After MVP

- Production Android build signing.
- Addressables or remote asset delivery.
- Final art replacement.
- Boss-specific choreography.
- Full tutorial sequence.
- Companion UI polish.
- Region map polish.
- Cloud save conflict merge UX.
- Analytics and crash reporting.

## Definition Of Done

The Unity MVP is done when it can replace the web prototype for a single
hands-on playtest of the core loop, while the web version still remains
available as a rules reference.
