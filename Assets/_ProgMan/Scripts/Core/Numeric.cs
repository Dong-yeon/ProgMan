using System;

namespace ProgMan.Core
{
    public static class Numeric
    {
        public static int JsRoundToInt(double value)
        {
            return (int)Math.Floor(value + 0.5d);
        }

        public static int NonNegativeInt(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return 0;
            }

            return Math.Max(0, (int)Math.Floor(value));
        }

        public static int PositiveInt(double value, int fallback)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return Math.Max(1, fallback);
            }

            return Math.Max(1, (int)Math.Floor(value));
        }

        public static double Clamp(double value, double min, double max)
        {
            return Math.Min(max, Math.Max(min, value));
        }
    }
}
