using System.Collections.Generic;
using UnityEngine;
using static RegisterData;

public class DropPoolManager : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private GameObject xpPrefab;
    [SerializeField] private int poolSize = 50;

    private Queue<GameObject> coinPool = new();
    private Queue<GameObject> xpPool = new();

    private bool isCoinPoolFull = false;
    private bool isXPPoolFull = false;

    public static DropPoolManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void InitializePool(Transform transform)
    {
        coinPrefab = PrefabDepartment.Prefabs["MoneyPrefab"];
        xpPrefab = PrefabDepartment.Prefabs["XPPrefab"];

        for (int i = 0; i < poolSize; i++)
        {
            var coin = Instantiate(coinPrefab, transform);
            coin.SetActive(false);
            coinPool.Enqueue(coin);

            var xp = Instantiate(xpPrefab, transform);
            xp.SetActive(false);
            xpPool.Enqueue(xp);
        }
    }

    public GameObject GetCoin(Vector3 position)
    {
        GameObject coin;
        if (coinPool.Count > 0)
        {
            coin = coinPool.Dequeue();
            isCoinPoolFull = false;
        }
        else
        {
            if (!isCoinPoolFull)
            {
                Debug.LogWarning("DropPoolManager: Coin Pool limit!");
                isCoinPoolFull = true;
            }
            return null;
        }
        coin.transform.position = position;
        coin.SetActive(true);
        return coin;
    }

    public GameObject GetXP(Vector3 position)
    {
        GameObject xp;
        if (xpPool.Count > 0)
        {
            xp = xpPool.Dequeue();
            isXPPoolFull = false;
        }
        else
        {
            if (!isXPPoolFull)
            {
                Debug.LogWarning("DropPoolManager: XP Pool limit!");
                isXPPoolFull = true;
            }
            return null;
        }
        xp.transform.position = position;
        xp.SetActive(true);
        return xp;
    }

    public void ReturnToPool(GameObject obj, DropEnums.DropTypes type)
    {
        obj.SetActive(false);
        switch (type)
        {
            case DropEnums.DropTypes.Coin: coinPool.Enqueue(obj); break;
            case DropEnums.DropTypes.XP: xpPool.Enqueue(obj); break;
        }
    }
}