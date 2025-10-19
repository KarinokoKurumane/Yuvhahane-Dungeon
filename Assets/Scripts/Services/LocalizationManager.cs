using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

public static class LocalizationManager
{
    private static Dictionary<string, string> currentLanguage;
    private static Dictionary<string, string> fallbackLanguage;

    private static HashSet<string> requiredKeys;

    private static readonly string langFolder = Path.Combine(Application.streamingAssetsPath, "Languages");

    private static string currentLangCode = "polski";
    public static string CurrentLanguageCode
    {
        get => currentLangCode;
        set
        {
            if (value != currentLangCode)
            {
                LoadLanguage(value);
            }
        }
    }

    public static void LoadLanguage(string langCode)
    {
        currentLangCode = langCode;
        currentLanguage = LoadFromFile(langCode);
        fallbackLanguage = LoadFromFile("polski");
    }

    private static Dictionary<string, string> LoadFromFile(string langCode)
    {
        string path = Path.Combine(langFolder, $"{langCode}.json");

        if (!File.Exists(path))
        {
            Debug.LogWarning($"Language file not found: {path}");
            return new Dictionary<string, string>();
        }

        string json = File.ReadAllText(path);
        return JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
    }

    public static string Translate(string key, Dictionary<string, string> tags = null)
    {
        string raw = currentLanguage.ContainsKey(key) ? currentLanguage[key] : fallbackLanguage.ContainsKey(key) ? fallbackLanguage[key] : $"#{key}";

        if (tags != null)
        {
            foreach (var tag in tags)
            {
                raw = raw.Replace($"{{{tag.Key}}}", tag.Value);
            }
        }

        return raw;
    }

    public static List<string> GetAvailableLanguages()
    {
        string _langFolder = langFolder;
        var files = Directory.GetFiles(_langFolder, "*.json");
        var langs = new List<string>();

        foreach (var file in files)
        {
            langs.Add(Path.GetFileNameWithoutExtension(file));
        }

        return langs;
    }

    private static void InitializeRequiredKeys()
    {
        string fallbackPath = Path.Combine(langFolder, "polski.json");

        if (!File.Exists(fallbackPath))
        {
            Debug.LogError("Fallback language file not found!");
            requiredKeys = new HashSet<string>();
            return;
        }

        string json = File.ReadAllText(fallbackPath);
        var fallbackDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
        requiredKeys = new HashSet<string>(fallbackDict.Keys);
    }

    private static bool ValidateLanguage(Dictionary<string, string> langDict, string langCode)
    {
        InitializeRequiredKeys();
        bool isValid = true;

        string logPath = Path.Combine(langFolder, $"{langCode}_ValidateErrors.txt");
        using (StreamWriter writer = new(logPath, false))
        {
            foreach (var key in requiredKeys)
            {
                if (!langDict.ContainsKey(key))
                {
                    writer.WriteLine($"Missing key: {key}");
                    isValid = false;
                }
                else if (string.IsNullOrWhiteSpace(langDict[key]))
                {
                    writer.WriteLine($"Empty key: {key}");
                    isValid = false;
                }
            }
        }

        if (isValid && File.Exists(logPath))
        {
            File.Delete(logPath);
        }
        else
        {
            Debug.LogWarning($"Validation errors found in {langCode}. See {logPath} for details.");
        }
        return isValid;
    }
}