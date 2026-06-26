# Unity Test Runner

The Unity client now opens as a real Unity project (the project root is the repo
root; assets live under `Assets/_ProgMan`). This document covers running the
EditMode test suite.

## Editor version

`6000.5.1f1` (see `ProjectSettings/ProjectVersion.txt`). Install the matching
editor via Unity Hub.

## Project config

- `ProjectSettings/` — generated project settings.
- `Packages/manifest.json` — adds `com.unity.test-framework` (1.4.6) for the
  Test Runner and `com.unity.ugui` (2.5.0) for `UnityEngine.UI`, on top of the
  default modules.
- `.meta` files are committed (required for a reproducible Unity project).
- Unity build artifacts (`Library/`, `Temp/`, `Logs/`, `obj/`, generated
  `*.csproj`/`*.sln`) are git-ignored.

## Run in the Editor

Open the project, then **Window → General → Test Runner → EditMode → Run All**.

## Run headless (batch mode / CI)

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.5.1f1\Editor\Unity.exe" `
  -runTests -batchmode -nographics `
  -projectPath "<repo root>" `
  -testPlatform EditMode `
  -testResults "<path>\editmode-results.xml" `
  -logFile "<path>\unity-editmode.log"
```

Exit code `0` = all passed, `2` = some failed.

> First-import note: on a brand-new `Library/` the very first `-runTests`
> invocation may only import + compile and exit without writing the results
> file. Run the same command a second time and it produces
> `editmode-results.xml`.

## Current suite (EditMode)

7 fixtures, **45 tests, all passing**:

| Fixture | Tests | Notes |
| --- | --- | --- |
| `CoreParityTests` | 9 | core rules / TS parity |
| `SkillMvpTests` | 4 | Phase 7 skills |
| `EquipmentMvpTests` | 8 | Phase 8 equipment |
| `EquipmentDepthTests` | 7 | Phase 9 enhancement / drops |
| `CombatGearDepthTests` | 7 | Phase 10 sell / element / monster variety |
| `SaveSyncStabilityTests` | 5 | Unity runtime (MonoBehaviour + mock API) |
| `AndroidRcStabilityTests` | 5 | Unity runtime (safe-area / diagnostics) |

The first five fixtures are engine-free and can also be run with a standalone
`dotnet test` over the `ProgMan.Core` / `Data` / `Save` assemblies; the last two
require the Unity Editor.

## Continuous integration

`.github/workflows/unity-editmode-tests.yml` runs the EditMode suite on every
pull request and on pushes to `master` (and via manual dispatch) using
[GameCI](https://game.ci) on `ubuntu-latest`. It pulls the
`unityci/editor:ubuntu-6000.5.1f1-base-*` image, caches `Library/`, and
publishes a check named **EditMode Test Results** plus a
`editmode-test-results` artifact.

### One-time license setup (required)

CI needs a Unity license. A free **Personal** license works:

1. Actions tab → **Unity Activation** → **Run workflow**.
2. Download the `Manual_Activation_File` artifact and extract the `.alf`.
3. Upload the `.alf` at <https://license.unity3d.com/manual> and download the
   resulting `.ulf`.
4. Repo **Settings → Secrets and variables → Actions → New repository secret**:
   - `UNITY_LICENSE` = the full contents of the `.ulf` file.

For a Pro/Plus seat instead, set `UNITY_SERIAL`, `UNITY_EMAIL`, and
`UNITY_PASSWORD` secrets. Until one of these is set, the workflow fails fast
with a clear message instead of a confusing licensing error.

