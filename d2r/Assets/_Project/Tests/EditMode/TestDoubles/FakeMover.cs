using System.Collections.Generic;
using System.Numerics;
using D2R.Core.Movement;

namespace D2R.Core.Tests.TestDoubles
{
    /// <summary>Records every destination and speed it is given instead of moving.</summary>
    public sealed class FakeMover : IMover
    {
        private readonly List<Vector3> _destinations = new List<Vector3>();
        private readonly List<float> _speeds = new List<float>();

        public Vector3 Position { get; set; }

        public IReadOnlyList<Vector3> Destinations => _destinations;

        /// <summary>Speed passed with each destination, in the same order.</summary>
        public IReadOnlyList<float> Speeds => _speeds;

        public void MoveTo(Vector3 destination, float speed)
        {
            _destinations.Add(destination);
            _speeds.Add(speed);
        }
    }
}
