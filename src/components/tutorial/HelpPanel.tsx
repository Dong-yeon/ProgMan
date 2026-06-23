import { TUTORIAL_STEP_DEFINITIONS } from "../../game/tutorial/tutorialDefinitions";
import type { TutorialSaveData, TutorialStepId } from "../../game/tutorial/tutorialTypes";

interface HelpPanelProps {
  tutorial: TutorialSaveData;
  activeStepId: TutorialStepId | null;
  onReset: () => void;
}

function getSeenLabel(tutorial: TutorialSaveData, stepId: TutorialStepId): string {
  if (tutorial.completedStepIds.includes(stepId)) {
    return "확인함";
  }

  if (tutorial.dismissedStepIds.includes(stepId)) {
    return "숨김";
  }

  return "미확인";
}

export function HelpPanel({ tutorial, activeStepId, onReset }: HelpPanelProps) {
  const seenCount = new Set([
    ...tutorial.completedStepIds,
    ...tutorial.dismissedStepIds,
  ]).size;

  return (
    <section className="panel help-panel" aria-label="Tutorial help panel">
      <div className="panel-heading">
        <h2>도움말</h2>
        <span>{tutorial.disabled ? "꺼짐" : `${seenCount}/${TUTORIAL_STEP_DEFINITIONS.length}`}</span>
      </div>

      <details>
        <summary>본 안내 다시 보기</summary>
        <div className="help-list">
          {TUTORIAL_STEP_DEFINITIONS.map((step) => (
            <article
              key={step.id}
              className={activeStepId === step.id ? "help-item active" : "help-item"}
            >
              <div>
                <strong>{step.title}</strong>
                <span>{getSeenLabel(tutorial, step.id)}</span>
              </div>
              <p>{step.message}</p>
            </article>
          ))}
        </div>
      </details>

      <button className="help-reset-button" type="button" onClick={onReset}>
        안내 기록 초기화
      </button>
    </section>
  );
}
