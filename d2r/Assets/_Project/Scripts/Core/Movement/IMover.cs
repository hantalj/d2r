using System.Numerics;

namespace D2R.Core.Movement
{
    /// <summary>
    /// Something that can walk to a point in the world. Core decides where to go;
    /// the implementation (e.g. a NavMesh agent) decides how to get there.
    /// </summary>
    public interface IMover
    {
        /// <summary>Current world position.</summary>
        Vector3 Position { get; }

        /// <summary>Starts moving towards <paramref name="destination"/>, replacing any previous destination.</summary>
        /// <param name="destination">World point to move to.</param>
        /// <param name="speed">Movement speed in metres per second.</param>
        void MoveTo(Vector3 destination, float speed);
    }
}
