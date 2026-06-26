namespace ProgMan.Core
{
    public static class ElementService
    {
        public const double AdvantageMultiplier = 1.25d;
        public const double DisadvantageMultiplier = 0.8d;
        public const double NeutralMultiplier = 1d;

        // Type triangle: rain beats fire, fire beats wood, wood beats rain.
        // The neutral element neither gains nor suffers an advantage.
        public static double GetAdvantageMultiplier(string attackerElement, string defenderElement)
        {
            if (string.IsNullOrEmpty(attackerElement) || string.IsNullOrEmpty(defenderElement))
            {
                return NeutralMultiplier;
            }

            if (attackerElement == defenderElement)
            {
                return NeutralMultiplier;
            }

            if (IsStrongAgainst(attackerElement, defenderElement))
            {
                return AdvantageMultiplier;
            }

            if (IsStrongAgainst(defenderElement, attackerElement))
            {
                return DisadvantageMultiplier;
            }

            return NeutralMultiplier;
        }

        public static bool IsStrongAgainst(string element, string otherElement)
        {
            return (element == FrogElements.Rain && otherElement == FrogElements.Fire) ||
                (element == FrogElements.Fire && otherElement == FrogElements.Wood) ||
                (element == FrogElements.Wood && otherElement == FrogElements.Rain);
        }
    }
}
