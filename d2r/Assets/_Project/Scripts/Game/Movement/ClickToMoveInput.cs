using D2R.Core.Movement;
using D2R.Game.Common;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace D2R.Game.Movement
{
    /// <summary>
    /// Reads the move button and pointer, finds the walkable ground under the pointer and feeds
    /// both into a <see cref="ClickToMoveController"/>. All "when to move" decisions live in Core.
    /// </summary>
    public sealed class ClickToMoveInput : MonoBehaviour
    {
        public const float DefaultWalkSpeed = 6f;

        [Header("Input")]
        [SerializeField] private InputActionProperty _moveAction;
        [SerializeField] private InputActionProperty _pointAction;

        [Header("References")]
        [SerializeField] private Camera _camera;
        [SerializeField] private NavMeshMover _mover;

        [Header("Ground detection")]
        [Tooltip("Layers the pointer ray can hit. Excludes 'Ignore Raycast' so the player never blocks clicks.")]
        [SerializeField] private LayerMask _groundMask = Physics.DefaultRaycastLayers;
        [SerializeField, Min(1f)] private float _maxRayDistance = 200f;
        [Tooltip("How far from the ray hit to search for walkable NavMesh (e.g. clicking the side of a wall).")]
        [SerializeField, Min(0.1f)] private float _navMeshSearchRadius = 1.5f;

        [Header("Click-to-move tuning")]
        [SerializeField, Min(0.01f)] private float _repathIntervalSeconds = ClickToMoveSettings.DefaultRepathIntervalSeconds;
        [SerializeField, Min(0f)] private float _minRepathDistance = ClickToMoveSettings.DefaultMinRepathDistance;
        [SerializeField, Min(0f)] private float _minMoveDistance = ClickToMoveSettings.DefaultMinMoveDistance;
        [Tooltip("Max seconds between the two clicks of a double-click (double-click runs).")]
        [SerializeField, Min(0.05f)] private float _doubleClickWindowSeconds = ClickToMoveSettings.DefaultDoubleClickWindowSeconds;
        [Tooltip("Max metres between the two clicks of a double-click.")]
        [SerializeField, Min(0f)] private float _doubleClickMaxDistance = ClickToMoveSettings.DefaultDoubleClickMaxDistance;

        [Header("Speed")]
        [Tooltip("Walking speed in metres per second.")]
        [SerializeField, Min(0.1f)] private float _walkSpeed = DefaultWalkSpeed;
        [Tooltip("Run speed as a multiple of walk speed.")]
        [SerializeField, Min(1f)] private float _runMultiplier = MovementSpeeds.DefaultRunMultiplier;

        private ClickToMoveController _controller;

        /// <summary>
        /// Sets references from code (scene builders, tests). Call while the GameObject is
        /// inactive so <c>Awake</c>/<c>OnEnable</c> run with everything in place.
        /// </summary>
        public void Configure(InputActionProperty moveAction, InputActionProperty pointAction, Camera camera, NavMeshMover mover)
        {
            _moveAction = moveAction;
            _pointAction = pointAction;
            _camera = camera;
            _mover = mover;
        }

        /// <summary>Finds the walkable NavMesh point under <paramref name="screenPosition"/>, if any.</summary>
        public bool TryGetGroundPoint(Vector2 screenPosition, out Vector3 groundPoint)
        {
            groundPoint = default;

            Ray ray = _camera.ScreenPointToRay(screenPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, _maxRayDistance, _groundMask, QueryTriggerInteraction.Ignore))
            {
                return false;
            }

            if (!NavMesh.SamplePosition(hit.point, out NavMeshHit navMeshHit, _navMeshSearchRadius, NavMesh.AllAreas))
            {
                return false;
            }

            groundPoint = navMeshHit.position;
            return true;
        }

        private void Awake()
        {
            if (_camera == null || _mover == null || _moveAction.action == null || _pointAction.action == null)
            {
                Debug.LogError($"{nameof(ClickToMoveInput)} on {name} is missing references; disabling.", this);
                enabled = false;
                return;
            }

            var settings = new ClickToMoveSettings(
                _repathIntervalSeconds, _minRepathDistance, _minMoveDistance, _doubleClickWindowSeconds, _doubleClickMaxDistance);
            var speeds = new MovementSpeeds(_walkSpeed, _runMultiplier);
            _controller = new ClickToMoveController(_mover, new UnityClock(), settings, speeds);
        }

        private void OnEnable()
        {
            _moveAction.action?.Enable();
            _pointAction.action?.Enable();
        }

        private void OnDisable()
        {
            _moveAction.action?.Disable();
            _pointAction.action?.Disable();
        }

        private void Update()
        {
            bool isHeld = _moveAction.action.IsPressed();
            System.Numerics.Vector3? groundPoint = null;

            // Only raycast while the button is down; no need to pay for it otherwise.
            if (isHeld && TryGetGroundPoint(_pointAction.action.ReadValue<Vector2>(), out Vector3 point))
            {
                groundPoint = point.ToNumerics();
            }

            _controller.Tick(isHeld, groundPoint);
        }
    }
}
