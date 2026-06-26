# Phase 7 Skill MVP

## Goal

Phase 7 adds the first Unity battle skill vertical slice after Android RC
stabilization. The goal is to make existing frog skill IDs meaningful in the
Unity battle loop without adding new equipment, bosses, evolutions, or manual
skill controls.

## Included

- Unity skill models:
  - `SkillDefinition`
  - `SkillUseResult`
  - target team and effect type constants
- Skill catalog entries matching the existing browser-game IDs:
  - `hop_slam`
  - `rain_splash`
  - `ember_hop`
  - `leaf_guard`
- Pure skill logic:
  - owned skill selection by priority
  - skill damage calculation
  - rain self-heal result
  - wood guard result
  - cooldown fallback helper
- Battle scene integration:
  - automatic frog skill use on cooldown
  - skill damage text through the existing damage text system
  - heal text through the existing damage text system
  - temporary guard reduction from `leaf_guard`
  - battle summary heal counts
  - battle start uses current server save when one is already available

## Excluded

- Manual skill buttons
- Skill upgrade UI
- New skills
- New equipment
- New bosses
- New evolutions
- Server-authoritative skill simulation
- New visual effect prefabs

## Runtime Behavior

The battle controller selects the highest-priority enemy-targeting skill owned
by the frog. Evolved frogs therefore prefer their evolution skill over
`hop_slam`:

- rain frog: `rain_splash`
- fire frog: `ember_hop`
- wood frog: `leaf_guard`
- base frog: `hop_slam`

The selected skill fires automatically after `skillOpeningDelaySeconds`, then
again after the selected skill's cooldown. Basic attacks continue on their own
attack timer.

## Save And Server Notes

No save schema version change was added. Skill ownership already exists in frog
save data as `skillIds`.

No new API request fields were added. Skill damage contributes to existing
battle damage counts. Rain self-heal contributes to the existing heal count.

## Tests

`SkillMvpTests` covers:

- every frog evolution skill ID exists in the Unity skill catalog
- priority selection chooses the evolution skill over `hop_slam`
- `rain_splash` deals damage and returns self-heal
- `leaf_guard` returns a temporary guard window

## Remaining Risks

- Battle scene bootstrap still depends on an already-populated
  `ProgManServerSyncService.CurrentSave`; if the scene is launched standalone,
  it falls back to the base frog.
- Skill use is automatic only. Manual control should be treated as a separate
  phase because it changes mobile battle UI and server validation assumptions.
- Skill visuals reuse existing attack and damage text feedback; bespoke VFX can
  be added later without changing skill math.
- Server-side battle validation still needs to understand the same skill logic
  before skill results can be fully authoritative.
