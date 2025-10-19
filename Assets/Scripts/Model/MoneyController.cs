using UnityEngine;

public class MoneyController : MonoBehaviour
{
    private bool isCollected = false;
    private int value = 1;

    public void Initialize(int coinValue)
    {
        value = coinValue + (coinValue * GameManager.GetBurstModifier());
        isCollected = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (!other.CompareTag("Player")) return;

        isCollected = true;

        GameEventsManager.TriggerOnMoneyCollected(value);
        DropPoolManager.Instance.ReturnToPool(gameObject, DropEnums.DropTypes.Coin);
    }

}
