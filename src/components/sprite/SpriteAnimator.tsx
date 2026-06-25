import { useEffect, useMemo, useState, type ReactNode } from "react";
import type { ActorDirection } from "../../game/types/actor";
import { getAnimationClip } from "../../game/rendering/animationStateMap";
import {
  getSpriteBackgroundPosition,
  getSpriteFrameIndex,
  getSpriteFrameRect,
} from "../../game/rendering/spriteFrameUtils";
import type {
  AnimationKey,
  SpriteSheetDefinition,
} from "../../game/rendering/spriteTypes";
import { SpriteFallback } from "./SpriteFallback";

interface SpriteAnimatorProps {
  sheet: SpriteSheetDefinition | null;
  animationKey: AnimationKey;
  direction?: ActorDirection;
  label: string;
  fallback: ReactNode;
}

function getClipDurationMs(sheet: SpriteSheetDefinition, animationKey: AnimationKey): number {
  const clip = getAnimationClip(sheet, animationKey);

  if (!clip) {
    return 0;
  }

  return (Math.max(1, clip.frameCount) / Math.max(1, clip.fps)) * 1000;
}

export function SpriteAnimator({
  sheet,
  animationKey,
  direction = "right",
  label,
  fallback,
}: SpriteAnimatorProps) {
  const [imageReady, setImageReady] = useState(false);
  const [imageFailed, setImageFailed] = useState(false);
  const [elapsedMs, setElapsedMs] = useState(0);

  useEffect(() => {
    if (!sheet) {
      setImageReady(false);
      setImageFailed(false);
      return;
    }

    let cancelled = false;
    const image = new Image();

    setImageReady(false);
    setImageFailed(false);
    image.onload = () => {
      if (!cancelled) {
        setImageReady(true);
      }
    };
    image.onerror = () => {
      if (!cancelled) {
        setImageFailed(true);
      }
    };
    image.src = sheet.imageSrc;

    return () => {
      cancelled = true;
    };
  }, [sheet]);

  useEffect(() => {
    if (!sheet) {
      return undefined;
    }

    const clip = getAnimationClip(sheet, animationKey);

    if (!clip) {
      setElapsedMs(0);
      return undefined;
    }

    let animationFrameId = 0;
    const startedAt = performance.now();
    const durationMs = getClipDurationMs(sheet, animationKey);

    const tick = (now: number) => {
      const nextElapsedMs = Math.max(0, now - startedAt);

      setElapsedMs(nextElapsedMs);

      if (clip.loop || nextElapsedMs < durationMs) {
        animationFrameId = window.requestAnimationFrame(tick);
      }
    };

    animationFrameId = window.requestAnimationFrame(tick);

    return () => {
      window.cancelAnimationFrame(animationFrameId);
    };
  }, [animationKey, sheet]);

  const frameStyle = useMemo(() => {
    if (!sheet) {
      return null;
    }

    const clip = getAnimationClip(sheet, animationKey);

    if (!clip) {
      return null;
    }

    const frameIndex = getSpriteFrameIndex(clip, elapsedMs);
    const rect = getSpriteFrameRect(sheet, frameIndex);

    return {
      width: `${rect.width}px`,
      height: `${rect.height}px`,
      backgroundImage: `url("${sheet.imageSrc}")`,
      backgroundPosition: getSpriteBackgroundPosition(rect),
      backgroundSize: `${sheet.frameWidth * sheet.columns}px ${
        sheet.frameHeight * sheet.rows
      }px`,
      transform: `scaleX(${direction === "left" ? -1 : 1})`,
    };
  }, [animationKey, direction, elapsedMs, sheet]);

  if (!sheet || imageFailed || !imageReady || !frameStyle) {
    return <SpriteFallback>{fallback}</SpriteFallback>;
  }

  return (
    <div
      className="sprite-animator"
      aria-label={label}
      style={{
        width: `${sheet.frameWidth}px`,
        height: `${sheet.frameHeight}px`,
        transform: `scale(${sheet.scale})`,
        transformOrigin: `${sheet.anchor.x * 100}% ${sheet.anchor.y * 100}%`,
      }}
    >
      <div className="sprite-frame" style={frameStyle} />
    </div>
  );
}
