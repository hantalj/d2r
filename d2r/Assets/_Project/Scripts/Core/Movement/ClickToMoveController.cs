using System;
using System.Numerics;
using D2R.Core.Timing;

namespace D2R.Core.Movement
{
    /// <summary>
    /// Turns "move" button state and the ground point under the cursor into destinations for an <see cref="IMover"/>.
    /// </summary>
    /// <remarks>
    /// A fresh press sends a destination immediately. While the button stays held, the
    /// destination follows the cursor, but is re-sent at most once per
    /// <see cref="ClickToMoveSettings.RepathIntervalSeconds"/> and only when the cursor moved
    /// at least <see cref="ClickToMoveSettings.MinRepathDistance"/>. That keeps pathfinding
    /// requests cheap without making movement feel laggy.
    /// </remarks>
    public sealed class ClickToMoveController
    {
        private readonly IMover _mover;
        private readonly IClock _clock;
        private readonly ClickToMoveSettings _settings;

        private bool _wasButtonHeld;
        private Vector3? _lastDestination;
        private double _lastDestinationTime;

        public ClickToMoveController(IMover mover, IClock clock, ClickToMoveSettings settings)
        {
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        /// <summary>Call once per frame.</summary>
        /// <param name="isButtonHeld">Whether the move button is currently down.</param>
        /// <param name="groundPoint">World point under the cursor, or <c>null</c> if the cursor is not over walkable ground.</param>
        public void Tick(bool isButtonHeld, Vector3? groundPoint)
        {
            bool justPressed = isButtonHeld && !_wasButtonHeld;
            _wasButtonHeld = isButtonHeld;

            if (!isButtonHeld || !groundPoint.HasValue)
            {
                return;
            }

            Vector3 target = groundPoint.Value;

            if (Vector3.Distance(target, _mover.Position) < _settings.MinMoveDistance)
            {
                return;
            }

            if (!justPressed && !ShouldRepath(target))
            {
                return;
            }

            _mover.MoveTo(target);
            _lastDestination = target;
            _lastDestinationTime = _clock.TimeSeconds;
        }

        private bool ShouldRepath(Vector3 target)
        {
            bool intervalElapsed = _clock.TimeSeconds - _lastDestinationTime >= _settings.RepathIntervalSeconds;
            bool cursorMoved = !_lastDestination.HasValue
                || Vector3.Distance(target, _lastDestination.Value) >= _settings.MinRepathDistance;

            return intervalElapsed && cursorMoved;
        }
    }
}
