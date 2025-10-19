using UnityEngine;
using UnityEngine.SceneManagement;
using static RegisterData;
using static RegisterData.KeysDepartment;

/// <summary>
/// Obiekt zarz¹dzaj¹cy stanem gry, w tym wybran¹ postaci¹ i broni¹, oraz mened¿erami puli dropów i systemu dropów.
/// </summary>
public static class GameManager
{
    private static BurstController _burstController;
    private static GameObject LoadingScreenHandler;
    private static GameObject ResultScreenHandler;

    private static Character _selectedCharacter;
    public static Character SelectedCharacter
    {
        get
        {
            if (_selectedCharacter == null)
            {
                Debug.LogWarning($"GameManager: No character selected, defaulting to character_3 ({CharacterDepartment.ToDisplayInfos[(int)CharacterKeys.character_3].Name}).");
                return CharacterDepartment.Characters[(int)CharacterKeys.character_3];
            }
            return _selectedCharacter;
        }
        private set => _selectedCharacter = value;
    }

    private static Weapon _selectedWeapon;
    public static Weapon SelectedWeapon
    {
        get
        {
            if (_selectedWeapon == null)
            {
                Debug.LogWarning($"GameManager: No weapon selected, defaulting to bow1 ({WeaponDepartment.ToDisplayInfos[(int)WeaponKeys.bow1].Name}).");
                return WeaponDepartment.Weapons[(int)WeaponKeys.bow1];
            }
            else
            {
                return _selectedWeapon;
            }
        }
        private set => _selectedWeapon = value;
    }


    public static GameObject CharacterPrefab { get; private set; } = PrefabDepartment.Prefabs["Player"];

    public static void SetBurstController(BurstController burstController)
    {
        _burstController = burstController;
    }

    public static int GetBurstModifier()
    {
        if (_burstController == null) return 0;
        return _burstController.BurstModifier;
    }

    public static void PrepareSesion(Character character, Weapon weapon)
    {
        SelectedCharacter = character;
        SelectedWeapon = weapon;
    }

    public static void AddWeapon(Weapon weapon) => SelectedWeapon = weapon;

    public static void ShowLoadingScreen()
    {
        if (LoadingScreenHandler == null)
        {
            LoadingScreenHandler = Object.Instantiate(PrefabDepartment.Prefabs["LoadingScreen"]);
            Object.DontDestroyOnLoad(LoadingScreenHandler);
        }
    }

    public static void HideLoadingScreen()
    {
        if (LoadingScreenHandler != null)
        {
            GameObject.Destroy(LoadingScreenHandler);
        }
    }

    public static void ShowResultScreen()
    {
        if (ResultScreenHandler != null)
            HideResultScreen();

        ResultScreenHandler = Object.Instantiate(PrefabDepartment.Prefabs["ResultScreen"]);
    }

    public static void HideResultScreen()
    {
        if (ResultScreenHandler != null)
        {
            GameObject.Destroy(ResultScreenHandler);
        }
    }

    /// <summary>
    /// Zamyka sesjê
    /// Wy³¹cza, zeruje, usuwa lub "nulluje" wszelkie deklarowane na potrzeby sesji obiekty
    /// </summary>
    public static void CloseSesion()
    {
        SelectedCharacter = null;
        SelectedWeapon = null;
        _burstController = null;
        HideResultScreen();
        ShowLoadingScreen();
        SceneManager.LoadScene("MainMenuScene");
    }
}
