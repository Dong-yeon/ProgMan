import type { SkillDefinition } from "../../game/data/skills";
import type { FrogCharacter, FrogEvolution, ResolvedFrogStats } from "../../game/types/frog";

interface FrogStatusPanelProps {
  frog: FrogCharacter;
  stats: ResolvedFrogStats;
  evolution: FrogEvolution;
  skills: Record<string, SkillDefinition>;
}

export function FrogStatusPanel({
  frog,
  stats,
  evolution,
  skills,
}: FrogStatusPanelProps) {
  return (
    <section className="panel frog-status-panel">
      <div className="panel-heading">
        <h2>{stats.name}</h2>
        <span>{evolution.element}</span>
      </div>
      <p>{evolution.description}</p>

      <dl className="stat-grid">
        <div>
          <dt>HP</dt>
          <dd>{stats.maxHp}</dd>
        </div>
        <div>
          <dt>공격</dt>
          <dd>{stats.attack}</dd>
        </div>
        <div>
          <dt>방어</dt>
          <dd>{stats.defense}</dd>
        </div>
        <div>
          <dt>진화</dt>
          <dd>{frog.evolutionId}</dd>
        </div>
        <div>
          <dt>기억 Lv.</dt>
          <dd>{stats.memoryLevel}</dd>
        </div>
        <div>
          <dt>기억 보너스</dt>
          <dd>+{Math.round((stats.memoryBonusMultiplier - 1) * 100)}%</dd>
        </div>
      </dl>

      <div className="skill-list">
        {stats.skillIds.map((skillId) => {
          const skill = skills[skillId];

          return (
            <div key={skillId} className="skill-row">
              <strong>{skill?.name ?? skillId}</strong>
              <span>{skill?.description ?? "확장 예정 스킬"}</span>
            </div>
          );
        })}
      </div>
    </section>
  );
}
