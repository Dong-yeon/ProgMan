import type { FrogEvolution, FrogEvolutionId } from "../../game/types/frog";

interface FrogEvolutionCardProps {
  evolution: FrogEvolution;
  onSelect: (evolutionId: FrogEvolutionId) => void;
}

export function FrogEvolutionCard({ evolution, onSelect }: FrogEvolutionCardProps) {
  return (
    <button
      className={`evolution-card evolution-${evolution.element}`}
      type="button"
      onClick={() => onSelect(evolution.id)}
    >
      <span className="evolution-name">{evolution.name}</span>
      <span className="evolution-desc">{evolution.description}</span>
      <span className="evolution-stats">
        HP x{evolution.hpMultiplier} / ATK x{evolution.attackMultiplier} / DEF x
        {evolution.defenseMultiplier}
      </span>
    </button>
  );
}
