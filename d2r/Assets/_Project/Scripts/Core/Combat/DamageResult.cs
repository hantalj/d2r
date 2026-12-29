namespace D2R.Core.Combat
{
    /// <summary>What happened when damage was applied to a <see cref="Health"/>.</summary>
    public readonly struct DamageResult
    {
        public DamageResult(int dealt, int overkill, bool killed)
        {
            Dealt = dealt;
            Overkill = overkill;
            Killed = killed;
        }

        /// <summary>Life actually removed.</summary>
        public int Dealt { get; }

        /// <summary>Damage beyond what was needed to reach 0 life.</summary>
        public int Overkill { get; }

        /// <summary>True only for the hit that brought life to 0.</summary>
        public bool Killed { get; }

        public override string ToString() => $"Dealt {Dealt}, overkill {Overkill}{(Killed ? ", killed" : string.Empty)}";
    }
}
