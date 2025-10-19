using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    private Button button_Arena;
    private Button button_StartGame;
    private Button button_Characters;
    private Button button_Lore;
    private Button button_Options;
    private Button button_ExitGame;

    void Awake()
    {
        var root = GetComponentInChildren<UIDocument>().rootVisualElement;

        button_Arena = root.Q<Button>("button_Arena");
        button_StartGame = root.Q<Button>("button_StartGame");
        button_Characters = root.Q<Button>("button_Characters");
        button_Lore = root.Q<Button>("button_Lore");
        button_Options = root.Q<Button>("button_Options");
        button_ExitGame = root.Q<Button>("button_ExitGame");

        SubscribeEvents();
    }

    public async Task WaitUntilReady()
    {
        while (button_Arena == null || button_StartGame == null || button_Characters == null || button_Lore == null || button_Options == null || button_ExitGame == null)
        {
            await Task.Yield();
        }
    }

    public void HandleArenaClicked()
    {
        AudioManager.Instance.PlaySFX("click");
        SceneController.LoadScene("CharacterSelectionScene", "ArenaScene");
    }

    private void HandleNewGameClicked()
    {
        AudioManager.Instance.PlaySFX("click");
        SceneManager.LoadScene("CharacterSelectionScene");
    }

    private void HandleCharacterClocked()
    {
        AudioManager.Instance.PlaySFX("click");
        Debug.Log("Character Clicked");
    }

    private void HandleLoreClicked()
    {
        AudioManager.Instance.PlaySFX("click");
        Debug.Log("Lore Clicked");
    }

    private void HandleOptionsClicked()
    {
        AudioManager.Instance.PlaySFX("click");
        Debug.Log("Options Clicked");
    }

    private void HandleExitGameClicked()
    {
        AudioManager.Instance.PlaySFX("click");
        Application.Quit();
    }

    private void SubscribeEvents()
    {
        button_Arena.clicked += HandleArenaClicked;
        button_StartGame.clicked += HandleNewGameClicked;
        button_Characters.clicked += HandleCharacterClocked;
        button_Lore.clicked += HandleLoreClicked;
        button_Options.clicked += HandleOptionsClicked;
        button_ExitGame.clicked += HandleExitGameClicked;
    }

    private void UnsubscribeEvents()
    {
        button_Arena.clicked -= HandleArenaClicked;
        button_StartGame.clicked -= HandleNewGameClicked;
        button_Characters.clicked -= HandleCharacterClocked;
        button_Lore.clicked -= HandleLoreClicked;
        button_Options.clicked -= HandleOptionsClicked;
        button_ExitGame.clicked -= HandleExitGameClicked;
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
