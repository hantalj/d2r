using System;
using D2R.Core.Randomness;
using NUnit.Framework;

namespace D2R.Core.Tests.Randomness
{
    public sealed class SeededRandomTests
    {
        private const int Rolls = 1000;

        [Test]
        public void Range_SameSeed_ProducesSameSequence()
        {
            var first = new SeededRandom(seed: 42);
            var second = new SeededRandom(seed: 42);

            for (int i = 0; i < Rolls; i++)
            {
                Assert.That(second.Range(0, 100), Is.EqualTo(first.Range(0, 100)), $"Roll {i} differed.");
            }
        }

        [Test]
        public void Range_DifferentSeeds_ProduceDifferentSequences()
        {
            var first = new SeededRandom(seed: 1);
            var second = new SeededRandom(seed: 2);

            int[] firstRolls = RollMany(first);
            int[] secondRolls = RollMany(second);

            Assert.That(secondRolls, Is.Not.EqualTo(firstRolls));
        }

        [TestCase(0, 1)]
        [TestCase(1, 7)]
        [TestCase(-10, 10)]
        public void Range_ManyRolls_StayWithinBounds(int minInclusive, int maxExclusive)
        {
            var random = new SeededRandom(seed: 7);

            for (int i = 0; i < Rolls; i++)
            {
                int roll = random.Range(minInclusive, maxExclusive);

                Assert.That(roll, Is.GreaterThanOrEqualTo(minInclusive).And.LessThan(maxExclusive));
            }
        }

        [Test]
        public void Range_ManyRolls_HitsEveryValueInSmallRange()
        {
            var random = new SeededRandom(seed: 7);
            var seen = new bool[6];

            for (int i = 0; i < Rolls; i++)
            {
                seen[random.Range(1, 7) - 1] = true;
            }

            Assert.That(seen, Is.All.True, "A six-sided roll should produce every face in 1000 rolls.");
        }

        [TestCase(5, 5)]
        [TestCase(5, 4)]
        public void Range_MaxNotGreaterThanMin_Throws(int minInclusive, int maxExclusive)
        {
            var random = new SeededRandom(seed: 0);

            Assert.Throws<ArgumentOutOfRangeException>(() => random.Range(minInclusive, maxExclusive));
        }

        [Test]
        public void Value_ManyRolls_StayInZeroToOneExclusive()
        {
            var random = new SeededRandom(seed: 3);

            for (int i = 0; i < Rolls; i++)
            {
                Assert.That(random.Value(), Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
            }
        }

        [Test]
        public void Seed_AfterConstruction_ReturnsSeedUsed()
        {
            var random = new SeededRandom(seed: 1234);

            Assert.That(random.Seed, Is.EqualTo(1234));
        }

        private static int[] RollMany(IRandom random)
        {
            var rolls = new int[Rolls];
            for (int i = 0; i < rolls.Length; i++)
            {
                rolls[i] = random.Range(0, 1000);
            }

            return rolls;
        }
    }
}
