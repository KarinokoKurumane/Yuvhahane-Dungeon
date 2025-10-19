using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential)]
public struct EnemyPool
{
    public int ID;
    public int Min;
    public int Max;

    public EnemyPool(int id, int min, int max)
    {
        ID = id;
        Min = min;
        Max = max;
    }
}