using System.Collections.Generic;

public static class ResultStatistics
{
    public static Dictionary<int, int> EnemyKilled { get; private set; } = new();
    public static string KilledBy { get; private set; }
    public static string PlayedTime { get; private set; }

    private static int _collectedXP = 0;
    public static int CollectedXP
    {
        get => _collectedXP;
        set
        {
            _collectedXP += value;
            GameEventsManager.TriggerOnCombatXPUIUpdate(_collectedXP);
        }
    }

    private static int _collectedMoney = 0;
    public static int CollectedMoney
    {
        get => _collectedMoney;
        set
        {
            _collectedMoney += value;
            GameEventsManager.TriggerOnMoneyUIUpdate(_collectedMoney);
        }
    }

    private static int _killCount = 0;
    public static int KillCount
    {
        get => _killCount;
        set { _killCount++; }
    }

    public static void SetPlayedTime(string value) => PlayedTime = value;
    public static void SetPlayerKiller(string value) => KilledBy = value;

    public static void ResetData()
    {
        EnemyKilled.Clear();
        KilledBy = string.Empty;
        PlayedTime = string.Empty;
        _killCount = 0;
        _collectedXP = 0;
        _collectedMoney = 0;
    }
}
