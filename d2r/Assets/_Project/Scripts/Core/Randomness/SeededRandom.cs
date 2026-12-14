using System;

namespace D2R.Core.Randomness
{
    /// <summary>
    /// Deterministic <see cref="IRandom"/>: the same seed always produces the same sequence.
    /// </summary>
    /// <remarks>
    /// Wraps <see cref="System.Random"/>, whose sequence is only guaranteed stable within one
    /// .NET runtime. That is fine for tests and gameplay. If seeds ever need to be portable
    /// between platforms or Unity upgrades (shared map seeds, save files), replace the
    /// internals with our own algorithm; callers won't change.
    /// </remarks>
    public sealed class SeededRandom : IRandom
    {
        // NextDouble() is in [0, 1), but casting values just below 1 to float can round up
        // to exactly 1f. Clamp to the largest float below 1 to keep the contract.
        private const float LargestFloatBelowOne = 0.99999994f;

        private readonly Random _random;

        public SeededRandom(int seed)
        {
            Seed = seed;
            _random = new Random(seed);
        }

        public int Seed { get; }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maxExclusive),
                    maxExclusive,
                    $"Must be greater than {nameof(minInclusive)} ({minInclusive}).");
            }

            return _random.Next(minInclusive, maxExclusive);
        }

        public float Value() => Math.Min((float)_random.NextDouble(), LargestFloatBelowOne);
    }
}
