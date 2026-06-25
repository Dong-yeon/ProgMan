# ProgMan Art Direction

## Purpose

This document is the v17 source of truth for frog sprite direction, sprite sheet
contracts, placeholder rules, and visual QA. v17 does not replace all art. It
sets the standard for later sprite work so character art can improve without
breaking combat, save data, tutorial flow, or balance testing.

## Current Runtime Contract

The current battle renderer uses sprite sheets from `src/assets/sprites/`.

- Frog sheets live in `src/assets/sprites/frogs/`.
- Monster sheets live in `src/assets/sprites/monsters/`.
- Current frog sheets are `base_frog.svg`, `rain_frog.svg`, `fire_frog.svg`,
  and `wood_frog.svg`.
- Current monster sheet is `leaf_dummy.svg`.
- Current sheets are `448x32` SVG files with `32x32` frames and `14` columns.
- Current frog display size is about `96px`, from `32px * scale 3`.
- Current monster display size is about `88px`, from `32px * scale 2.75`.
- Sprite anchoring is bottom-center: `anchor: { x: 0.5, y: 1 }`.
- SpriteAnimator slices frames with CSS background-position and flips direction
  with `scaleX(-1)`.
- If a sheet fails to load, the game falls back to the 8x8 CSS-grid
  `PixelSprite` fallback.

The current `ActorState` values are:

- `idle`
- `hop`
- `attack`
- `skill`
- `hit`
- `downed`

`revive` exists as a reserved animation clip in sheet metadata, but it is not an
`ActorState`. Revive is currently rendered through the `revive_pulse` combat
feedback effect.

## Current Placeholder Assessment

The current frog sheets are acceptable placeholders for gameplay testing, but
they are not final art.

- P0: no blocking issue. Sprites load, fallback exists, and combat remains
  readable.
- P1: all frog evolutions share almost the same silhouette and mainly differ by
  color.
- P1: every animation clip currently uses two frames, so attack, skill, and hit
  reads are minimal.
- P2: normal monsters and bosses share `leaf_dummy`, so boss identity is weak.

The current placeholder can remain until a base frog final-style sample is
approved.

## Art Pillars

ProgMan's frog should read clearly at small battle size.

- Small and cute.
- Bouncy and alive.
- A bipedal frog hero, not a normal animal frog.
- Cute, but clearly capable of fighting.
- Weak at first, but visibly capable of becoming heroic.
- Evolutions should become more warrior-like and avatar-like over time.
- Simple silhouette first, detail second.
- Strong color contrast against the battle field.
- Readable face and body shape at roughly `96px` on desktop and smaller mobile
  layouts.

Avoid:

- Thin outlines or tiny details that disappear at game scale.
- Low-contrast colors close to the field background.
- Heavy accessories that hide the frog body.
- Overly mature, scary, armored, or mascot-logo styling.
- One-off frame poses that change the character's mass or anchor.
- Direct copying of any existing monster-raising franchise design, silhouette,
  costume, pose language, or evolution line.

Reference direction:

- It is acceptable to use the broad idea of "evolutions become more warrior-like
  and avatar-like" as genre inspiration.
- Do not imitate specific Digimon characters, proportions, armor layouts,
  head shapes, claws, wings, masks, or signature silhouettes.
- ProgMan's identity must remain a readable frog hero with its own round eyes,
  bouncy posture, and elemental role language.

## Evolution Design Direction

### base_frog

- Rounded green body.
- Bipedal stance with clear feet and small hands.
- Beginner-friendly and slightly underpowered.
- Large readable eyes.
- Optional tiny leaf, twig, or pouch accent.
- Must not look stronger than the evolved forms.

### rain_frog

- Blue, cyan, and teal palette.
- Water drop, small raincoat, cloud, or droplet accents.
- Soft, stable silhouette.
- Should imply area damage and multi-enemy control.
- Stance should feel calm and caster-like, with a broader splash or droplet read.

### fire_frog

- Red, orange, and yellow palette.
- Flame brow, ember crest, or spark accents.
- Slightly sharper or forward-leaning silhouette.
- Should imply burst damage and boss pressure.
- Stance should feel aggressive and duelist-like without becoming spiky noise.

### wood_frog

- Olive, green, and brown palette.
- Leaf, vine, bark, or small shield accents.
- Wider and steadier silhouette.
- Should imply survival, defense, and recovery.
- Stance should feel guardian-like, grounded, and durable.

Color swaps alone are not enough for final evolution art. Each evolution needs a
visible silhouette cue.

## Regional Readability Goals

Regional recommendation should be readable before the player reads UI text.

- Region 1, `rain_forest`: `rain_frog` should read as the water/area-control
  frog through blue-cyan color, droplet shape language, and calm caster posture.
- Region 2, `ember_cave`: `fire_frog` should read as the burst/boss-pressure
  frog through warm color, ember accents, and aggressive attack posture.
- Region 3, `vine_swamp`: `wood_frog` should read as the survival/guardian frog
  through olive-brown color, leaf or shield motifs, and stable stance.

At game scale, the player should be able to distinguish rain, fire, and wood
frogs by silhouette even if the sprite is viewed without name labels.

## Final Sprite Sheet Target

The final target for frog sheets is `64x64` frames.

Reasoning:

- Current game footprint is `32x32 * scale 3 = 96px`.
- A `64x64` sheet can use `scale 1.5` to keep the same game footprint.
- `64x64` gives enough room for a bipedal frog body, readable limbs, and
  evolution-specific warrior/avatar details.
- `48x48` is acceptable for quick tests, but it is no longer the final target.
- `32x32` is still fine for placeholders, but it is not the final target.

Final frog sheet defaults:

- Frame size: `64x64`.
- Columns: `14`.
- Display scale: `1.5`.
- Anchor: bottom-center, `{ x: 0.5, y: 1 }`.
- Background: transparent.
- Style: crisp pixel-art clusters, no blur, no soft painterly edges.

The current runtime can load either SVG or PNG as long as
`SpriteSheetDefinition` points at the asset and its metadata matches the actual
file.

## Frame Slot Contract

Keep the current 14-slot layout unless a later version intentionally expands the
animation metadata.

| Frames | Animation | Current use |
| --- | --- | --- |
| 0-1 | `idle` | ActorState |
| 2-3 | `hop` | ActorState |
| 4-5 | `attack` | ActorState |
| 6-7 | `skill` | ActorState |
| 8-9 | `hit` | ActorState |
| 10-11 | `downed` | ActorState |
| 12-13 | `revive` | Reserved, not ActorState in v17 |

v17.1 MVP can validate only `idle`, `hop`, and `attack` for `base_frog`.
v17.2 can fill `skill`, `hit`, and `downed`.

Do not add `revive` to `ActorState` in v17. Use the existing `revive_pulse`
effect unless a later gameplay task explicitly changes revival state handling.

## Animation Requirements

Minimum v17 production requirements:

- `idle`: bipedal ready stance with calm breathing or tiny bob; face must stay
  readable.
- `hop`: vertical bounce that preserves bottom-center anchor and shows frog-like
  leg action.
- `attack`: forward commitment from a fighting stance; should line up with
  damage timing.
- `skill`: stronger elemental pose or charge; effect must not hide the face or
  silhouette.
- `hit`: short recoil or flash pose; must be readable in two frames.
- `downed`: exhausted recovery-wait pose; no large anchor jump.
- `revive`: reserved frame slots should show a clear rise/awake pose for future
  sheet completeness, but runtime v17 still uses the `revive_pulse` effect
  rather than an ActorState.

Long-term optional upgrade after v17:

- `idle`: 4 frames.
- `hop`: 4 frames.
- `attack`: 4 frames.
- `skill`: 6 frames.
- `hit`: 2 or 3 frames.
- `downed`: 4 frames.

Longer clips require a deliberate `SpriteSheetDefinition` update and visual QA.

## Asset Naming Rules

Do not overwrite current placeholder assets while testing final art.

Recommended files:

- `base_frog.placeholder.svg`
- `base_frog.v1.png`
- `base_frog.final.png`
- `rain_frog.v1.png`
- `fire_frog.v1.png`
- `wood_frog.v1.png`
- `leaf_dummy.placeholder.svg`
- `leaf_dummy.v1.png`

Use `.placeholder` for temporary runtime-safe art, `.v1` for candidate art, and
`.final` only after an in-game visual pass is approved.

Only approved runtime assets should be connected in `spriteDefinitions.ts`.

## Image Generation Workflow

Do not start with a full animation strip. Start with one approved seed frame.

1. Generate or draw `base_frog` seed frame first.
2. Validate it in the game footprint: about `96px` tall/wide after scale.
3. Use the approved seed frame to create full strips.
4. Generate a whole strip at once, not one frame at a time.
5. Normalize every frame to the same `64x64` frame size and bottom-center anchor.
6. Preview the strip before changing runtime mapping.

If using image generation:

- Use a transparent or removable chroma-key workflow.
- Ask for crisp pixel-art clusters, no scenery, no labels, and no poster
  composition.
- Preserve the same character, palette family, silhouette family, facing
  direction, and slot layout.
- Do not use image generation output directly in runtime until it has been
  normalized into the sheet contract.

Seed prompt template:

```text
Use case: stylized-concept
Asset type: 64x64 game sprite seed frame
Primary request: one small cute bipedal green frog hero for ProgMan, beginner form
Subject: round frog body, large readable eyes, clear feet and small hands, tiny
beginner adventurer accent
Style/medium: crisp pixel art, transparent or chroma-key background
Composition/framing: single centered character, 3/4 side-facing game sprite,
bottom-center anchor, generous padding inside a 64x64 frame
Color palette: green body, darker green shadow clusters, light highlight,
minimal accent colors
Constraints: no scenery, no text, no watermark, no soft blur, no painterly
shading, readable at 96px in game, original frog hero design
Avoid: direct imitation of existing monster-raising franchise characters,
signature silhouettes, armor layouts, masks, claws, wings, or pose language
```

Strip prompt invariant:

```text
Create one horizontal sprite strip from the approved seed character.
Use exactly 14 equal slots for 64x64 frames in this order:
idle 1-2, hop 1-2, attack 1-2, skill 1-2, hit 1-2, downed 1-2, revive 1-2.
Keep the same character, facing direction, palette, silhouette family, and
bottom-center anchor in every frame. Transparent background only. No scenery,
labels, shadows, or poster composition. Keep the design original and avoid
recognizable silhouettes from existing monster-raising franchises.
```

## Rendering And Gameplay Guardrails

Sprite replacement must not change:

- Combat rules.
- Damage timing.
- Save data.
- Evolution data.
- Tutorial logic.
- Stage or boss balance.

If attack or skill timing feels wrong after art replacement, adjust animation
metadata or feedback timing in a separate scoped task. Do not alter combat
damage logic to match art.

## Monster And Boss Plan

Monster and boss art is not part of the first v17 implementation pass.

- Keep `leaf_dummy` for current v17 work.
- Improve `leaf_dummy` only after `base_frog` final direction is approved.
- Region-specific monsters and boss-specific sprite sheets are v18 candidates.

Boss-specific art will need a later mapping change because current bosses share
the `leaf_dummy` sheet through boss metadata.

## Visual QA Checklist

Run this checklist before approving any sprite candidate:

- Sprite loads through `SpriteAnimator`.
- Fallback still works if the sheet fails to load.
- `idle`, `hop`, `attack`, `skill`, `hit`, and `downed` map to the intended
  frames.
- Direction flip works without awkward asymmetric details.
- Feet or body base do not jump because of anchor drift.
- Attack pose lines up with damage/effect feedback.
- Skill pose remains visible under rain/fire/wood effects.
- DamageText does not hide the eyes or main silhouette too often.
- Frog remains readable against the field background.
- Frog remains readable on mobile layout.
- Rain, fire, and wood evolutions are distinguishable by silhouette, not only
  color.
- Save, reload, stage clear, boss clear, evolution, and tutorial behavior remain
  unchanged.

Required technical checks for runtime-connected asset changes:

```powershell
npm.cmd run typecheck
npm.cmd run build
```

## Versioned Rollout

- v17.0: establish this document and keep current placeholders.
- v17.1: create and review `base_frog` seed frame candidates.
- v17.2: create `base_frog` `idle/hop/attack` MVP sheet and preview in game.
- v17.3: complete `base_frog` `skill/hit/downed` frames.
- v17.4: expand rain, fire, and wood frogs from the approved base style.
- v18 candidate: split monster and boss sprite sheets.
