import type { TutorialStepDefinition } from "../../game/tutorial/tutorialTypes";

interface CoachMessageProps {
  step: TutorialStepDefinition | null;
  onComplete: () => void;
  onDismiss: () => void;
}

export function CoachMessage({
  step,
  onComplete,
  onDismiss,
}: CoachMessageProps) {
  if (!step || step.displayType !== "coach_message") {
    return null;
  }

  return (
    <section
      className="coach-message"
      data-tutorial-target={step.targetUiKey}
      aria-label="Tutorial guidance"
    >
      <div>
        <span>Guide</span>
        <strong>{step.title}</strong>
        <p>{step.message}</p>
      </div>
      <div className="coach-actions">
        <button type="button" onClick={onComplete}>
          알겠어요
        </button>
        <button type="button" onClick={onDismiss}>
          숨기기
        </button>
      </div>
    </section>
  );
}
