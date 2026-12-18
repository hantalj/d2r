using System;
using D2R.Core.Combat;
using D2R.Core.Randomness;
using D2R.Core.Stats;
using D2R.Core.Tests.TestDoubles;
using NUnit.Framework;

namespace D2R.Core.Tests.Combat
{
    public sealed class AttackResolverTests
    {
        private Combatant _attacker;
        private Combatant _defender;

        [SetUp]
        public void SetUp()
        {
            var attackerStats = new StatSheet();
            attackerStats.SetBase(StatType.MaxLife, 100f);
            attackerStats.SetBase(StatType.MinDamage, 4f);
            attackerStats.SetBase(StatType.MaxDamage, 9f);
            _attacker = new Combatant("Hero", attackerStats);

            var defenderStats = new StatSheet();
            defenderStats.SetBase(StatType.MaxLife, 20f);
            _defender = new Combatant("Dummy", defenderStats);
        }

        [Test]
        public void Resolve_LowestRoll_DealsMinDamage()
        {
            var resolver = new AttackResolver(FakeRandom.AlwaysMin());

            DamageResult result = resolver.Resolve(_attacker, _defender);

            Assert.That(result.Dealt, Is.EqualTo(4));
            Assert.That(_defender.Health.Current, Is.EqualTo(16));
        }

        [Test]
        public void Resolve_HighestRoll_DealsMaxDamage()
        {
            var resolver = new AttackResolver(FakeRandom.AlwaysMax());

            DamageResult result = resolver.Resolve(_attacker, _defender);

            Assert.That(result.Dealt, Is.EqualTo(9));
        }

        [Test]
        public void Resolve_RollsBetweenAttackersMinAndMaxInclusive()
        {
            var random = FakeRandom.AlwaysMin();
            var resolver = new AttackResolver(random);

            resolver.Resolve(_attacker, _defender);

            Assert.That(random.LastMinInclusive, Is.EqualTo(4));
            Assert.That(random.LastMaxExclusive, Is.EqualTo(10));
        }

        [Test]
        public void Resolve_UsesAttackersModifiedStats()
        {
            _attacker.Stats.AddModifier(new StatModifier(StatType.MinDamage, ModifierKind.More, 100f, source: this));
            var resolver = new AttackResolver(FakeRandom.AlwaysMin());

            Assert.That(resolver.Resolve(_attacker, _defender).Dealt, Is.EqualTo(8));
        }

        [Test]
        public void Resolve_RepeatedHits_KillDefender()
        {
            var resolver = new AttackResolver(FakeRandom.AlwaysMax());
            bool died = false;
            _defender.Health.Died += () => died = true;

            resolver.Resolve(_attacker, _defender);
            resolver.Resolve(_attacker, _defender);
            DamageResult killingBlow = resolver.Resolve(_attacker, _defender);

            Assert.That(killingBlow.Killed, Is.True);
            Assert.That(killingBlow.Overkill, Is.EqualTo(7), "20 life: 9 + 9 + 2 dealt, 7 overkill.");
            Assert.That(died, Is.True);
        }

        [Test]
        public void Resolve_SameSeed_GivesSameFight()
        {
            int[] first = FightWithSeed(42);
            int[] second = FightWithSeed(42);

            Assert.That(second, Is.EqualTo(first));
        }

        [Test]
        public void Resolve_InvalidArguments_Throw()
        {
            var resolver = new AttackResolver(new SeededRandom(1));

            Assert.Throws<ArgumentNullException>(() => resolver.Resolve(null, _defender));
            Assert.Throws<ArgumentNullException>(() => resolver.Resolve(_attacker, null));
            Assert.Throws<ArgumentException>(() => resolver.Resolve(_attacker, _attacker));
        }

        [Test]
        public void Constructor_NullRandom_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new AttackResolver(null));
        }

        private int[] FightWithSeed(int seed)
        {
            SetUp(); // Fresh combatants for each fight.
            var resolver = new AttackResolver(new SeededRandom(seed));
            var hits = new int[3];
            for (int i = 0; i < hits.Length; i++)
            {
                hits[i] = resolver.Resolve(_attacker, _defender).Dealt;
            }

            return hits;
        }
    }
}
