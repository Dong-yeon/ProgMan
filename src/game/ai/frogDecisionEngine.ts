import { getActorDistance } from "../logic/movementLogic";
import type { FrogBattleAction, FrogDecisionContext } from "./frogAiTypes";
import { getFrogAiProfile } from "./frogAiProfiles";
import { selectSkill } from "./skillDecision";
import { selectTarget } from "./targetSelection";

export function decideFrogBattleAction(
  context: FrogDecisionContext,
): FrogBattleAction {
  const profile = getFrogAiProfile(context.frog.evolutionId);
  const target = selectTarget(context, profile);

  if (!target) {
    return { type: "idle", reason: "대상 없음" };
  }

  const distance = getActorDistance(context.hero, target);

  if (distance > context.hero.attackRange) {
    return {
      type: "move",
      targetId: target.id,
      reason: "사거리 접근",
    };
  }

  const skillMatch = selectSkill(context, profile, target);

  if (skillMatch) {
    return {
      type: "use_skill",
      skillId: skillMatch.skill.id,
      targetId: target.id,
      reason: skillMatch.rule.reason,
    };
  }

  const heroCooldown = context.battleState.cooldowns[context.hero.id] ?? {
    attackRemainingMs: 0,
    skillRemainingMs: 0,
  };

  if (heroCooldown.attackRemainingMs <= 0) {
    return {
      type: "basic_attack",
      targetId: target.id,
      reason: "기본 공격",
    };
  }

  return {
    type: "idle",
    targetId: target.id,
    reason: "쿨다운 대기",
  };
}
