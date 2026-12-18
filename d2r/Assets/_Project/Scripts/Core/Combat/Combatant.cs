using System;
using D2R.Core.Stats;

namespace D2R.Core.Combat
{
    /// <summary>
    /// Anything that fights: a <see cref="StatSheet"/> plus the <see cref="Health"/> it drives.
    /// Max life follows the <see cref="StatType.MaxLife"/> stat as modifiers come and go.
    /// </summary>
    public sealed class Combatant
    {
        /// <param name="name">Display name, used in logs and debugging.</param>
        /// <param name="stats">Stats; <see cref="StatType.MaxLife"/> below 1 is treated as 1.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="stats"/> is null.</exception>
        public Combatant(string name, StatSheet stats)
        {
            Name = name ?? string.Empty;
            Stats = stats ?? throw new ArgumentNullException(nameof(stats));
            Health = new Health(MaxLifeFromStats());
            Stats.Changed += OnStatChanged;
        }

        public string Name { get; }

        public StatSheet Stats { get; }

        public Health Health { get; }

        public override string ToString() => $"{Name} ({Health.Current}/{Health.Max})";

        private void OnStatChanged(StatType stat)
        {
            if (stat == StatType.MaxLife)
            {
                Health.SetMax(MaxLifeFromStats());
            }
        }

        // Max life can't drop to 0 through modifiers: that would kill without damage.
        private int MaxLifeFromStats() => Math.Max(1, StatRounding.ToWholePoints(Stats.Get(StatType.MaxLife)));
    }
}
