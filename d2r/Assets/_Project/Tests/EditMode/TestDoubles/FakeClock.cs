using D2R.Core.Timing;

namespace D2R.Core.Tests.TestDoubles
{
    /// <summary>Clock that only moves when a test calls <see cref="Advance"/>.</summary>
    public sealed class FakeClock : IClock
    {
        public double TimeSeconds { get; private set; }

        public void Advance(double seconds) => TimeSeconds += seconds;
    }
}
