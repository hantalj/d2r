using System;
using System.Collections.Generic;
using System.Linq;
using D2R.Core.Stats;
using NUnit.Framework;

namespace D2R.Core.Tests.Stats
{
    public sealed class StatSheetTests
    {
        private const float Tolerance = 1e-4f;

        private readonly object _sword = new object();
        private readonly object _ring = new object();

        private StatSheet _sheet;

        [SetUp]
        public void SetUp()
        {
            _sheet = new StatSheet();
            _sheet.SetBase(StatType.MaxLife, 100f);
        }

        [Test]
        public void StatType_Values_AreContiguousFromZero()
        {
            // StatSheet indexes arrays by StatType; a gap or duplicate would break it.
            int[] values = Enum.GetValues(typeof(StatType)).Cast<int>().OrderBy(v => v).ToArray();

            Assert.That(values, Is.EqualTo(Enumerable.Range(0, values.Length)));
        }

        [Test]
        public void Get_NoModifiers_ReturnsBase()
        {
            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(100f));
        }

        [Test]
        public void Get_StatNeverSet_ReturnsZero()
        {
            Assert.That(_sheet.Get(StatType.AttacksPerSecond), Is.Zero);
        }

        [Test]
        public void Get_FlatModifiers_AreAddedToBase()
        {
            _sheet.AddModifier(Flat(StatType.MaxLife, 20f, _sword));
            _sheet.AddModifier(Flat(StatType.MaxLife, 5f, _ring));

            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(125f).Within(Tolerance));
        }

        [Test]
        public void Get_IncreasedModifiers_AreSummedBeforeMultiplying()
        {
            _sheet.AddModifier(Increased(StatType.MaxLife, 50f, _sword));
            _sheet.AddModifier(Increased(StatType.MaxLife, 50f, _ring));

            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(200f).Within(Tolerance), "100 × (1 + 0.5 + 0.5)");
        }

        [Test]
        public void Get_MoreModifiers_MultiplyEachOther()
        {
            _sheet.AddModifier(More(StatType.MaxLife, 50f, _sword));
            _sheet.AddModifier(More(StatType.MaxLife, 50f, _ring));

            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(225f).Within(Tolerance), "100 × 1.5 × 1.5");
        }

        [Test]
        public void Get_AllKinds_ApplyFlatThenIncreasedThenMore()
        {
            _sheet.AddModifier(More(StatType.MaxLife, 10f, _ring));
            _sheet.AddModifier(Increased(StatType.MaxLife, 20f, _sword));
            _sheet.AddModifier(Flat(StatType.MaxLife, 50f, _sword));

            // Order of adding doesn't matter: (100 + 50) × 1.2 × 1.1
            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(198f).Within(Tolerance));
        }

        [Test]
        public void Get_NegativeModifiers_ReduceValue()
        {
            _sheet.AddModifier(Flat(StatType.MaxLife, -20f, _sword));
            _sheet.AddModifier(Increased(StatType.MaxLife, -25f, _ring));

            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(60f).Within(Tolerance), "(100 - 20) × 0.75");
        }

        [Test]
        public void Get_ModifiersPushBelowZero_FloorsAtZero()
        {
            _sheet.AddModifier(Flat(StatType.MaxLife, -150f, _sword));

            Assert.That(_sheet.Get(StatType.MaxLife), Is.Zero);
        }

        [Test]
        public void Get_ModifierOnOtherStat_DoesNotAffectThisStat()
        {
            _sheet.AddModifier(Flat(StatType.MinDamage, 10f, _sword));

            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(100f));
            Assert.That(_sheet.Get(StatType.MinDamage), Is.EqualTo(10f));
        }

        [Test]
        public void Get_AfterBaseChanges_ReflectsNewBase()
        {
            _sheet.AddModifier(Increased(StatType.MaxLife, 10f, _sword));
            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(110f).Within(Tolerance)); // Fills the cache.

            _sheet.SetBase(StatType.MaxLife, 200f);

            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(220f).Within(Tolerance));
        }

        [Test]
        public void Get_AfterModifierAdded_ReflectsNewModifier()
        {
            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(100f)); // Fills the cache.

            _sheet.AddModifier(Flat(StatType.MaxLife, 1f, _sword));

            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(101f).Within(Tolerance));
        }

        [Test]
        public void RemoveModifiersFrom_Source_RemovesOnlyThatSourcesModifiers()
        {
            _sheet.AddModifier(Flat(StatType.MaxLife, 20f, _sword));
            _sheet.AddModifier(Increased(StatType.MaxLife, 50f, _sword));
            _sheet.AddModifier(Flat(StatType.MaxLife, 10f, _ring));
            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(195f).Within(Tolerance)); // Fills the cache.

            int removed = _sheet.RemoveModifiersFrom(_sword);

            Assert.That(removed, Is.EqualTo(2));
            Assert.That(_sheet.Get(StatType.MaxLife), Is.EqualTo(110f).Within(Tolerance));
            Assert.That(_sheet.Modifiers.Select(m => m.Source), Is.All.SameAs(_ring));
        }

        [Test]
        public void RemoveModifiersFrom_UnknownSource_RemovesNothing()
        {
            _sheet.AddModifier(Flat(StatType.MaxLife, 20f, _sword));

            Assert.That(_sheet.RemoveModifiersFrom(new object()), Is.Zero);
            Assert.That(_sheet.Modifiers, Has.Count.EqualTo(1));
        }

        [Test]
        public void Changed_OnSetBaseAndModifierChanges_ReportsAffectedStats()
        {
            var changed = new List<StatType>();
            _sheet.Changed += changed.Add;

            _sheet.SetBase(StatType.MinDamage, 1f);
            _sheet.AddModifier(Flat(StatType.MaxLife, 5f, _sword));
            _sheet.AddModifier(Flat(StatType.MaxDamage, 5f, _sword));
            _sheet.RemoveModifiersFrom(_sword);

            Assert.That(changed, Is.EqualTo(new[]
            {
                StatType.MinDamage,
                StatType.MaxLife,
                StatType.MaxDamage,
                StatType.MaxLife,
                StatType.MaxDamage,
            }));
        }

        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void SetBase_InvalidValue_Throws(float value)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _sheet.SetBase(StatType.MaxLife, value));
        }

        [Test]
        public void AddModifier_DefaultStruct_Throws()
        {
            Assert.Throws<ArgumentException>(() => _sheet.AddModifier(default));
        }

        [Test]
        public void AddModifier_UnknownStat_Throws()
        {
            var modifier = new StatModifier((StatType)999, ModifierKind.Flat, 1f, _sword);

            Assert.Throws<ArgumentOutOfRangeException>(() => _sheet.AddModifier(modifier));
        }

        [Test]
        public void RemoveModifiersFrom_NullSource_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _sheet.RemoveModifiersFrom(null));
        }

        private static StatModifier Flat(StatType stat, float value, object source) =>
            new StatModifier(stat, ModifierKind.Flat, value, source);

        private static StatModifier Increased(StatType stat, float value, object source) =>
            new StatModifier(stat, ModifierKind.Increased, value, source);

        private static StatModifier More(StatType stat, float value, object source) =>
            new StatModifier(stat, ModifierKind.More, value, source);
    }
}
