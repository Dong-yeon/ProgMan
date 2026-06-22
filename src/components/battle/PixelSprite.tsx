import type { PixelSpriteFrame } from "../../game/data/pixelSprites";

interface PixelSpriteProps {
  frame: PixelSpriteFrame;
  label: string;
}

export function PixelSprite({ frame, label }: PixelSpriteProps) {
  const columns = frame.pixels[0]?.length ?? 1;

  return (
    <div
      className="pixel-art"
      aria-label={label}
      style={{ gridTemplateColumns: `repeat(${columns}, 1fr)` }}
    >
      {frame.pixels.flatMap((row, y) =>
        Array.from(row).map((key, x) => (
          <span
            key={`${y}-${x}`}
            className="pixel-cell"
            style={{ backgroundColor: frame.palette[key] ?? "transparent" }}
          />
        )),
      )}
    </div>
  );
}
