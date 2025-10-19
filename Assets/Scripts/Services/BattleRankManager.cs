using UnityEngine;

public static class BattleRankManager
{
    public static float GetRank(float factor, float coeff)
    {
        return (factor * 6f) + (coeff * 1f);
    }

    public static float GetXP(float battleRankPlayer, float battleRankEnemy)
    {
        return Mathf.Clamp((battleRankEnemy / battleRankPlayer) * 10, 1, 50); // kolejnoœæ ma znaczenie
    }

    public static int GetBR(int minutesPassed, BRProfile profile, int sceneDuration = 30)
    {
        int BRperMinute = (profile.Max - profile.Min) / (sceneDuration / 5);
        float _BRperMinute = (profile.Max - profile.Min) / (sceneDuration / 5);
        int extra = Mathf.FloorToInt((_BRperMinute - BRperMinute) * (sceneDuration / 5));
        return Mathf.Clamp(profile.Min + (BRperMinute * (minutesPassed / 5)) + extra, profile.Min, profile.Max);
    }

    public static PotentialsValues<int> GetPotencialFromBattleRank(float battleRank, int id)
    {
        PotentialsWeight wages = RegisterData.EnemyDepartment.EnemyPotentialsWeight[id];

        int minX = Mathf.FloorToInt(battleRank / 6 / 2);
        int maxX = Mathf.FloorToInt(battleRank / 6 * 3 / 4);
        int factor = Random.Range(minX, maxX);
        float intensity = battleRank - (6 * factor);

        int[] _factor = new int[5];
        int[] _intensity = new int[5];
        int i = 0;
        foreach (PotentialWeight weight in wages.GetAllPotentialWeights())
        {
            _factor[i] = Mathf.FloorToInt(factor * weight.FactorWeight);
            _intensity[i] = Mathf.FloorToInt(intensity * weight.IntensityWeight);
            i++;
        }

        return new PotentialsValues<int>(_factor, _intensity);
    }
}
