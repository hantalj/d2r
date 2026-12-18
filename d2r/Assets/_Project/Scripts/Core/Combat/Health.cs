using System;

namespace D2R.Core.Combat
{
    /// <summary>Current and maximum life in whole points.</summary>
    /// <remarks>
    /// Death is final: once life reaches 0, further damage and healing are ignored and
    /// <see cref="Died"/> is raised exactly once.
    /// </remarks>
    public sealed class Health
    {
        /// <param name="max">Maximum life; the owner starts at full life.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="max"/> is below 1.</exception>
        public Health(int max)
        {
            ValidateMax(max);
            Max = max;
            Current = max;
        }

        /// <summary>Raised after damage removes life.</summary>
        public event Action<DamageResult> Damaged;

        /// <summary>Raised once, when life reaches 0.</summary>
        public event Action Died;

        public int Current { get; private set; }

        public int Max { get; private set; }

        public bool IsDead => Current == 0;

        /// <summary>Removes up to <paramref name="amount"/> life.</summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="amount"/> is negative.</exception>
        public DamageResult TakeDamage(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Must not be negative; use Heal to restore life.");
            }

            if (IsDead || amount == 0)
            {
                return new DamageResult(dealt: 0, overkill: 0, killed: false);
            }

            int dealt = Math.Min(amount, Current);
            Current -= dealt;
            var result = new DamageResult(dealt, overkill: amount - dealt, killed: IsDead);

            Damaged?.Invoke(result);
            if (result.Killed)
            {
                Died?.Invoke();
            }

            return result;
        }

        /// <summary>Restores up to <paramref name="amount"/> life, never above <see cref="Max"/>.</summary>
        /// <returns>Life actually restored (0 if dead or already full).</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="amount"/> is negative.</exception>
        public int Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Must not be negative; use TakeDamage to remove life.");
            }

            if (IsDead)
            {
                return 0;
            }

            int healed = Math.Min(amount, Max - Current);
            Current += healed;
            return healed;
        }

        /// <summary>
        /// Changes maximum life. Lowering it clamps current life; raising it does not heal.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="max"/> is below 1.</exception>
        public void SetMax(int max)
        {
            ValidateMax(max);
            Max = max;
            Current = Math.Min(Current, max);
        }

        private static void ValidateMax(int max)
        {
            if (max < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(max), max, "Must be at least 1.");
            }
        }
    }
}
