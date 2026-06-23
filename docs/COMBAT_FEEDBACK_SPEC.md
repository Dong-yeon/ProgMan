# ProgMan v13 Combat Feedback Spec

## Goal
- Keep combat math unchanged and derive all visual feedback from `BattleEvent`.
- Render feedback only inside `BattleField`.
- Do not save feedback state.
- Keep CSS fallback effects working without new bitmap assets.

## Event Mapping
- `damage` with no `skillId`: `basic_hit` and `hit_spark`.
- `damage` with `hop_slam`: `skill_hit` and `impact_wave`.
- `damage` with `rain_splash`: `skill_hit` and `rain_splash`.
- `damage` with `ember_hop`: `skill_hit` and `fire_burst`.
- `damage` with `leaf_guard`: `skill_hit`, `wood_guard`, and a `guard_shimmer`.
- `heal`: `heal` and a small rain/heal glow.
- `death` on a normal monster: short `death_poof`.
- `death` on a boss actor: `boss_death`.
- `spawn` for a boss actor: `boss_intro`.
- Lotus retry creates a render-only `revive` feedback event.

## Damage Numbers
- Variants: `normal`, `skill`, `critical`, `heal`, `blocked`, `boss`.
- `critical` and `blocked` are style-ready only in v13; combat does not calculate them yet.
- Damage numbers are capped at 10 active items.
- Lane offsets reduce overlap when hits land close together.

## Effect Limits
- Feedback events are capped at 16 active items.
- Most effects last 300-1200ms.
- Camera shake is render-only and never pauses battle ticks, cooldowns, or pending hit timers.
- `prefers-reduced-motion` disables shake transforms and effectively removes animation.

## QA Checklist
- Basic attacks show a small spark at hit timing.
- `hop_slam`, `rain_splash`, `ember_hop`, and `leaf_guard` show distinct effects.
- `rain_splash` healing shows green numbers.
- `leaf_guard` shows damage plus guard shimmer.
- Lotus retry shows revive feedback after the defeat overlay retry action.
- Boss spawn and boss death feedback stay inside the field and do not cover tutorial or reward UI.
- Damage numbers do not accumulate beyond the cap during long idle play.
- Refreshing the page does not restore old feedback events.
