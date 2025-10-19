using UnityEngine;

public static class AttackSpeedConverter
{
    public static float Convert(int attackSpeed)
    {
        const float minCooldown = 0.5f;
        const float maxCooldown = 2f;

        float normalized = Mathf.Clamp01((attackSpeed - 1f) / 1000f);

        return Mathf.Lerp(maxCooldown, minCooldown, Mathf.Pow(normalized, 0.6f));
    }
}
