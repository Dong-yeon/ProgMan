# Performance Baseline

## Scope

This baseline covers the Unity Android MVP release candidate. It measures
runtime stability for the existing Main and Battle scenes only.

## Runtime Budget

`MobileRuntimeDiagnostics` and `MobileRuntimeBudget` define the first MVP
thresholds:

- Target frame rate: `60 FPS`
- Good frame budget: average and worst frame below `33.4 ms`
- Warning frame budget: average or worst frame at or above `33.4 ms`
- Critical frame budget: average or worst frame at or above `50 ms`
- Warning memory budget: allocated memory at or above `256 MB`
- Critical memory budget: allocated memory at or above `512 MB`

## Measurement Procedure

Use a development Android build for the first RC pass.

1. Launch Main scene and idle for 60 seconds.
2. Switch Growth, Evolution, and Stage tabs repeatedly for 60 seconds.
3. Open and close stage reward popup 20 times.
4. Open and close offline reward popup 20 times.
5. Launch Battle scene and run at least 3 stage-clear windows.
6. Trigger repeated damage text events for at least 60 seconds.
7. Background and resume the app during an active sync operation.

## Main Scene Pass Criteria

- No critical runtime snapshot during normal tab and popup use.
- No visible safe-area clipping.
- No progressive memory growth after popup open/close loop.
- Sync status remains readable during network failure and recovery.

## Battle Scene Pass Criteria

- No critical runtime snapshot during normal combat.
- Damage text cleanup prevents unbounded UI object accumulation.
- HP bars and log text stay readable on narrow portrait screens.
- Battle result submission failure is queued or shown as deferred.

## Evidence To Record

- Device model
- Android version
- Build number
- Server environment
- Worst observed average frame time
- Worst observed single-frame time
- Peak allocated memory
- Any critical runtime snapshot message

## Follow-Up Thresholds

If the MVP content grows, tighten this document into per-scene budgets:

- Main scene tab switch time
- Popup open latency
- Battle stage-clear duration
- Damage text active count
- Save flush latency
- Cold launch time
