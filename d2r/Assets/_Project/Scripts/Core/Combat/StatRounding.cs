using System;

namespace D2R.Core.Combat
{
    /// <summary>The single rule for turning fractional stat values into whole life and damage points.</summary>
    public static class StatRounding
    {
        /// <summary>
        /// Rounds to the nearest whole number, with halves rounded up (2.5 → 3).
        /// </summary>
        /// <remarks>
        /// <see cref="Math.Round(double)"/> defaults to "banker's rounding" (2.5 → 2, 3.5 → 4),
        /// which looks like a bug to players, so the midpoint rule is stated explicitly.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is negative, not finite or too large for an int.</exception>
        public static int ToWholePoints(float value)
        {
            if (value < 0f || float.IsNaN(value) || float.IsInfinity(value) || value >= int.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Must be finite, not negative and fit in an int.");
            }

            return (int)Math.Round(value, MidpointRounding.AwayFromZero);
        }
    }
}
