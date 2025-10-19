using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using UnityEngine;

public class SaveManager
{
    private static readonly string SavesDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), RegisterData.GameFolderName, RegisterData.SaveFolderName);
    private static readonly string ArchivePath = Path.Combine(SavesDir, RegisterData.SaveGameFileName);

    static SaveManager()
    {
        Directory.CreateDirectory(SavesDir);
    }

    public static void CreateEmptySave()
    {
        SDSaveData.SDCharacter data = new();
        SaveToFile(data);
        SDSaveData.SDPlayer playerData = new();
        SaveToFile(playerData);
        SDSaveData.SDSceneRecord sceneData = new();
        SaveToFile(sceneData);
    }

    public static void Save<T>(Action<T> updateSaveData) where T : new()
    {
        T data = new();
        try
        {
            data = Load<T>();
        }
        catch (FileNotFoundException)
        {
            Debug.Log($"Nie znaleziono istniejących danych zapisu dla typu {typeof(T).Name}. Utworzono nowe dane zapisu.");
        }
        catch (IOException ex)
        {
            Debug.Log($"Błąd wejścia/wyjścia podczas wczytywania danych zapisu dla typu {typeof(T).Name}: {ex.Message}. Utworzono nowe dane zapisu.");
        }
        catch (System.Runtime.Serialization.SerializationException ex)
        {
            Debug.Log($"Błąd serializacji podczas wczytywania danych zapisu dla typu {typeof(T).Name}: {ex.Message}. Utworzono nowe dane zapisu.");
        }
        catch (Exception ex)
        {
            Debug.Log($"Nie udało się wczytać istniejących danych zapisu dla typu {typeof(T).Name}: {ex.Message}. Utworzono nowe dane zapisu.");
        }
        updateSaveData(data);
        SaveToFile(data);
    }

    public static void SaveToFile<T>(T data)
    {
        string fileName = GetFileName<T>();

        using var ms = new MemoryStream();
        var formatter = new BinaryFormatter();
        formatter.Serialize(ms, data);
        byte[] content = ms.ToArray();

        PackSave(fileName, content);
    }

    public static T Load<T>()
    {
        string fileName = GetFileName<T>();
        //string fileName = typeof(T).Name.ToLower() + ".dat";
        byte[] fileData = UnpackSave(fileName);

        using var ms = new MemoryStream(fileData);
        var formatter = new BinaryFormatter();
        return (T)formatter.Deserialize(ms);
    }

    private static string GetFileName<T>()
    {
        return typeof(T) switch
        {
            Type t when t == typeof(SDSaveData.SDCharacter) => RegisterData.SaveFileCharacters,
            Type t when t == typeof(SDSaveData.SDPlayer) => RegisterData.SaveFilePlayer,
            Type t when t == typeof(SDSaveData.SDSceneRecord) => RegisterData.SaveFileScenes,
            _ => typeof(T).Name.ToLower() + ".dat",
        };
    }

    public static void PackSave(string fileName, byte[] content)
    {
        Dictionary<string, byte[]> archive = new();

        // Wczytaj istniejące dane z archiwum
        if (File.Exists(ArchivePath))
        {
            using var stream = new FileStream(ArchivePath, FileMode.Open);
            using var reader = new BinaryReader(stream);

            string controllerSaveKey = reader.ReadString();
            string version = reader.ReadString();
            DateTime timestamp = DateTime.FromBinary(reader.ReadInt64());
            int fileCount = reader.ReadInt32();

            for (int i = 0; i < fileCount; i++)
            {
                string name = reader.ReadString();
                int length = reader.ReadInt32();
                byte[] data = reader.ReadBytes(length);
                archive[name] = data;
            }
        }

        // Nadpisz lub dodaj nowy plik
        archive[fileName] = content;

        // Zapisz nowe archiwum
        using var outStream = new FileStream(ArchivePath, FileMode.Create);
        using var writer = new BinaryWriter(outStream);

        writer.Write(RegisterData.ControllerSaveKey); // string, np: "bb14-1025-a17a"
        writer.Write(RegisterData.GameVersion); // string, np: "2510171400"
        writer.Write(DateTime.Now.ToBinary());
        writer.Write(archive.Count);

        foreach (var (name, data) in archive)
        {
            writer.Write(name);
            writer.Write(data.Length);
            writer.Write(data);
        }

        writer.Close();
    }

    public static async Task<bool> SaveCheckAsync()
    {
        if (!File.Exists(ArchivePath))
        {
            return false;
        }

        byte[] buffer;
        try
        {
            await using var fs = new FileStream(ArchivePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);
            buffer = new byte[fs.Length];
            int bytesRead = await fs.ReadAsync(buffer, 0, buffer.Length);
            if (bytesRead != buffer.Length)
            {
                Debug.LogWarning("Nie udało się odczytać pełnych danych z archiwum.");
                return false;
            }
        }
        catch (OutOfMemoryException ex)
        {
            Debug.LogWarning($"Archiwum zapisu jest zbyt duże, aby je wczytać: {ex.Message}");
            return false;
        }
        catch (IOException ex)
        {
            Debug.LogWarning($"Błąd wejścia/wyjścia podczas odczytu archiwum: {ex.Message}");
            return false;
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"Błąd podczas odczytu archiwum: {ex.Message}");
            return false;
        }

        await using var ms = new MemoryStream(buffer);
        using var reader = new BinaryReader(ms);

        string controllerSaveKey = reader.ReadString();
        if (!controllerSaveKey.Equals(RegisterData.ControllerSaveKey))
        {
            Debug.LogWarning($"Nieprawidłowy klucz kontrolny zapisu. {controllerSaveKey} -- {RegisterData.ControllerSaveKey}");
            return false;
        }

        string version = reader.ReadString();
        if (!RegisterData.VersionDepartment.IsVersionSupported(version))
        {
            Debug.LogWarning("Nieprawidłowa wersja zapisu.");
            return false;
        }

        return true;
    }

    public static byte[] UnpackSave(string fileName)
    {
        using var stream = new FileStream(ArchivePath, FileMode.Open);
        using var reader = new BinaryReader(stream);

        string controllerSaveKey = reader.ReadString();
        string version = reader.ReadString();
        DateTime timestamp = DateTime.FromBinary(reader.ReadInt64());
        int fileCount = reader.ReadInt32();

        for (int i = 0; i < fileCount; i++)
        {
            string name = reader.ReadString();
            int length = reader.ReadInt32();
            byte[] content = reader.ReadBytes(length);

            if (name == fileName)
                return content;
        }

        throw new FileNotFoundException($"Plik '{fileName}' nie został znaleziony w archiwum.");
    }

    public static void DeleteSave()
    {
        if (File.Exists(ArchivePath))
            File.Delete(ArchivePath);
    }

}