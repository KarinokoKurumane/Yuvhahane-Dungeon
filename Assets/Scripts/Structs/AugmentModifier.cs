/// <summary>
/// Modyfikator Augmentu, pozwala na dok³adniejsze zarz¹dzanie zmianami jakie ma wprowadziæ modyfikator danego Augmentu.
/// </summary>
public struct AugmentModifier
{
    /// <summary>
    /// Wartoœæ jak¹ ma mieæ modyfikator.
    /// </summary>
    public float ModifierValue { get; private set; }
    /// <summary>
    /// Tyb modyfikatora - flat lub procent.
    /// </summary>
    public AttributeModifierEnums.ValueTypes ModifierType { get; private set; }

    public AugmentModifier(float modifierValue, AttributeModifierEnums.ValueTypes modifierType)
    {
        ModifierValue = modifierValue;
        ModifierType = modifierType;
    }
}
