public readonly struct TierAscendency
{
    /// <summary>
    /// AttributeID tieru po nawigacjê po s³ownikach i takich tam
    /// </summary>
    public readonly TierEnums.Tiers ID;
    /// <summary>
    /// Zbiorcze informacje o tier (dla kodu)
    /// </summary>
    public readonly (float Soft, int Hard) Modifier;

    public TierAscendency(TierEnums.Tiers id, (float Soft, int Hard) modifier)
    {
        ID = id;
        Modifier = modifier;
    }
}
