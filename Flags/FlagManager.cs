using System.Collections.Generic;
using UnityEngine;

public enum FlagType
{
    temporary = 0,
    permanant = 1,
    session = 2
}

public static class FlagManager
{
    private readonly static Dictionary<string, FlagType> flags = new();

    private const string saveFile = "profile";

    public static void AddFlag(string name, FlagType type)
    {
        bool exists = flags.TryGetValue(name, out FlagType previousType);

        flags[name] = type;

        if (type == FlagType.permanant || (exists && previousType == FlagType.permanant))
            SaveProfile();

        Debug.Log($"[Flags] {(exists ? "Updated" : "Added")}: {name} ({type})");
    }

    public static void RemoveFlag(string name)
    {
        if (flags.TryGetValue(name, out FlagType type))
        {
            flags.Remove(name);

            if (type == FlagType.permanant)
                SaveProfile();

            Debug.Log($"[Flags] Removed: {name}");
        }
        else
            Debug.LogWarning($"[Flags] Cannot remove: {name} (Not Found)");
    }

    public static bool ContainsFlag(string name)
    {
        return flags.ContainsKey(name);
    }

    public static void ClearTemporaryFlags()
    {
        List<string> toRemove = new();

        foreach (var flag in flags)
        {
            if (flag.Value == FlagType.temporary)
                toRemove.Add(flag.Key);
        }

        foreach (string name in toRemove)
            RemoveFlag(name);
    }

    public static string[] ExportPermanantFlags()
    {
        List<string> exported = new();

        foreach (var flag in flags)
        {
            if (flag.Value == FlagType.permanant)
                exported.Add(flag.Key);
        }

        return exported.ToArray();
    }

    public static void LoadPermanantFlags(string[] savedFlags)
    {
        if (savedFlags == null) return;

        foreach (string name in savedFlags)
            flags[name] = FlagType.permanant;
    }
    public static string[] ExportTempFlags()
    {
        List<string> exported = new();

        foreach (var flag in flags)
        {
            if (flag.Value == FlagType.temporary)
                exported.Add(flag.Key);
        }

        return exported.ToArray();
    }

    public static void LoadTempFlags(string[] savedFlags)
    {
        if (savedFlags == null) return;

        foreach (string name in savedFlags)
            flags[name] = FlagType.temporary;
    }

    public static void SaveProfile()
    {
        PlayerProfileSaveData data = new()
        {
            flags = ExportPermanantFlags(),
            statistics = PlayerStats.ExportSaveData()
        };

        SaveManager.Save("profile", data);
    }

    public static void LoadProfile()
    {
        if (!SaveManager.Exists("profile")) return;

        PlayerProfileSaveData data = SaveManager.Load<PlayerProfileSaveData>("profile");

        LoadPermanantFlags(data.flags);
        PlayerStats.LoadSaveData(data.statistics);

        Debug.Log("[Profile] Player profile loaded.");
    }

    public static void DebugCommand()
    {
        AddFlag("First Game", FlagType.permanant);
    }
}

[System.Serializable]
public class PlayerProfileSaveData
{
    public string[] flags;
    public PlayerStatsSaveData statistics = new();
}