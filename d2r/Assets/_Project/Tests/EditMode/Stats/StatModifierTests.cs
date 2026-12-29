using System;
using D2R.Core.Stats;
using NUnit.Framework;

namespace D2R.Core.Tests.Stats
{
    public sealed class StatModifierTests
    {
        private readonly object _source = new object();

        [Test]
        public void Constructor_ValidArguments_StoresThem()
        {
            var modifier = new StatModifier(StatType.MinDamage, ModifierKind.Increased, 15f, _source);

            Assert.That(modifier.Stat, Is.EqualTo(StatType.MinDamage));
            Assert.That(modifier.Kind, Is.EqualTo(ModifierKind.Increased));
            Assert.That(modifier.Value, Is.EqualTo(15f));
            Assert.That(modifier.Source, Is.SameAs(_source));
        }

        [Test]
        public void Constructor_NullSource_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new StatModifier(StatType.MaxLife, ModifierKind.Flat, 1f, null));
        }

        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void Constructor_NonFiniteValue_Throws(float value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new StatModifier(StatType.MaxLife, ModifierKind.Flat, value, _source));
        }

        [TestCase(-100f)]
        [TestCase(-150f)]
        public void Constructor_MoreAtOrBelowMinus100Percent_Throws(float value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new StatModifier(StatType.MaxLife, ModifierKind.More, value, _source));
        }

        [Test]
        public void Constructor_IncreasedBelowMinus100Percent_IsAllowed()
        {
            // Increased modifiers are summed with others first, so one large penalty may be offset.
            var modifier = new StatModifier(StatType.MaxLife, ModifierKind.Increased, -150f, _source);

            Assert.That(modifier.Value, Is.EqualTo(-150f));
        }

        [TestCase(ModifierKind.Flat, 10f, "+10 MaxLife (Flat)")]
        [TestCase(ModifierKind.Increased, 25f, "+25% MaxLife (Increased)")]
        [TestCase(ModifierKind.More, -10f, "-10% MaxLife (More)")]
        public void ToString_DescribesModifier(ModifierKind kind, float value, string expected)
        {
            var modifier = new StatModifier(StatType.MaxLife, kind, value, _source);

            Assert.That(modifier.ToString(), Is.EqualTo(expected));
        }
    }
}
