using System;

namespace D2R.Core.Movement
{
    /// <summary>Tuning values for <see cref="ClickToMoveController"/>.</summary>
    public sealed class ClickToMoveSettings
    {
        public const float DefaultRepathIntervalSeconds = 0.1f;
        public const float DefaultMinRepathDistance = 0.25f;
        public const float DefaultMinMoveDistance = 0.1f;

        /// <param name="repathIntervalSeconds">While the button is held, minimum time between new destinations.</param>
        /// <param name="minRepathDistance">While the button is held, how far the cursor must move before a new destination is sent.</param>
        /// <param name="minMoveDistance">Clicks closer than this to the mover are ignored.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value is negative, or the interval is not positive.</exception>
        public ClickToMoveSettings(
            float repathIntervalSeconds = DefaultRepathIntervalSeconds,
            float minRepathDistance = DefaultMinRepathDistance,
            float minMoveDistance = DefaultMinMoveDistance)
        {
            if (repathIntervalSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(repathIntervalSeconds), repathIntervalSeconds, "Must be positive.");
            }

            if (minRepathDistance < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(minRepathDistance), minRepathDistance, "Must not be negative.");
            }

            if (minMoveDistance < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(minMoveDistance), minMoveDistance, "Must not be negative.");
            }

            RepathIntervalSeconds = repathIntervalSeconds;
            MinRepathDistance = minRepathDistance;
            MinMoveDistance = minMoveDistance;
        }

        public float RepathIntervalSeconds { get; }

        public float MinRepathDistance { get; }

        public float MinMoveDistance { get; }
    }
}
