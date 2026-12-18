using D2R.Core.Movement;
using D2R.Game.Common;
using UnityEngine;
using UnityEngine.AI;

namespace D2R.Game.Movement
{
    /// <summary>
    /// <see cref="IMover"/> that walks a <see cref="NavMeshAgent"/> along the NavMesh.
    /// The agent handles pathfinding, steering and turning to face the walking direction.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class NavMeshMover : MonoBehaviour, IMover
    {
        private NavMeshAgent _agent;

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
            _agent.SetDestination(destination.ToUnity());
        }

        private void Awake() => _agent = GetComponent<NavMeshAgent>();
    }
}
