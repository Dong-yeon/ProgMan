import { useEffect, useMemo, useState, type CSSProperties } from "react";
import baseFrogAttackSample from "../../assets/sprites/samples/frogs/base_frog/base_frog_attack_sample_v1.png";
import baseFrogHopSample from "../../assets/sprites/samples/frogs/base_frog/base_frog_hop_sample_v1.png";
import baseFrogIdleSample from "../../assets/sprites/samples/frogs/base_frog/base_frog_idle_sample_v1.png";
import {
  BASE_FROG_FULL_STRIP_REVIEW,
  clampReviewFrameIndex,
  getReviewClipFrameIndex,
  getReviewFramePosition,
  type ReviewClipDefinition,
  type ReviewClipKey,
} from "./artReviewSpriteConfig";

type PreviewBackground = "light" | "dark" | "battle";

interface ArtReviewSample {
  id: string;
  label: string;
  imageSrc: string;
  note: string;
  stripFrameIndex: number;
}

const REVIEW_SAMPLES: ArtReviewSample[] = [
  {
    id: "idle",
    label: "Idle",
    imageSrc: baseFrogIdleSample,
    note: "Standing read, beginner hero silhouette",
    stripFrameIndex: 0,
  },
  {
    id: "hop",
    label: "Hop",
    imageSrc: baseFrogHopSample,
    note: "Airborne pose and two-legged readability",
    stripFrameIndex: 5,
  },
  {
    id: "attack",
    label: "Attack",
    imageSrc: baseFrogAttackSample,
    note: "Simple melee action, not a skill cast",
    stripFrameIndex: 9,
  },
];

const BACKGROUND_OPTIONS: Array<{
  id: PreviewBackground;
  label: string;
}> = [
  { id: "light", label: "Light" },
  { id: "dark", label: "Dark" },
  { id: "battle", label: "Battle" },
];

const REVIEW_CHECKLIST_SUMMARY = [
  "Same character across every frame",
  "Stable bottom-center anchor",
  "Readable at 96px",
  "Clear attack impact frame",
  "Clear skill peak frame",
  "Downed state fits revive loop",
  "14 columns / 2 rows order",
];

function getBackgroundButtonClassName(
  background: PreviewBackground,
  selectedBackground: PreviewBackground,
): string {
  return background === selectedBackground ? "active" : "";
}

function getClipByKey(clipKey: ReviewClipKey): ReviewClipDefinition {
  return (
    BASE_FROG_FULL_STRIP_REVIEW.clips.find((clip) => clip.key === clipKey) ??
    BASE_FROG_FULL_STRIP_REVIEW.clips[0]
  );
}

function getFrameSpriteStyle(
  frameIndex: number,
  scale: number,
  isFlipped: boolean,
): CSSProperties {
  const position = getReviewFramePosition(frameIndex);

  return {
    width: `${BASE_FROG_FULL_STRIP_REVIEW.frameWidth}px`,
    height: `${BASE_FROG_FULL_STRIP_REVIEW.frameHeight}px`,
    backgroundImage: `url("${BASE_FROG_FULL_STRIP_REVIEW.imageSrc}")`,
    backgroundPosition: `-${position.x}px -${position.y}px`,
    backgroundSize: `${
      BASE_FROG_FULL_STRIP_REVIEW.frameWidth *
      BASE_FROG_FULL_STRIP_REVIEW.columns
    }px ${
      BASE_FROG_FULL_STRIP_REVIEW.frameHeight *
      BASE_FROG_FULL_STRIP_REVIEW.rows
    }px`,
    transform: `scale(${scale})${isFlipped ? " scaleX(-1)" : ""}`,
  };
}

interface FullStripFramePreviewProps {
  background: PreviewBackground;
  frameIndex: number;
  isFlipped: boolean;
  label: string;
  showBaseline: boolean;
  showDamageProbe?: boolean;
  size: 64 | 96;
}

function FullStripFramePreview({
  background,
  frameIndex,
  isFlipped,
  label,
  showBaseline,
  showDamageProbe = false,
  size,
}: FullStripFramePreviewProps) {
  const scale = size / BASE_FROG_FULL_STRIP_REVIEW.frameWidth;

  return (
    <div
      className={`art-sprite-stage art-sprite-stage-${background} art-sprite-stage-${size}`}
    >
      {showBaseline ? <span className="art-baseline" /> : null}
      <div
        aria-label={label}
        className="art-strip-frame-sprite"
        style={getFrameSpriteStyle(frameIndex, scale, isFlipped)}
      />
      {showDamageProbe ? <em className="art-damage-probe">-128</em> : null}
    </div>
  );
}

export function ArtReviewPanel() {
  const [background, setBackground] = useState<PreviewBackground>("battle");
  const [isFlipped, setIsFlipped] = useState(false);
  const [showBaseline, setShowBaseline] = useState(true);
  const [selectedFrameIndex, setSelectedFrameIndex] = useState(0);
  const [selectedClipKey, setSelectedClipKey] = useState<ReviewClipKey>("idle");
  const [clipFrameOffset, setClipFrameOffset] = useState(0);
  const [isPlaying, setIsPlaying] = useState(true);
  const [loopPreview, setLoopPreview] = useState(false);
  const [playbackFps, setPlaybackFps] = useState(
    getClipByKey("idle").fps,
  );

  const selectedClip = useMemo(
    () => getClipByKey(selectedClipKey),
    [selectedClipKey],
  );
  const clipFrameIndex = getReviewClipFrameIndex(selectedClip, clipFrameOffset);
  const selectedFramePosition = getReviewFramePosition(selectedFrameIndex);

  useEffect(() => {
    setClipFrameOffset(0);
    setPlaybackFps(selectedClip.fps);
  }, [selectedClip]);

  useEffect(() => {
    if (!isPlaying) {
      return undefined;
    }

    const intervalMs = 1000 / Math.max(1, playbackFps);
    const intervalId = window.setInterval(() => {
      setClipFrameOffset((current) => {
        const next = current + 1;

        if (next < selectedClip.frameCount) {
          return next;
        }

        if (selectedClip.loop || loopPreview) {
          return 0;
        }

        setIsPlaying(false);
        return selectedClip.frameCount - 1;
      });
    }, intervalMs);

    return () => {
      window.clearInterval(intervalId);
    };
  }, [isPlaying, loopPreview, playbackFps, selectedClip]);

  const handleFrameIndexChange = (frameIndex: number) => {
    setSelectedFrameIndex(clampReviewFrameIndex(frameIndex));
  };

  const handleClipSelect = (clipKey: ReviewClipKey) => {
    setSelectedClipKey(clipKey);
    setIsPlaying(true);
  };

  const handleReplayClip = () => {
    setClipFrameOffset(0);
    setIsPlaying(true);
  };

  return (
    <section className="panel art-review-panel" aria-label="Base frog art review">
      <div className="panel-heading">
        <h2>Art Review</h2>
        <span>base_frog 64x64</span>
      </div>

      <div className="art-review-controls" aria-label="Sprite preview controls">
        <div className="art-background-toggle" aria-label="Preview background">
          {BACKGROUND_OPTIONS.map((option) => (
            <button
              key={option.id}
              type="button"
              className={getBackgroundButtonClassName(option.id, background)}
              onClick={() => setBackground(option.id)}
            >
              {option.label}
            </button>
          ))}
        </div>
        <button
          type="button"
          className={isFlipped ? "active" : ""}
          onClick={() => setIsFlipped((current) => !current)}
        >
          Flip
        </button>
        <button
          type="button"
          className={showBaseline ? "active" : ""}
          onClick={() => setShowBaseline((current) => !current)}
        >
          Baseline
        </button>
      </div>

      <div className="art-review-grid">
        {REVIEW_SAMPLES.map((sample) => (
          <article key={sample.id} className="art-review-card">
            <div className="art-review-card-heading">
              <strong>{sample.label}</strong>
              <span>{sample.note}</span>
            </div>
            <div className="art-review-scale-row">
              <div>
                <span>64px</span>
                <div
                  className={`art-sprite-stage art-sprite-stage-${background} art-sprite-stage-64`}
                >
                  {showBaseline ? <span className="art-baseline" /> : null}
                  <img
                    src={sample.imageSrc}
                    alt={`base_frog ${sample.label.toLowerCase()} 64px preview`}
                    className={isFlipped ? "flipped" : undefined}
                    width="64"
                    height="64"
                  />
                </div>
              </div>
              <div>
                <span>96px</span>
                <div
                  className={`art-sprite-stage art-sprite-stage-${background} art-sprite-stage-96`}
                >
                  {showBaseline ? <span className="art-baseline" /> : null}
                  <img
                    src={sample.imageSrc}
                    alt={`base_frog ${sample.label.toLowerCase()} 96px game-scale preview`}
                    className={isFlipped ? "flipped" : undefined}
                    width="96"
                    height="96"
                  />
                  <em className="art-damage-probe">-128</em>
                </div>
              </div>
            </div>
            <div className="art-sample-comparison">
              <span>Strip frame {sample.stripFrameIndex}</span>
              <FullStripFramePreview
                background={background}
                frameIndex={sample.stripFrameIndex}
                isFlipped={isFlipped}
                label={`Full strip ${sample.label} comparison frame`}
                showBaseline={showBaseline}
                size={64}
              />
            </div>
          </article>
        ))}
      </div>

      <article className="art-review-card art-full-strip-card">
        <div className="art-review-card-heading">
          <strong>Full Strip Overview</strong>
          <span>
            14 columns / 2 rows / 24 populated frames / empty slots 24-27
          </span>
        </div>
        <div className="art-strip-overview">
          <img
            src={BASE_FROG_FULL_STRIP_REVIEW.imageSrc}
            alt="base_frog full strip sample"
            width={
              BASE_FROG_FULL_STRIP_REVIEW.frameWidth *
              BASE_FROG_FULL_STRIP_REVIEW.columns
            }
            height={
              BASE_FROG_FULL_STRIP_REVIEW.frameHeight *
              BASE_FROG_FULL_STRIP_REVIEW.rows
            }
          />
        </div>
        <div className="art-strip-meta-grid">
          <div>
            <span>Frame</span>
            <strong>64x64</strong>
          </div>
          <div>
            <span>Sheet</span>
            <strong>896x128</strong>
          </div>
          <div>
            <span>Slots</span>
            <strong>{BASE_FROG_FULL_STRIP_REVIEW.physicalSlots}</strong>
          </div>
          <div>
            <span>Used</span>
            <strong>{BASE_FROG_FULL_STRIP_REVIEW.totalFrames}</strong>
          </div>
        </div>
      </article>

      <article className="art-review-card">
        <div className="art-review-card-heading">
          <strong>Single Frame Preview</strong>
          <span>
            Frame {selectedFrameIndex} / col {selectedFramePosition.column} / row{" "}
            {selectedFramePosition.row}
          </span>
        </div>
        <div className="art-frame-controls">
          <button
            type="button"
            onClick={() => handleFrameIndexChange(selectedFrameIndex - 1)}
          >
            Prev
          </button>
          <input
            aria-label="Full strip frame index"
            max={BASE_FROG_FULL_STRIP_REVIEW.totalFrames - 1}
            min="0"
            onChange={(event) => handleFrameIndexChange(Number(event.target.value))}
            step="1"
            type="range"
            value={selectedFrameIndex}
          />
          <button
            type="button"
            onClick={() => handleFrameIndexChange(selectedFrameIndex + 1)}
          >
            Next
          </button>
        </div>
        <div className="art-review-scale-row">
          <div>
            <span>64px</span>
            <FullStripFramePreview
              background={background}
              frameIndex={selectedFrameIndex}
              isFlipped={isFlipped}
              label={`Full strip frame ${selectedFrameIndex} at 64px`}
              showBaseline={showBaseline}
              size={64}
            />
          </div>
          <div>
            <span>96px</span>
            <FullStripFramePreview
              background={background}
              frameIndex={selectedFrameIndex}
              isFlipped={isFlipped}
              label={`Full strip frame ${selectedFrameIndex} at 96px`}
              showBaseline={showBaseline}
              showDamageProbe
              size={96}
            />
          </div>
        </div>
      </article>

      <article className="art-review-card">
        <div className="art-review-card-heading">
          <strong>Clip Playback</strong>
          <span>
            {selectedClip.label} frames {selectedClip.startFrame}-
            {selectedClip.startFrame + selectedClip.frameCount - 1} /{" "}
            {selectedClip.loop ? "loop" : "non-loop"}
          </span>
        </div>
        <div className="art-clip-selector" aria-label="Clip selection">
          {BASE_FROG_FULL_STRIP_REVIEW.clips.map((clip) => (
            <button
              key={clip.key}
              type="button"
              className={clip.key === selectedClipKey ? "active" : ""}
              onClick={() => handleClipSelect(clip.key)}
            >
              {clip.label}
            </button>
          ))}
        </div>
        <div className="art-playback-controls">
          <button
            type="button"
            className={isPlaying ? "active" : ""}
            onClick={() => setIsPlaying((current) => !current)}
          >
            {isPlaying ? "Pause" : "Play"}
          </button>
          <button type="button" onClick={handleReplayClip}>
            Replay
          </button>
          <button
            type="button"
            className={loopPreview ? "active" : ""}
            onClick={() => setLoopPreview((current) => !current)}
          >
            Loop preview
          </button>
          <label>
            FPS
            <input
              max="16"
              min="1"
              onChange={(event) => setPlaybackFps(Number(event.target.value))}
              type="number"
              value={playbackFps}
            />
          </label>
        </div>
        <p className="art-clip-note">
          Frame {clipFrameIndex} / offset {clipFrameOffset + 1} of{" "}
          {selectedClip.frameCount}. {selectedClip.note}
        </p>
        <div className="art-review-scale-row">
          <div>
            <span>64px</span>
            <FullStripFramePreview
              background={background}
              frameIndex={clipFrameIndex}
              isFlipped={isFlipped}
              label={`${selectedClip.label} playback at 64px`}
              showBaseline={showBaseline}
              size={64}
            />
          </div>
          <div>
            <span>96px</span>
            <FullStripFramePreview
              background={background}
              frameIndex={clipFrameIndex}
              isFlipped={isFlipped}
              label={`${selectedClip.label} playback at 96px`}
              showBaseline={showBaseline}
              showDamageProbe
              size={96}
            />
          </div>
        </div>
      </article>

      <article className="art-review-card">
        <div className="art-review-card-heading">
          <strong>Checklist Summary</strong>
          <span>Use this before any runtime swap discussion.</span>
        </div>
        <ul className="art-checklist-summary">
          {REVIEW_CHECKLIST_SUMMARY.map((item) => (
            <li key={item}>{item}</li>
          ))}
        </ul>
      </article>

      <p className="art-review-footnote">
        base_frog는 현재 64x64 full strip 런타임 시트를 사용 중입니다.
        다른 진화체는 아직 기존 런타임/placeholder 매핑을 유지합니다.
      </p>
    </section>
  );
}
