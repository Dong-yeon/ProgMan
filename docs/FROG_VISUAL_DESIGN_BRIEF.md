# Frog Visual Design Brief

## Goal

`rain_frog`, `fire_frog`, `wood_frog`의 시각 디자인 방향과 샘플 제작 기준을 고정한다. 이 문서는 새 스프라이트 샘플을 만들거나 기존 SVG 스프라이트를 교체할 때의 기준 문서다.

## Source Of Truth

- Evolution ids: `rain_frog`, `fire_frog`, `wood_frog`
- Runtime assets: `src/assets/sprites/frogs/{evolutionId}.svg`
- Runtime sprite contract: `src/game/rendering/spriteDefinitions.ts`
- Combat feedback contract: `docs/COMBAT_FEEDBACK_SPEC.md`
- Current evolution contract: `docs/FROG_EVOLUTION_SPEC.md`

## Runtime Sprite Contract

All frog samples must keep the current runtime contract unless the implementation is intentionally changed in the same work.

- Sprite sheet size: `448x32`
- Frame size: `32x32`
- Columns: `14`
- Animation clips: 7 clips, 2 frames each
- Frame order:
  - `0-1`: `idle`
  - `2-3`: `hop`
  - `4-5`: `attack`
  - `6-7`: `skill`
  - `8-9`: `hit`
  - `10-11`: `dead`
  - `12-13`: `revive`
- Render scale: `3`
- Anchor: bottom center, `{ x: 0.5, y: 1 }`
- Facing: right-facing source frames; runtime mirrors left-facing movement.
- Background: transparent only.
- Pixel style: crisp, blocky, no anti-aliased painterly edges.

## Shared Character Rules

All evolved frogs must read as the same main character, not as three unrelated creatures.

- Keep the base frog silhouette family: compact body, large eyes, squat legs, readable face.
- Keep the face visible at game size, especially eyes and mouth.
- Keep the body centered around the same bottom-center anchor.
- Keep motion readable at `32x32`, not only in zoomed concept views.
- Use element motifs as small, clear accents rather than large costume changes.
- Do not add weapons, scenery, labels, UI, or background effects into the sprite sheet.
- Do not imply new gameplay not present in code. Visual differences should support current roles: rain is sustain, fire is burst attack, wood is guard and durability.

## rain_frog Brief

`rain_frog` should feel calm, resilient, and restorative. Its visual promise is controlled water, not ice, metal, or storm villain energy.

- Core role: sustain fighter with healing and stable defense.
- Skill association: `rain_splash`
- Primary colors:
  - Body: `#4aa7d8`
  - Shadow/deep accent: `#2f7ba5`
  - Water highlight: `#a2e9f0`
- Silhouette accents:
  - Small droplet crest, cheek drops, or rounded water pads.
  - Soft rounded forms, slightly buoyant posture.
  - Skill frames may add a short water halo or side splash, contained inside the `32x32` slot.
- Avoid:
  - Snowflake, ice shard, lightning, or ocean-monster motifs.
  - Overly pale colors that disappear on bright UI panels.
  - Large transparent water shapes that make the body hard to read.

Sample acceptance notes:

- The idle frame must read as a water evolution before seeing the skill frame.
- The `skill` frames must visually connect to `rain_splash` and the rain/heal feedback.
- The hit and dead frames must remain readable without looking like melted water.

## fire_frog Brief

`fire_frog` should feel fast, sharp, and energetic. It is the aggressive evolution, but it should stay heroic and playful rather than hostile.

- Core role: burst attacker with the highest attack direction.
- Skill association: `ember_hop`
- Primary colors:
  - Body: `#e65d3a`
  - Shadow/deep accent: `#af3a28`
  - Ember highlight: `#ffbd6e`
- Silhouette accents:
  - Small ember crest, cheek glow, flame-tipped back mark, or spark pads.
  - Slight forward lean in attack frames.
  - Skill frames may add a compact ember burst, contained inside the `32x32` slot.
- Avoid:
  - Demon horns, skull shapes, smoke-heavy silhouettes, or lava armor.
  - Excess red-only palettes that flatten against fire combat effects.
  - Oversized flame plumes that change the hitbox read.

Sample acceptance notes:

- The attack and skill frames must be the clearest frames in the sheet.
- The body must not become so angular that it stops reading as the same frog.
- The ember highlight must be visible against both cave and forest backgrounds.

## wood_frog Brief

`wood_frog` should feel sturdy, grounded, and protective. It is nature-rooted and defensive, not slow or sleepy.

- Core role: durable guard fighter with strong HP and defense direction.
- Skill association: `leaf_guard`
- Primary colors:
  - Body: `#7b9f45`
  - Shadow/deep accent: `#4f7630`
  - Leaf highlight: `#c9ee81`
- Silhouette accents:
  - Small leaf crest, vine markings, moss pads, or root-like feet.
  - Slightly broader posture in idle and guard-like skill frames.
  - Skill frames may add a compact leaf shield shimmer, contained inside the `32x32` slot.
- Avoid:
  - Turning the character into a tree stump or plant monster.
  - Dense leaf clusters that hide the eyes.
  - Brown-heavy palettes that merge with shadows and lose element identity.

Sample acceptance notes:

- The idle frame must read as protective and sturdy without needing an effect overlay.
- The `skill` frames must visually connect to `leaf_guard` and the guard shimmer feedback.
- The frog must still feel agile enough to hop.

## Sample Production Criteria

Use this sequence for each evolution sample.

1. Create or revise one approved seed frame.
   - Prefer the `idle` frame as the seed.
   - The seed must already contain the final silhouette, palette, face, and element motif.
2. Produce the whole strip in one pass.
   - Do not generate one animation frame at a time unless consistency loss is accepted in advance.
   - Keep the same character, facing direction, palette family, silhouette family, and outfit proportions across all frames.
3. Normalize to the runtime contract.
   - Final review image must fit the `448x32` sheet with `14` fixed `32x32` slots.
   - Use one shared scale across the strip.
   - Align every frame to bottom center.
4. Review at production scale.
   - Check at `1x` for pixel cleanliness.
   - Check at `3x` because that is the in-game render scale.
   - Check against the existing battle field backgrounds and element feedback colors.
5. Ship only after checklist approval.

## Sample Deliverables

For each evolution, a production-ready sample should include:

- One full transparent sprite sheet named `{evolutionId}.svg` or `{evolutionId}.png`.
- One enlarged preview sheet at `3x` scale for review.
- One short note listing:
  - evolution id
  - intended role read
  - palette used
  - changed silhouette accents
  - any known compromises

The current app imports SVG files. If a final sample is delivered as PNG, update the runtime import and asset expectations in the same implementation task. Otherwise, keep final assets as `448x32` SVG sheets.

## Review Checklist

A frog sample is approved only when all checks pass.

- Correct id and filename.
- Transparent background.
- `448x32` full sheet or a documented source file that can normalize to it.
- Exactly 14 frames in the expected order.
- Every frame fits inside its `32x32` slot.
- Bottom-center anchor remains stable.
- Face stays readable at `32x32`.
- Element identity is clear in the idle frame.
- Skill frame matches the evolution skill:
  - `rain_frog`: water splash and sustain read.
  - `fire_frog`: ember burst and attack read.
  - `wood_frog`: leaf guard and durability read.
- No scenery, text, UI, or unrelated props.
- No new gameplay meaning is implied.
- Preview looks stable at `3x` scale.
- The sheet still works if the runtime mirrors it horizontally.

## Rejection Triggers

Reject or revise the sample if any of these appear:

- Frame count or slot size differs from the runtime contract.
- The design no longer reads as the same main frog.
- The element motif hides the face.
- The pose drifts upward, downward, or sideways between frames.
- The sample only works as concept art and fails at game scale.
- The skill pose depends on large external effects not present in the sprite.
- The file requires source-code changes that were not planned for the sample task.

## Prompt Contract For Generated Samples

When using image generation for a sample, preserve this contract in the request:

```text
Create one transparent 2D pixel-art sprite sheet for {evolutionId}. The sheet is exactly 448x32 pixels, arranged as 14 frames in one row, each frame exactly 32x32 pixels. The character is the same frog across every frame, right-facing, bottom-center anchored, crisp pixel clusters, no anti-aliased painterly edges, no scenery, no labels, no poster layout. Frame order is idle idle, hop hop, attack attack, skill skill, hit hit, dead dead, revive revive. Preserve the same silhouette family, face, proportions, and palette family across all frames. The design should express {rain/fire/wood role} through small readable element accents while staying readable at 32x32.
```

Use the evolution-specific brief above to fill `{evolutionId}` and `{rain/fire/wood role}`.
