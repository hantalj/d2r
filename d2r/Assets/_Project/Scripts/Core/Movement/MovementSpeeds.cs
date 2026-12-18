using System;

namespace D2R.Core.Movement
{
    /// <summary>Walk and run speeds. Running is always a multiple of walking.</summary>
    public sealed class MovementSpeeds
    {
        public const float DefaultRunMultiplier = 1.5f;

        /// <param name="walkSpeed">Walking speed in metres per second.</param>
        /// <param name="runMultiplier">Run speed as a multiple of walk speed.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="walkSpeed"/> is not positive or <paramref name="runMultiplier"/> is below 1.
        /// </exception>
        public MovementSpeeds(float walkSpeed, float runMultiplier = DefaultRunMultiplier)
        {
            if (walkSpeed <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(walkSpeed), walkSpeed, "Must be positive.");
            }

            if (runMultiplier < 1f)
            {
                throw new ArgumentOutOfRangeException(nameof(runMultiplier), runMultiplier, "Running must not be slower than walking.");
            }

            WalkSpeed = walkSpeed;
            RunMultiplier = runMultiplier;
        }

        public float WalkSpeed { get; }

        public float RunMultiplier { get; }

        public float RunSpeed => WalkSpeed * RunMultiplier;

        public float SpeedFor(Gait gait) => gait == Gait.Run ? RunSpeed : WalkSpeed;
    }
}
