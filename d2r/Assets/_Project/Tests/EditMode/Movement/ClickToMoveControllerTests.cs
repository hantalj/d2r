using System;
using System.Numerics;
using D2R.Core.Movement;
using D2R.Core.Tests.TestDoubles;
using NUnit.Framework;

namespace D2R.Core.Tests.Movement
{
    public sealed class ClickToMoveControllerTests
    {
        private const float RepathInterval = 0.1f;
        private const float MinRepathDistance = 0.25f;
        private const float MinMoveDistance = 0.1f;
        private const float DoubleClickWindow = 0.3f;
        private const float DoubleClickMaxDistance = 1.5f;
        private const float WalkSpeed = 4f;
        private const float RunSpeed = WalkSpeed * 1.5f;

        private static readonly Vector3 PointA = new Vector3(5f, 0f, 5f);
        private static readonly Vector3 PointB = new Vector3(10f, 0f, 2f);

        private FakeMover _mover;
        private FakeClock _clock;
        private ClickToMoveController _controller;

        [SetUp]
        public void SetUp()
        {
            _mover = new FakeMover { Position = Vector3.Zero };
            _clock = new FakeClock();
            var settings = new ClickToMoveSettings(
                RepathInterval, MinRepathDistance, MinMoveDistance, DoubleClickWindow, DoubleClickMaxDistance);
            _controller = new ClickToMoveController(_mover, _clock, settings, new MovementSpeeds(WalkSpeed, 1.5f));
        }

        [Test]
        public void Tick_ButtonPressedOverGround_MovesToPointImmediately()
        {
            _controller.Tick(isButtonHeld: true, PointA);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA }));
        }

        [Test]
        public void Tick_ButtonNotHeld_DoesNotMove()
        {
            _controller.Tick(isButtonHeld: false, PointA);

            Assert.That(_mover.Destinations, Is.Empty);
        }

        [Test]
        public void Tick_PointerNotOverGround_DoesNotMove()
        {
            _controller.Tick(isButtonHeld: true, groundPoint: null);

            Assert.That(_mover.Destinations, Is.Empty);
        }

        [Test]
        public void Tick_ClickAtMoversFeet_DoesNotMove()
        {
            var nearFeet = new Vector3(MinMoveDistance / 2f, 0f, 0f);

            _controller.Tick(isButtonHeld: true, nearFeet);

            Assert.That(_mover.Destinations, Is.Empty);
        }

        [Test]
        public void Tick_HeldBeforeRepathInterval_DoesNotSendNewDestination()
        {
            _controller.Tick(isButtonHeld: true, PointA);

            _clock.Advance(RepathInterval / 2f);
            _controller.Tick(isButtonHeld: true, PointB);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA }));
        }

        [Test]
        public void Tick_HeldAfterRepathInterval_FollowsCursor()
        {
            _controller.Tick(isButtonHeld: true, PointA);

            _clock.Advance(RepathInterval);
            _controller.Tick(isButtonHeld: true, PointB);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA, PointB }));
        }

        [Test]
        public void Tick_HeldButCursorBarelyMoved_DoesNotSendNewDestination()
        {
            _controller.Tick(isButtonHeld: true, PointA);
            var slightlyMoved = PointA + new Vector3(MinRepathDistance / 2f, 0f, 0f);

            _clock.Advance(RepathInterval * 5f);
            _controller.Tick(isButtonHeld: true, slightlyMoved);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA }));
        }

        [Test]
        public void Tick_PressedAgainWithinRepathInterval_MovesImmediately()
        {
            _controller.Tick(isButtonHeld: true, PointA);
            _controller.Tick(isButtonHeld: false, PointA);

            _clock.Advance(RepathInterval / 10f);
            _controller.Tick(isButtonHeld: true, PointB);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA, PointB }));
        }

        [Test]
        public void Tick_AfterRelease_StopsFollowingCursor()
        {
            _controller.Tick(isButtonHeld: true, PointA);
            _controller.Tick(isButtonHeld: false, PointA);

            _clock.Advance(RepathInterval * 5f);
            _controller.Tick(isButtonHeld: false, PointB);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA }));
        }

        [Test]
        public void Tick_PressedOffGroundThenDraggedOntoGround_Moves()
        {
            _controller.Tick(isButtonHeld: true, groundPoint: null);

            _clock.Advance(RepathInterval);
            _controller.Tick(isButtonHeld: true, PointA);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA }));
        }

        [Test]
        public void Tick_SingleClick_WalksAndReportsWalkGait()
        {
            _controller.Tick(isButtonHeld: true, PointA);

            Assert.That(_mover.Speeds, Is.EqualTo(new[] { WalkSpeed }));
            Assert.That(_controller.CurrentGait, Is.EqualTo(Gait.Walk));
        }

        [Test]
        public void Tick_DoubleClick_FirstClickWalksSecondClickRuns()
        {
            Click(PointA);
            _clock.Advance(DoubleClickWindow / 2f);
            Click(PointA);

            Assert.That(_mover.Speeds, Is.EqualTo(new[] { WalkSpeed, RunSpeed }));
            Assert.That(_controller.CurrentGait, Is.EqualTo(Gait.Run));
        }

        [Test]
        public void Tick_DoubleClickThenHold_KeepsRunningWhenFollowingCursor()
        {
            Click(PointA);
            _clock.Advance(DoubleClickWindow / 2f);
            _controller.Tick(isButtonHeld: true, PointA);

            _clock.Advance(RepathInterval * 2f);
            _controller.Tick(isButtonHeld: true, PointB);

            Assert.That(_mover.Destinations, Is.EqualTo(new[] { PointA, PointA, PointB }));
            Assert.That(_mover.Speeds, Is.EqualTo(new[] { WalkSpeed, RunSpeed, RunSpeed }));
        }

        [Test]
        public void Tick_SingleClickAfterRunning_WalksAgain()
        {
            Click(PointA);
            _clock.Advance(DoubleClickWindow / 2f);
            Click(PointA);

            _clock.Advance(DoubleClickWindow * 2f);
            Click(PointB);

            Assert.That(_mover.Speeds, Is.EqualTo(new[] { WalkSpeed, RunSpeed, WalkSpeed }));
            Assert.That(_controller.CurrentGait, Is.EqualTo(Gait.Walk));
        }

        [Test]
        public void Tick_TwoQuickClicksFarApart_BothWalk()
        {
            Click(PointA);
            _clock.Advance(DoubleClickWindow / 2f);
            Click(PointB);

            Assert.That(_mover.Speeds, Is.EqualTo(new[] { WalkSpeed, WalkSpeed }));
        }

        [Test]
        public void Constructor_NullDependency_Throws()
        {
            var settings = new ClickToMoveSettings();
            var speeds = new MovementSpeeds(WalkSpeed);

            Assert.Throws<ArgumentNullException>(() => new ClickToMoveController(null, _clock, settings, speeds));
            Assert.Throws<ArgumentNullException>(() => new ClickToMoveController(_mover, null, settings, speeds));
            Assert.Throws<ArgumentNullException>(() => new ClickToMoveController(_mover, _clock, null, speeds));
            Assert.Throws<ArgumentNullException>(() => new ClickToMoveController(_mover, _clock, settings, null));
        }

        /// <summary>Press and release in consecutive frames at <paramref name="point"/>.</summary>
        private void Click(Vector3 point)
        {
            _controller.Tick(isButtonHeld: true, point);
            _controller.Tick(isButtonHeld: false, point);
        }
    }
}
