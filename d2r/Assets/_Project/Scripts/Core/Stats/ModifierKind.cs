namespace D2R.Core.Stats
{
    /// <summary>
    /// How a <see cref="StatModifier"/> changes a stat. Final value:
    /// <c>(base + Σ Flat) × (1 + Σ Increased / 100) × Π (1 + More / 100)</c>, floored at 0.
    /// </summary>
    public enum ModifierKind
    {
        /// <summary>Added to the base value, e.g. +10 life.</summary>
        Flat,

        /// <summary>Percent; all Increased modifiers on a stat are summed, e.g. +20% and +30% give ×1.5.</summary>
        Increased,

        /// <summary>Percent; each More modifier multiplies separately, e.g. +20% and +30% give ×1.56.</summary>
        More,
    }
}
