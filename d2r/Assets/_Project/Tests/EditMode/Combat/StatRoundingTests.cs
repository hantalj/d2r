using System;
using D2R.Core.Combat;
using NUnit.Framework;

namespace D2R.Core.Tests.Combat
{
    public sealed class StatRoundingTests
    {
        [TestCase(0f, 0)]
        [TestCase(2.4f, 2)]
        [TestCase(2.5f, 3)]
        [TestCase(3.5f, 4)]
        [TestCase(2.6f, 3)]
        [TestCase(100f, 100)]
        public void ToWholePoints_RoundsHalvesUp(float value, int expected)
        {
            // 2.5 → 3 (banker's rounding would give 2).
            Assert.That(StatRounding.ToWholePoints(value), Is.EqualTo(expected));
        }

        [TestCase(-0.1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(3e9f)]
        public void ToWholePoints_InvalidValue_Throws(float value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => StatRounding.ToWholePoints(value));
        }
    }
}
