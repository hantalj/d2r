using System;
using D2R.Core.Randomness;
using D2R.Core.Stats;

namespace D2R.Core.Combat
{
    /// <summary>Inclusive range of whole damage points, e.g. 3–7.</summary>
    public readonly struct DamageRange
    {
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="min"/> is negative, <paramref name="max"/> is below
        /// <paramref name="min"/>, or <paramref name="max"/> is <see cref="int.MaxValue"/>.
        /// </exception>
        public DamageRange(int min, int max)
        {
            if (min < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(min), min, "Must not be negative.");
            }

            if (max < min)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, $"Must be at least {nameof(min)} ({min}).");
            }

            if (max == int.MaxValue)
            {
                // Roll uses max + 1 as an exclusive bound.
                throw new ArgumentOutOfRangeException(nameof(max), max, "Must be below int.MaxValue.");
            }

            Min = min;
            Max = max;
        }

        public int Min { get; }

        public int Max { get; }

        /// <summary>
        /// Builds a range from the <see cref="StatType.MinDamage"/> and <see cref="StatType.MaxDamage"/>
        /// stats, rounded to whole points. If modifiers push max below min, max is raised to min.
        /// </summary>
        public static DamageRange FromStats(StatSheet stats)
        {
            if (stats == null)
            {
                throw new ArgumentNullException(nameof(stats));
            }

            int min = StatRounding.ToWholePoints(stats.Get(StatType.MinDamage));
            int max = StatRounding.ToWholePoints(stats.Get(StatType.MaxDamage));
            return new DamageRange(min, Math.Max(min, max));
        }

        /// <summary>Returns a value between <see cref="Min"/> and <see cref="Max"/>, both inclusive.</summary>
        public int Roll(IRandom random)
        {
            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            return random.Range(Min, Max + 1);
        }

        public override string ToString() => $"{Min}-{Max}";
    }
}
