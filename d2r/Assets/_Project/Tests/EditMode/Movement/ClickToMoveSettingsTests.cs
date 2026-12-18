using System;
using D2R.Core.Movement;
using NUnit.Framework;

namespace D2R.Core.Tests.Movement
{
    public sealed class ClickToMoveSettingsTests
    {
        [Test]
        public void Constructor_NoArguments_UsesDefaults()
        {
            var settings = new ClickToMoveSettings();

            Assert.That(settings.RepathIntervalSeconds, Is.EqualTo(ClickToMoveSettings.DefaultRepathIntervalSeconds));
            Assert.That(settings.MinRepathDistance, Is.EqualTo(ClickToMoveSettings.DefaultMinRepathDistance));
            Assert.That(settings.MinMoveDistance, Is.EqualTo(ClickToMoveSettings.DefaultMinMoveDistance));
            Assert.That(settings.DoubleClickWindowSeconds, Is.EqualTo(ClickToMoveSettings.DefaultDoubleClickWindowSeconds));
            Assert.That(settings.DoubleClickMaxDistance, Is.EqualTo(ClickToMoveSettings.DefaultDoubleClickMaxDistance));
        }

        [TestCase(0f)]
        [TestCase(-0.1f)]
        public void Constructor_NonPositiveDoubleClickWindow_Throws(float window)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ClickToMoveSettings(doubleClickWindowSeconds: window));
        }

        [Test]
        public void Constructor_NegativeDoubleClickDistance_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ClickToMoveSettings(doubleClickMaxDistance: -1f));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void Constructor_NonPositiveRepathInterval_Throws(float interval)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ClickToMoveSettings(repathIntervalSeconds: interval));
        }

        [Test]
        public void Constructor_NegativeMinRepathDistance_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ClickToMoveSettings(minRepathDistance: -0.1f));
        }

        [Test]
        public void Constructor_NegativeMinMoveDistance_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ClickToMoveSettings(minMoveDistance: -0.1f));
        }

        [Test]
        public void Constructor_ZeroDistances_AreAllowed()
        {
            var settings = new ClickToMoveSettings(minRepathDistance: 0f, minMoveDistance: 0f);

            Assert.That(settings.MinRepathDistance, Is.Zero);
            Assert.That(settings.MinMoveDistance, Is.Zero);
        }
    }
}
