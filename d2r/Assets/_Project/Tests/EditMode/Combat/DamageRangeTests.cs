using System;
using D2R.Core.Combat;
using D2R.Core.Randomness;
using D2R.Core.Stats;
using D2R.Core.Tests.TestDoubles;
using NUnit.Framework;

namespace D2R.Core.Tests.Combat
{
    public sealed class DamageRangeTests
    {
        [Test]
        public void Roll_AlwaysMin_ReturnsMin()
        {
            var range = new DamageRange(3, 7);

            Assert.That(range.Roll(FakeRandom.AlwaysMin()), Is.EqualTo(3));
        }

        [Test]
        public void Roll_AlwaysMax_ReturnsMaxInclusive()
        {
            var range = new DamageRange(3, 7);

            Assert.That(range.Roll(FakeRandom.AlwaysMax()), Is.EqualTo(7));
        }

        [Test]
        public void Roll_ManySeededRolls_HitsEveryValueAndStaysInRange()
        {
            var range = new DamageRange(3, 7);
            var random = new SeededRandom(seed: 11);
            var seen = new bool[5];

            for (int i = 0; i < 1000; i++)
            {
                int roll = range.Roll(random);
                Assert.That(roll, Is.InRange(3, 7));
                seen[roll - 3] = true;
            }

            Assert.That(seen, Is.All.True);
        }

        [Test]
        public void Roll_MinEqualsMax_ReturnsThatValue()
        {
            var range = new DamageRange(5, 5);

            Assert.That(range.Roll(new SeededRandom(1)), Is.EqualTo(5));
        }

        [Test]
        public void Roll_NullRandom_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new DamageRange(1, 2).Roll(null));
        }

        [TestCase(-1, 5)]
        [TestCase(5, 4)]
        [TestCase(0, int.MaxValue)]
        public void Constructor_InvalidRange_Throws(int min, int max)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DamageRange(min, max));
        }

        [Test]
        public void FromStats_RoundsMinAndMaxDamage()
        {
            var stats = new StatSheet();
            stats.SetBase(StatType.MinDamage, 2.5f);
            stats.SetBase(StatType.MaxDamage, 6.4f);

            DamageRange range = DamageRange.FromStats(stats);

            Assert.That(range.Min, Is.EqualTo(3));
            Assert.That(range.Max, Is.EqualTo(6));
        }

        [Test]
        public void FromStats_MaxBelowMin_RaisesMaxToMin()
        {
            var stats = new StatSheet();
            stats.SetBase(StatType.MinDamage, 10f);
            stats.SetBase(StatType.MaxDamage, 4f);

            DamageRange range = DamageRange.FromStats(stats);

            Assert.That(range.Min, Is.EqualTo(10));
            Assert.That(range.Max, Is.EqualTo(10));
        }

        [Test]
        public void FromStats_IncludesModifiers()
        {
            var stats = new StatSheet();
            stats.SetBase(StatType.MinDamage, 2f);
            stats.SetBase(StatType.MaxDamage, 4f);
            stats.AddModifier(new StatModifier(StatType.MaxDamage, ModifierKind.Increased, 50f, source: this));

            Assert.That(DamageRange.FromStats(stats).Max, Is.EqualTo(6));
        }

        [Test]
        public void ToString_ShowsRange()
        {
            Assert.That(new DamageRange(2, 9).ToString(), Is.EqualTo("2-9"));
        }
    }
}
