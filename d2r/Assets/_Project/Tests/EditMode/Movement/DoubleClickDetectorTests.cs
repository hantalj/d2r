using System;
using System.Numerics;
using D2R.Core.Movement;
using D2R.Core.Tests.TestDoubles;
using NUnit.Framework;

namespace D2R.Core.Tests.Movement
{
    public sealed class DoubleClickDetectorTests
    {
        private const float Window = 0.3f;
        private const float MaxDistance = 1.5f;

        private static readonly Vector3 Point = new Vector3(2f, 0f, 3f);

        private FakeClock _clock;
        private DoubleClickDetector _detector;

        [SetUp]
        public void SetUp()
        {
            _clock = new FakeClock();
            _detector = new DoubleClickDetector(_clock, Window, MaxDistance);
        }

        [Test]
        public void RegisterPress_FirstPress_IsNotDoubleClick()
        {
            Assert.That(_detector.RegisterPress(Point), Is.False);
        }

        [Test]
        public void RegisterPress_SecondPressWithinWindowAtSamePoint_IsDoubleClick()
        {
            _detector.RegisterPress(Point);
            _clock.Advance(Window / 2f);

            Assert.That(_detector.RegisterPress(Point), Is.True);
        }

        [Test]
        public void RegisterPress_SecondPressExactlyAtWindow_IsDoubleClick()
        {
            _detector.RegisterPress(Point);
            _clock.Advance(Window);

            Assert.That(_detector.RegisterPress(Point), Is.True);
        }

        [Test]
        public void RegisterPress_SecondPressAfterWindow_IsNotDoubleClick()
        {
            _detector.RegisterPress(Point);
            _clock.Advance(Window * 1.5f);

            Assert.That(_detector.RegisterPress(Point), Is.False);
        }

        [Test]
        public void RegisterPress_SecondPressWithinMaxDistance_IsDoubleClick()
        {
            _detector.RegisterPress(Point);
            _clock.Advance(Window / 2f);

            Assert.That(_detector.RegisterPress(Point + new Vector3(MaxDistance * 0.9f, 0f, 0f)), Is.True);
        }

        [Test]
        public void RegisterPress_SecondPressTooFarAway_IsNotDoubleClick()
        {
            _detector.RegisterPress(Point);
            _clock.Advance(Window / 2f);

            Assert.That(_detector.RegisterPress(Point + new Vector3(MaxDistance * 2f, 0f, 0f)), Is.False);
        }

        [Test]
        public void RegisterPress_ThirdQuickPress_StartsNewSequence()
        {
            _detector.RegisterPress(Point);
            _clock.Advance(0.05);
            _detector.RegisterPress(Point);

            _clock.Advance(0.05);
            bool third = _detector.RegisterPress(Point);
            _clock.Advance(0.05);
            bool fourth = _detector.RegisterPress(Point);

            Assert.That(third, Is.False, "A triple click is not a second double-click.");
            Assert.That(fourth, Is.True, "Presses three and four form a new double-click.");
        }

        [Test]
        public void RegisterPress_FarSecondPress_BecomesFirstOfNewSequence()
        {
            Vector3 farPoint = Point + new Vector3(10f, 0f, 0f);
            _detector.RegisterPress(Point);
            _clock.Advance(0.05);
            _detector.RegisterPress(farPoint);

            _clock.Advance(0.05);

            Assert.That(_detector.RegisterPress(farPoint), Is.True);
        }

        [Test]
        public void RegisterPress_PressOffGround_IsNeverPartOfDoubleClick()
        {
            _detector.RegisterPress(null);
            _clock.Advance(0.05);
            bool afterOffGround = _detector.RegisterPress(Point);
            _clock.Advance(0.05);
            bool offGroundSecond = _detector.RegisterPress(null);

            Assert.That(afterOffGround, Is.False);
            Assert.That(offGroundSecond, Is.False);
        }

        [Test]
        public void Constructor_InvalidArguments_Throw()
        {
            Assert.Throws<ArgumentNullException>(() => new DoubleClickDetector(null, Window, MaxDistance));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DoubleClickDetector(_clock, 0f, MaxDistance));
            Assert.Throws<ArgumentOutOfRangeException>(() => new DoubleClickDetector(_clock, Window, -1f));
        }
    }
}
