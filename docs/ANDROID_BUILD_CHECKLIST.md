# Android Build Checklist

## Scope

Phase 6 prepares the Unity client for an Android MVP release candidate.
This checklist does not add gameplay content. It only covers build settings,
runtime safety, and device readiness.

## Unity Editor Setup

Run these menu items after opening the Unity project:

- `ProgMan/Android/Apply MVP RC Build Settings`
- `ProgMan/Android/Validate MVP RC Build Settings`
- `ProgMan/Build Main Mobile UI Scene`
- `ProgMan/Build Battle MVP Scene`

## Required Android Settings

- Build target: `Android`
- Scripting backend: `IL2CPP`
- Target architecture: `ARM64`
- Min SDK: `AndroidApiLevel23` or higher
- Target SDK: `AndroidApiLevelAuto`
- Orientation: `Portrait`
- Package name: `com.happyeon.progman`
- Product name: `ProgMan`

## Runtime Settings

`MobileRuntimeDiagnostics` applies these settings when the generated scenes
start:

- `Application.targetFrameRate = 60`
- `QualitySettings.vSyncCount = 0`
- `Screen.sleepTimeout = NeverSleep`

## Build Before Device QA

- Regenerate `Assets/_ProgMan/Scenes/Main.unity`.
- Regenerate `Assets/_ProgMan/Scenes/Battle.unity`.
- Confirm both scenes include:
  - `Server Sync Service`
  - `Mobile App Lifecycle Guard`
  - `Mobile Runtime Diagnostics`
- Use a development build for the first RC pass.
- Keep backend URL, auth mode, and server environment explicit before testing
  real accounts.

## Pass Criteria

- Android validation report has `Fail: 0`.
- APK/AAB installs on a physical Android device.
- Main scene opens without missing references.
- Battle scene opens without missing references.
- App pause/resume does not lose pending save queue data.
- Safe area does not clip header, tabs, popups, HP bars, or battle log.

## Not Covered

- Store listing assets
- Keystore ownership
- Billing
- Push notifications
- New stages, bosses, skills, equipment, or evolutions
