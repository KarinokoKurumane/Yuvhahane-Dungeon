using UnityEngine;

public class BurstController : MonoBehaviour
{
    private float burstCountdown = 2f;
    private int killsPerBonusStep = 10;
    private int burstKillCount = 0;
    private float burstTimer = 0f;
    private bool isBurstActive = false;

    public int BurstModifier
    {
        get
        {
            if (!isBurstActive) return 0;
            return Mathf.FloorToInt(burstKillCount / (float)killsPerBonusStep);
        }
    }

    public void Awake()
    {
        ResetBurst();

        GameEventsManager.OnEnemyKilled += HandleOnEnemyKilled;
    }

    private void Update()
    {
        if (!isBurstActive) return;

        burstTimer -= Time.deltaTime;

        float cooldownPercent = Mathf.Clamp01(burstTimer / burstCountdown) * 100f;
        GameEventsManager.TriggerOnBurstCooldownUpdated(cooldownPercent);

        if (burstTimer <= 0f)
        {
            ResetBurst();
        }
    }

    private void HandleOnEnemyKilled(GameObject go, Enemy enemy, float value)
    {
        if (!isBurstActive || burstTimer <= 0f)
        {
            burstKillCount = 1;
            isBurstActive = true;
        }
        else
        {
            burstKillCount++;
        }

        burstTimer = burstCountdown;

        float bonusPercent = Mathf.Floor(burstKillCount / (float)killsPerBonusStep) * 1f;
        GameEventsManager.TriggerOnBurstLevelUpadated(bonusPercent);
    }

    private void ResetBurst()
    {
        burstKillCount = 0;
        burstTimer = 0f;
        isBurstActive = false;

        GameEventsManager.TriggerOnBurstLevelUpadated(0f);
        GameEventsManager.TriggerOnBurstCooldownUpdated(0f);
    }
}