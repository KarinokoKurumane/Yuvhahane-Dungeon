using UnityEngine;
using System;
using System.Text;

public static class DebugManager
{
    public static bool IsDebug = true;

    private static float fpsTimer = 0f;
    private static int fps = 0;

    public static string ShowFPS()
    {
        if (!IsDebug) return string.Empty;

        fpsTimer += Time.unscaledDeltaTime;

        if (fpsTimer >= .5f)
        {
            fps = (int)(1f / Time.unscaledDeltaTime);
            fpsTimer = 0f;
        }

        Span<char> buffer = stackalloc char[3]; // max "999"
        int length = 0;

        if (fps >= 100)
            buffer[length++] = (char)('0' + (fps / 100) % 10);
        if (fps >= 10)
            buffer[length++] = (char)('0' + (fps / 10) % 10);

        buffer[length++] = (char)('0' + fps % 10);

        return new string(buffer.Slice(0, length));
    }

    public static void LogNullCheck(object caller, params (string, object)[] args)
    {
        bool isNull = false;
        if (caller == null)
        {
            Debug.LogError($"DebugManager.LogNullCheck: caller does not exist");
            return;
        }

        StringBuilder sb = new();
        sb.AppendLine($"{caller.GetType().FullName} NullCheck (is NOT Null):");
        foreach ((string, object) obj in args)
        {
            if (obj.Item2 == null)
                isNull = true;
            sb.AppendLine($"{(obj.Item2 == null ? obj.Item1 : obj.Item2.GetType().Name)}: {obj.Item2 != null}");
        }
        if (isNull)
            Debug.LogWarning(sb.ToString());
        else
            Debug.Log(sb.ToString());
        sb.Clear();
    }

    public static void LogAttributeCheck(object caller, Attribute attribute, Weapon weapon)
    {
        if (caller == null)
        {
            Debug.LogError($"DebugManager.LogAttributeCheck: caller does not exist");
            return;
        }

        if (!Enum.IsDefined(typeof(RegisterData.KeysDepartment.AttributeKeys), attribute.Key))
        {
            Debug.LogError($"{caller.GetType().FullName} Attribute error: Unknown attribute key {attribute.Key} in weapon {weapon.Key}");
        }
        else
        {
            var att = (RegisterData.KeysDepartment.AttributeKeys)attribute.Key;
            Debug.LogError($"{caller.GetType().FullName} Attribute error: No attribute {attribute.Key} ({att}) in weapon {weapon.Key}");
        }
    }
}