using System;

namespace D2R.Core.Movement
{
    /// <summary>Tuning values for <see cref="ClickToMoveController"/>.</summary>
    public sealed class ClickToMoveSettings
    {
        public const float DefaultRepathIntervalSeconds = 0.1f;
        public const float DefaultMinRepathDistance = 0.25f;
        public const float DefaultMinMoveDistance = 0.1f;
        public const float DefaultDoubleClickWindowSeconds = 0.3f;
        public const float DefaultDoubleClickMaxDistance = 1.5f;

        /// <param name="repathIntervalSeconds">While the button is held, minimum time between new destinations.</param>
        /// <param name="minRepathDistance">While the button is held, how far the cursor must move before a new destination is sent.</param>
        /// <param name="minMoveDistance">Clicks closer than this to the mover are ignored.</param>
        /// <param name="doubleClickWindowSeconds">Maximum time between the presses of a double-click (which runs).</param>
        /// <param name="doubleClickMaxDistance">Maximum world distance between the presses of a double-click.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when any value is negative, or a time window is not positive.</exception>
        public ClickToMoveSettings(
            float repathIntervalSeconds = DefaultRepathIntervalSeconds,
            float minRepathDistance = DefaultMinRepathDistance,
            float minMoveDistance = DefaultMinMoveDistance,
            float doubleClickWindowSeconds = DefaultDoubleClickWindowSeconds,
            float doubleClickMaxDistance = DefaultDoubleClickMaxDistance)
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

            if (doubleClickWindowSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(doubleClickWindowSeconds), doubleClickWindowSeconds, "Must be positive.");
            }

            if (doubleClickMaxDistance < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(doubleClickMaxDistance), doubleClickMaxDistance, "Must not be negative.");
            }

            RepathIntervalSeconds = repathIntervalSeconds;
            MinRepathDistance = minRepathDistance;
            MinMoveDistance = minMoveDistance;
            DoubleClickWindowSeconds = doubleClickWindowSeconds;
            DoubleClickMaxDistance = doubleClickMaxDistance;
        }

        public float RepathIntervalSeconds { get; }

        public float MinRepathDistance { get; }

        public float MinMoveDistance { get; }

        public float DoubleClickWindowSeconds { get; }

        public float DoubleClickMaxDistance { get; }
    }
}
