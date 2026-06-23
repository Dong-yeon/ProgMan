import type { TutorialStepDefinition, TutorialStepId } from "./tutorialTypes";

export const TUTORIAL_STEP_DEFINITIONS: TutorialStepDefinition[] = [
  {
    id: "first_battle",
    title: "전투 시작",
    message: "개굴이는 자동으로 다가가 공격합니다. HP와 몬스터 HP를 보며 전투 흐름을 확인하세요.",
    displayType: "coach_message",
    targetUiKey: "battle_hud",
    priority: 20,
    once: true,
  },
  {
    id: "first_level_up",
    title: "성장",
    message: "전투 보상으로 경험치를 얻고 레벨이 오릅니다. 레벨업할수록 기본 능력치가 좋아져요.",
    displayType: "coach_message",
    targetUiKey: "battle_hud",
    priority: 35,
    once: true,
  },
  {
    id: "evolution_available",
    title: "진화 가능",
    message: "Lv.10이 되었습니다. 비개굴이, 불개굴이, 나무개굴이 중 하나로 진화할 수 있어요.",
    displayType: "coach_message",
    targetUiKey: "evolution_panel",
    priority: 90,
    once: true,
  },
  {
    id: "first_evolution",
    title: "진화 완료",
    message: "진화는 고정 선택이 아닙니다. 나중에 퇴화하고 다른 진화로 다시 성장할 수 있어요.",
    displayType: "coach_message",
    targetUiKey: "evolution_panel",
    priority: 65,
    once: true,
  },
  {
    id: "recommended_evolution",
    title: "추천 진화",
    message: "추천 진화는 필수는 아니지만 이 스테이지를 더 수월하게 만듭니다.",
    displayType: "coach_message",
    targetUiKey: "stage_recommendation",
    priority: 70,
    once: true,
  },
  {
    id: "first_defeat",
    title: "연꽃심 부활",
    message: "쓰러져도 연꽃심이 다시 깨웁니다. 패배 기억은 조금 남고, 클리어 보상이 더 큽니다.",
    displayType: "inline_overlay_note",
    targetUiKey: "defeat_overlay",
    priority: 100,
    once: true,
  },
  {
    id: "lotus_heart_memory",
    title: "연꽃심 기억",
    message: "연꽃심 기억은 해당 진화로 다시 싸울 때 능력치 보너스로 돌아옵니다.",
    displayType: "coach_message",
    targetUiKey: "lotus_heart_panel",
    priority: 60,
    once: true,
  },
  {
    id: "first_devolution",
    title: "퇴화와 재진화",
    message: "퇴화하면 현재 진화의 기억이 연꽃심에 남습니다. 이후 다른 진화로 다시 갈 수 있어요.",
    displayType: "coach_message",
    targetUiKey: "evolution_panel",
    priority: 45,
    once: true,
  },
  {
    id: "first_boss",
    title: "보스전",
    message: "보스는 일반 몬스터보다 강합니다. 추천 진화와 연꽃심 기억을 활용해 도전하세요.",
    displayType: "coach_message",
    targetUiKey: "boss_hud",
    priority: 80,
    once: true,
  },
  {
    id: "first_boss_clear",
    title: "다음 지역 해금",
    message: "지역 보스를 클리어하면 다음 지역이 열립니다. 저장 후 새로고침해도 해금 상태가 유지돼요.",
    displayType: "coach_message",
    targetUiKey: "boss_hud",
    priority: 85,
    once: true,
  },
  {
    id: "first_companion_unlock",
    title: "보조 동료",
    message: "보조 개굴이와 펫은 직접 싸우지 않지만, 장착하면 패시브 보너스를 제공합니다.",
    displayType: "coach_message",
    targetUiKey: "companion_panel",
    priority: 55,
    once: true,
  },
  {
    id: "first_offline_reward",
    title: "오프라인 보상",
    message: "쉬는 동안에도 최고 클리어 스테이지 기준으로 일부 골드와 경험치를 받을 수 있습니다.",
    displayType: "coach_message",
    targetUiKey: "offline_reward",
    priority: 75,
    once: true,
  },
];

export const TUTORIAL_STEP_IDS = TUTORIAL_STEP_DEFINITIONS.map((step) => step.id);

export function isTutorialStepId(value: unknown): value is TutorialStepId {
  return (
    typeof value === "string" &&
    TUTORIAL_STEP_IDS.includes(value as TutorialStepId)
  );
}

export function getTutorialStepDefinition(
  stepId: TutorialStepId | null | undefined,
): TutorialStepDefinition | null {
  if (!stepId) {
    return null;
  }

  return TUTORIAL_STEP_DEFINITIONS.find((step) => step.id === stepId) ?? null;
}
