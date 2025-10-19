using UnityEngine;

public class ArenaBootstraper : MonoBehaviour
{
    [SerializeField] private GameObject playerHandler;
    [SerializeField] private GameObject enemyHandler;
    [SerializeField] private GameObject dropHandler;
    [SerializeField] private GameObject tilemapHandler;
    [SerializeField] private GameObject borderHadler;

    private ArenaSceneView arenaSceneView;
    private ArenaSceneLogic arenaSceneLogic;
    private GameStatistic gameStatistic;
    private BurstController burstController;
    private DropPoolManager dropPoolManager;
    private DropSystemManager dropSystemManager;
    private ArenaGenerator arenaGenerator;

    private void Awake()
    {
        SubscribeEvents();

        GameManager.ShowLoadingScreen();
        Time.timeScale = 0f;

        if (playerHandler == null)
        {
            Debug.LogError("PlayerHandler is not assigned in the inspector.");
            return;
        }
        if (enemyHandler == null)
        {
            Debug.LogError("EnemyHandler is not assigned in the inspector.");
            return;
        }
        if (dropHandler == null)
        {
            Debug.LogError("DropHandler is not assigned in the inspector.");
            return;
        }
        if (tilemapHandler == null)
        {
            Debug.LogError("TilemapHandler is not assigned in the inspector.");
            return;
        }
        if (borderHadler == null)
        {
            Debug.LogError("BorderHandler is not assigned in the inspector.");
            return;
        }

        if (AudioManager.Instance == null)
        {
            Instantiate(RegisterData.PrefabDepartment.Prefabs["AudioManager"]);
        }
        AudioManager.Instance.PlayMusic("arenaMusik");

        Instantiate(RegisterData.PrefabDepartment.Prefabs["BHGameUI"], this.transform);

        arenaSceneView = gameObject.AddComponent<ArenaSceneView>();
        arenaSceneView.enabled = false;

        arenaSceneLogic = gameObject.AddComponent<ArenaSceneLogic>();
        arenaSceneLogic.InitializeLogic(playerHandler.transform);
        arenaSceneLogic.enabled = false;

        gameStatistic = gameObject.AddComponent<GameStatistic>();
        gameStatistic.enabled = false;

        burstController = playerHandler.AddComponent<BurstController>();
        burstController.enabled = false;
        GameManager.SetBurstController(burstController);

        dropPoolManager = gameObject.AddComponent<DropPoolManager>();
        dropPoolManager.InitializePool(dropHandler.transform);

        dropSystemManager = gameObject.AddComponent<DropSystemManager>();
        dropSystemManager.enabled = false;

        arenaGenerator = gameObject.AddComponent<ArenaGenerator>();
        arenaGenerator.InitializeGenerator(tilemapHandler, borderHadler.transform);
    }

    private async void Start()
    {
        await arenaGenerator.GenerateArena();
        await arenaSceneView.WaitUntilReady();
        arenaSceneView.enabled = true;
        arenaSceneLogic.enabled = true;
        gameStatistic.enabled = true;
        burstController.enabled = true;
        dropPoolManager.enabled = true;
        dropSystemManager.enabled = true;

        Destroy(arenaGenerator);
        arenaGenerator = null;

        GameManager.HideLoadingScreen();

        Time.timeScale = 1f;
    }

    private void HandleOnGameOver()
    {
        enemyHandler.SetActive(false);
        arenaSceneView.enabled = false;
        arenaSceneLogic.enabled = false;
        gameStatistic.enabled = false;
        burstController.enabled = false;
        dropPoolManager.enabled = false;
        dropSystemManager.enabled = false;
    }

    //private void HandleOnReturnToMainMenuClicked()
    //{

    //}

    private void SubscribeEvents()
    {
        GameEventsManager.OnGameOver += HandleOnGameOver;
        //GameEventsManager.OnReturnToMainMenuClicked += HandleOnReturnToMainMenuClicked;
    }

    private void UnsubscribeEvents()
    {
        GameEventsManager.OnGameOver += HandleOnGameOver;
        //GameEventsManager.OnReturnToMainMenuClicked -= HandleOnReturnToMainMenuClicked;
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }
}
