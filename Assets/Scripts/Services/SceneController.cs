using System;
using UnityEngine.SceneManagement;

public static class SceneController
{
    public static string PlannedScene = "MainMenuScene";

    public static void LoadScene(string targetScene, string plannedScene = default)
    {
        PlannedScene = plannedScene != default ? plannedScene : targetScene;
        SceneManager.LoadScene(targetScene);
    }
}
