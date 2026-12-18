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
    /// <para>
    /// A single click walks; a double-click runs. The gait is chosen on each press and kept
    /// while the button stays held, so double-click-and-hold keeps running.
    /// </para>
    /// </remarks>
    public sealed class ClickToMoveController
    {
        private readonly IMover _mover;
        private readonly IClock _clock;
        private readonly ClickToMoveSettings _settings;
        private readonly MovementSpeeds _speeds;
        private readonly DoubleClickDetector _doubleClick;

        private bool _wasButtonHeld;
        private Vector3? _lastDestination;
        private double _lastDestinationTime;

        public ClickToMoveController(IMover mover, IClock clock, ClickToMoveSettings settings, MovementSpeeds speeds)
        {
            _mover = mover ?? throw new ArgumentNullException(nameof(mover));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _speeds = speeds ?? throw new ArgumentNullException(nameof(speeds));
            _doubleClick = new DoubleClickDetector(clock, settings.DoubleClickWindowSeconds, settings.DoubleClickMaxDistance);
        }

        /// <summary>Gait chosen by the most recent press.</summary>
        public Gait CurrentGait { get; private set; } = Gait.Walk;

        /// <summary>Call once per frame.</summary>
        /// <param name="isButtonHeld">Whether the move button is currently down.</param>
        /// <param name="groundPoint">World point under the cursor, or <c>null</c> if the cursor is not over walkable ground.</param>
        public void Tick(bool isButtonHeld, Vector3? groundPoint)
        {
            bool justPressed = isButtonHeld && !_wasButtonHeld;
            _wasButtonHeld = isButtonHeld;

            if (justPressed)
            {
                CurrentGait = _doubleClick.RegisterPress(groundPoint) ? Gait.Run : Gait.Walk;
            }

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

            _mover.MoveTo(target, _speeds.SpeedFor(CurrentGait));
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
