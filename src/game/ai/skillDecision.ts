import { SKILLS, type SkillDefinition } from "../data/skills";
import type { BattleActor } from "../types/actor";
import type { SkillCondition, SkillUseRule, FrogDecisionContext, FrogAiProfile } from "./frogAiTypes";
import { getActiveEnemies } from "./targetSelection";

interface SkillRuleMatch {
  rule: SkillUseRule;
  skill: SkillDefinition;
  priority: number;
}

function getHpRatio(actor: BattleActor): number {
  return actor.maxHp > 0 ? actor.hp / actor.maxHp : 0;
}

function hasManyEnemyPressure(context: FrogDecisionContext): boolean {
  return (
    getActiveEnemies(context).length >= 2 ||
    context.stage.type === "swarm" ||
    context.stage.monsterCount >= 4
  );
}

function isConditionMet(
  context: FrogDecisionContext,
  target: BattleActor,
  condition: SkillCondition,
): boolean {
  if (condition === "always_when_ready") {
    return true;
  }

  if (condition === "enemy_count_at_least_2") {
    return hasManyEnemyPressure(context);
  }

  if (condition === "target_is_boss") {
    return context.stage.type === "boss";
  }

  if (condition === "target_hp_above_50_percent") {
    return getHpRatio(target) >= 0.5;
  }

  if (condition === "self_hp_below_50_percent") {
    return getHpRatio(context.hero) <= 0.5;
  }

  if (condition === "stage_type_swarm") {
    return context.stage.type === "swarm";
  }

  if (condition === "stage_type_boss") {
    return context.stage.type === "boss";
  }

  if (condition === "stage_type_survival") {
    return context.stage.type === "survival";
  }

  if (condition === "target_attack_above_self_defense") {
    return target.attack > context.hero.defense;
  }

  return false;
}

function isRuleMet(
  context: FrogDecisionContext,
  target: BattleActor,
  rule: SkillUseRule,
): boolean {
  if (rule.conditions.length === 0) {
    return false;
  }

  const checks = rule.conditions.map((condition) =>
    isConditionMet(context, target, condition),
  );

  return rule.conditionMode === "all"
    ? checks.every(Boolean)
    : checks.some(Boolean);
}

function getSkillRuleMatch(
  context: FrogDecisionContext,
  profile: FrogAiProfile,
  target: BattleActor,
  rule: SkillUseRule,
): SkillRuleMatch | null {
  const skill = SKILLS[rule.skillId];
  const heroCooldown = context.battleState.cooldowns[context.hero.id];

  if (!skill || !context.hero.skillIds.includes(rule.skillId)) {
    return null;
  }

  if (skill.targetTeam !== "enemy") {
    return null;
  }

  if ((heroCooldown?.skillRemainingMs ?? 0) > 0) {
    return null;
  }

  if (!isRuleMet(context, target, rule)) {
    return null;
  }

  const stageBonus = profile.preferredStageTypes?.includes(context.stage.type) ? 5 : 0;

  return {
    rule,
    skill,
    priority: rule.priority + stageBonus,
  };
}

export function selectSkill(
  context: FrogDecisionContext,
  profile: FrogAiProfile,
  target: BattleActor,
): SkillRuleMatch | null {
  return profile.skillRules
    .map((rule) => getSkillRuleMatch(context, profile, target, rule))
    .filter((match): match is SkillRuleMatch => Boolean(match))
    .sort((a, b) => b.priority - a.priority)[0] ?? null;
}
