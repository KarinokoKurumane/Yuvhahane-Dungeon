using System;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Klasa reprezentuj¹ca augment — specjalny przedmiot bojowy, który modyfikuje statystyki.
/// Dziedziczy po CombatItemBehaviour i zawiera dane oraz logikê dotycz¹c¹ modyfikatorów.
/// </summary>
public class Augment : CombatItemBehaviour
{
    public readonly int Key = new();
    /// <summary>
    /// Prefab augmentu — obiekt wizualny reprezentuj¹cy augment w grze.
    /// </summary>
    public readonly GameObject Prefab = default;

    /// <summary>
    /// S³ownik przechowuj¹cy modyfikatory augmentu przypisane do konkretnych atrybutów.
    /// Klucz to typ atrybutu, wartoœæ to obiekt AugmentModifier zawieraj¹cy szczegó³y modyfikacji.
    /// </summary>
    private readonly Dictionary<int, AugmentModifier> CachedAttributes = new();

    /// <summary>
    /// Konstruktor augmentu. Inicjalizuje dane bazowe oraz oblicza modyfikatory zale¿ne od tieru.
    /// </summary>
    /// <param name="tier">Tier augmentu — wp³ywa na si³ê modyfikatorów.</param>
    /// <param name="maxLevel">Maksymalny poziom augmentu.</param>
    /// <param name="cachedAttributes">S³ownik modyfikatorów przypisanych do atrybutów.</param>
    /// <param name="uiImage">Obraz augmentu w interfejsie u¿ytkownika.</param>
    /// <param name="prefab">Prefab augmentu w œwiecie gry.</param>
    public Augment(int key, TierEnums.Tiers tier, int maxLevel, Dictionary<int, AugmentModifier> cachedAttributes, Texture2D uiImage, GameObject prefab)
    {
        Initialize(tier, maxLevel, uiImage); // Inicjalizacja danych bazowych

        Key = key;
        Prefab = prefab;
        CachedAttributes = cachedAttributes;
    }

    /// <summary>
    /// Zwraca wszystkie modyfikatory augmentu przypisane do atrybutów.
    /// </summary>
    /// <returns>S³ownik modyfikatorów augmentu.</returns>
    public Dictionary<int, AugmentModifier> GetAllModifiers() => CachedAttributes;

    /// <summary>
    /// Zwraca listê wszystkich kluczy atrybutów, które s¹ modyfikowane przez augment.
    /// Pomocne przy sprawdzaniu, które statystyki s¹ zmieniane.
    /// </summary>
    /// <returns>Lista kluczy atrybutów.</returns>
    public IEnumerable<int> CheckAttributeKeys() => CachedAttributes.Keys;

    /// <summary>
    /// Zwraca funkcjê modyfikuj¹c¹ wartoœæ atrybutu na podstawie typu modyfikatora i skali wynikaj¹cej z tieru augmentu.
    /// Funkcja uwzglêdnia typ modyfikatora:
    /// - Flat: dodaje wartoœæ bezpoœrednio,
    /// - Percentage: zwiêksza wartoœæ procentowo.
    /// Jeœli augment nie zawiera modyfikatora dla danego klucza, zwracana funkcja nie zmienia wartoœci.
    /// </summary>
    /// <param name="key">Klucz atrybutu, którego modyfikator ma zostaæ zastosowany.</param>
    /// <returns>Funkcja modyfikuj¹ca wartoœæ bazow¹ atrybutu.</returns>
    public Func<int, int> GetModifierValue(int key)
    {
        if (!CachedAttributes.ContainsKey(key))
            return value => value;

        var modifier = CachedAttributes[key];
        float modValue = modifier.ModifierValue;
        int result = Mathf.FloorToInt((modValue * TierData.Modifier.Soft) - modValue);

        return modifier.ModifierType switch
        {
            AttributeModifierEnums.ValueTypes.Flat => value => value + result,
            AttributeModifierEnums.ValueTypes.Percentage => value => value + Mathf.FloorToInt(value * result / 100f),
            _ => value => value
        };
    }

    /// <summary>
    /// Zwraca typ wartoœci modyfikatora dla danego atrybutu (np. Flat, Percentage).
    /// </summary>
    /// <param name="key">Klucz atrybutu.</param>
    /// <returns>Typ wartoœci modyfikatora lub None, jeœli atrybut nie istnieje.</returns>
    public AttributeModifierEnums.ValueTypes GetModifierType(int key)
    {
        if (!CachedAttributes.ContainsKey(key))
            return AttributeModifierEnums.ValueTypes.None;

        return CachedAttributes[key].ModifierType;
    }
}