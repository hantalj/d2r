using System.Collections;
using D2R.Core.Movement;
using D2R.Game.Sandbox;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace D2R.Game.Tests.Movement
{
    /// <summary>
    /// End-to-end checks of how movement feels: how fast it responds, walk vs run speed
    /// and turning. Uses simulated mouse input against the sandbox world.
    /// </summary>
    public sealed class MovementFeelTests : SandboxTestBase
    {
        private const int MeasureFrames = 6;
        private const float SpeedTolerance = 0.05f; // 5%

        private static readonly Vector3 FarEast = SandboxWorld.PlayerSpawn + new Vector3(14f, 0f, 0f);

        [UnityTest]
        public IEnumerator Click_ReachesFullWalkSpeedImmediately()
        {
            float speed = 0f;

            // Click() takes two frames; measuring right after shows there is no ramp-up.
            yield return Click(FarEast);
            yield return MeasurePlayerSpeed(MeasureFrames, s => speed = s);

            Assert.That(speed, Is.EqualTo(SandboxWorld.PlayerWalkSpeed).Within(SandboxWorld.PlayerWalkSpeed * SpeedTolerance));
        }

        [UnityTest]
        public IEnumerator DoubleClick_RunsAtRunMultiplierTimesWalkSpeed()
        {
            float speed = 0f;
            float expectedRunSpeed = SandboxWorld.PlayerWalkSpeed * MovementSpeeds.DefaultRunMultiplier;

            yield return Click(FarEast);
            yield return Click(FarEast);
            yield return MeasurePlayerSpeed(MeasureFrames, s => speed = s);

            Assert.That(speed, Is.EqualTo(expectedRunSpeed).Within(expectedRunSpeed * SpeedTolerance));
        }

        [UnityTest]
        public IEnumerator SingleClickAfterRunning_WalksAgain()
        {
            float speed = 0f;

            yield return Click(FarEast);
            yield return Click(FarEast);
            yield return WaitFrames(15); // Well past the double-click window.
            yield return Click(FarEast);
            yield return MeasurePlayerSpeed(MeasureFrames, s => speed = s);

            Assert.That(speed, Is.EqualTo(SandboxWorld.PlayerWalkSpeed).Within(SandboxWorld.PlayerWalkSpeed * SpeedTolerance));
        }

        [UnityTest]
        public IEnumerator ClickBehindWhileWalking_FacesNewDirectionWithinTwoFrames()
        {
            yield return Click(FarEast);
            yield return WaitFrames(10);
            Assert.That(Vector3.Dot(World.Player.transform.forward, Vector3.right), Is.GreaterThan(0.95f), "Should face east while walking east.");

            Vector3 west = PlayerFeet + new Vector3(-8f, 0f, 0f);
            yield return Click(west);

            Assert.That(Vector3.Dot(World.Player.transform.forward, Vector3.left), Is.GreaterThan(0.95f), "Should face west right after clicking west.");
        }
    }
}
