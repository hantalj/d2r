using D2R.Core.Movement;
using D2R.Game.Common;
using UnityEngine;
using UnityEngine.AI;

namespace D2R.Game.Movement
{
    /// <summary>
    /// <see cref="IMover"/> that walks a <see cref="NavMeshAgent"/> along the NavMesh.
    /// The agent handles pathfinding and steering; facing is either instant (default) or
    /// left to the agent's own angular speed.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NavMeshMover : MonoBehaviour, IMover
    {
        // Below this speed (m/s) the facing is left alone, so the character doesn't spin
        // on tiny corrections when standing still.
        private const float MinFacingSpeed = 0.1f;

        [Tooltip("Face the walking direction immediately. Off: turn gradually using the NavMeshAgent's Angular Speed.")]
        [SerializeField] private bool _instantFacing = true;

        private NavMeshAgent _agent;

        // Reused for every path calculation to avoid allocating per click.
        private NavMeshPath _path;

        /// <summary>Position of the mover's feet on the ground (pivot minus the agent's base offset).</summary>
        public System.Numerics.Vector3 Position =>
            (transform.position - (Vector3.up * _agent.baseOffset)).ToNumerics();

        public void MoveTo(System.Numerics.Vector3 destination, float speed)
        {
            if (!_agent.isOnNavMesh)
            {
                Debug.LogWarning($"{name} is not on a NavMesh; ignoring move to {destination}.", this);
                return;
            }

            _agent.speed = speed;

            // SetDestination computes the path asynchronously, so the agent would keep
            // following its old path for a frame or more. Calculating it here and handing it
            // over with SetPath makes the new path take effect in the same frame as the click.
            Vector3 target = destination.ToUnity();
            if (NavMesh.CalculatePath(_agent.nextPosition, target, _agent.areaMask, _path)
                && _path.status != NavMeshPathStatus.PathInvalid)
            {
                _agent.SetPath(_path);
                FaceAlong(FirstLegDirection(_path));
            }
            else
            {
                _agent.SetDestination(target);
            }
        }

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.updateRotation = !_instantFacing;
            _path = new NavMeshPath();
        }

        // Face the next corner of the path. steeringTarget changes as soon as a path is set;
        // desiredVelocity would lag a frame behind (the agent recomputes it in its next update).
        private void LateUpdate()
        {
            if (_agent.hasPath)
            {
                FaceAlong(_agent.steeringTarget - _agent.nextPosition);
            }
        }

        private static Vector3 FirstLegDirection(NavMeshPath path)
        {
            Vector3[] corners = path.corners;
            return corners.Length >= 2 ? corners[1] - corners[0] : Vector3.zero;
        }

        private void FaceAlong(Vector3 direction)
        {
            if (!_instantFacing)
            {
                return;
            }

            direction.y = 0f;
            if (direction.sqrMagnitude > MinFacingSpeed * MinFacingSpeed)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }
}
