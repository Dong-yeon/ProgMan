import baseFrogFullStripSample from "../../assets/sprites/samples/frogs/base_frog/base_frog_full_strip_sample_v1_64x64.png";

export type ReviewClipKey =
  | "idle"
  | "hop"
  | "attack"
  | "skill"
  | "hit"
  | "dead";

export interface ReviewClipDefinition {
  key: ReviewClipKey;
  label: string;
  startFrame: number;
  frameCount: number;
  fps: number;
  loop: boolean;
  note: string;
}

export const BASE_FROG_FULL_STRIP_REVIEW = {
  imageSrc: baseFrogFullStripSample,
  frameWidth: 64,
  frameHeight: 64,
  columns: 14,
  rows: 2,
  totalFrames: 24,
  physicalSlots: 28,
  emptySlots: [24, 25, 26, 27],
  clips: [
    {
      key: "idle",
      label: "Idle",
      startFrame: 0,
      frameCount: 4,
      fps: 4,
      loop: true,
      note: "Ready stance and breathing cadence",
    },
    {
      key: "hop",
      label: "Hop",
      startFrame: 4,
      frameCount: 4,
      fps: 7,
      loop: true,
      note: "Crouch, lift, peak, landing",
    },
    {
      key: "attack",
      label: "Attack",
      startFrame: 8,
      frameCount: 4,
      fps: 10,
      loop: false,
      note: "Basic melee strike, impact around frame 10",
    },
    {
      key: "skill",
      label: "Skill",
      startFrame: 12,
      frameCount: 6,
      fps: 10,
      loop: false,
      note: "Small hop-down impact, peak around frames 14 or 16",
    },
    {
      key: "hit",
      label: "Hit",
      startFrame: 18,
      frameCount: 2,
      fps: 12,
      loop: false,
      note: "Short recoil readable at game scale",
    },
    {
      key: "dead",
      label: "Downed",
      startFrame: 20,
      frameCount: 4,
      fps: 8,
      loop: false,
      note: "Exhausted recovery-wait pose for the lotus revive loop",
    },
  ] satisfies ReviewClipDefinition[],
} as const;

export function clampReviewFrameIndex(frameIndex: number): number {
  return Math.min(
    BASE_FROG_FULL_STRIP_REVIEW.totalFrames - 1,
    Math.max(0, Math.floor(frameIndex)),
  );
}

export function getReviewFramePosition(frameIndex: number) {
  const safeFrameIndex = clampReviewFrameIndex(frameIndex);
  const column = safeFrameIndex % BASE_FROG_FULL_STRIP_REVIEW.columns;
  const row = Math.floor(safeFrameIndex / BASE_FROG_FULL_STRIP_REVIEW.columns);

  return {
    column,
    row,
    x: column * BASE_FROG_FULL_STRIP_REVIEW.frameWidth,
    y: row * BASE_FROG_FULL_STRIP_REVIEW.frameHeight,
  };
}

export function getReviewClipFrameIndex(
  clip: ReviewClipDefinition,
  frameOffset: number,
): number {
  const safeOffset = Math.min(
    clip.frameCount - 1,
    Math.max(0, Math.floor(frameOffset)),
  );

  return clip.startFrame + safeOffset;
}
