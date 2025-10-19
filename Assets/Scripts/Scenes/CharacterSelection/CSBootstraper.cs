using UnityEngine;

public class CSBootstraper : MonoBehaviour
{
    [SerializeField] private CharacterSelectionUI ui;

    private void Awake()
    {
        GameManager.ShowLoadingScreen();

        ui = GetComponent<CharacterSelectionUI>();
        ui.enabled = false;

        if (AudioManager.Instance == null)
        {
            Instantiate(RegisterData.PrefabDepartment.Prefabs["AudioManager"]);
        }
    }

    private async void Start()
    {
        await ui.WaitUntilReady();
        ui.enabled = true;

        if (!AudioManager.Instance.IsMusicPlaying)
            AudioManager.Instance.PlayMusic("mainMusik");

        GameEventsManager.TriggerOnSceneLoaded();
        GameManager.HideLoadingScreen();
    }
}
