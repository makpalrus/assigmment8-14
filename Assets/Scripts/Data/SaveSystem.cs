using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    public static string FilePath
    {
        get { return Path.Combine(Application.persistentDataPath, "save.json"); }
    }

    public static SaveData Load()
    {
        if (!File.Exists(FilePath))
            return new SaveData();

        try
        {
            string json = File.ReadAllText(FilePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null) return new SaveData();
            if (data.unlockedLevels == null) return new SaveData();
            if (!data.unlockedLevels.Contains(1)) return new SaveData();
            if (data.bestTime < 0f) return new SaveData();
            if (float.IsNaN(data.bestTime)) return new SaveData();
            if (float.IsInfinity(data.bestTime)) return new SaveData();
            return data;
        }
        catch (Exception error)
        {
            Debug.LogWarning("Save reset to defaults. " + error.Message);
            return new SaveData();
        }
    }

    public static bool Save(SaveData data)
    {
        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
            return true;
        }
        catch (Exception error)
        {
            Debug.LogWarning("Could not save progress. " + error.Message);
            return false;
        }
    }

    public static bool Delete()
    {
        try
        {
            if (File.Exists(FilePath)) File.Delete(FilePath);
            return true;
        }
        catch (Exception error)
        {
            Debug.LogWarning("Could not reset progress. " + error.Message);
            return false;
        }
    }
}
