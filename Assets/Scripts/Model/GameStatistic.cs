using UnityEngine;
using static ResultStatistics;

/// <summary>
/// Zbiera dane z ca³ej sesji gry, takie jak liczba zabitych wrogów, zebrana kasa i doœwiadczenie.
/// Jesli to mo¿liwe, przekazuje te dane do innych systemów gry takich jak ResultStatistics.
/// </summary>
public class GameStatistic : MonoBehaviour
{
    private void Start()
    {
        GameEventsManager.OnEnemyKilled += HandleOnEnemyKilled;
        GameEventsManager.OnMoneyCollected += HandleOnMoneyCollected;
        GameEventsManager.OnXPCollected += HandleOnXPCollected;
    }

    private void HandleOnEnemyKilled(GameObject gameObject, Enemy enemy, float enemyBattleRank)
    {
        KillCount++;
        GameEventsManager.TriggerKillCounted(KillCount);

        if(EnemyKilled.ContainsKey(enemy.Key))
            EnemyKilled[enemy.Key]++;
        else
            EnemyKilled.Add(enemy.Key, 1);
    }

    private void HandleOnMoneyCollected(int amount)
    {
        CollectedMoney = amount;
    }

    private void HandleOnXPCollected(int amount)
    {
        CollectedXP = amount;
    }

    private void OnDestroy()
    {
        GameEventsManager.OnEnemyKilled -= HandleOnEnemyKilled;
        GameEventsManager.OnMoneyCollected -= HandleOnMoneyCollected;
        GameEventsManager.OnXPCollected -= HandleOnXPCollected;
    }
}