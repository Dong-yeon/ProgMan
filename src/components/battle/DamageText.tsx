import type { DamageTextModel } from "./ProgManBattlePage";

interface DamageTextProps {
  text: DamageTextModel;
}

export function DamageText({ text }: DamageTextProps) {
  const progress = text.ageMs / 900;

  return (
    <div
      className={`damage-text damage-text-${text.kind}`}
      style={{
        left: `${text.x}px`,
        top: `${text.y - 78 - progress * 34}px`,
        opacity: Math.max(0, 1 - progress),
      }}
    >
      {text.kind === "heal" ? "+" : "-"}
      {text.amount}
    </div>
  );
}
