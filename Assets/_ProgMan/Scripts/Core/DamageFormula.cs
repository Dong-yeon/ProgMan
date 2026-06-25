using System;

namespace ProgMan.Core
{
    public static class DamageFormula
    {
        public static int CalculateBasicAttackDamage(
            BattleActor attacker,
            BattleActor defender,
            double damageMultiplier = 1d,
            double damageReduction = 0d)
        {
            double rawDamage = attacker.Attack * damageMultiplier - defender.Defense * 0.55d;
            double reducedDamage = rawDamage * Math.Max(0d, 1d - damageReduction);
            return Math.Max(1, Numeric.JsRoundToInt(reducedDamage));
        }
    }
}
