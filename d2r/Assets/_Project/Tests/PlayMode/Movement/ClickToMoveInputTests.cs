using System.Collections;
using D2R.Game.Sandbox;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace D2R.Game.Tests.Movement
{
    public sealed class ClickToMoveInputTests : SandboxTestBase
    {
        private const float ArrivalTolerance = 0.3f;

        [Test]
        public void TryGetGroundPoint_PointerOverGround_ReturnsPointUnderPointer()
        {
            Vector3 target = SandboxWorld.PlayerSpawn + new Vector3(4f, 0f, 2f);

            bool found = World.ClickToMove.TryGetGroundPoint(ScreenPointOf(target), out Vector3 groundPoint);

            Assert.That(found, Is.True);
            Assert.That(Vector3.Distance(groundPoint, target), Is.LessThan(0.2f));
        }

        [Test]
        public void TryGetGroundPoint_PointerAtSky_ReturnsFalse()
        {
            // Look straight up so nothing is under the pointer.
            World.CameraFollow.enabled = false;
            World.Camera.transform.rotation = Quaternion.LookRotation(Vector3.up);
            var screenCentre = new Vector2(World.Camera.pixelWidth / 2f, World.Camera.pixelHeight / 2f);

            bool found = World.ClickToMove.TryGetGroundPoint(screenCentre, out _);

            Assert.That(found, Is.False);
        }

        [UnityTest]
        public IEnumerator Click_OnGround_PlayerWalksToClickedPoint()
        {
            Vector3 target = SandboxWorld.PlayerSpawn + new Vector3(-5f, 0f, 3f);

            Input.Set(Mouse.position, ScreenPointOf(target));
            Input.Press(Mouse.leftButton);
            yield return null;
            Input.Release(Mouse.leftButton);

            yield return WaitUntil(() => HorizontalDistanceToPlayer(target) < ArrivalTolerance);

            Assert.That(HorizontalDistanceToPlayer(target), Is.LessThan(ArrivalTolerance));
        }

        [UnityTest]
        public IEnumerator Click_ThenRelease_PlayerStopsAtClickedPointWhileCursorStays()
        {
            Vector3 target = SandboxWorld.PlayerSpawn + new Vector3(4f, 0f, 0f);

            Input.Set(Mouse.position, ScreenPointOf(target));
            Input.Press(Mouse.leftButton);
            yield return null;
            Input.Release(Mouse.leftButton);

            // The camera follows the player, so the world point under the unmoved cursor keeps
            // shifting. After release that must not matter: the player stops at the clicked point.
            yield return WaitFrames(60);

            Assert.That(HorizontalDistanceToPlayer(target), Is.LessThan(ArrivalTolerance));
        }

        [UnityTest]
        public IEnumerator Hold_CursorStillAheadOfPlayer_PlayerKeepsWalking()
        {
            Vector3 firstTarget = SandboxWorld.PlayerSpawn + new Vector3(3f, 0f, 0f);

            Input.Set(Mouse.position, ScreenPointOf(firstTarget));
            Input.Press(Mouse.leftButton);

            // While held, the camera follows the player, so the cursor keeps pointing ahead
            // and the destination keeps being pushed further along.
            yield return WaitFrames(60);

            Assert.That(PlayerFeet.x, Is.GreaterThan(firstTarget.x + 2f));
        }

        [UnityTest]
        public IEnumerator NoClick_PlayerStaysAtSpawn()
        {
            Input.Set(Mouse.position, ScreenPointOf(SandboxWorld.PlayerSpawn + new Vector3(5f, 0f, 0f)));

            yield return WaitFrames(30);

            Assert.That(HorizontalDistanceToPlayer(SandboxWorld.PlayerSpawn), Is.LessThan(0.05f));
        }
    }
}
