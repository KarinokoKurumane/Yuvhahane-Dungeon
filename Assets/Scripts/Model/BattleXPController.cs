using UnityEngine;

public class BattleXPController : MonoBehaviour
{
    private bool isCollected = false;
    private int xpValue = 1;

    public void Initialize(int value)
    {
        xpValue = value;
        isCollected = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (!other.CompareTag("Player")) return;

        isCollected = true;

        GameEventsManager.TriggerOnXPCollected(xpValue);
        DropPoolManager.Instance.ReturnToPool(gameObject, DropEnums.DropTypes.XP);
    }

}
