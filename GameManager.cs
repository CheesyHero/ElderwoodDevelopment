using System.Collections; 
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Army
{
    static GameManager manager;
    public static GameManager Player { get { return manager ? manager : null; } }
    public static int CurrentLevel { get { return Player.level; } }
    public static RunMapData CurrentMap { get { return Player.runMap; } }
    public static MapNodeData CurrentEncounter { get { return Player.lastNode; } }
    public static Inventory Inventory { get { return Player.inventory; } }
    public static int Distance { get { return (CurrentLevel * 5) + manager.lastNode.depth; } }

    [Header("Run Management")]
    public int level = 0;
    public World currentWorld; 
    public RunMapData runMap; 
    public MapNodeData lastNode;

    protected override void Awake()
    {
        if (manager && manager != this)
            Destroy(gameObject);
        else
        {
            manager = this;
            DontDestroyOnLoad(gameObject);

            FlagManager.LoadProfile();

            base.Awake();

            if (runMap.seed == 0 && currentWorld)
                SetNewWorld(currentWorld);
        }
    } 

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Backspace))
            FlagManager.DebugCommand();

        if (Input.GetKeyDown(KeyCode.F5))
            SaveGame();

        if (Input.GetKeyDown(KeyCode.F9))
            LoadGame();

        if (Input.GetKeyDown(KeyCode.F10))
            SaveManager.OpenSaveDirectory();
    }
    

    public static ArmyGenerator GetRandomOpponent()
    {
        if (Player.currentWorld == null) return null;

        else return Player.currentWorld.GetRandomProfile(CurrentLevel);
    }

    public static void NextLevel()
    {
        if(Player.currentWorld == null) 
            return; 
        
        if(Player.currentWorld.nextWorld == null)
        {
            // PLAYER WINS!
            Debug.LogWarning("GAME OVER");
            SceneChanger.ChangeScenes(18); // 18 is results screen

            PlayerStats.CompleteRun();
        }
        else
        {
            // Generate next level
            SetNewWorld(Player.currentWorld.nextWorld);

            PlayerStats.ReachWorld(Player.currentWorld.difficulty);
        }

        Player.defeated = false; 
    }
    public static void SetNewWorld(World next)
    {
        if (!Player) return;

        Player.defeated = false; 

        Player.currentWorld = next;
        Player.level = next.difficulty - 1;
        manager.runMap = RunMapGenerator.Generate(manager.currentWorld.mapSettings);
        manager.lastNode = manager.runMap.nodes[0];
    }
    public static void LoadNewEncounter(MapNodeData data)
    {
        if (!Player) return;

        Player.lastNode = data;
    }
    public static void CompleteCurrentLevel()
    {
        if (!Player) return;

        CurrentEncounter.completed = true;
    }
    public static Item GetStoreItem(int index)
    {
        return manager.lastNode.GetStoreItem(index);
    }
    public static Item TakeStoreItem(int index)
    {
        return manager.lastNode.TakeStoreItem(index);
    } 

    public static int GetPlayerSpawnCost(Unit unitIndex)
    {
        if(unitIndex == null) return 0;

        for (int i = 0; i < Player.units.Count; i++)
        {
            Unit item = Player.units[i];
            if (item == unitIndex)
                return GetPlayerSpawnCost(i);
        }

        return -1;
    }
    public static int GetPlayerSpawnCost(int unitIndex)
    { 
        return Player ? Player.SpawnCost(unitIndex) : -1;
    }

    public static void NewGame(ArmyGenerator newArmy, World newWorld)
    {
        if (!manager) return;

        DeleteSave();

        PlayerStats.ResetRunStats();

        Player.defeated = false;

        Player.party.Clear();
        Player.units.Clear();
        Player.deck.Clear();

        Player.inventory.ClearInventory();
        Player.inventory.SetMoney(600);

        Player.generationList = newArmy;
        Player.GenerateArmy();
        Player.PopulateArmy();
        Player.deck.LoadDeck(Player);

        SetNewWorld(newWorld);

        FlagManager.ClearTemporaryFlags();

        PlayerStats.StartRun();
        SaveGame(1);

        SceneChanger.ChangeScenes(!FlagManager.ContainsFlag("First Game") ? 2 : 1);
    }

    public static bool HasSave => SaveManager.Exists("run");

    public static void SaveGame(int sceneOverride = -1)
    {
        if (IsLoadingEncounter) return;

        SaveManager.Save("run", Player.ExportSaveData(sceneOverride));

        FlagManager.SaveProfile();
    }

    public static void LoadGame()
    {
        if (!HasSave) return;

        GameSaveData data = SaveManager.Load<GameSaveData>("run");

        Player.LoadSaveData(data);

        pendingSave = data.encounter != null ? data : null;

        SceneManager.sceneLoaded -= OnEncounterSceneLoaded;

        if (pendingSave != null)
            SceneManager.sceneLoaded += OnEncounterSceneLoaded;

        SceneChanger.ChangeScenes(data.sceneIndex);
    }

    private static void OnEncounterSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex != pendingSave.sceneIndex)
            return;

        SceneManager.sceneLoaded -= OnEncounterSceneLoaded;

        Player.StartCoroutine(RestoreEncounter());
    }
    private static IEnumerator RestoreEncounter()
    {
        // Allow scene objects to complete initialization.
        yield return null;

        EncounterSaveData data = pendingSave?.encounter;
        if (data != null)
        { 
            EnemyArmyManager.LoadSaveData(data.enemyArmies);

            HexTile.LoadAllTiles(data.tiles);

            HexWalker.LoadAllWalkers(data.walkers);

            TurnManager.LoadSaveData(data.turn);

            pendingSave = null;

            TurnManager.ResumeGame();

            Debug.Log("[GameManager] Encounter restored.");
        }
    }

    public static void DeleteSave()
    {
        SaveManager.Delete("run");
    }
    public static void ArchiveSave()
    {
        GameSaveData data = Player.ExportSaveData();

        string faction = Player.generationList.name.ToLowerInvariant();
        string date = System.DateTime.Now.ToString("MMddyyyyHHmm", System.Globalization.CultureInfo.InvariantCulture);

        string fileName = $"{faction}{date}";

        int duplicate = 1;

        while (SaveManager.Exists($"Archive/{fileName}"))
            fileName = $"{faction}{date}_{duplicate++}";

        SaveManager.Save($"Archive/{fileName}", data);

        DeleteSave();

        Debug.Log($"[GameManager] Run archived: {fileName}");
    }

    // SAVE DATA //
    private static GameSaveData pendingSave;
    public static bool IsLoadingEncounter => pendingSave != null && pendingSave.encounter != null;

    public GameSaveData ExportSaveData(int sceneOverride = -1)
    {
        GameSaveData data = ExportArmySaveData(new GameSaveData());

        data.level = level;
        data.currentWorld = currentWorld.name;
        data.lastNodeID = lastNode.id;

        data.runMap = runMap.ExportSaveData();
        data.flags = FlagManager.ExportTempFlags(); 
        data.runStats = PlayerStats.ExportRunSaveData();

        int currentScene = SceneManager.GetActiveScene().buildIndex;

        data.sceneIndex = sceneOverride >= 0 ? sceneOverride : currentScene;

        // Save encounter data if saving the current encounter scene.
        if (EnemyArmyManager.manager && data.sceneIndex == currentScene)
        {
            data.encounter = new EncounterSaveData()
            {
                enemyArmies = EnemyArmyManager.ExportSaveData(),
                walkers = HexWalker.ExportAllWalkers(),
                tiles = HexTile.ExportAllTiles(),
                turn = TurnManager.ExportSaveData()
            };

            Debug.Log($"[SAVE] Encounter exported: {data.encounter.walkers.Length} walkers, {data.encounter.tiles.Length} tiles.");
        }

        return data;
    }

    public void LoadSaveData(GameSaveData data)
    {
        // Restore Run Management
        level = data.level;
        currentWorld = GetWorldAsset(data.currentWorld);

        // Restore Flags
        FlagManager.LoadTempFlags(data.flags);

        // Restore Run Map
        runMap = new();
        runMap.LoadSaveData(data.runMap);
        lastNode = runMap.GetNode(data.lastNodeID);
        PlayerStats.LoadRunSaveData(data.runStats);

        // Restore Player Army
        LoadArmySaveData(data);

        Debug.Log("[GameManager] Save data restored.");
    }

    public static World GetWorldAsset(string assetName)
    {
        foreach (var world in Resources.LoadAll<World>(""))
            if (world.name == assetName)
                return world;

        throw new System.Exception($"World asset not found: {assetName}");
    }
}

[System.Serializable] 
public class GameSaveData : ArmySaveData
{
    public int version = 3;

    // Run Management
    public int level;
    public string currentWorld;
    public int lastNodeID;

    // Scene Management
    public int sceneIndex = 1;
    public EncounterSaveData encounter;

    // Game Systems
    public RunMapSaveData runMap;

    // Temporary Flags
    public string[] flags;

    // Run Statistics
    public RunStatsSaveData runStats = new();
}
[System.Serializable]
public class EncounterSaveData
{
    public EnemyArmyManagerSaveData enemyArmies;
    public HexWalkerSaveData[] walkers;
    public HexTileSaveData[] tiles;
    public TurnSaveData turn;
}