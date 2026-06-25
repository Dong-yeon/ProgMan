# ProgMan v17.3 Base Frog Full Strip Review Checklist

## Review Target

```text
src/assets/sprites/samples/frogs/base_frog/base_frog_full_strip_sample_v1_64x64.png
```

This is a sample/review asset. It must not replace the runtime `base_frog.svg` until a separate approved runtime swap task.

## Required Sheet Contract

- PNG has an alpha channel.
- Frame size is `64x64`.
- Sheet size is `896x128`.
- Columns are `14`.
- Rows are `2`.
- Populated frames are `24`.
- Physical slots are `28`.
- Slots `24-27` are intentionally transparent and must not be referenced by animation clips.
- Frame order matches:
  - idle: `0-3`
  - hop: `4-7`
  - attack: `8-11`
  - skill: `12-17`
  - hit: `18-19`
  - downed: `20-23`

## Character Consistency

- Every frame reads as the same `base_frog` character.
- The design matches the v17.2 `idle/hop/attack` samples.
- The character still looks like a beginner form, not an evolved warrior form.
- The large eyes, rounded head, compact body, and two-legged frog silhouette remain clear.
- The palette stays compact and readable.

## Anchor And Frame Stability

- Bottom-center anchor feels stable across grounded frames.
- Hop and skill airborne frames intentionally move upward, but do not drift sideways too far.
- Downed frames stay inside the `64x64` frame.
- No frame feels cropped in a way that hides important silhouette information.
- Frame-to-frame body size does not pulse more than the intended motion.

## State Readability

- `idle` reads as a ready stance.
- `hop` reads as a frog hop, not a second idle.
- `attack` reads as a simple melee attack.
- `skill` reads as a larger action than attack without relying on sprite-contained effects.
- `hit` reads as a short damage reaction at `96px`.
- `downed` reads as an exhausted recovery-wait state that fits a revive/retry loop.

## Impact Frames

- Attack impact candidate frame `10` is clear enough for timing review.
- Skill peak candidate frame `14` or `16` is clear enough for timing review.
- The impact frames should not require large magic effects inside the sprite to be understood.

## Background And Overlay Review

Review the strip or extracted frames against:

- light background
- dark background
- current battle-style background
- horizontal baseline guide
- horizontal flip
- damage text overlap

## IP And Style Safety

- The design must not resemble a specific existing IP character.
- Avoid recognizable franchise monster silhouettes, costumes, markings, or pose language.
- The sprite can use broad monster-raising evolution inspiration, but must remain original.

## Decision

Pass:

- All required states are readable at `64px` and `96px`.
- The frame order and sheet size are correct.
- The sample can be used for v17.4 preview/runtime connection tests.

Revise:

- One or two states need pose cleanup.
- Baseline or spacing is slightly unstable.
- Skill or downed tone needs adjustment.

Reject:

- The character identity changes across states.
- The sheet order is wrong.
- The sprite is not readable at game scale.
- The design is too close to an existing IP.
