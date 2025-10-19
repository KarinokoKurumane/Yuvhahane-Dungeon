public struct DedicatedWeaponsData
{
    public readonly int WeaponKey;
    public bool IsUnlock { get; private set; }

    public DedicatedWeaponsData(int weaponKey, bool isUnlock)
    {
        WeaponKey = weaponKey;
        IsUnlock = isUnlock;
    }

    public void UnlockWeapon() => IsUnlock = false;
    public void LockWeapon() => IsUnlock = true;
}
