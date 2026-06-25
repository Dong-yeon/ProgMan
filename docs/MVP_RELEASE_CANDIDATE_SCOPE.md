# MVP Release Candidate Scope

## Goal

Phase 6 creates an Android MVP release-candidate gate for the Unity client.
The goal is to prove that the current client can survive real device install,
pause, resume, network loss, reward retry, and save recovery before adding
new gameplay content.

## Included

- Android build settings validator and apply menu.
- Generated Main and Battle scenes include lifecycle and runtime diagnostics.
- Safe-area anchor calculation is guarded and covered by tests.
- Runtime frame and memory budget classification is covered by tests.
- Device QA checklist for save, reward, offline reward, battle, and lifecycle.
- Performance baseline for MVP scenes.

## Excluded

- New skills
- New equipment
- New bosses
- New stages
- New evolutions
- Shop, billing, ads, push, or store integration
- Server-authoritative combat simulation

## Release Candidate Gate

The build can be called MVP RC only when:

- `ProgMan/Android/Validate MVP RC Build Settings` reports `Fail: 0`.
- Main scene passes Android device safe-area QA.
- Battle scene passes Android device runtime QA.
- Save queue survives app kill and relaunch.
- Stage reward claim cannot be duplicated by repeated taps or retry.
- Offline reward uses server time only in server mode.
- Network failure produces user-visible sync state and recoverable pending work.
- Existing ally `downed` and enemy `dead` rules are unchanged.

## Build Owner Notes

- First RC build should be a development build.
- Do not clear PlayerPrefs during save-recovery QA unless the test explicitly
  requires a clean install.
- Keep API base URL fixed per build.
- Record device model, Android version, build number, and server environment
  for every RC pass.

## Remaining Risks

- Unity Editor is required to execute the new Android settings validator.
- Actual Android SDK and Gradle versions are controlled by the local Unity
  installation.
- `OnApplicationQuit` cannot guarantee network flush completion on Android;
  pause/background flush and persisted queue recovery remain the primary
  safety path.
- Server idempotency must still be enforced server-side for complete duplicate
  reward protection.
