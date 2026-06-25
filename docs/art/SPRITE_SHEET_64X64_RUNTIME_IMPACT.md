# ProgMan 64x64 Sprite Sheet Runtime Impact

## Current Runtime Contract

Current runtime frog sheets are defined in:

```text
src/game/rendering/spriteDefinitions.ts
```

Current values:

```text
frameWidth: 32
frameHeight: 32
columns: 14
scale: 3
display footprint: about 96px
```

The current runtime asset remains:

```text
src/assets/sprites/frogs/base_frog.svg
```

v17.3 does not change this runtime mapping.

## Proposed 64x64 Runtime Contract

Future runtime candidate:

```text
frameWidth: 64
frameHeight: 64
columns: 14
scale: 1.5
display footprint: about 96px
```

This keeps the current on-screen size while allowing more sprite detail.

## Scale Comparison

| Contract | Frame | Scale | Display |
| --- | ---: | ---: | ---: |
| current | 32x32 | 3 | 96px |
| candidate | 64x64 | 1.5 | 96px |

The candidate uses a non-integer scale. Pixel readability must be reviewed carefully in browser.

## Pixel Rendering

The current CSS already applies `image-rendering: pixelated` to sprite rendering surfaces.
Before runtime replacement, verify:

- `SpriteAnimator` output remains crisp at `scale(1.5)`.
- Browser rendering does not blur diagonal or eye pixels.
- 96px preview still reads better than the current 32x32 placeholder.

## Frame Size Impact

Changing `frameWidth` and `frameHeight` from `32` to `64` affects:

- background-position frame slicing
- rendered animator box size
- transform origin
- actor footprint inside `.frog-sprite`
- perceived hit/effect alignment
- damage text overlap

No battle, save, reward, or AI logic should depend on the sprite frame size.

## Columns / Rows Impact

The current frame utility calculates both column and row from `frameIndex` and `columns`.

```text
column = frameIndex % columns
row = Math.floor(frameIndex / columns)
```

Therefore a `14 columns / 2 rows` sheet is compatible with the current coordinate model in principle.
The actual browser rendering still needs v17.4 visual verification.

The v17.3 sample has 28 physical slots because `14 * 2 = 28`, but only frames `0-23` are populated. Future animation clips must not reference transparent padding slots `24-27`.

## Future spriteDefinitions.ts Changes

When the sample passes review, a later runtime connection task may need:

- import `base_frog_full_strip_sample_v1_64x64.png` or an approved successor
- define a sample or runtime sheet entry with `frameWidth: 64`
- define `frameHeight: 64`
- keep `columns: 14`
- change frog `scale` from `3` to `1.5`
- replace common 2-frame clips with per-state frame counts:
  - idle: `startFrame 0`, `frameCount 4`
  - hop: `startFrame 4`, `frameCount 4`
  - attack: `startFrame 8`, `frameCount 4`
  - skill: `startFrame 12`, `frameCount 6`
  - hit: `startFrame 18`, `frameCount 2`
  - downed: `startFrame 20`, `frameCount 4`

`revive` should stay outside `ActorState` unless a separate task intentionally changes the revive pipeline.

## ArtReviewPanel Before Runtime Swap

Before replacing runtime assets, extend the review surface to support:

- full strip preview
- individual frame index preview
- clip playback by state
- 64px and 96px display checks
- light, dark, and battle backgrounds
- horizontal flip
- baseline guide
- damage text probe
- comparison against current runtime `base_frog.svg`

## Runtime Swap Guardrails

- Do not overwrite `base_frog.svg` directly.
- Do not connect sample assets to runtime until review passes.
- Keep sample, placeholder, and final file names distinct.
- Run typecheck/build after any runtime mapping change.
- Use browser screenshot review before approving the swap.
