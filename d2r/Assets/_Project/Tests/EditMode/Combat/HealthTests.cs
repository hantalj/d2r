using System;
using System.Collections.Generic;
using D2R.Core.Combat;
using NUnit.Framework;

namespace D2R.Core.Tests.Combat
{
    public sealed class HealthTests
    {
        private Health _health;

        [SetUp]
        public void SetUp() => _health = new Health(max: 50);

        [Test]
        public void Constructor_StartsAtFullLife()
        {
            Assert.That(_health.Current, Is.EqualTo(50));
            Assert.That(_health.Max, Is.EqualTo(50));
            Assert.That(_health.IsDead, Is.False);
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void Constructor_MaxBelowOne_Throws(int max)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(max));
        }

        [Test]
        public void TakeDamage_LessThanCurrent_RemovesThatMuch()
        {
            DamageResult result = _health.TakeDamage(20);

            Assert.That(_health.Current, Is.EqualTo(30));
            Assert.That(result.Dealt, Is.EqualTo(20));
            Assert.That(result.Overkill, Is.Zero);
            Assert.That(result.Killed, Is.False);
        }

        [Test]
        public void TakeDamage_ExactlyCurrent_Kills()
        {
            DamageResult result = _health.TakeDamage(50);

            Assert.That(_health.IsDead, Is.True);
            Assert.That(result.Killed, Is.True);
            Assert.That(result.Overkill, Is.Zero);
        }

        [Test]
        public void TakeDamage_MoreThanCurrent_KillsAndReportsOverkill()
        {
            _health.TakeDamage(40);

            DamageResult result = _health.TakeDamage(25);

            Assert.That(_health.Current, Is.Zero);
            Assert.That(result.Dealt, Is.EqualTo(10));
            Assert.That(result.Overkill, Is.EqualTo(15));
            Assert.That(result.Killed, Is.True);
        }

        [Test]
        public void TakeDamage_Zero_ChangesNothingAndRaisesNoEvent()
        {
            int damagedEvents = 0;
            _health.Damaged += _ => damagedEvents++;

            DamageResult result = _health.TakeDamage(0);

            Assert.That(_health.Current, Is.EqualTo(50));
            Assert.That(result.Dealt, Is.Zero);
            Assert.That(damagedEvents, Is.Zero);
        }

        [Test]
        public void TakeDamage_Negative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _health.TakeDamage(-1));
        }

        [Test]
        public void TakeDamage_WhenDead_IsIgnored()
        {
            _health.TakeDamage(50);

            DamageResult result = _health.TakeDamage(10);

            Assert.That(result.Dealt, Is.Zero);
            Assert.That(result.Overkill, Is.Zero);
            Assert.That(result.Killed, Is.False, "Only the killing blow reports Killed.");
        }

        [Test]
        public void Damaged_EachHit_RaisedWithResult()
        {
            var results = new List<DamageResult>();
            _health.Damaged += results.Add;

            _health.TakeDamage(10);
            _health.TakeDamage(45);

            Assert.That(results, Has.Count.EqualTo(2));
            Assert.That(results[0].Dealt, Is.EqualTo(10));
            Assert.That(results[1].Killed, Is.True);
        }

        [Test]
        public void Died_RaisedExactlyOnce()
        {
            int deaths = 0;
            _health.Died += () => deaths++;

            _health.TakeDamage(60);
            _health.TakeDamage(10);

            Assert.That(deaths, Is.EqualTo(1));
        }

        [Test]
        public void Died_RaisedAfterDamaged()
        {
            var order = new List<string>();
            _health.Damaged += _ => order.Add("damaged");
            _health.Died += () => order.Add("died");

            _health.TakeDamage(50);

            Assert.That(order, Is.EqualTo(new[] { "damaged", "died" }));
        }

        [Test]
        public void Heal_RestoresUpToMax()
        {
            _health.TakeDamage(30);

            int healed = _health.Heal(100);

            Assert.That(healed, Is.EqualTo(30));
            Assert.That(_health.Current, Is.EqualTo(50));
        }

        [Test]
        public void Heal_WhenDead_DoesNothing()
        {
            _health.TakeDamage(50);

            Assert.That(_health.Heal(20), Is.Zero);
            Assert.That(_health.IsDead, Is.True);
        }

        [Test]
        public void Heal_Negative_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _health.Heal(-1));
        }

        [Test]
        public void SetMax_Lower_ClampsCurrent()
        {
            _health.SetMax(20);

            Assert.That(_health.Max, Is.EqualTo(20));
            Assert.That(_health.Current, Is.EqualTo(20));
        }

        [Test]
        public void SetMax_Higher_DoesNotHeal()
        {
            _health.TakeDamage(10);

            _health.SetMax(80);

            Assert.That(_health.Max, Is.EqualTo(80));
            Assert.That(_health.Current, Is.EqualTo(40));
        }

        [Test]
        public void SetMax_BelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _health.SetMax(0));
        }
    }
}
