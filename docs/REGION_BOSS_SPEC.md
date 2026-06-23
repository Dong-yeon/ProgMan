# ProgMan v9 Region And Boss Spec

## Summary

ProgMan v9 expands the 9-stage loop into 12 stages grouped into three regions. Each region has four stages, and the fourth stage is a boss stage. Boss fights reuse the existing single-enemy auto-battle loop, so evolution, AI, lotus memory, sprite fallback, save, and offline reward systems continue to work through the same boundaries.

## Regions

- `rain_forest`: stages 1-4, always unlocked, boss stage `stage_4_deep_rain_forest`.
- `ember_cave`: stages 5-8, unlocked after clearing `stage_4_deep_rain_forest`.
- `vine_swamp`: stages 9-12, unlocked after clearing `stage_8_molten_den`.

Region unlock state is not saved directly. It is derived from `clearedStageIds`, which is backed by lotus clear memory and save progress data.

## Boss Stages

- Boss stages use `type: "boss"`, `isBossStage: true`, `monsterCount: 1`, and `clearCondition: "kill_boss"`.
- Initial bosses are `cloud_toad`, `volcanic_lizard`, and `thornroot_golem`.
- Bosses are converted into normal monster actors with boss metadata such as `isBoss`, `bossId`, recommended evolution, and slower boss attack cooldown.
- Recommended evolution remains optional. Matching it grants the existing stage bonus and a larger lotus memory recommendation bonus.

## Rewards

- Normal first clear: `rewardGold * 1`, `rewardExp * 1`.
- Normal repeat clear: `rewardGold * 0.5`, `rewardExp * 0.5`.
- Boss first clear: boss `firstClearRewardMultiplier`, currently `3x`.
- Boss repeat clear: boss `repeatClearRewardMultiplier`, currently `1.5x`.

Stage reward calculation lives in `stageRewardLogic`; React applies the returned gold delta and displays battle log entries.

## Save And Offline Reward

Save version stays at v8's current version because region unlocks are derived from cleared stage IDs. Load validation removes unknown cleared stage IDs and corrects a saved wave if it points into a locked region.

Offline reward still never simulates clears. Its base stage is the highest cleared and unlocked stage, so locked future-region rewards cannot be claimed.
