using UnityEngine;

public class DropSystemManager : MonoBehaviour
{
    public static DropSystemManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        GameEventsManager.OnEnemyKilled += HandleEnemyKilled;
        Debug.Log("DropSystemManager initialized and listening for enemy kills.");
    }

    private void HandleEnemyKilled(GameObject enemyObj, Enemy enemyData, float battleRank)
    {
        Vector3 dropPosition = enemyObj.transform.position;

        TrySpawnDrop(dropPosition, battleRank);
    }

    private void TrySpawnDrop(Vector3 position, float battleRank)
    {
        float dropRoll = Random.value;
        if (dropRoll > 0.5f) return; // 50% szansy na jakikolwiek drop

        float typeRoll = Random.value;
        if (typeRoll < 0.2f)
        {
            TrySpawnCombatXP(position, battleRank); // 20% XP
        }
        else
        {
            TrySpawnCoin(position, battleRank); // 80% monety
        }
    }

    private void TrySpawnCoin(Vector3 position, float battleRank)
    {
        var coin = DropPoolManager.Instance.GetCoin(position);
        //if (coin != null)
        //{
        //    var controller = coin.GetComponent<MoneyController>();
        //    controller.Initialize(CalculateCoinValue(battleRank));
        //}
    }

    private void TrySpawnCombatXP(Vector3 position, float battleRank)
    {
        var xp = DropPoolManager.Instance.GetXP(position);
        //if (xp != null)
        //{
        //    var controller = xp.GetComponent<XPController>();
        //    controller.Initialize(CalculateXPValue(battleRank));
        //}
    }

    private int CalculateCoinValue(float battleRank)
    {
        return Mathf.RoundToInt(Random.Range(1f, 3f + battleRank * 2f));
    }

    private int CalculateXPValue(float battleRank)
    {
        return Mathf.RoundToInt(Random.Range(5f, 10f + battleRank * 5f));
    }

    private void OnDestroy()
    {
        GameEventsManager.OnEnemyKilled -= HandleEnemyKilled;
    }
}