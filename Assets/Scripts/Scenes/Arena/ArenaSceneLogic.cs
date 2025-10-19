using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[Serializable]
public class ArenaSceneLogic : MonoBehaviour, ISceneSettings
{
    public int EnemiesMinCount { get; set; } = 10;
    public int EnemiesMaxCount { get; set; } = 100;
    public int InitialBattleRank { get; set; } = 50;
    public int MaxBattleRank { get; set; } = 1500;

    private bool isPaused = false;

    public void InitializeLogic(Transform playerHandler)
    {
        Instantiate(GameManager.CharacterPrefab, playerHandler.transform).GetComponent<PlayerBootstraper>().Initialize(GameManager.SelectedCharacter, GameManager.SelectedWeapon);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WavesManager wavesManager = new(this, SceneManager.GetActiveScene().name);

        GameEventsManager.OnGameOver += HandleOnGameOver;
    }

    // Update is called once per frame
    void Update()
    {
        TimeManager.Update();
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isPaused = !isPaused;
            if (isPaused)
            {
                GameEventsManager.TriggerOnPauseToggled(isPaused);
                Time.timeScale = 0f;
            }
            else
            {
                GameEventsManager.TriggerOnPauseToggled(isPaused);
                Time.timeScale = 1f;
            }
        }
    }

    private void HandleOnGameOver()
    {
        //GameManager.CloseSesion();
        ResultStatistics.SetPlayedTime(TimeManager.PlayedTime);
        GameManager.ShowResultScreen();
        //SceneController.LoadScene("ResultScene");
    }

    private void OnDestroy()
    {
        GameEventsManager.OnGameOver -= HandleOnGameOver;
    }
}
