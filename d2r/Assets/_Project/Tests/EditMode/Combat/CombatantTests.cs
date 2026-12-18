using System;
using D2R.Core.Combat;
using D2R.Core.Stats;
using NUnit.Framework;

namespace D2R.Core.Tests.Combat
{
    public sealed class CombatantTests
    {
        private readonly object _amulet = new object();

        [Test]
        public void Constructor_HealthMaxComesFromMaxLifeStat()
        {
            Combatant combatant = Create(maxLife: 80f);

            Assert.That(combatant.Health.Max, Is.EqualTo(80));
            Assert.That(combatant.Health.Current, Is.EqualTo(80));
        }

        [Test]
        public void Constructor_FractionalMaxLife_IsRounded()
        {
            Assert.That(Create(maxLife: 79.5f).Health.Max, Is.EqualTo(80));
        }

        [Test]
        public void Constructor_MaxLifeBelowOne_UsesOne()
        {
            Assert.That(Create(maxLife: 0f).Health.Max, Is.EqualTo(1));
        }

        [Test]
        public void MaxLifeModifierAdded_RaisesHealthMaxWithoutHealing()
        {
            Combatant combatant = Create(maxLife: 100f);
            combatant.Health.TakeDamage(30);

            combatant.Stats.AddModifier(new StatModifier(StatType.MaxLife, ModifierKind.Flat, 50f, _amulet));

            Assert.That(combatant.Health.Max, Is.EqualTo(150));
            Assert.That(combatant.Health.Current, Is.EqualTo(70));
        }

        [Test]
        public void MaxLifeModifierRemoved_LowersMaxAndClampsCurrent()
        {
            Combatant combatant = Create(maxLife: 100f);
            combatant.Stats.AddModifier(new StatModifier(StatType.MaxLife, ModifierKind.Increased, 50f, _amulet));
            combatant.Health.Heal(50);
            Assert.That(combatant.Health.Current, Is.EqualTo(150), "Precondition: at full life with the amulet.");

            combatant.Stats.RemoveModifiersFrom(_amulet);

            Assert.That(combatant.Health.Max, Is.EqualTo(100));
            Assert.That(combatant.Health.Current, Is.EqualTo(100));
        }

        [Test]
        public void OtherStatChanges_DoNotAffectHealth()
        {
            Combatant combatant = Create(maxLife: 100f);
            combatant.Health.TakeDamage(10);

            combatant.Stats.SetBase(StatType.MaxDamage, 99f);

            Assert.That(combatant.Health.Current, Is.EqualTo(90));
            Assert.That(combatant.Health.Max, Is.EqualTo(100));
        }

        [Test]
        public void Constructor_NullStats_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new Combatant("x", null));
        }

        [Test]
        public void ToString_ShowsNameAndLife()
        {
            Combatant combatant = Create(maxLife: 40f);
            combatant.Health.TakeDamage(15);

            Assert.That(combatant.ToString(), Is.EqualTo("Dummy (25/40)"));
        }

        private static Combatant Create(float maxLife)
        {
            var stats = new StatSheet();
            stats.SetBase(StatType.MaxLife, maxLife);
            return new Combatant("Dummy", stats);
        }
    }
}
