using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public static class SaveManager
{
    private static string SaveDirectory =>
        Path.Combine(Application.persistentDataPath, "Saves");

    private static string GetPath(string fileName)
    {
        return Path.Combine(SaveDirectory, fileName + ".json");
    }

    public static void Save<T>(string fileName, T data)
    {
        string path = GetPath(fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path));

        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        File.WriteAllText(path, json);

        Debug.Log($"[SaveManager] Saved: {path}");
    }

    public static T Load<T>(string fileName)
    {
        if (!Exists(fileName))
            return default;

        string json = File.ReadAllText(GetPath(fileName));
        return JsonConvert.DeserializeObject<T>(json);
    }

    public static bool Exists(string fileName)
    {
        return File.Exists(GetPath(fileName));
    }

    public static void Delete(string fileName)
    {
        if (Exists(fileName))
            File.Delete(GetPath(fileName));
    }

    public static void OpenSaveDirectory()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        Debug.LogWarning("Save directory is stored in browser storage.");
#else
        Directory.CreateDirectory(SaveDirectory);
        Application.OpenURL(SaveDirectory);
#endif
    }
}