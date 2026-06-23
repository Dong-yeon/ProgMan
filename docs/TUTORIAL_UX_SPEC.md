# ProgMan v12 Tutorial UX Spec

## Goal
- Teach the core loop with short contextual guidance instead of blocking popups.
- Keep combat running while tutorial messages appear.
- Save completed and dismissed tutorial steps per mode.

## MVP Surfaces
- `CoachMessage`: shown below offline reward notice and above the battle layout.
- `DefeatOverlay` inline note: used for the first defeat/lotus revive explanation.
- `HelpPanel`: compact side-column panel for rereading tutorial messages.
- `SaveDebugPanel`: shows tutorial counts and exposes test toggles.

## Save Policy
- Save version is `5`.
- `normal` mode starts with tutorial enabled.
- `test` mode starts with tutorial disabled.
- Saved state stores only `completedStepIds`, `dismissedStepIds`, and `disabled`.
- Runtime active tutorial step is not saved.

## Trigger Policy
- React gathers signals from battle events and page-derived state.
- `tutorialManager` chooses one step by priority.
- Completed or dismissed steps never show again unless tutorial progress is reset.
- `recommended_evolution` is only shown after leaving `base_frog`.

## QA Checklist
- Fresh normal save shows `first_battle` once.
- Dismissing or completing a message suppresses it after refresh.
- Lv.10 shows `evolution_available`.
- Evolution mismatch shows `recommended_evolution`.
- First defeat shows inline lotus revive guidance.
- First lotus memory gain shows memory guidance.
- Boss, companion, and offline reward guidance trigger under their own conditions.
- Test mode does not show tutorial until debug toggle enables it.
- Coach messages do not overlap the battle field on desktop or mobile widths.
