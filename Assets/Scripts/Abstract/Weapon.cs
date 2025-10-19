using System;
using System.Collections.Generic;
using UnityEngine;
using static RegisterData;

public abstract class Weapon
{
    public int ID { get; protected set; } = default;
    public int Key { get; protected set; } = default;
    public TierEnums.Tiers Tier { get; protected set; } = default;
    public KeysDepartment.WeaponEffectKeys AttackTypes { get; protected set; } = default;
    public Attributes Attributes { get; protected set; } = new();

    // AttackEffect można zastąpić tylko key AE, bo AE będzie miał GameObject AE - prefab AE
    // nie ma więc sensu powielać kodu
    // do weryfikacji
    public GameObject AttackEffect { get; protected set; } = default;

    public Character Character { get; protected set; } = default;

    public event Action<GameObject> OnAttack;

    public void Initialize(int key, TierEnums.Tiers tier, int attackEffectKey, Dictionary<int, int> attributes)
    {
        ID = RecordingData.SetID(this);
        Key = key;
        Tier = tier;
        this.AttackTypes = (KeysDepartment.WeaponEffectKeys)attackEffectKey;

        InitializeWeaponAttributes(attributes);
        AttackEffect = WeaponDepartment.AttackEffectData[attackEffectKey];

    }

    /// <summary>
    /// Inicjuje atrybuty broni na podstawie zarejestrowanych atrybutów broni i ustawia je na 1.
    /// Jeśli w przekazanym słowniku znajdują się wartości dla danego atrybutu, są one używane do inicjalizacji.
    /// </summary>
    private void InitializeWeaponAttributes(Dictionary<int, int> attributes)
    {
        foreach (var attribute in AttributeDepartment.WeaponAttributes)
        {
            if (attributes.ContainsKey(attribute))
            {
                var value = attributes[attribute];
                Attributes.Set(attribute, value);
                Attributes.Get(attribute).SetValue(ID, Mathf.FloorToInt((value * TierDepartment.RegistredTierAscendencies[Tier].Modifier.Soft)) - value);
                continue;
            }
            Attributes.Set(attribute, 1);
        }
    }

    public void Attack()
    {
        OnAttack?.Invoke(AttackEffect);
        GameEventsManager.TriggerOnWeaponAttack(AttackTypes);
    }
}