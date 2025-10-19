using System.Collections.Generic;

public class Bow : Weapon
{
    public Bow(int key, TierEnums.Tiers tier, int attackEffectKey, Dictionary<int, int> attributes)
    {
        Init(key, tier, attackEffectKey, attributes);
    }

    public Bow(int key, Dictionary<int, int> attributes)
    {
        Init(key, TierEnums.Tiers.T1, (int)RegisterData.KeysDepartment.WeaponEffectKeys.arrow, attributes);
    }

    private void Init(int key, TierEnums.Tiers tier, int attackEffectKey, Dictionary<int, int> attributes)
    {
        Initialize(key, tier, attackEffectKey, attributes);
    }
}