using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

public class WavesManager
{
    private readonly Camera camera;
    private readonly Tilemap tilemap;
    private readonly MonoBehaviour caller;
    private readonly EnemyPoolManager enemyPool;

    private readonly Vector3 mapSizeMin;
    private readonly Vector3 mapSizeMax;
    private bool bossTime = false;
    private bool eliteTime = false;

    private int maxEnemies = 100;

    public BRProfile currentProfile;

    public WavesManager(MonoBehaviour caller, string sceneName)
    {
        camera = Camera.main;

        this.caller = caller;

        currentProfile = new((caller as ISceneSettings).InitialBattleRank, (caller as ISceneSettings).MaxBattleRank);
        GameEventsManager.TriggerOnBRMapIncreased(currentProfile.Current);

        var _gameObject = caller.gameObject.scene;
        tilemap = _gameObject.GetRootGameObjects().FirstOrDefault(x => x.name == "Grid").GetComponentInChildren<Tilemap>();
        var enemyParent = _gameObject.GetRootGameObjects().FirstOrDefault(x => x.name == "EnemiesHandler");

        BoundsInt bounds = tilemap.cellBounds;
        mapSizeMin = tilemap.CellToWorld(bounds.min);
        mapSizeMax = tilemap.CellToWorld(bounds.max);

        enemyPool = new("ArenaScene", maxEnemies, enemyParent.transform);

        GameEventsManager.On5minPassed += HandleOn5minPassed;
        GameEventsManager.On10minPassed += HandleOn10minPassed;
        GameEventsManager.OnEnemyKilled += HandleOnEnemyKilled;

        StartWaveCycle(10f);
    }

    private void HandleOnEnemyKilled(GameObject gameObcject, Enemy enemy, float arg3)
    {
        enemyPool.Return(gameObcject);
    }

    public void StartWaveCycle(float interval)
    {
        caller.StartCoroutine(WaveCycle(interval));
    }

    private IEnumerator WaveCycle(float interval)
    {
        int wave = 1;
        while (true)
        {
            GenerateWave(wave++);

            yield return new WaitForSeconds(interval);
        }
    }

    public void GenerateWave(int waveNumber)
    {
        int enemyCount = Mathf.Clamp(waveNumber * 3, 5, maxEnemies);
        for (int i = 0; i < enemyCount; i++)
        {
            caller.StartCoroutine(SpawnEnemy(i * 0.5f));

            if (bossTime)
            {
                bossTime = false;
                break;
            }

            if (eliteTime)
            {
                eliteTime = false;
            }
        }
    }

    private Vector3 GetSpawnPositionNearCamera()
    {
        Vector3 screenBottomLeft = camera.ScreenToWorldPoint(new Vector3(0, 0, camera.nearClipPlane));
        Vector3 screenTopRight = camera.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, camera.nearClipPlane));

        // albo zast¹p to jakimœ HasTile lub alternatywa na wypadek jakieœ specyficznej mapy
        int edge = Random.Range(0, 4);
        Vector3 spawnPos = edge switch
        {
            0 => new Vector3(Random.Range(screenBottomLeft.x, screenTopRight.x), screenTopRight.y + 1f, 0f), // góra
            1 => new Vector3(Random.Range(screenBottomLeft.x, screenTopRight.x), screenBottomLeft.y - 1f, 0f), // dó³
            2 => new Vector3(screenBottomLeft.x - 1f, Random.Range(screenBottomLeft.y, screenTopRight.y), 0f), // lewo
            3 => new Vector3(screenTopRight.x + 1f, Random.Range(screenBottomLeft.y, screenTopRight.y), 0f), // prawo
            _ => Vector3.zero
        };

        spawnPos.x = Mathf.Clamp(spawnPos.x, mapSizeMin.x, mapSizeMax.x);
        spawnPos.y = Mathf.Clamp(spawnPos.y, mapSizeMin.y, mapSizeMax.y);

        return spawnPos;
    }

    public IEnumerator SpawnEnemy(float delay)
    {
        yield return new WaitForSeconds(delay);
        GameObject enemy = enemyPool.Get(GetSpawnPositionNearCamera(), currentProfile.Current, eliteTime, bossTime);
    }

    private void HandleOn5minPassed(int minutes)
    {
        if (minutes % 10 != 0)
            eliteTime = true;

        currentProfile.Set(BattleRankManager.GetBR(minutes, currentProfile));
        GameEventsManager.TriggerOnBRMapIncreased(currentProfile.Current);
    }

    private void HandleOn10minPassed(int minutes)
    {
        bossTime = true;
    }
}
