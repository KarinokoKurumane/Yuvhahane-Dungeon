using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static ResultStatistics;

public class ResultScreenLogic : MonoBehaviour
{
    private void Awake()
    {
        SaveGameData();
        Debug.Log($"ResultScreenLogic: Awake");
    }

    public void SaveGameData()
    {
        // zapis postępów gracza
        SaveManager.Save<SDSaveData.SDPlayer>(data =>
        {
            data.SDPCombatXP += CollectedXP;
            data.SDPMoney += CollectedMoney;
            data.UpdateKillRecord(EnemyKilled);
        });

        // zapis rekordu sceny
        SaveManager.Save<SDSaveData.SDSceneRecord>(scene =>
        {
            scene.AddRecord(SceneManager.GetActiveScene().buildIndex, new SDSaveData.SDSceneRecord.SDSaveDataRecord(GameManager.SelectedCharacter.Key, KillCount, PlayedTime));
        });
    }

    public IEnumerable<SDSaveData.SDSceneRecord.SDSaveDataRecord> GetRecordsSceneFormSave()
    {
        Debug.Log($"ResultScreenLogic: IEnumerable");
        return SaveManager.Load<SDSaveData.SDSceneRecord>().SceneRecords[SceneManager.GetActiveScene().buildIndex]?.Records;
    }
}