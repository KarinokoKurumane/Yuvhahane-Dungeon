using UnityEngine;

public struct BRProfile
{
    public readonly int Min;
    public readonly int Max;
    public int Current { get; private set; }

    public BRProfile(int min, int max, int current = 0)
    {
        Min = min;
        Max = max;
        Current = Mathf.Clamp(current, Min, Max);
    }

    public void Increase(int amount)
    {
        Current = Mathf.Clamp(Current + amount, Min, Max);
    }

    public void Set(int amount)
    {
        Current = Mathf.Clamp(amount, Min, Max);
    }
}
