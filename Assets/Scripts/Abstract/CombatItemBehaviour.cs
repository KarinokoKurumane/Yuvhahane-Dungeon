using UnityEngine;

public abstract class CombatItemBehaviour
{
    public int ID { get; protected set; }
    public TierEnums.Tiers Tier { get; protected set; }
    public Texture2D UIImage { get; protected set; }

    /// <summary>
    /// Obecny poziom przedmiotu
    /// </summary>
    protected int CurrentLevel = 1;
    /// <summary>
    /// Surowy maksymalny poziom przedmiotu, bez modyfikatorów z Tier i innych gówien
    /// </summary>
    protected int RawMaxLevel = 1;
    /// <summary>
    /// Maksymalny poziom przedmiotu, z modyfikatorami z Tier i innych gówien
    /// </summary>
    protected int MaxLevel = 1;
    /// <summary>
    /// Jakoœæ Tier przedmiotu
    /// </summary>
    protected TierAscendency TierData = default;

    public void Initialize(TierEnums.Tiers tier, int maxLevel, Texture2D uiImage)
    {
        ID = RegisterData.RecordingData.SetID(this);
        Tier = tier;
        RawMaxLevel = maxLevel;
        UIImage = uiImage;


        TierData = RegisterData.TierDepartment.RegistredTierAscendencies[Tier];
        MaxLevel = RawMaxLevel + (1 * TierData.Modifier.Hard);

    }

    public int GetMaxLevel() => MaxLevel;
    public int GetCurrentLevel() => CurrentLevel;
    public bool CanLevelUp() => CurrentLevel < MaxLevel;
    public bool LevelUp()
    {
        if (CanLevelUp())
        {
            CurrentLevel++;
            GameEventsManager.TriggerLevelUpItem(this);
            return true;
        }
        return false;
    }

    public TierAscendency GetTierAscendency() => TierData;
}
