# Frog Evolution Art Direction

## Scope

This document defines the v18.2 review-sample art direction for `rain_frog`, `fire_frog`, and `wood_frog`.

The v18.2 samples are review assets only. They do not replace runtime frog assets, do not update `spriteDefinitions.ts`, and do not change battle logic, save data, balance, AI, or tutorial logic.

## Review Asset Paths

Samples live under:

- `src/assets/sprites/samples/frogs/rain_frog/`
- `src/assets/sprites/samples/frogs/fire_frog/`
- `src/assets/sprites/samples/frogs/wood_frog/`

Required v18.2 sample files:

- `rain_frog_idle_sample_v1.png`
- `rain_frog_hop_sample_v1.png`
- `rain_frog_attack_sample_v1.png`
- `fire_frog_idle_sample_v1.png`
- `fire_frog_hop_sample_v1.png`
- `fire_frog_attack_sample_v1.png`
- `wood_frog_idle_sample_v1.png`
- `wood_frog_hop_sample_v1.png`
- `wood_frog_attack_sample_v1.png`

## Sample Format

- Canvas: `64x64`
- Format: transparent PNG
- Poses: `idle`, `hop`, `attack`
- Character visible height target: `46-54px`
- Anchor target: stable bottom-center foot baseline
- Review scale: readable at native `64x64` and at `96px`
- Style: crisp 2D pixel-avatar sprite, not vector-only, painterly, or over-antialiased

The current checkout still uses separate runtime frog SVG sheets. These samples are intentionally stored outside the runtime asset path so they can be reviewed before any later runtime replacement decision.

## Shared Lineage From base_frog

All evolved samples should look like the same main frog evolved into different roles.

- Keep the compact frog body, large readable eyes, short legs, and friendly SD-avatar proportions.
- Keep the foot baseline stable so the frog does not jump around when poses are compared.
- Use silhouette and accessory changes to communicate evolution, not only body recolors.
- Keep decoration simple enough to read at `96px`.
- Avoid weapons, scenery, labels, full-screen effects, and props that imply new gameplay.
- Avoid designs that resemble a specific existing IP character or famous monster.

## rain_frog

Role:

- First-region focused evolution.
- Multi-target, area, water, and rain identity.
- Calm and natural rather than aggressive.

Palette:

- Main body: blue and sky-blue family.
- Accent: aqua or pale cyan water highlights.
- Shadow: deeper blue for feet and underside pixels.

Silhouette and decoration:

- Softer and lighter than `base_frog`.
- Small water-drop crest, rain-pad marks, wave-like body marks, or a small raincoat-like motif are allowed.
- Keep water details attached to the character body; do not add large water effects inside the sprite.

Pose direction:

- `idle`: calm ready stance.
- `hop`: light and natural jump.
- `attack`: quick body movement or compact water-splash suggestion, without excessive effects.

Avoid:

- Mere blue recolor with no silhouette or decoration change.
- Long robes or shapes that hide the frog silhouette.
- Large water effects that fill the whole sprite.

## fire_frog

Role:

- Second-region focused evolution.
- Single-target burst, boss attack, and aggressive combat identity.
- Sharp and confident while still heroic.

Palette:

- Main body: red, orange, and ember family.
- Accent: warm yellow-orange flame highlights.
- Shadow: deep red-brown for feet and underside pixels.

Silhouette and decoration:

- Sharper and more battle-ready than `base_frog`.
- Small flame crest, ember ankle marks, sharp short mantle edge, or smoke-like markings are allowed.
- Keep flame motifs compact and attached to the frog.

Pose direction:

- `idle`: battle-ready stance with gathered energy.
- `hop`: light, fast forward jump.
- `attack`: strong forward strike with a slightly stretched body pose.

Avoid:

- Villain, demon, or monster-heavy styling.
- Excessive armor.
- Similarity to famous fire-type monster designs.
- Large fire effects inside the sprite.

## wood_frog

Role:

- Third-region focused evolution.
- Survival, defense, recovery, and durability identity.
- Stable and protective, not sleepy or slow.

Palette:

- Main body: green and olive family.
- Accent: leaf green and light beige highlights.
- Shadow: deep forest green for feet and underside pixels.

Silhouette and decoration:

- Broader and more grounded than `base_frog`, while still clearly frog-shaped.
- Small leaf crest, vine line, bark-like body mark, small shield-like shape, or head leaf decoration are allowed.
- Decorations must not cover the face.

Pose direction:

- `idle`: low, stable guard stance.
- `hop`: weighty but still frog-like jump.
- `attack`: body slam, push, or compact vine/leaf strike.

Avoid:

- Turning the frog into a tree monster.
- Dense details that become muddy at `96px`.
- Losing the agile frog identity.

## v18.2.1 Sample Refinement Notes

v18.2.1 keeps the same nine `idle`, `hop`, and `attack` PNG samples and improves readability inside the existing `64x64` review format.

- `wood_frog`: add stronger brown and olive points, make leaf/vine/bark marks readable at `64x64`, widen the stance slightly, and push the guardian/defender read.
- `fire_frog`: strengthen the eye angle and attack pose by only a few pixels, and improve forward hit impact while keeping flame decoration compact.
- `rain_frog`: preserve the current calm water direction, add small water-drop hints to `attack`, and keep feet/legs clearly frog-like so the form does not read as slime.

These refinements remain sample-only. They do not imply full strip production or runtime replacement.

## v18.2 Out Of Scope

- Full animation strips.
- `skill`, `hit`, `dead`, or `revive` frames.
- Monster or boss art.
- Runtime asset replacement.
- `spriteDefinitions.ts` changes.
- Battle, save, balance, AI, or tutorial logic changes.
