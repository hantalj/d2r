using System.Collections;
using D2R.Game.Common;
using D2R.Game.Sandbox;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.TestTools;

namespace D2R.Game.Tests.Movement
{
    public sealed class NavMeshMoverTests : SandboxTestBase
    {
        private const float ArrivalTolerance = 0.3f;

        [UnityTest]
        public IEnumerator MoveTo_OpenGround_ReachesDestination()
        {
            Vector3 destination = SandboxWorld.PlayerSpawn + new Vector3(6f, 0f, 0f);

            World.Player.MoveTo(destination.ToNumerics());
            yield return WaitUntil(() => HorizontalDistanceToPlayer(destination) < ArrivalTolerance);

            Assert.That(HorizontalDistanceToPlayer(destination), Is.LessThan(ArrivalTolerance));
        }

        [UnityTest]
        public IEnumerator MoveTo_BehindWall_PathsAroundWallAndArrives()
        {
            // Straight north from spawn would go through the wall at Z = 0.
            Vector3 destination = new Vector3(SandboxWorld.PlayerSpawn.x, 0f, 8f);
            var agent = World.Player.GetComponent<NavMeshAgent>();

            World.Player.MoveTo(destination.ToNumerics());
            yield return WaitUntil(() => !agent.pathPending);

            Assert.That(agent.path.corners.Length, Is.GreaterThan(2), "Path should bend around the wall, not go straight.");

            yield return WaitUntil(() => HorizontalDistanceToPlayer(destination) < ArrivalTolerance);

            Assert.That(HorizontalDistanceToPlayer(destination), Is.LessThan(ArrivalTolerance));
        }

        [Test]
        public void Position_StandingAtSpawn_ReturnsFeetOnGround()
        {
            Vector3 position = World.Player.Position.ToUnity();

            Assert.That(Vector3.Distance(position, SandboxWorld.PlayerSpawn), Is.LessThan(0.1f));
        }
    }
}
