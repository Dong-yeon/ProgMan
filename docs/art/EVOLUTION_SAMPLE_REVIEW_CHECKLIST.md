# Evolution Sample Review Checklist

## Scope

Use this checklist to review the v18.2 `rain_frog`, `fire_frog`, and `wood_frog` sample PNGs.

The samples are review-only assets. Passing this checklist does not mean the runtime should be replaced. Runtime replacement belongs to a later review task.

## Required Files

`rain_frog`:

- `src/assets/sprites/samples/frogs/rain_frog/rain_frog_idle_sample_v1.png`
- `src/assets/sprites/samples/frogs/rain_frog/rain_frog_hop_sample_v1.png`
- `src/assets/sprites/samples/frogs/rain_frog/rain_frog_attack_sample_v1.png`

`fire_frog`:

- `src/assets/sprites/samples/frogs/fire_frog/fire_frog_idle_sample_v1.png`
- `src/assets/sprites/samples/frogs/fire_frog/fire_frog_hop_sample_v1.png`
- `src/assets/sprites/samples/frogs/fire_frog/fire_frog_attack_sample_v1.png`

`wood_frog`:

- `src/assets/sprites/samples/frogs/wood_frog/wood_frog_idle_sample_v1.png`
- `src/assets/sprites/samples/frogs/wood_frog/wood_frog_hop_sample_v1.png`
- `src/assets/sprites/samples/frogs/wood_frog/wood_frog_attack_sample_v1.png`

## Common Checks

- Each PNG exists at the expected path.
- Each PNG is exactly `64x64`.
- Each PNG has a transparent background.
- The visible character height is roughly `46-54px`.
- The foot baseline and bottom-center anchor are stable across the three poses.
- The frog reads as a two-head SD frog avatar at `64x64` and `96px`.
- The sample looks like the same character family as `base_frog`.
- `idle`, `hop`, and `attack` are distinguishable.
- The evolution color and silhouette are distinct from the other two evolutions.
- The design matches the intended region role.
- The sprite does not include large internal effects, scenery, labels, UI, or unrelated props.
- The sprite does not resemble a specific existing IP character or famous monster.
- The shape can plausibly expand into a full strip later.

## rain_frog Checks

- Reads as water, rain, and area-control themed.
- Feels lighter and more natural than `base_frog`.
- Has at least one readable water/rain decoration beyond recolor.
- `idle` feels calm and ready.
- `hop` feels light.
- `attack` suggests quick motion or compact water force without becoming an effect sprite.
- Fits a first-region focused evolution.

## fire_frog Checks

- Reads as fire, attack, and boss-pressure themed.
- Feels stronger and more battle-ready than `base_frog`.
- Has at least one readable ember/flame decoration beyond recolor.
- `idle` feels prepared to fight.
- `hop` feels fast.
- `attack` has the strongest forward-motion read of the three evolutions.
- Fits a second-region focused evolution.

## wood_frog Checks

- Reads as wood, defense, recovery, and durability themed.
- Feels stable and protective.
- Has at least one readable leaf/vine/wood decoration beyond recolor.
- `idle` feels grounded.
- `hop` remains frog-like, not heavy in a non-frog way.
- `attack` suggests body pressure, push, or compact nature force.
- Fits a third-region focused evolution.

## Hard Rejection Triggers

- Missing required file.
- Non-PNG deliverable.
- Canvas is not `64x64`.
- Background is opaque.
- Character is too small or too large to review.
- Pose baseline drifts enough that a future animation would jitter.
- The frog identity disappears.
- The asset depends on large effects instead of the character pose.
- A runtime asset or forbidden source file was changed as part of v18.2.

## v18.2.1 Delta Checks

Use these additional checks when reviewing the refined v18.2.1 samples:

- `wood_frog` has readable brown or olive detail at `64x64`.
- `wood_frog` looks wider and more stable than the first v18.2 sample, without becoming a tree monster.
- `wood_frog` communicates defense, protection, or guardian identity.
- `fire_frog` has a slightly sharper eye/attack read without oversized flame effects.
- `fire_frog` `attack` shows stronger forward impact than `idle` and `hop`.
- `rain_frog` keeps the same calm water direction.
- `rain_frog` `attack` adds only small water-drop or splash hints.
- `rain_frog` feet and legs remain clearly frog-like, not slime-like.
- No full-strip, runtime replacement, or `spriteDefinitions.ts` change was introduced.

## Verification Commands

Run these checks after producing the samples:

```powershell
npm.cmd run typecheck
npm.cmd run build
```

Also verify by script or image inspection:

- image size
- alpha channel
- expected filenames
- unchanged runtime frog assets
- unchanged `src/game/rendering/spriteDefinitions.ts`
