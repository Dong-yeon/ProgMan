using System;
using System.Collections.Generic;
using System.Linq;

namespace ProgMan.Core
{
    public static class SkillService
    {
        public static SkillDefinition GetSkill(
            IReadOnlyDictionary<string, SkillDefinition> skills,
            string skillId)
        {
            if (skills == null || string.IsNullOrEmpty(skillId) || !skills.ContainsKey(skillId))
            {
                return null;
            }

            return skills[skillId];
        }

        public static SkillDefinition SelectSkill(
            BattleActor actor,
            IReadOnlyDictionary<string, SkillDefinition> skills)
        {
            if (actor == null || actor.SkillIds == null || skills == null)
            {
                return null;
            }

            return actor.SkillIds
                .Select(skillId => GetSkill(skills, skillId))
                .Where(skill => skill != null && skill.TargetTeam == SkillTargetTeams.Enemy)
                .OrderByDescending(skill => skill.Priority)
                .ThenBy(skill => skill.CooldownMs)
                .FirstOrDefault();
        }

        public static SkillUseResult ResolveSkillUse(
            BattleActor attacker,
            BattleActor defender,
            SkillDefinition skill,
            double extraDamageReduction = 0d,
            double elementMultiplier = 1d)
        {
            if (attacker == null || defender == null || skill == null)
            {
                return new SkillUseResult
                {
                    Skill = skill,
                    Applied = false
                };
            }

            double skillDamageMultiplier = attacker.SkillDamageMultiplier > 0d
                ? attacker.SkillDamageMultiplier
                : 1d;
            double damageMultiplier = (skill.DamageMultiplier > 0d ? skill.DamageMultiplier : 1d) *
                skillDamageMultiplier *
                (elementMultiplier > 0d ? elementMultiplier : 1d);
            double damageReduction = Numeric.Clamp(
                defender.DamageReduction + Math.Max(0d, extraDamageReduction),
                0d,
                0.85d);
            int damage = DamageFormula.CalculateBasicAttackDamage(
                attacker,
                defender,
                damageMultiplier,
                damageReduction);
            int selfHeal = skill.SelfHealRatio > 0d
                ? Math.Max(0, Numeric.JsRoundToInt(damage * skill.SelfHealRatio))
                : 0;

            return new SkillUseResult
            {
                Skill = skill,
                Damage = damage,
                SelfHeal = selfHeal,
                GuardDurationMs = Math.Max(0, skill.GuardDurationMs),
                GuardDamageReduction = Math.Max(0d, skill.GuardDamageReduction),
                Applied = damage > 0 || selfHeal > 0 || skill.GuardDurationMs > 0
            };
        }

        public static int GetCooldownMs(SkillDefinition skill, int fallbackCooldownMs)
        {
            if (skill == null || skill.CooldownMs <= 0)
            {
                return Math.Max(1, fallbackCooldownMs);
            }

            return skill.CooldownMs;
        }
    }
}
