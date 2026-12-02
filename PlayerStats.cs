public static class PlayerStats
{
    // Lifetime Statistics
    private static int totalRuns = 0;
    private static int runsCompleted = 0;
    private static int runsFailed = 0;
    private static int runsAbandoned = 0;

    private static int highestWorldReached = 0;
    private static int encountersCompleted = 0;
    private static int totalMoneyAccumulated = 0;

    // Current Run Statistics
    private static int runHighestWorld = 0;
    private static int runEncountersCompleted = 0;
    private static int runMoneyAccumulated = 0;

    // Lifetime Properties
    public static int TotalRuns => totalRuns;
    public static int RunsCompleted => runsCompleted;
    public static int RunsFailed => runsFailed;
    public static int RunsAbandoned => runsAbandoned;

    public static int HighestWorldReached => highestWorldReached;
    public static int EncountersCompleted => encountersCompleted;
    public static int TotalMoney => totalMoneyAccumulated;

    public static float WinRate => totalRuns > 0 ? (float)runsCompleted / totalRuns : 0f;

    // Current Run Properties
    public static int RunHighestWorld => runHighestWorld;
    public static int RunEncountersCompleted => runEncountersCompleted;
    public static int RunMoney => runMoneyAccumulated;

    public static void StartRun()
    {
        ResetRunStats();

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

    public static void ResetRunStats()
    {
        runHighestWorld = 0;
        runEncountersCompleted = 0;
        runMoneyAccumulated = 0;
    }

    public static void ReachWorld(int world)
    {
        if (world > runHighestWorld)
            runHighestWorld = world;

        if (world > highestWorldReached)
        {
            highestWorldReached = world;
            FlagManager.SaveProfile();
        }
    }

    public static void CompleteEncounter()
    {
        encountersCompleted++;
        runEncountersCompleted++;

        FlagManager.SaveProfile();
    }

    public static void AddTotalMoney(int add)
    {
        totalMoneyAccumulated += add;
        runMoneyAccumulated += add;
    }

    // Lifetime Save Data

    public static PlayerStatsSaveData ExportSaveData()
    {
        return new PlayerStatsSaveData()
        {
            totalRuns = totalRuns,
            runsCompleted = runsCompleted,
            runsFailed = runsFailed,
            runsAbandoned = runsAbandoned,

            highestWorldReached = highestWorldReached,
            encountersCompleted = encountersCompleted,
            totalMoneyAccumulated = totalMoneyAccumulated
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
        totalMoneyAccumulated = data.totalMoneyAccumulated;
    }

    // Current Run Save Data

    public static RunStatsSaveData ExportRunSaveData()
    {
        return new RunStatsSaveData()
        {
            highestWorldReached = runHighestWorld,
            encountersCompleted = runEncountersCompleted,
            moneyAccumulated = runMoneyAccumulated
        };
    }

    public static void LoadRunSaveData(RunStatsSaveData data)
    {
        runHighestWorld = data.highestWorldReached;
        runEncountersCompleted = data.encountersCompleted;
        runMoneyAccumulated = data.moneyAccumulated;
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
    public int totalMoneyAccumulated;
}

[System.Serializable]
public class RunStatsSaveData
{
    public int highestWorldReached;
    public int encountersCompleted;
    public int moneyAccumulated;
}