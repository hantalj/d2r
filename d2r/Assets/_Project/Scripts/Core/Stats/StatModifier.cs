using System;
using System.Globalization;

namespace D2R.Core.Stats
{
    /// <summary>A single change to one stat, remembered together with whatever applied it.</summary>
    public readonly struct StatModifier
    {
        /// <param name="stat">Stat to change.</param>
        /// <param name="kind">How the value is applied.</param>
        /// <param name="value">Amount: points for <see cref="ModifierKind.Flat"/>, percent otherwise (20 = +20%).</param>
        /// <param name="source">What applied the modifier (an item, a skill…); used to remove all of its modifiers at once.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="value"/> is not a finite number, or a More modifier is -100% or lower
        /// (which would zero or flip the stat regardless of everything else).
        /// </exception>
        public StatModifier(StatType stat, ModifierKind kind, float value, object source)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Must be a finite number.");
            }

            if (kind == ModifierKind.More && value <= -100f)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "A More modifier must be above -100%.");
            }

            Stat = stat;
            Kind = kind;
            Value = value;
            Source = source ?? throw new ArgumentNullException(nameof(source));
        }

        public StatType Stat { get; }

        public ModifierKind Kind { get; }

        public float Value { get; }

        public object Source { get; }

        // Invariant culture: "+2.5", not "+2,5" on machines set to e.g. German.
        public override string ToString() => string.Format(
            CultureInfo.InvariantCulture,
            Kind == ModifierKind.Flat ? "{0:+0.##;-0.##} {1} ({2})" : "{0:+0.##;-0.##}% {1} ({2})",
            Value,
            Stat,
            Kind);
    }
}
