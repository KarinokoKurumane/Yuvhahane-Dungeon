using UnityEngine;

public class MainMenuBootstraper : MonoBehaviour
{
    [SerializeField] private MainMenuUI ui;

    private void Awake()
    {
        ui = GetComponent<MainMenuUI>();
        ui.enabled = false;

        if (AudioManager.Instance == null)
        {
            Instantiate(RegisterData.PrefabDepartment.Prefabs["AudioManager"]);
        }
    }

    private async void Start()
    {
        if (!await SaveManager.SaveCheckAsync())
        {
            SaveManager.CreateEmptySave();
        }
        await ui.WaitUntilReady();
        ui.enabled = true;

        AudioManager.Instance.PlayMusic("mainMusik");
        GameManager.HideLoadingScreen();

        GameEventsManager.TriggerOnSceneLoaded();
    }
}
