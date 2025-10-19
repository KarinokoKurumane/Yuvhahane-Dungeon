using UnityEngine;

public interface ISceneSettings
{
    public int EnemiesMinCount { get; set; }
    public int EnemiesMaxCount { get; set; }

    public int InitialBattleRank { get; set; }
    public int MaxBattleRank { get; set; }
}