import { EVOLUTION_CHOICES, FROG_EVOLUTIONS } from "../../game/data/frogEvolutions";
import {
  getMemoryBonusMultiplier,
  LOTUS_MEMORY_EXP_PER_LEVEL,
  normalizeLotusHeart,
} from "../../game/logic/lotusHeartLogic";
import type { FrogCharacter, FrogEvolutionId } from "../../game/types/frog";

interface LotusHeartPanelProps {
  frog: FrogCharacter;
}

function formatBonus(multiplier: number): string {
  return `+${Math.round((multiplier - 1) * 100)}%`;
}

function MemoryRow({
  evolutionId,
  frog,
  isSecondary = false,
}: {
  evolutionId: FrogEvolutionId;
  frog: FrogCharacter;
  isSecondary?: boolean;
}) {
  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);
  const evolution = FROG_EVOLUTIONS[evolutionId];
  const memoryExp = lotusHeart.memoryExp[evolutionId] ?? 0;
  const memoryLevel = lotusHeart.memoryLevel[evolutionId] ?? 0;
  const nextLevelProgress = memoryExp % LOTUS_MEMORY_EXP_PER_LEVEL;
  const isCurrent = frog.evolutionId === evolutionId;

  return (
    <div
      className={[
        "lotus-memory-row",
        `lotus-memory-${evolution.element}`,
        isCurrent ? "active" : "",
        isSecondary ? "secondary" : "",
      ].filter(Boolean).join(" ")}
    >
      <div>
        <strong>{evolution.name}</strong>
        <span>
          Lv.{memoryLevel} / EXP {memoryExp}
        </span>
      </div>
      <em>{memoryLevel >= 5 ? "MAX" : `${nextLevelProgress}/10`}</em>
    </div>
  );
}

export function LotusHeartPanel({ frog }: LotusHeartPanelProps) {
  const lotusHeart = normalizeLotusHeart(frog.lotusHeart);
  const currentMemoryLevel = lotusHeart.memoryLevel[frog.evolutionId] ?? 0;
  const currentBonusMultiplier = getMemoryBonusMultiplier(currentMemoryLevel);

  return (
    <section className="panel lotus-heart-panel" data-tutorial-key="lotus_heart_panel">
      <div className="panel-heading">
        <h2>연꽃심 기억</h2>
        <span>부활 {lotusHeart.reviveCount}</span>
      </div>

      <div className="lotus-active-bonus">
        <span>현재 기억 보너스</span>
        <strong>{formatBonus(currentBonusMultiplier)}</strong>
      </div>

      <div className="lotus-memory-list">
        {EVOLUTION_CHOICES.map((evolutionId) => (
          <MemoryRow key={evolutionId} evolutionId={evolutionId} frog={frog} />
        ))}
        <MemoryRow evolutionId="base_frog" frog={frog} isSecondary />
      </div>
    </section>
  );
}
