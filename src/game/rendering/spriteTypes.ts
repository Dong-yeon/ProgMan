export type SpriteSheetId =
  | "base_frog"
  | "rain_frog"
  | "fire_frog"
  | "wood_frog"
  | "leaf_dummy";

export type AnimationKey =
  | "idle"
  | "hop"
  | "attack"
  | "skill"
  | "hit"
  | "dead"
  | "revive";

export interface SpriteAnchor {
  x: number;
  y: number;
}

export interface SpriteFrameRect {
  x: number;
  y: number;
  width: number;
  height: number;
}

export interface SpriteAnimationClip {
  key: AnimationKey;
  startFrame: number;
  frameCount: number;
  fps: number;
  loop: boolean;
  holdLastFrame: boolean;
  offsetX?: number;
  offsetY?: number;
}

export interface SpriteSheetDefinition {
  id: SpriteSheetId;
  imageSrc: string;
  frameWidth: number;
  frameHeight: number;
  columns: number;
  rows: number;
  scale: number;
  anchor: SpriteAnchor;
  animations: Partial<Record<AnimationKey, SpriteAnimationClip>>;
}
