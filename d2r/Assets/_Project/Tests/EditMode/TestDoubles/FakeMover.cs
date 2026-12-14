using System.Collections.Generic;
using System.Numerics;
using D2R.Core.Movement;

namespace D2R.Core.Tests.TestDoubles
{
    /// <summary>Records every destination it is given instead of moving.</summary>
    public sealed class FakeMover : IMover
    {
        private readonly List<Vector3> _destinations = new List<Vector3>();

        public Vector3 Position { get; set; }

        public IReadOnlyList<Vector3> Destinations => _destinations;

        public void MoveTo(Vector3 destination) => _destinations.Add(destination);
    }
}
