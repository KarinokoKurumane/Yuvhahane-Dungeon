using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

public class ResultScreenView : MonoBehaviour
{
    private UIDocument uiDocument;

    private VisualElement root;
    private Label label_KillCount;
    private Label label_PlayedTime;
    private Label label_ValueKiller;
    private Label label_CollectedMoney;
    private Label label_CollectedXP;
    private ScrollView sv_EnemyKilled;
    private ScrollView sv_RecordsScene;
    private Button button_MainMenuButton;

    private void Awake()
    {
        if (uiDocument == null)
        {
            uiDocument = GetComponent<UIDocument>();
        }

        root = uiDocument.rootVisualElement;
        label_KillCount = root.Q<Label>(name: "ValueKillCountLabel");
        label_PlayedTime = root.Q<Label>(name: "ValuePlayedTimeLabel");
        label_ValueKiller = root.Q<Label>(name: "ValueKillerLabel");
        label_CollectedMoney = root.Q<Label>(name: "ValueCollectedMoneyLabel");
        label_CollectedXP = root.Q<Label>(name: "ValueCollectedXPLabel");
        button_MainMenuButton = root.Q<Button>(name: "MainMenuButton");
        sv_EnemyKilled = root.Q<ScrollView>(name: "sv_DetailsKilledEnemies");
        sv_RecordsScene = root.Q<ScrollView>(name: "sv_RecordScene");

        button_MainMenuButton.clicked += MainMenuButtonClicked;
    }

    public async Task WaitUntilReady()
    {
        while (root == null || label_KillCount == null || label_PlayedTime == null || label_ValueKiller == null || label_CollectedMoney == null || label_CollectedXP == null)
        {
            await Task.Yield();
        }
    }

    public void PrepareUI(string _killCount, string _playedTime, string _killedBy, string _collectedMoney, string _collectedXP)
    {
        label_KillCount.text = _killCount;
        label_PlayedTime.text = _playedTime;
        label_ValueKiller.text = _killedBy;
        label_CollectedMoney.text = _collectedMoney;
        label_CollectedXP.text = _collectedXP;
    }

    public void LoadKilledEnemies(Dictionary<int, int> enemyKiledList)
    {
        if (enemyKiledList.Count > 0)
        {
            foreach (var enemy in enemyKiledList)
            {
                var item = new VisualElement();

                var nameLabel = new Label(RegisterData.EnemyDepartment.ToDisplayInfos[enemy.Key].Name);
                nameLabel.AddToClassList("label-item");
                var countLabel = new Label($"x{enemy.Value}");
                countLabel.AddToClassList("value-label");

                item.Add(nameLabel);
                item.Add(countLabel);
                sv_EnemyKilled.Add(item);
            }
        }
    }

    public void LoadRecords(IEnumerable<SDSaveData.SDSceneRecord.SDSaveDataRecord> listRecords)
    {
        foreach (var record in listRecords)
        {
            var item = new VisualElement();
            item.AddToClassList("inline-container");

            var characterNameLabel = new Label(RegisterData.CharacterDepartment.ToDisplayInfos[record.SDRCharacterKey].Name);
            characterNameLabel.AddToClassList("inline-item");
            var killCountLabel = new Label(record.SDRKillCount.ToString());
            killCountLabel.AddToClassList("inline-item");
            var timeLabel = new Label(record.SDRTimePlay);
            timeLabel.AddToClassList("inline-item");

            item.Add(characterNameLabel);
            item.Add(killCountLabel);
            item.Add(timeLabel);
            sv_RecordsScene.Add(item);
        }
    }

    private void MainMenuButtonClicked()
    {
        AudioManager.Instance.PlaySFX("click");
        GameEventsManager.TriggerOnReturnToMainMenuClicked();
    }

    private void OnDestroy()
    {
        button_MainMenuButton.clicked -= MainMenuButtonClicked;
    }
}
