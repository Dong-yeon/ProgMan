import baseFrogFullStripSample from "../../assets/sprites/samples/frogs/base_frog/base_frog_full_strip_sample_v1_64x64.png";
import fireFrogSheet from "../../assets/sprites/frogs/fire_frog.svg";
import rainFrogSheet from "../../assets/sprites/frogs/rain_frog.svg";
import woodFrogSheet from "../../assets/sprites/frogs/wood_frog.svg";
import leafDummySheet from "../../assets/sprites/monsters/leaf_dummy.svg";
import type { FrogEvolutionId } from "../types/frog";
import type {
  AnimationKey,
  SpriteAnimationClip,
  SpriteSheetDefinition,
  SpriteSheetId,
} from "./spriteTypes";

function createClip(
  key: AnimationKey,
  startFrame: number,
  frameCount: number,
  loop: boolean,
  fps = 6,
): SpriteAnimationClip {
  return {
    key,
    startFrame,
    frameCount,
    fps,
    loop,
    holdLastFrame: !loop,
  };
}

const COMMON_ANIMATIONS: SpriteSheetDefinition["animations"] = {
  idle: createClip("idle", 0, 2, true, 4),
  hop: createClip("hop", 2, 2, true, 7),
  attack: createClip("attack", 4, 2, false, 10),
  skill: createClip("skill", 6, 2, false, 10),
  hit: createClip("hit", 8, 2, false, 12),
  dead: createClip("dead", 10, 2, false, 8),
  revive: createClip("revive", 12, 2, false, 8),
};

const BASE_FROG_FULL_STRIP_ANIMATIONS: SpriteSheetDefinition["animations"] = {
  idle: createClip("idle", 0, 4, true, 4),
  hop: createClip("hop", 4, 4, true, 7),
  attack: createClip("attack", 8, 4, false, 10),
  skill: createClip("skill", 12, 6, false, 10),
  hit: createClip("hit", 18, 2, false, 12),
  dead: createClip("dead", 20, 4, false, 8),
};

function createSheet(
  id: SpriteSheetId,
  imageSrc: string,
  scale: number,
  options?: Partial<
    Pick<
      SpriteSheetDefinition,
      "frameWidth" | "frameHeight" | "columns" | "rows" | "animations"
    >
  >,
): SpriteSheetDefinition {
  return {
    id,
    imageSrc,
    frameWidth: options?.frameWidth ?? 32,
    frameHeight: options?.frameHeight ?? 32,
    columns: options?.columns ?? 14,
    rows: options?.rows ?? 1,
    scale,
    anchor: { x: 0.5, y: 1 },
    animations: options?.animations ?? COMMON_ANIMATIONS,
  };
}

export const SPRITE_SHEETS: Record<SpriteSheetId, SpriteSheetDefinition> = {
  base_frog: createSheet("base_frog", baseFrogFullStripSample, 1.5, {
    frameWidth: 64,
    frameHeight: 64,
    columns: 14,
    rows: 2,
    animations: BASE_FROG_FULL_STRIP_ANIMATIONS,
  }),
  rain_frog: createSheet("rain_frog", rainFrogSheet, 3),
  fire_frog: createSheet("fire_frog", fireFrogSheet, 3),
  wood_frog: createSheet("wood_frog", woodFrogSheet, 3),
  leaf_dummy: createSheet("leaf_dummy", leafDummySheet, 2.75),
};

const FROG_EVOLUTION_SHEETS: Record<FrogEvolutionId, SpriteSheetId> = {
  base_frog: "base_frog",
  rain_frog: "rain_frog",
  fire_frog: "fire_frog",
  wood_frog: "wood_frog",
};

export function getSpriteSheet(id: SpriteSheetId): SpriteSheetDefinition | null {
  return SPRITE_SHEETS[id] ?? null;
}

export function getFrogSpriteSheet(
  evolutionId: FrogEvolutionId,
): SpriteSheetDefinition | null {
  const sheetId = FROG_EVOLUTION_SHEETS[evolutionId] ?? "base_frog";

  return getSpriteSheet(sheetId) ?? getSpriteSheet("base_frog");
}

export function getMonsterSpriteSheet(): SpriteSheetDefinition | null {
  return getSpriteSheet("leaf_dummy");
}
