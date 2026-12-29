using System;
using D2R.Core.Randomness;

namespace D2R.Core.Combat
{
    /// <summary>
    /// Resolves one attack: rolls damage from the attacker's stats and applies it to the defender.
    /// </summary>
    /// <remarks>
    /// Deliberately minimal. Hit chance, critical strikes, armor and resistances will be added
    /// here, so callers only ever ask "resolve this attack".
    /// </remarks>
    public sealed class AttackResolver
    {
        private readonly IRandom _random;

        public AttackResolver(IRandom random)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        /// <exception cref="ArgumentNullException">Thrown when either combatant is null.</exception>
        /// <exception cref="ArgumentException">Thrown when a combatant attacks itself.</exception>
        public DamageResult Resolve(Combatant attacker, Combatant defender)
        {
            if (attacker == null)
            {
                throw new ArgumentNullException(nameof(attacker));
            }

            if (defender == null)
            {
                throw new ArgumentNullException(nameof(defender));
            }

            if (ReferenceEquals(attacker, defender))
            {
                throw new ArgumentException("A combatant cannot attack itself.", nameof(defender));
            }

            int damage = DamageRange.FromStats(attacker.Stats).Roll(_random);
            return defender.Health.TakeDamage(damage);
        }
    }
}
