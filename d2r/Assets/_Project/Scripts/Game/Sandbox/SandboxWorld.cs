using D2R.Game.Cameras;
using D2R.Game.Movement;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace D2R.Game.Sandbox
{
    /// <summary>
    /// Builds a small test level in code: flat ground, a wall, a few pillars, a baked NavMesh,
    /// a click-to-move player and an isometric camera. Shared by the editor's sandbox scene
    /// builder and PlayMode tests, so both always use the same layout.
    /// </summary>
    public sealed class SandboxWorld
    {
        /// <summary>Width and depth of the square ground, centred on the origin.</summary>
        public const float GroundSize = 40f;

        public const float PlayerWalkSpeed = ClickToMoveInput.DefaultWalkSpeed;

        /// <summary>Where the player's feet start: south of the wall.</summary>
        public static readonly Vector3 PlayerSpawn = new Vector3(0f, 0f, -8f);

        /// <summary>A wall across the middle (along X at Z = 0) that paths must go around.</summary>
        public static readonly Vector3 WallCenter = new Vector3(0f, 1f, 0f);
        public static readonly Vector3 WallSize = new Vector3(10f, 2f, 0.5f);

        private static readonly Vector3[] PillarPositions =
        {
            new Vector3(12f, 1f, 10f),
            new Vector3(-12f, 1f, 8f),
            new Vector3(10f, 1f, -14f),
        };

        private const float PlayerHeight = 2f;

        // At 1000 m/s² the agent reaches run speed in under 0.01 s and brakes within ~4 cm,
        // so auto-braking near the destination is not noticeable.
        private const float SnappyAcceleration = 1000f;

        private SandboxWorld(GameObject root, NavMeshMover player, ClickToMoveInput clickToMove, Camera camera, IsometricCameraFollow cameraFollow)
        {
            Root = root;
            Player = player;
            ClickToMove = clickToMove;
            Camera = camera;
            CameraFollow = cameraFollow;
        }

        public GameObject Root { get; }

        public NavMeshMover Player { get; }

        public ClickToMoveInput ClickToMove { get; }

        public Camera Camera { get; }

        public IsometricCameraFollow CameraFollow { get; }

        public static SandboxWorld Create(InputActionProperty moveAction, InputActionProperty pointAction)
        {
            var root = new GameObject("Sandbox");

            CreateLevelGeometry(root.transform);
            BakeNavMesh(root);

            Camera camera = CreateCamera(root.transform, out IsometricCameraFollow cameraFollow);
            NavMeshMover player = CreatePlayer(root.transform, camera, moveAction, pointAction, out ClickToMoveInput clickToMove);

            cameraFollow.Configure(player.transform);
            cameraFollow.SnapToTarget();

            // Colliders created or moved this frame aren't visible to raycasts until physics
            // syncs transforms; do it now so the world is clickable immediately.
            Physics.SyncTransforms();

            return new SandboxWorld(root, player, clickToMove, camera, cameraFollow);
        }

        private static void CreateLevelGeometry(Transform parent)
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(parent, false);
            ground.transform.localScale = new Vector3(GroundSize / 10f, 1f, GroundSize / 10f); // Plane is 10x10 units.

            CreateObstacle(parent, "Wall", WallCenter, WallSize);

            for (int i = 0; i < PillarPositions.Length; i++)
            {
                CreateObstacle(parent, $"Pillar {i + 1}", PillarPositions[i], new Vector3(2f, 2f, 2f));
            }
        }

        private static void CreateObstacle(Transform parent, string name, Vector3 position, Vector3 size)
        {
            GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obstacle.name = name;
            obstacle.transform.SetParent(parent, false);
            obstacle.transform.localPosition = position;
            obstacle.transform.localScale = size;
        }

        private static void BakeNavMesh(GameObject root)
        {
            var surface = root.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            // Colliders rather than render meshes: works the same with or without a GPU (batch mode).
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
        }

        private static Camera CreateCamera(Transform parent, out IsometricCameraFollow follow)
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.SetParent(parent, false);

            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 40f;
            follow = cameraObject.AddComponent<IsometricCameraFollow>();
            return camera;
        }

        private static NavMeshMover CreatePlayer(
            Transform parent,
            Camera camera,
            InputActionProperty moveAction,
            InputActionProperty pointAction,
            out ClickToMoveInput clickToMove)
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            // Configure everything while inactive so Awake/OnEnable see complete references.
            player.SetActive(false);
            player.transform.SetParent(parent, false);
            player.transform.localPosition = PlayerSpawn + (Vector3.up * (PlayerHeight / 2f));
            // Keep the pointer ray from hitting the player instead of the ground.
            player.layer = LayerMask.NameToLayer("Ignore Raycast");

            var agent = player.AddComponent<NavMeshAgent>();
            agent.baseOffset = PlayerHeight / 2f; // Capsule pivot is at its centre.
            agent.height = PlayerHeight;
            agent.radius = 0.5f;
            agent.speed = PlayerWalkSpeed;
            // "Snappy" ARPG feel: full speed within a frame. Lower Acceleration on the
            // NavMeshAgent in the Inspector to bring back a gradual start. Facing is made
            // instant by NavMeshMover; AngularSpeed only applies if that is switched off.
            agent.acceleration = SnappyAcceleration;
            agent.angularSpeed = 720f;
            agent.stoppingDistance = 0.1f;

            var mover = player.AddComponent<NavMeshMover>();
            clickToMove = player.AddComponent<ClickToMoveInput>();
            clickToMove.Configure(moveAction, pointAction, camera, mover);

            player.SetActive(true);
            return mover;
        }
    }
}
