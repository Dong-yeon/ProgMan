# Lotus Heart Spec

## v4 Direction

The lotus heart stores battle and evolution memory. Defeat is no longer the primary progression path: stage clear gives the best memory reward, while defeat only gives a small one-time fallback reward for a stage/evolution pair.

The v4 loop must preserve the v3 stage recommendation system. Recommended evolution bonuses make a stage easier, and recommended clears also grant extra lotus memory, but non-recommended clears remain valid.

## Data

`FrogCharacter.lotusHeart` contains:

- `reviveCount`: total retries through the lotus heart.
- `memoryExp`: memory experience by `FrogEvolutionId`.
- `memoryLevel`: derived memory level by `FrogEvolutionId`.
- `defeatMemoryClaimed`: one-time defeat memory keys, using `stageId:evolutionId`.
- `clearMemoryClaimed`: stage IDs that have received first-clear memory.

Old save data is normalized from the previous `evolutionMemory` and `defeatMemoryStageKeys` fields. The save version is not changed in v4.

## Memory Level

Memory level is calculated from memory experience:

- `memoryLevel = min(5, floor(memoryExp / 10))`
- `memoryBonusMultiplier = min(1.15, 1 + memoryLevel * 0.03)`

The active memory bonus is based on the current `evolutionId`. It applies to max HP, attack, and defense before stage recommendation bonuses are applied.

## Memory Rewards

Stage clear grants memory to the current evolution:

- First clear of a stage: `+10`
- Repeat clear: `+4`
- Recommended evolution clear: `+3`
- Boss stage clear: `+2`

Defeat grants memory to the current evolution:

- Defeat memory: `+1`
- The reward can be claimed only once for the same `stageId:evolutionId` pair.

Devolution grants memory to the current evolved form:

- Requires `evolutionId !== base_frog`
- Requires level 15 or higher
- Grants current evolution memory `+3`
- Sets `evolutionId` to `base_frog`
- Sets level to `10` and exp to `0`
- Resets active skills to base frog skills
- Keeps accumulated base stats; v4 is not a stat-reset prestige system.

## Battle Flow

1. When an enemy dies, the battle engine grants normal monster EXP.
2. If the killed monster is the last wave of the current stage, the battle engine records stage clear memory.
3. Stage clear emits `stage_clear` and `lotus_memory` battle events.
4. If the hero dies, the battle engine records defeat memory if the current `stageId:evolutionId` has not already claimed it.
5. Defeat creates `defeatState`; retry through the lotus heart starts from the current stage start wave.
6. React UI displays memory results from battle events and defeat state, but does not calculate combat rewards.

## UI

The battle screen shows:

- Per-evolution memory level and memory EXP.
- Current active memory bonus.
- Recent lotus memory log entries, such as `비개굴이 연꽃심 기억 +13`.
- Defeat memory gain or already-claimed messaging.
- Devolution action when the current evolved frog is level 15 or higher.

## Out Of Scope

- Lotus heart durability.
- Permanent loss or unrecoverable failure for the frog hero.
- Revival failure.
- Offline lotus memory rewards.
- Shop, equipment, or currency systems.
