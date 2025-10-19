using UnityEngine;

public class Character : CharacterBehaviour
{
    /// <summary>
    /// Czy postaæ jest zablokowana (true - jest zablokowana), zablokowana postaæ jest niewidoczna podczas wyboru postaci
    /// </summary>
    public bool isUnlock { get; private set; } = default;

    public Character(int id, CharacterEnums.CharacterTypes characterType, bool isunlock, Potentials potentials)
    {
        PotentialsValues<int> _potentials = PotentialsValues<int>.ConvertFromPotentials(potentials);

        Init(id, characterType, isunlock, _potentials);
    }

    public Character(int id, CharacterEnums.CharacterTypes characterType, bool isunlock, PotentialsValues<int> potentials)
    {
        Init(id, characterType, isunlock, potentials);
    }

    private void Init(int id, CharacterEnums.CharacterTypes characterType, bool isunlock, PotentialsValues<int> potentials)
    {
        Sprite igImage = RegisterData.ArtDepartment.RegistredSprites[(RegisterData.KeysDepartment.CharacterKeys)id];
        Texture2D uiImage = RegisterData.ArtDepartment.RegistredTextures[(RegisterData.KeysDepartment.CharacterKeys)id];

        Initialize(id, characterType, potentials, uiImage, igImage);

        isUnlock = isunlock;
    }

    public void LockCharacter() => isUnlock = false;
    public void UnlockCharacter() => isUnlock = true;
}
