using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

[Serializable]
public class ArenaSceneView : MonoBehaviour
{
    public UIDocument uiDocument;

    private Label killCountLabel;
    private Label timeCounterLabel;
    private Label enemyCounterLabel;
    private Label fpsCounterLabel;
    private Label brCounterLabel;
    private Label moneyCounteLabel;
    private Label xpCounterLabel;
    private Label burstCounterLabel;
    private VisualElement burstBar;

    private int enemyCount = 0;

    private void Awake()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponentInChildren<UIDocument>();
        }

        killCountLabel = uiDocument.rootVisualElement.Q<Label>("label_KillCounter");
        timeCounterLabel = uiDocument.rootVisualElement.Q<Label>("label_TimeCounter");
        enemyCounterLabel = uiDocument.rootVisualElement.Q<Label>("label_EnemyCounter");
        fpsCounterLabel = uiDocument.rootVisualElement.Q<Label>("label_FPSCounter");
        brCounterLabel = uiDocument.rootVisualElement.Q<Label>("label_BRCounter");
        moneyCounteLabel = uiDocument.rootVisualElement.Q<Label>("label_MoneyCounter");
        xpCounterLabel = uiDocument.rootVisualElement.Q<Label>("label_XPCounter");
        burstCounterLabel = uiDocument.rootVisualElement.Q<Label>("label_BurstCounter");
        burstBar = uiDocument.rootVisualElement.Q<VisualElement>("va_BurstBar");


        GameEventsManager.OnKillConuted += HandleOnKillCounted;
        GameEventsManager.OnEnemySpawned += HandleOnEnemySpawned;
        GameEventsManager.OnEnemyReturned += HandleOnEnemyReturned;
        GameEventsManager.OnBRMapIncreased += HandleOnBRMapIncreased;
        GameEventsManager.OnMoneyUIUpdate += HandleOnMoneyUIUpdate;
        GameEventsManager.OnCombatXPUIUpdate += HandleOnCombatXPUIUpdate;
        GameEventsManager.OnBurstLevelUpadated += HandleOnBurstLevelUpadated;
        GameEventsManager.OnBurstCooldownUpdated += HandleOnBurstCooldownUpdated;
    }

    public async Task WaitUntilReady()
    {
        while (killCountLabel == null || timeCounterLabel == null || brCounterLabel == null || moneyCounteLabel == null || xpCounterLabel == null || burstCounterLabel == null)
        {
            await Task.Yield();
        }
    }

    private void Update()
    {
        fpsCounterLabel.text = DebugManager.ShowFPS();
        timeCounterLabel.text = TimeManager.PlayedTime;
    }

    private void HandleOnBurstCooldownUpdated(float value)
    {
        burstBar.style.width = value;
    }

    private void HandleOnBurstLevelUpadated(float value)
    {
        burstCounterLabel.text = value.ToString();
    }

    private void HandleOnMoneyUIUpdate(int value)
    {
        moneyCounteLabel.text = value.ToString();
    }

    private void HandleOnCombatXPUIUpdate(int value)
    {
        xpCounterLabel.text = value.ToString();
    }

    private void HandleOnEnemyReturned(EnemyController enemyController)
    {
        enemyCount--;
        enemyCounterLabel.text = enemyCount.ToString();
    }

    private void HandleOnKillCounted(int count)
    {
        enemyCount--;
        killCountLabel.text = count.ToString();
        enemyCounterLabel.text = enemyCount.ToString();
    }

    private void HandleOnEnemySpawned(EnemyController enemyController = default)
    {
        enemyCount++;
        enemyCounterLabel.text = enemyCount.ToString();
    }

    private void HandleOnBRMapIncreased(int amount)
    {
        brCounterLabel.text = amount.ToString();
    }

    private void OnDestroy()
    {
        GameEventsManager.OnKillConuted -= HandleOnKillCounted;
        GameEventsManager.OnEnemySpawned -= HandleOnEnemySpawned;
        GameEventsManager.OnEnemyReturned -= HandleOnEnemyReturned;
        GameEventsManager.OnBRMapIncreased -= HandleOnBRMapIncreased;
        GameEventsManager.OnMoneyUIUpdate -= HandleOnMoneyUIUpdate;
        GameEventsManager.OnCombatXPUIUpdate -= HandleOnCombatXPUIUpdate;
    }
}
