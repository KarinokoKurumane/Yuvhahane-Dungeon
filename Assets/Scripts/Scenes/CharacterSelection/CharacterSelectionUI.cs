using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static CharacterSelectionUIBuilder;

public class CharacterSelectionUI : MonoBehaviour
{
    private VisualElement root;
    private ScrollView characterContainer;
    private Button selectButton;
    private Button backButton;

    private Weapon selectedWeapon = default;
    private Character selectedCharacter = default;

    private void Awake()
    {
        root = GetComponentInChildren<UIDocument>().rootVisualElement;

        characterContainer = root.Q<ScrollView>("ve_CharacterContainer");
        selectButton = root.Q<Button>("button_SelectCharacter");
        backButton = root.Q<Button>("button_BackCharacter");

        SubscribeEvents();

        DisplayCharactersCards(characterContainer);
    }

    public async Task WaitUntilReady()
    {
        while (characterContainer == null || selectButton == null || backButton == null)
        {
            await Task.Yield();
        }
    }

    private void HandleOnWeaponSelected(Weapon weapon)
    {
        // reakcja na wybranie bronie (pozwala to traktowaæ domyœl¹ broñ jako wybran¹, gracz nie musi dodatkowo klikaæ
        // w broñ, aby wyœwietliæ okno wyboru broni, by w nim wybraæ broñ domyœln¹)
        selectedWeapon = weapon;
    }

    private void HandleOnWeaponConfirmed(Weapon weapon)
    {
        // reakcja na wybranie broni i jej zatwierdzenie, przycisk Confirm
        selectedWeapon = weapon;
        SetWeaponData(selectedWeapon);
    }

    private void HandleOnCharacterCardClicked(VisualElement characterCard, Character character)
    {
        selectedCharacter = character;
    }

    private void HandleOnBackClicked()
    {
        GameEventsManager.TriggerOnButtonClicked();
        SceneManager.LoadScene("MainMenuScene");
    }

    private void HandleOnSelectClicked()
    {
        if (selectedWeapon == null || selectedCharacter == null)
            return;

        GameEventsManager.TriggerOnButtonClicked();
        selectedCharacter.EquipWeapon(selectedWeapon);
        var sceneName = SceneController.PlannedScene;
        GameManager.PrepareSesion(selectedCharacter, selectedWeapon);
        GameManager.ShowLoadingScreen();

        SceneManager.LoadScene(sceneName);
    }



    private void SubscribeEvents()
    {
        GameEventsManager.OnWeaponSelected += HandleOnWeaponSelected;
        GameEventsManager.OnWeaponConfirmed += HandleOnWeaponConfirmed;
        OnCharacterCardClicked += HandleOnCharacterCardClicked;
        selectButton.clicked += HandleOnSelectClicked;
        backButton.clicked += HandleOnBackClicked;
    }

    private void UnsubscribeEvents()
    {
        GameEventsManager.OnWeaponSelected -= HandleOnWeaponSelected;
        GameEventsManager.OnWeaponConfirmed -= HandleOnWeaponConfirmed;
        OnCharacterCardClicked -= HandleOnCharacterCardClicked;
        selectButton.clicked -= HandleOnSelectClicked;
        backButton.clicked -= HandleOnBackClicked;
    }

    private void OnDisable()
    {
        UnsubscribeEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}
