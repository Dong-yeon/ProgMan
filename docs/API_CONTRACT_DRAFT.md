# API Contract Draft

## Purpose

This draft defines the first server contract for the Unity client. It is not a
final backend design. It is a stable starting point so the Unity client can be
built with mock responses first and then connected to the real server.

## Principles

- Use JSON over HTTPS.
- Version the API path with `/api/v1`.
- Keep request and response DTOs close to the current save schema.
- Use server time for offline reward and conflict decisions.
- Use idempotency keys for reward and battle-result writes.
- Treat the Unity client as untrusted for rewards and progress jumps.

## Common Headers

```http
Authorization: Bearer <accessToken>
Content-Type: application/json
X-Client-Version: unity-mvp-0.1.0
X-Save-Version: 5
X-Idempotency-Key: <uuid>
```

`X-Idempotency-Key` is required only for write endpoints that grant rewards or
advance progress.

## Common Envelope

```json
{
  "ok": true,
  "serverTimeMs": 1760000000000,
  "data": {}
}
```

Error envelope:

```json
{
  "ok": false,
  "serverTimeMs": 1760000000000,
  "error": {
    "code": "save_conflict",
    "message": "The submitted save is older than the server save.",
    "details": {}
  }
}
```

## Auth

Auth can start with a simple device account or developer login. The endpoint
shape should remain replaceable when a full account system is added.

### POST `/api/v1/auth/device-login`

Request:

```json
{
  "deviceId": "client-generated-stable-device-id",
  "platform": "windows_editor",
  "clientVersion": "unity-mvp-0.1.0"
}
```

Response `data`:

```json
{
  "playerId": "player_001",
  "accessToken": "jwt-or-session-token",
  "refreshToken": "refresh-token",
  "isNewPlayer": true
}
```

### POST `/api/v1/auth/refresh`

Request:

```json
{
  "refreshToken": "refresh-token"
}
```

Response `data`:

```json
{
  "accessToken": "new-access-token",
  "refreshToken": "new-refresh-token"
}
```

## Bootstrap

### GET `/api/v1/game/bootstrap`

Returns server time, content versions, remote config, and the latest save.

Response `data`:

```json
{
  "playerId": "player_001",
  "serverTimeMs": 1760000000000,
  "contentVersion": "content-2026-06-25-001",
  "minClientVersion": "unity-mvp-0.1.0",
  "save": {
    "version": 5,
    "mode": "normal",
    "createdAtMs": 1760000000000,
    "updatedAtMs": 1760000000000,
    "savedAtMs": 1760000000000,
    "frog": {},
    "lotusHeart": {},
    "progress": {},
    "currencies": {},
    "offlineReward": {},
    "companions": {},
    "tutorial": {}
  },
  "pendingOfflineReward": null
}
```

## Save Sync

### GET `/api/v1/save`

Response `data`:

```json
{
  "save": {},
  "revision": 12,
  "serverSavedAtMs": 1760000000000
}
```

### PUT `/api/v1/save`

Request:

```json
{
  "expectedRevision": 12,
  "save": {},
  "clientSavedAtMs": 1760000000000,
  "reason": "auto_save"
}
```

Allowed `reason` values:

- `auto_save`
- `manual_save`
- `app_pause`
- `battle_checkpoint`
- `tutorial_step`
- `debug_reset`

Response `data`:

```json
{
  "save": {},
  "revision": 13,
  "serverSavedAtMs": 1760000000100
}
```

Conflict response code:

- `save_conflict`: client should fetch `/api/v1/save` and run the client
  conflict UI or overwrite policy.

## Stage Reward

### POST `/api/v1/rewards/stage/claim`

Requires `X-Idempotency-Key`.

Request:

```json
{
  "expectedRevision": 13,
  "save": {},
  "stageId": "rain_forest_1",
  "clientClaimedAtMs": 1760000000000
}
```

Response `data`:

```json
{
  "save": {},
  "revision": 14,
  "claim": {
    "rewardGold": 30,
    "rewardExp": 60,
    "levelsGained": [2]
  }
}
```

Server rule:

- Treat the submitted save as advisory.
- Recalculate first-clear and repeat-clear reward server-side.
- Reject or adjust progress jumps that do not match the player's known stage
  state.

## Offline Reward

### POST `/api/v1/rewards/offline/preview`

The server previews offline reward using server time and the submitted current
save. This endpoint does not mutate the save.

Request:

```json
{
  "save": {},
  "clientNowMs": 1760000000000
}
```

Response `data`:

```json
{
  "reward": {
    "elapsedMs": 3600000,
    "cappedElapsedMs": 3600000,
    "offlineMinutes": 60,
    "rewardGold": 120,
    "rewardExp": 240,
    "goldPerMinute": 2,
    "expPerMinute": 4,
    "baseStageId": "stage_001",
    "baseStageName": "Stage 1",
    "baseStageNumber": 1,
    "cappedByMaxTime": false,
    "calculatedAtMs": 1760000000000
  }
}
```

### POST `/api/v1/rewards/offline/claim`

Requires `X-Idempotency-Key`.

Request:

```json
{
  "expectedRevision": 13,
  "save": {},
  "clientClaimedAtMs": 1760000000000
}
```

Response `data`:

```json
{
  "save": {},
  "revision": 14,
  "claim": {
    "rewardGold": 120,
    "rewardExp": 240,
    "levelsGained": [2]
  }
}
```

## Battle Result

For MVP, Unity can simulate battle locally and submit checkpoints. The server
validates broad consistency instead of simulating every tick.

### POST `/api/v1/battle/checkpoint`

Requires `X-Idempotency-Key`.

Request:

```json
{
  "expectedRevision": 14,
  "beforeSave": {},
  "afterSave": {},
  "summary": {
    "mode": "normal",
    "startWave": 1,
    "endWave": 4,
    "clearedStageIds": ["rain_forest_1"],
    "frogLevelBefore": 1,
    "frogLevelAfter": 2,
    "goldDelta": 10,
    "expDelta": 35,
    "durationMs": 90000,
    "eventCounts": {
      "damage": 42,
      "heal": 2,
      "death": 3,
      "stage_clear": 1,
      "lotus_memory": 1
    }
  }
}
```

Response `data`:

```json
{
  "save": {},
  "revision": 15,
  "accepted": true,
  "serverAdjustments": []
}
```

Possible server adjustment:

```json
{
  "field": "currencies.gold",
  "clientValue": 999999,
  "serverValue": 10,
  "reason": "reward_limit"
}
```

## Catalog

Catalog can initially ship inside the Unity build. The endpoint exists so the
server can later gate client content or expose content hashes.

### GET `/api/v1/catalog`

Response `data`:

```json
{
  "contentVersion": "content-2026-06-25-001",
  "saveVersion": 5,
  "stagesHash": "sha256:...",
  "regionsHash": "sha256:...",
  "monstersHash": "sha256:...",
  "skillsHash": "sha256:...",
  "frogEvolutionsHash": "sha256:...",
  "companionsHash": "sha256:..."
}
```

## Save DTO Shape

The first Unity save DTO should mirror `ProgManSaveData`:

```json
{
  "version": 5,
  "mode": "normal",
  "createdAtMs": 1760000000000,
  "updatedAtMs": 1760000000000,
  "savedAtMs": 1760000000000,
  "frog": {
    "id": "frog-hero",
    "baseName": "Prog",
    "level": 1,
    "exp": 0,
    "evolutionId": "base_frog",
    "baseHp": 120,
    "baseAttack": 16,
    "baseDefense": 4,
    "skillIds": ["hop_slam"]
  },
  "lotusHeart": {
    "reviveCount": 0,
    "memoryExp": {
      "base_frog": 0,
      "rain_frog": 0,
      "fire_frog": 0,
      "wood_frog": 0
    },
    "memoryLevel": {
      "base_frog": 0,
      "rain_frog": 0,
      "fire_frog": 0,
      "wood_frog": 0
    },
    "defeatMemoryClaimed": [],
    "clearMemoryClaimed": []
  },
  "progress": {
    "wave": 1,
    "currentStageId": "rain_forest_1",
    "clearedStageIds": [],
    "stageClearCounts": {}
  },
  "currencies": {
    "gold": 0
  },
  "offlineReward": {
    "lastOfflineRewardAtMs": 1760000000000
  },
  "companions": {
    "unlockedCompanionIds": [],
    "equippedCompanionIds": []
  },
  "tutorial": {
    "completedStepIds": [],
    "dismissedStepIds": [],
    "disabled": false
  }
}
```

Unity `JsonUtility` cannot serialize dictionaries directly. The Unity HTTP
client sends dictionary-like save fields as `[{ "key": "...", "value": 0 }]`
wire arrays, then maps them back into `Dictionary<string, int>` inside the
client. A backend can either accept those arrays directly or normalize them to
object maps at the edge.

## Open Decisions

- Account model: device-only, email login, platform login, or mixed.
- Whether battle validation should become fully server-authoritative.
- Whether catalog data is build-time only or server-delivered.
- Conflict policy when Unity and web clients both write saves.
- Production naming for stage IDs if current IDs change before Unity MVP.
