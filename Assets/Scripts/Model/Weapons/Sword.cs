using System.Collections.Generic;

public class Sword : Weapon
{
    public Sword(int key, TierEnums.Tiers tier, int attackEffectKey, Dictionary<int, int> attributes)
    {
        Init(Key, tier, attackEffectKey, attributes);
    }

    public Sword(int key, Dictionary<int, int> attributes)
    {
        Init(key, TierEnums.Tiers.T1, (int)RegisterData.KeysDepartment.WeaponEffectKeys.swordSlash, attributes);
    }

    private void Init(int key, TierEnums.Tiers tier, int attackEffectKey, Dictionary<int, int> attributes)
    {
        Initialize(key, tier, attackEffectKey, attributes);
    }
}
