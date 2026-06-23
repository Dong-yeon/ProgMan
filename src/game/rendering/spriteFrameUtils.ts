import type { SpriteAnimationClip, SpriteFrameRect, SpriteSheetDefinition } from "./spriteTypes";

export function getSpriteFrameIndex(
  clip: SpriteAnimationClip,
  elapsedMs: number,
): number {
  const safeFrameCount = Math.max(1, Math.floor(clip.frameCount));
  const safeFps = Math.max(1, clip.fps);
  const frameOffset = Math.floor((elapsedMs / 1000) * safeFps);

  if (clip.loop) {
    return clip.startFrame + (frameOffset % safeFrameCount);
  }

  const clampedOffset = clip.holdLastFrame
    ? Math.min(frameOffset, safeFrameCount - 1)
    : frameOffset % safeFrameCount;

  return clip.startFrame + clampedOffset;
}

export function getSpriteFrameRect(
  sheet: SpriteSheetDefinition,
  frameIndex: number,
): SpriteFrameRect {
  const safeColumns = Math.max(1, Math.floor(sheet.columns));
  const column = frameIndex % safeColumns;
  const row = Math.floor(frameIndex / safeColumns);

  return {
    x: column * sheet.frameWidth,
    y: row * sheet.frameHeight,
    width: sheet.frameWidth,
    height: sheet.frameHeight,
  };
}

export function getSpriteBackgroundPosition(rect: SpriteFrameRect): string {
  return `-${rect.x}px -${rect.y}px`;
}
