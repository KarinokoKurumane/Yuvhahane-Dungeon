/// <summary>
/// Clasa zawieraj¹ca typy wartoœci statystyk.
/// </summary>
public class AttributeModifierEnums
{
    /// <summary>
    /// Reprezentuje typ wartoœci u¿ywanej w obliczeniach lub wyœwietlaniu.
    /// </summary>
    /// <remarks>Ten enum jest zazwyczaj u¿ywane do okreœlenia sposobu interpretacji wartoœci, na przyk³ad
    /// czy jest to wartoœæ podstawowa, wartoœæ surowa czy procent.</remarks>
    public enum ValueTypes
    {
        /// <summary>
        /// Na wypadek jakby by³o trzeba zwróciæ coœ w stylu null tylko bez null
        /// </summary>
        None = 0,
        /// <summary>
        /// Podstawowy typ wartoœci. U¿ywany do wyœwietlania standardowych wartoœci statystyk.
        /// </summary>
        Basic,
        /// <summary>
        /// Surowy typ wartoœci. U¿ywany do obliczeñ i modyfikacji statystyk jako wartoœæ dodana lub odejmowana.
        /// </summary>
        Flat,
        /// <summary>
        /// Procentowy typ wartoœci. U¿ywany do obliczeñ i modyfikacji statystyk jako procent.
        /// </summary>
        Percentage
    }
}
