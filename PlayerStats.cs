public static class PlayerStats
{
    private static int totalRuns = 0;
    private static int runsCompleted = 0;
    private static int runsFailed = 0;
    private static int runsAbandoned = 0;

    private static int highestWorldReached = 0;
    private static int encountersCompleted = 0;

    public static int TotalRuns => totalRuns;
    public static int RunsCompleted => runsCompleted;
    public static int RunsFailed => runsFailed;
    public static int RunsAbandoned => runsAbandoned;

    public static int HighestWorldReached => highestWorldReached;
    public static int EncountersCompleted => encountersCompleted;

    public static float WinRate => totalRuns > 0 ? (float)runsCompleted / totalRuns : 0f;

    public static void StartRun()
    {
        totalRuns++;
        FlagManager.SaveProfile();
    }

    public static void CompleteRun()
    {
        runsCompleted++;
        FlagManager.SaveProfile();
    }

    public static void FailRun()
    {
        runsFailed++;
        FlagManager.SaveProfile();
    }

    public static void AbandonRun()
    {
        runsAbandoned++;
        FlagManager.SaveProfile();
    }

    public static void ReachWorld(int world)
    {
        if (world <= highestWorldReached) return;

        highestWorldReached = world;
        FlagManager.SaveProfile();
    }

    public static void CompleteEncounter()
    {
        encountersCompleted++;
        FlagManager.SaveProfile();
    }

    public static PlayerStatsSaveData ExportSaveData()
    {
        return new PlayerStatsSaveData()
        {
            totalRuns = totalRuns,
            runsCompleted = runsCompleted,
            runsFailed = runsFailed,
            runsAbandoned = runsAbandoned,

            highestWorldReached = highestWorldReached,
            encountersCompleted = encountersCompleted
        };
    }

    public static void LoadSaveData(PlayerStatsSaveData data)
    {
        totalRuns = data.totalRuns;
        runsCompleted = data.runsCompleted;
        runsFailed = data.runsFailed;
        runsAbandoned = data.runsAbandoned;

        highestWorldReached = data.highestWorldReached;
        encountersCompleted = data.encountersCompleted;
    }
}

[System.Serializable]
public class PlayerStatsSaveData
{
    public int totalRuns;
    public int runsCompleted;
    public int runsFailed;
    public int runsAbandoned;

    public int highestWorldReached;
    public int encountersCompleted;
}