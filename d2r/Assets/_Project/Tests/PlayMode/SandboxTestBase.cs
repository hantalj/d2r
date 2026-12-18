using System;
using System.Collections;
using D2R.Game.Sandbox;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace D2R.Game.Tests
{
    /// <summary>
    /// Base for PlayMode tests that need a <see cref="SandboxWorld"/>. Simulates input with the
    /// Input System's test fixture and fixes the frame time so movement is deterministic.
    /// </summary>
    public abstract class SandboxTestBase
    {
        /// <summary>Simulated seconds per frame. Each frame advances game time by exactly this.</summary>
        protected const float FrameSeconds = 1f / 30f;

        /// <summary>Upper bound for any wait, so a broken test fails instead of hanging.</summary>
        protected const int MaxWaitFrames = 30 * 10;

        private readonly InputTestFixture _input = new InputTestFixture();

        protected SandboxWorld World { get; private set; }

        protected InputTestFixture Input => _input;

        protected Mouse Mouse { get; private set; }

        [SetUp]
        public void SetUpSandbox()
        {
            // Replaces the real input system with an isolated, simulated one for this test.
            _input.Setup();
            Mouse = InputSystem.AddDevice<Mouse>();

            Time.captureDeltaTime = FrameSeconds;

            var moveAction = new InputAction("Move", InputActionType.Button, "<Mouse>/leftButton");
            var pointAction = new InputAction("Point", InputActionType.Value, "<Pointer>/position");
            World = SandboxWorld.Create(new InputActionProperty(moveAction), new InputActionProperty(pointAction));
        }

        [TearDown]
        public void TearDownSandbox()
        {
            if (World != null)
            {
                Object.DestroyImmediate(World.Root);
            }

            Time.captureDeltaTime = 0f;
            _input.TearDown();
        }

        /// <summary>Waits frame by frame until <paramref name="condition"/> holds or the frame limit is hit.</summary>
        protected static IEnumerator WaitUntil(Func<bool> condition, int maxFrames = MaxWaitFrames)
        {
            for (int frame = 0; frame < maxFrames && !condition(); frame++)
            {
                yield return null;
            }
        }

        protected static IEnumerator WaitFrames(int frames)
        {
            for (int frame = 0; frame < frames; frame++)
            {
                yield return null;
            }
        }

        /// <summary>Presses and releases the left mouse button over <paramref name="worldPoint"/>, one frame apart.</summary>
        protected IEnumerator Click(Vector3 worldPoint)
        {
            Input.Set(Mouse.position, ScreenPointOf(worldPoint));
            Input.Press(Mouse.leftButton);
            yield return null;
            Input.Release(Mouse.leftButton);
            yield return null;
        }

        /// <summary>Average horizontal speed of the player over the next <paramref name="frames"/> frames.</summary>
        protected IEnumerator MeasurePlayerSpeed(int frames, Action<float> result)
        {
            Vector3 start = PlayerFeet;
            yield return WaitFrames(frames);
            Vector3 delta = PlayerFeet - start;
            result(new Vector2(delta.x, delta.z).magnitude / (frames * FrameSeconds));
        }

        protected Vector3 PlayerFeet =>
            World.Player.transform.position - (Vector3.up * World.Player.GetComponent<NavMeshAgent>().baseOffset);

        /// <summary>Distance between the player's feet and <paramref name="point"/>, ignoring height.</summary>
        protected float HorizontalDistanceToPlayer(Vector3 point)
        {
            Vector3 feet = PlayerFeet;
            return Vector2.Distance(new Vector2(feet.x, feet.z), new Vector2(point.x, point.z));
        }

        protected Vector2 ScreenPointOf(Vector3 worldPoint) => World.Camera.WorldToScreenPoint(worldPoint);
    }
}
