using UnityEngine;
using UnityEngine.SceneManagement;

public class RSBootstraper: MonoBehaviour
{
    [SerializeField] private ResultScreenView resultScreenView;
    [SerializeField] private ResultScreenLogic resultScreenLogic;

    private void Awake()
    {
        resultScreenView = GetComponent<ResultScreenView>();
        resultScreenView.enabled = false;
        resultScreenLogic = GetComponent<ResultScreenLogic>();
        resultScreenLogic.enabled = false;

        SubscribeEvents();
    }

    private async void Start()
    {
        await resultScreenView.WaitUntilReady();
        resultScreenView.enabled = true;
        resultScreenLogic.enabled = true;
        resultScreenView.LoadRecords(resultScreenLogic.GetRecordsSceneFormSave());
        resultScreenView.LoadKilledEnemies(ResultStatistics.EnemyKilled);
        resultScreenView.PrepareUI(
            ResultStatistics.KillCount.ToString(),
            ResultStatistics.PlayedTime,
            ResultStatistics.KilledBy,
            ResultStatistics.CollectedMoney.ToString(),
            ResultStatistics.CollectedXP.ToString()
        );
    }

    private void HandleOnReturnToMainMenuClicked()
    {
        ResultStatistics.ResetData();
        resultScreenView.enabled = false;
        resultScreenLogic.enabled = false;
        GameManager.CloseSesion();
    }

    private void SubscribeEvents()
    {
        GameEventsManager.OnReturnToMainMenuClicked += HandleOnReturnToMainMenuClicked;
    }

    private void UnsubscribeEvents()
    {
        GameEventsManager.OnReturnToMainMenuClicked -= HandleOnReturnToMainMenuClicked;
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}