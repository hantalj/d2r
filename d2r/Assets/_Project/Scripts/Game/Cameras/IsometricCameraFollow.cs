using UnityEngine;

namespace D2R.Game.Cameras
{
    /// <summary>
    /// Keeps the camera at a fixed isometric angle and distance from a target.
    /// Runs in <c>LateUpdate</c> so it follows the target's position after movement for the frame.
    /// </summary>
    public sealed class IsometricCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [Tooltip("Downward tilt in degrees.")]
        [SerializeField, Range(10f, 89f)] private float _pitch = 50f;
        [Tooltip("Rotation around the vertical axis in degrees; 45 gives the classic diagonal view.")]
        [SerializeField] private float _yaw = 45f;
        [SerializeField, Min(1f)] private float _distance = 20f;

        public Quaternion Rotation => Quaternion.Euler(_pitch, _yaw, 0f);

        /// <summary>Camera position relative to the target.</summary>
        public Vector3 Offset => Rotation * (Vector3.back * _distance);

        public void Configure(Transform target) => _target = target;

        /// <summary>Moves the camera to its follow position immediately.</summary>
        public void SnapToTarget()
        {
            if (_target == null)
            {
                return;
            }

            transform.SetPositionAndRotation(_target.position + Offset, Rotation);
        }

        private void LateUpdate() => SnapToTarget();
    }
}
