# ProgMan v17.2 Art Sample Review Checklist

## Scope

- Target: `base_frog`
- Samples: `idle`, `hop`, `attack`
- Canvas: `64x64` PNG
- Preview scale: original `64px` and game-scale `96px`
- Runtime replacement: not included in v17.2

## Sample Asset Location

Review-only samples live under:

```text
src/assets/sprites/samples/frogs/base_frog/
```

Files:

```text
base_frog_idle_sample_v1.png
base_frog_hop_sample_v1.png
base_frog_attack_sample_v1.png
```

These files must not replace `src/assets/sprites/frogs/base_frog.svg` until a later approved runtime swap task.

## Review Criteria

- The character reads as a frog inside a `64x64` canvas.
- The character reads as a bipedal avatar, not a realistic frog.
- `idle`, `hop`, and `attack` poses are clearly distinguishable.
- Feet and bottom-center anchor feel stable across the three poses.
- The sprite remains readable when displayed at `96px`.
- Pixel edges stay crisp with `image-rendering: pixelated`.
- The silhouette works on light, dark, and current battle-style backgrounds.
- The face and body remain visible with damage text overlap.
- The design still feels like a beginner `base_frog`, not an evolved form.
- The design does not resemble a specific existing IP character.

## Pass / Revise / Reject

Pass:

- All three poses are readable at both `64px` and `96px`.
- Baseline drift is not noticeable.
- The design can become the seed for a full `base_frog` sheet.

Revise:

- One pose is unclear, but the base design is usable.
- The silhouette works, but baseline, contrast, or pose spacing needs cleanup.
- The sample needs fewer colors or larger pixel clusters.

Reject:

- The character does not read as a frog.
- The pose set cannot support animation expansion.
- The design looks too evolved, too armored, too human, or too close to an existing IP.

## v17.2 Guardrails

- Do not edit battle, save, growth, stage, reward, or balance logic.
- Do not change `spriteDefinitions.ts` runtime sheet mapping.
- Do not overwrite existing SVG sprite sheets.
- Keep all new assets in the sample/review path.
- Treat `revive` as a feedback effect, not a required sprite state for this pass.

## Next Step After Approval

If the samples pass review, v17.3 can create a full `base_frog` animation strip plan using the approved pose language:

- `idle`
- `hop`
- `attack`
- `skill`
- `hit`
- `downed`

Runtime replacement should remain a separate task after the full sheet is verified.
