using System;
using UnityEngine;

public class TimeManager
{
    private static int time = 0;

    private static string _playedTime = string.Empty;
    public static string PlayedTime
    {
        get
        {
            FormatTime();
            return _playedTime;
        }
        set => _playedTime = value;
    }

    private static int last5EventTime = 0;
    private static int last10EventTime = 0;

    private static int _minutes = 0;
    public static int Minutes
    {
        get { return _minutes; }
        set
        {
            if (value % 5 == 0 && last5EventTime != value)
            {
                last5EventTime = value;
                GameEventsManager.TriggerOn5minPassed(value);
            }
            if (value % 10 == 0 && last10EventTime != value)
            {
                last10EventTime = value;
                GameEventsManager.TriggerOn10minPassed(value);
            }
            _minutes = value;
        }
    }

    public static void Update()
    {
        time = Mathf.FloorToInt(Time.timeSinceLevelLoad);
    }

    public static void FormatTime()
    {
        int totalSeconds = time;
        int hours = totalSeconds / 3600;
        Minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        Span<char> buffer = stackalloc char[8];
        int pos = 0;

        buffer[pos++] = (char)('0' + hours / 10);
        buffer[pos++] = (char)('0' + hours % 10);
        buffer[pos++] = ':';

        buffer[pos++] = (char)('0' + Minutes / 10);
        buffer[pos++] = (char)('0' + Minutes % 10);
        buffer[pos++] = ':';

        buffer[pos++] = (char)('0' + seconds / 10);
        buffer[pos++] = (char)('0' + seconds % 10);

        _playedTime = new string(buffer);
    }

    // zewnętrzne zastosowanie, nie ma nic wspólnego z pomiarem czasu sesji
    public static string FormatTime(int _time)
    {
        int totalSeconds = _time;
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        Span<char> buffer = stackalloc char[8];
        int pos = 0;

        buffer[pos++] = (char)('0' + hours / 10);
        buffer[pos++] = (char)('0' + hours % 10);
        buffer[pos++] = ':';

        buffer[pos++] = (char)('0' + minutes / 10);
        buffer[pos++] = (char)('0' + minutes % 10);
        buffer[pos++] = ':';

        buffer[pos++] = (char)('0' + seconds / 10);
        buffer[pos++] = (char)('0' + seconds % 10);

        return new string(buffer);
    }
}