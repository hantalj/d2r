using System.Collections;
using D2R.Game.Common;
using D2R.Game.Sandbox;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace D2R.Game.Tests.Cameras
{
    public sealed class IsometricCameraFollowTests : SandboxTestBase
    {
        private const float Tolerance = 0.01f;

        [Test]
        public void SnapToTarget_AtStart_CameraIsAboveAndBehindPlayer()
        {
            Vector3 offset = World.Camera.transform.position - World.Player.transform.position;

            Assert.That(offset.y, Is.GreaterThan(0f), "Camera should be above the player.");
            Assert.That(Vector3.Distance(offset, World.CameraFollow.Offset), Is.LessThan(Tolerance));
        }

        [Test]
        public void SnapToTarget_AtStart_CameraLooksAtPlayer()
        {
            Vector3 toPlayer = (World.Player.transform.position - World.Camera.transform.position).normalized;

            Assert.That(Vector3.Angle(World.Camera.transform.forward, toPlayer), Is.LessThan(0.1f));
        }

        [UnityTest]
        public IEnumerator LateUpdate_TargetMoves_KeepsSameOffset()
        {
            // A plain target, moved by the test, makes the frame timing exact. (The NavMeshAgent
            // moves the player at a different point in Unity's frame than this coroutine resumes,
            // so comparing against the walking player would be off by one frame of movement.)
            var target = new GameObject("Camera Target").transform;
            target.SetParent(World.Root.transform, false);
            World.CameraFollow.Configure(target);

            target.position = new Vector3(7f, 0f, -3f);
            yield return null; // LateUpdate runs at the end of this frame.

            Vector3 offset = World.Camera.transform.position - target.position;
            Assert.That(Vector3.Distance(offset, World.CameraFollow.Offset), Is.LessThan(Tolerance));
        }

        [UnityTest]
        public IEnumerator LateUpdate_PlayerWalks_CameraMovesWithPlayer()
        {
            Vector3 startCameraPosition = World.Camera.transform.position;
            Vector3 destination = SandboxWorld.PlayerSpawn + new Vector3(6f, 0f, 0f);

            World.Player.MoveTo(destination.ToNumerics(), SandboxWorld.PlayerWalkSpeed);
            yield return WaitFrames(60);

            Vector3 cameraMoved = World.Camera.transform.position - startCameraPosition;
            Assert.That(cameraMoved.x, Is.EqualTo(6f).Within(0.3f), "Camera should travel with the player.");
            Assert.That(cameraMoved.z, Is.EqualTo(0f).Within(0.3f));
        }
    }
}
