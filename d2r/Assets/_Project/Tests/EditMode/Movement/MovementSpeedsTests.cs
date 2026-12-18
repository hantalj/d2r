using System;
using D2R.Core.Movement;
using NUnit.Framework;

namespace D2R.Core.Tests.Movement
{
    public sealed class MovementSpeedsTests
    {
        [Test]
        public void RunSpeed_DefaultMultiplier_IsOneAndAHalfTimesWalk()
        {
            var speeds = new MovementSpeeds(walkSpeed: 4f);

            Assert.That(speeds.RunSpeed, Is.EqualTo(6f).Within(1e-5f));
        }

        [Test]
        public void RunSpeed_CustomMultiplier_ScalesWalkSpeed()
        {
            var speeds = new MovementSpeeds(walkSpeed: 5f, runMultiplier: 2f);

            Assert.That(speeds.RunSpeed, Is.EqualTo(10f).Within(1e-5f));
        }

        [TestCase(Gait.Walk, 4f)]
        [TestCase(Gait.Run, 6f)]
        public void SpeedFor_Gait_ReturnsMatchingSpeed(Gait gait, float expected)
        {
            var speeds = new MovementSpeeds(walkSpeed: 4f);

            Assert.That(speeds.SpeedFor(gait), Is.EqualTo(expected).Within(1e-5f));
        }

        [Test]
        public void Constructor_MultiplierOfOne_IsAllowed()
        {
            var speeds = new MovementSpeeds(walkSpeed: 4f, runMultiplier: 1f);

            Assert.That(speeds.RunSpeed, Is.EqualTo(speeds.WalkSpeed));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void Constructor_NonPositiveWalkSpeed_Throws(float walkSpeed)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MovementSpeeds(walkSpeed));
        }

        [Test]
        public void Constructor_MultiplierBelowOne_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MovementSpeeds(walkSpeed: 4f, runMultiplier: 0.9f));
        }
    }
}
