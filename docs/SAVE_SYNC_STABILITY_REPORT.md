# Save Sync Stability Report

## Scope

Phase 5.5 focuses only on save/API reliability after server integration.
No new content, skills, equipment, bosses, evolutions, or balance changes were
added.

## Current Flow Reviewed

- `ProgManServerSyncService` is the single Unity-side gateway for login,
  bootstrap, load, save, battle result, stage reward claim, offline reward
  preview, and offline reward claim.
- `IProgManApiClient` has two implementations:
  - `MockProgManApiClient` for Editor and scene-builder smoke flows.
  - `UnityHttpProgManApiClient` for real `/api/v1` server calls.
- `MobileMainController` delegates server-mode reward and offline reward
  claims to `ProgManServerSyncService`.
- `BattleController` can submit battle checkpoints through
  `ProgManServerSyncService`.

## Stability Changes

### Pending Save Queue

Added `PendingSaveQueue` under `Assets/_ProgMan/Scripts/Api`.

The queue stores failed write operations with:

- operation type: `save`, `battle_result`, `reward_claim`,
  `offline_reward_claim`
- `expectedRevision`
- local `clientRevision`
- stable `idempotencyKey`
- attempt count and timestamps
- full save/request payload snapshot

`PlayerPrefsPendingSaveQueueStore` persists the queue using
`progman:api:pendingSaveQueue:v1`, so Android app restart can recover failed
writes before the next server sync.

### Revision Guard

`ProgManServerSyncService` now tracks:

- `CurrentRevision`: latest server save revision known by the client.
- `ClientRevision`: local monotonic write counter used for pending operation
  ordering and recovery metadata.

Before a new write, the service tries to flush existing pending writes. If a
pending operation's `expectedRevision` differs from `CurrentRevision`, the
client stops instead of rebasing automatically. This avoids overwriting
server-granted rewards with stale full-save snapshots.

### Idempotency

Write APIs now accept a stable idempotency key:

- `SaveAsync(..., idempotencyKey)`
- `SubmitBattleResultAsync(..., idempotencyKey)`
- `ClaimRewardAsync(..., idempotencyKey)`
- `ClaimOfflineRewardAsync(..., idempotencyKey)`

`UnityHttpProgManApiClient` sends this key as `X-Idempotency-Key`.
`MockProgManApiClient` replays successful responses for repeated keys, which
prevents duplicate stage/offline/battle reward effects during retry tests.

### Offline Reward Server-Time Rule

Server mode continues to preview and claim offline rewards only through the
API service:

- preview: `PreviewOfflineRewardAsync`
- claim: `ClaimOfflineRewardAsync`

The local offline calculator is now used only when server sync is disabled.
Mock server calculations use server-side `NowMs()` and update
`LastOfflineRewardAtMs` from server time on claim.

### Duplicate Claim Guard

Added two layers of duplicate prevention:

- UI in-flight locks in `MobileMainController` for stage reward and offline
  reward claim buttons.
- Queue semantic checks for duplicate pending `reward_claim` and
  `offline_reward_claim` operations.

### API Error Model

Added `ApiErrorClassifier` and `ApiErrorDisplayModel`.

Classified categories:

- `Network`
- `Auth`
- `Conflict`
- `Duplicate`
- `Server`
- `Validation`
- `Unknown`

Each model includes a UI-ready title, message, action label, retryable flag,
and reward-blocking flag.

## Tests Added

Added `Assets/_ProgMan/Tests/EditMode/SaveSyncStabilityTests.cs`.

Coverage:

- pending save queue survives restart through its store
- duplicate offline reward claim is collapsed into one pending operation
- mock server idempotency replays stage reward claim without granting twice
- retryable network and save conflict errors are classified for UI
- failed save is queued, restored after a simulated restart, and flushed

## Verification Run

Completed in this environment:

- asmdef JSON parse check
- unresolved-marker scan
- pure Core/Data/Save/Api queue compile and smoke:
  - `phase55-pure-smoke ok pending=1 revision=2`
- UnityEngine-stubbed Api compile for:
  - `ProgManServerSyncService`
  - `UnityHttpProgManApiClient`
  - `PlayerPrefsPendingSaveQueueStore`
  - result: `0 warnings / 0 errors`

Unity Editor was not available in this environment, so real EditMode execution
inside Unity still needs to be run before Android device build.

## Remaining Risks

- Server must implement idempotency storage. The Unity client now sends stable
  keys, but duplicate reward protection is only complete if the backend stores
  and replays them.
- Pending `save` after pending reward/battle operations can hit revision
  conflict. The client intentionally stops instead of rebasing automatically to
  avoid overwriting server rewards.
- PlayerPrefs persistence is adequate for MVP pending metadata, but encrypted
  or file-backed storage may be needed before production if tamper resistance
  matters.
- Battle result validation is still broad checkpoint validation, not fully
  server-authoritative combat simulation.
- Real Android lifecycle hooks still need final wiring checks for pause,
  background, quit, and network reconnect timing.
