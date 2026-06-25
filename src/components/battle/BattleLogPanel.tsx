export interface BattleLogEntry {
  id: string;
  text: string;
  tone: "lotus" | "stage" | "ai" | "companion" | "growth";
}

interface BattleLogPanelProps {
  entries: BattleLogEntry[];
}

export function BattleLogPanel({ entries }: BattleLogPanelProps) {
  return (
    <section className="panel battle-log-panel" aria-label="Recent battle log">
      <div className="panel-heading">
        <h2>전투 로그</h2>
        <span>최근 기억</span>
      </div>

      {entries.length > 0 ? (
        <ol className="battle-log-list">
          {entries.map((entry, index) => (
            <li key={`${entry.id}-${index}`} className={`battle-log-entry ${entry.tone}`}>
              {entry.text}
            </li>
          ))}
        </ol>
      ) : (
        <p>스테이지 클리어, 연꽃심 기억, AI 스킬 선택이 여기에 기록됩니다.</p>
      )}
    </section>
  );
}
