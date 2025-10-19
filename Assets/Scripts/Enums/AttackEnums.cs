using System;

public class AttackEnums
{
    [Flags]
    public enum AttackTypes
    {
        Melee = 0,
        Ranged = 1 << 0,
        Magic = 1 << 1,
        Void = 1 << 2,
        Piercing = 1 << 3,
        Directional = 1 << 4,
        Area = 1 << 5,
        Homing = 1 << 6,
        Bounce = 1 << 7,
        Slash = 1 << 8
    }
}
