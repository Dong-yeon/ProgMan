# Device QA Checklist

## Scope

This checklist verifies the Unity Android MVP release candidate on a physical
device. It assumes Phase 5 server integration and Phase 5.5 save-sync
stability are already present.

## Device Matrix

Minimum manual device coverage for MVP RC:

- One small portrait phone
- One tall portrait phone with cutout or rounded corners
- One mid-range Android device with limited memory

## Install And Launch

- Install a fresh build.
- Launch Main scene.
- Close and relaunch the app.
- Upgrade over the previous build without uninstalling.
- Confirm there are no missing-reference dialogs or blank screens.

## Login And Save

- Start online with a reachable server.
- Login succeeds.
- Bootstrap/load returns the current save.
- Manual save succeeds.
- Kill the app after a save and relaunch.
- Loaded state matches the last server save.

## Network Failure

- Start online, then disable network.
- Trigger a manual save.
- Confirm the operation is queued, not lost.
- Relaunch while still offline.
- Confirm pending save count is restored.
- Re-enable network and confirm pending saves flush.

## Rewards

- Claim a stage reward once.
- Tap the claim button repeatedly during the request.
- Confirm only one reward is granted.
- Disable network during reward claim.
- Confirm duplicate claim is blocked while pending.
- Re-enable network and confirm the pending claim resolves.

## Offline Reward

- Preview offline reward in server mode.
- Confirm preview comes from server API, not local device time.
- Change device time manually.
- Confirm claim amount does not increase from local clock manipulation.
- Tap claim repeatedly and confirm only one claim is processed.

## Battle

- Enter Battle scene.
- Let at least one stage-clear submission occur.
- Disable network during a battle result submission.
- Confirm battle result is queued or reported as deferred.
- Relaunch and confirm the queued result is retried.
- Existing `downed` ally and `dead` enemy semantics must remain unchanged.

## App Lifecycle

- Press Home during save/reward/battle-result activity.
- Return to the app.
- Lock and unlock the device.
- Rotate the physical device.
- Kill from app switcher and relaunch.
- Confirm pending save queue survives all restart paths.

## UI And Safe Area

- Header text remains visible.
- Bottom tabs remain tappable.
- Reward popup buttons remain inside safe area.
- Offline reward popup buttons remain inside safe area.
- HP bars do not overlap cutouts.
- Damage text does not cover permanent controls.

## Pass Criteria

- No data loss after restart.
- No duplicate reward grants.
- No save overwrite after conflict.
- No UI element is clipped by device safe area.
- No crash during pause/resume.
- No sustained critical runtime budget state in normal MVP flow.
