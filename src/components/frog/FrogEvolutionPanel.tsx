import type { FrogEvolution, FrogEvolutionId } from "../../game/types/frog";
import { FrogEvolutionCard } from "./FrogEvolutionCard";

interface FrogEvolutionPanelProps {
  choices: FrogEvolution[];
  onSelect: (evolutionId: FrogEvolutionId) => void;
}

export function FrogEvolutionPanel({ choices, onSelect }: FrogEvolutionPanelProps) {
  return (
    <section className="panel evolution-panel" data-tutorial-key="evolution_panel">
      <div className="panel-heading">
        <h2>진화 선택</h2>
        <span>Lv.10</span>
      </div>
      <div className="evolution-grid">
        {choices.map((evolution) => (
          <FrogEvolutionCard
            key={evolution.id}
            evolution={evolution}
            onSelect={onSelect}
          />
        ))}
      </div>
    </section>
  );
}
