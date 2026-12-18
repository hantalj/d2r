using System;
using System.Collections.Generic;

namespace D2R.Core.Stats
{
    /// <summary>
    /// Base values and modifiers for every <see cref="StatType"/> of one character or monster.
    /// </summary>
    /// <remarks>
    /// Final values follow <see cref="ModifierKind"/>'s formula and are cached until a base value
    /// or modifier of that stat changes, so reading stats every frame is cheap. Storage is
    /// arrays indexed by the enum rather than dictionaries: no hashing, no allocations.
    /// </remarks>
    public sealed class StatSheet
    {
        private static readonly int StatCount = Enum.GetValues(typeof(StatType)).Length;

        private readonly float[] _baseValues = new float[StatCount];
        private readonly float[] _cachedValues = new float[StatCount];
        private readonly bool[] _isCacheValid = new bool[StatCount];
        private readonly List<StatModifier> _modifiers = new List<StatModifier>();

        /// <summary>Raised after the final value of a stat may have changed.</summary>
        public event Action<StatType> Changed;

        /// <summary>All active modifiers, in the order they were added.</summary>
        public IReadOnlyList<StatModifier> Modifiers => _modifiers;

        public float GetBase(StatType stat) => _baseValues[Index(stat)];

        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is negative or not finite.</exception>
        public void SetBase(StatType stat, float value)
        {
            if (value < 0f || float.IsNaN(value) || float.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Base values must be finite and not negative.");
            }

            _baseValues[Index(stat)] = value;
            Invalidate(stat);
        }

        /// <summary>Final value after all modifiers, never below 0.</summary>
        public float Get(StatType stat)
        {
            int index = Index(stat);
            if (!_isCacheValid[index])
            {
                _cachedValues[index] = Calculate(stat);
                _isCacheValid[index] = true;
            }

            return _cachedValues[index];
        }

        public void AddModifier(StatModifier modifier)
        {
            if (modifier.Source == null)
            {
                // default(StatModifier) bypasses the constructor's validation.
                throw new ArgumentException("Modifier has no source; create it with the constructor.", nameof(modifier));
            }

            _ = Index(modifier.Stat); // Validates the stat before storing the modifier.
            _modifiers.Add(modifier);
            Invalidate(modifier.Stat);
        }

        /// <summary>Removes every modifier applied by <paramref name="source"/>.</summary>
        /// <returns>How many modifiers were removed.</returns>
        public int RemoveModifiersFrom(object source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            var affected = new bool[StatCount];
            int removed = 0;

            for (int i = _modifiers.Count - 1; i >= 0; i--)
            {
                if (ReferenceEquals(_modifiers[i].Source, source))
                {
                    affected[Index(_modifiers[i].Stat)] = true;
                    _modifiers.RemoveAt(i);
                    removed++;
                }
            }

            for (int i = 0; i < StatCount; i++)
            {
                if (affected[i])
                {
                    Invalidate((StatType)i);
                }
            }

            return removed;
        }

        private float Calculate(StatType stat)
        {
            float flat = 0f;
            float increasedPercent = 0f;
            float moreMultiplier = 1f;

            for (int i = 0; i < _modifiers.Count; i++)
            {
                StatModifier modifier = _modifiers[i];
                if (modifier.Stat != stat)
                {
                    continue;
                }

                switch (modifier.Kind)
                {
                    case ModifierKind.Flat:
                        flat += modifier.Value;
                        break;
                    case ModifierKind.Increased:
                        increasedPercent += modifier.Value;
                        break;
                    case ModifierKind.More:
                        moreMultiplier *= 1f + (modifier.Value / 100f);
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown modifier kind {modifier.Kind}.");
                }
            }

            float value = (_baseValues[Index(stat)] + flat) * (1f + (increasedPercent / 100f)) * moreMultiplier;
            return Math.Max(0f, value);
        }

        private void Invalidate(StatType stat)
        {
            _isCacheValid[Index(stat)] = false;
            Changed?.Invoke(stat);
        }

        private static int Index(StatType stat)
        {
            int index = (int)stat;
            if (index < 0 || index >= StatCount)
            {
                throw new ArgumentOutOfRangeException(nameof(stat), stat, "Unknown stat.");
            }

            return index;
        }
    }
}
