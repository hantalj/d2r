using System;
using System.Numerics;
using D2R.Core.Timing;

namespace D2R.Core.Movement
{
    /// <summary>
    /// Recognises a second press that comes quickly after the first and lands close to it.
    /// </summary>
    /// <remarks>
    /// Detection never delays the first press: it is reported as a single click straight away,
    /// and only the second press is reported as a double-click. A third quick press starts a
    /// new sequence rather than counting as another double-click.
    /// </remarks>
    public sealed class DoubleClickDetector
    {
        private readonly IClock _clock;
        private readonly float _windowSeconds;
        private readonly float _maxDistance;

        private bool _hasPendingFirstClick;
        private double _firstClickTime;
        private Vector3 _firstClickPoint;

        /// <param name="windowSeconds">Maximum time between the two presses.</param>
        /// <param name="maxDistance">Maximum world distance between the two press points.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="clock"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the window is not positive or the distance is negative.</exception>
        public DoubleClickDetector(IClock clock, float windowSeconds, float maxDistance)
        {
            if (windowSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(windowSeconds), windowSeconds, "Must be positive.");
            }

            if (maxDistance < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDistance), maxDistance, "Must not be negative.");
            }

            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _windowSeconds = windowSeconds;
            _maxDistance = maxDistance;
        }

        /// <summary>Records a press and reports whether it completes a double-click.</summary>
        /// <param name="point">World point pressed, or <c>null</c> if not over the ground (never part of a double-click).</param>
        public bool RegisterPress(Vector3? point)
        {
            double now = _clock.TimeSeconds;

            if (!point.HasValue)
            {
                _hasPendingFirstClick = false;
                return false;
            }

            bool isDoubleClick = _hasPendingFirstClick
                && now - _firstClickTime <= _windowSeconds
                && Vector3.Distance(point.Value, _firstClickPoint) <= _maxDistance;

            if (isDoubleClick)
            {
                _hasPendingFirstClick = false;
                return true;
            }

            _hasPendingFirstClick = true;
            _firstClickTime = now;
            _firstClickPoint = point.Value;
            return false;
        }
    }
}
