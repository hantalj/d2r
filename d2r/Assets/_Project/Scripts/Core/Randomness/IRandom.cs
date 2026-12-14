namespace D2R.Core.Randomness
{
    /// <summary>
    /// Source of random numbers for game rules (loot rolls, damage ranges, AI choices).
    /// Core code receives an <see cref="IRandom"/> instead of creating its own, so tests
    /// can pass a seeded instance and get the same results every run.
    /// </summary>
    public interface IRandom
    {
        /// <summary>Returns an integer in [<paramref name="minInclusive"/>, <paramref name="maxExclusive"/>).</summary>
        /// <exception cref="System.ArgumentOutOfRangeException">
        /// Thrown when <paramref name="maxExclusive"/> is not greater than <paramref name="minInclusive"/>.
        /// </exception>
        int Range(int minInclusive, int maxExclusive);

        /// <summary>Returns a float in [0, 1).</summary>
        float Value();
    }
}
