using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class CharacterBehaviour
{
    public int Key { get; protected set; } = default;
    public CharacterEnums.CharacterTypes CharacterType { get; protected set; } = default;

    public Potentials Potentials { get; protected set; } = default;
    public Attributes Attributes { get; protected set; } = new();
    public Weapon EquippedWeapon { get; protected set; } = default;

    public Texture2D UIImage { get; protected set; } = default;
    public Sprite IGImage { get; protected set; } = default;

    public void Initialize(int key, CharacterEnums.CharacterTypes characterType, PotentialsValues<int> potentials, Texture2D uiImage, Sprite igImage)
    {
        Key = key;
        CharacterType = characterType;
        Potentials = new Potentials(potentials);
        UIImage = uiImage;
        IGImage = igImage;

        foreach (Potential _potential in this.Potentials.GetAllPotentials())
        {
            SetData(_potential);
        }
    }

    public bool EquipWeapon(Weapon weapon)
    {
        if (weapon == null)
        {
            Debug.LogError("CharacterBehaviour.EquipWeapon: Cannot equip SDCharacter null weapon.");
            return false;
        }
        if (EquippedWeapon != null)
        {
            Debug.LogWarning($"CharacterBehaviour.EquipWeapon: Replacing currently equipped weapon {EquippedWeapon.Key} with {weapon.Key}.");
        }
        EquippedWeapon = weapon;
        return true;
    }

    public void SetAttributes(int potentialKey)
    {
        Potential _potential = Potentials.GetPotential(potentialKey);

        if (_potential == null)
        {
            Debug.LogError($"CharacterBehaviour.SetAttributes: PotentialOld with key {potentialKey} not found.");
            return;
        }

        SetData(_potential);
    }

    private void SetData(Potential _potential)
    {
        foreach (KeyValuePair<int, Func<int, int>> _attributeData in RegisterData.PotentialsDepartment.Dependencies[_potential.Key])
        {
            this.Attributes.Set(_attributeData.Key, _attributeData.Value(_potential.Intensity));
        }
    }

    public bool LevelUp()
    {
        int potentialKey = GetIntensityToLevelUp();
        if (potentialKey == -1)
        {
            Debug.LogError("CharacterBehaviour.LevelUp: No valid potentials key returned for level up.");
            return false;
        }

        Potential _potential = Potentials.GetPotential(potentialKey);
        if (_potential == null)
        {
            Debug.LogError($"CharacterBehaviour.LevelUp: PotentialOld with key {potentialKey} not found.");
            return false;
        }
        _potential.GrowthIntensity();
        SetData(_potential);
        return true;
    }

    private int GetIntensityToLevelUp()
    {
        float roll = UnityEngine.Random.value;
        float cumulative = 0f;

        List<PotentialWeight> possibleWeights = RegisterData.CharacterDepartment.Weights[Key].GetAllNonDefaultIntensityWeights(Potentials.GetGrowthPotentials()).ToList();
        
        if (possibleWeights.Count > 0)
        {
            foreach (PotentialWeight weight in possibleWeights)
            {
                cumulative += weight.IntensityWeight;
                if (roll <= cumulative)
                    return weight.Key;
            }
        }

        Debug.LogWarning($"CharacterBehaviour.GetIntensityToLevelUp: No upgradable intensitients found for Character Key {Key}. Defaulting to Strength.");
        return -1;
    }
}