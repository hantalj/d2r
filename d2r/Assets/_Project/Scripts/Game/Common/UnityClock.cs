using D2R.Core.Timing;
using UnityEngine;

namespace D2R.Game.Common
{
    /// <summary><see cref="IClock"/> backed by Unity's scaled game time.</summary>
    public sealed class UnityClock : IClock
    {
        public double TimeSeconds => Time.timeAsDouble;
    }
}
