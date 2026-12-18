namespace D2R.Core.Timing
{
    /// <summary>
    /// Source of game time. Core code asks an <see cref="IClock"/> instead of reading
    /// Unity's <c>Time</c> directly, so tests can move time forward explicitly.
    /// </summary>
    public interface IClock
    {
        /// <summary>Seconds since the game started. Never decreases.</summary>
        double TimeSeconds { get; }
    }
}
