using System;
using D2R.Core.Randomness;

namespace D2R.Core.Tests.TestDoubles
{
    /// <summary><see cref="IRandom"/> whose results are chosen by the test, e.g. always the lowest value.</summary>
    public sealed class FakeRandom : IRandom
    {
        private readonly Func<int, int, int> _range;

        private FakeRandom(Func<int, int, int> range) => _range = range;

        /// <summary>Exclusive upper bound passed to the last <see cref="Range"/> call.</summary>
        public int LastMaxExclusive { get; private set; }

        public int LastMinInclusive { get; private set; }

        /// <summary>Always returns the lowest allowed value.</summary>
        public static FakeRandom AlwaysMin() => new FakeRandom((min, _) => min);

        /// <summary>Always returns the highest allowed value.</summary>
        public static FakeRandom AlwaysMax() => new FakeRandom((_, maxExclusive) => maxExclusive - 1);

        public int Range(int minInclusive, int maxExclusive)
        {
            LastMinInclusive = minInclusive;
            LastMaxExclusive = maxExclusive;
            return _range(minInclusive, maxExclusive);
        }

        public float Value() => 0f;
    }
}
