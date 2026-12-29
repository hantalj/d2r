namespace D2R.Core.Stats
{
    /// <summary>
    /// Every stat a <see cref="StatSheet"/> can hold. Values must stay contiguous from 0:
    /// <see cref="StatSheet"/> stores stats in arrays indexed by this enum.
    /// </summary>
    public enum StatType
    {
        MaxLife = 0,
        MinDamage = 1,
        MaxDamage = 2,
        AttacksPerSecond = 3,
    }
}
