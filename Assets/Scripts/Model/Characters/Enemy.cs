using UnityEngine;

public class Enemy : CharacterBehaviour
{
    public readonly BRProfile Profile;

    public Enemy(int id, CharacterEnums.CharacterTypes characterType, BRProfile profile, int br)
    {
        PotentialsValues<int> potential = BattleRankManager.GetPotencialFromBattleRank(br, id);

        Sprite igImage = RegisterData.ArtDepartment.RegistredSprites[(RegisterData.KeysDepartment.EnemyKeys)id];
        //Texture2D uiImage = RegisterData.ArtDepartment.RegistredTextures[(RegisterData.KeysDepartment.EnemyKeys)id];

        Initialize(id, characterType, potential, default, igImage); // popraw default na uiImage 
        Profile = profile;
    }
}