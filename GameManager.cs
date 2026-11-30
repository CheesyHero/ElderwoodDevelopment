using System.Collections.Generic;
using UnityEngine; 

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
            base.Awake();

            if (runMap.seed == 0 && currentWorld)
                SetNewWorld(currentWorld);
        } 
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Backspace))
            FlagManager.DebugCommand();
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
        }
        else
        {
            // Generate next level
            SetNewWorld(Player.currentWorld.nextWorld);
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

        if (!FlagManager.ContainsFlag("First Game")) 
            SceneChanger.ChangeScenes(2); // Go to tutorial

        else SceneChanger.ChangeScenes(1); // Go to tavern
    }

    public static bool HasSave => SaveManager.Exists("run");

    public static void SaveGame()
    {
        SaveManager.Save("run", Player.ExportSaveData());
    }

    public static void LoadGame()
    {
        if (!HasSave) return;

        Player.LoadSaveData(SaveManager.Load<GameSaveData>("run"));

        SceneChanger.ChangeScenes(1);
    }

    public static void DeleteSave()
    {
        SaveManager.Delete("run");
    }

    // SAVE DATA //
    public GameSaveData ExportSaveData()
    {
        GameSaveData data = new()
        {
            level = level,
            currentWorld = currentWorld.name,
            lastNodeID = lastNode.id,

            generationList = generationList.name,
            defeated = defeated,
            commandPoints = commandPoints,
            knockOutsThisGame = knockOutsThisGame,

            inventory = inventory.ExportSaveData(),
            deck = deck.ExportSaveData(),
            runMap = runMap.ExportSaveData(),

            flags = FlagManager.ExportPermanantFlags()
        };

        foreach (var hero in party)
            data.party.Add(hero.ExportSaveData());

        foreach (var unit in units)
            data.units.Add(unit.ExportSaveData(party));

        return data;
    }

    public void LoadSaveData(GameSaveData data)
    {
        // Restore Run Management
        level = data.level;
        currentWorld = GetWorldAsset(data.currentWorld);

        // Restore Army Management
        generationList = MapNodeData.GetArmyAsset(data.generationList);
        team = generationList.GetTeam();

        defeated = data.defeated;
        commandPoints = data.commandPoints;
        knockOutsThisGame = data.knockOutsThisGame;

        // Restore Flags
        FlagManager.LoadPermanantFlags(data.flags);

        // Restore Run Map
        runMap = new();
        runMap.LoadSaveData(data.runMap);
        lastNode = runMap.GetNode(data.lastNodeID);

        // Restore Heroes
        party.Clear();

        foreach (var entry in data.party)
        {
            Hero hero = new();
            hero.LoadSaveData(entry, team);
            party.Add(hero);
        }

        // Restore Units
        units.Clear();

        foreach (var entry in data.units)
        {
            Unit unit = new();
            unit.LoadSaveData(entry, party, team);
            units.Add(unit);
        }

        // Restore Inventory
        inventory.LoadSaveData(data.inventory);

        // Restore Deck
        deck.LoadSaveData(data.deck, this);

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
public class GameSaveData
{
    public int version = 1;

    // Run Management
    public int level;
    public string currentWorld;
    public int lastNodeID;

    // Army Management
    public string generationList;
    public bool defeated;
    public int commandPoints;
    public int knockOutsThisGame;

    // Heroes and Units
    public List<HeroSaveData> party = new();
    public List<UnitSaveData> units = new();

    // Game Systems
    public InventorySaveData inventory;
    public DeckSaveData deck;
    public RunMapSaveData runMap;

    // Permanent Flags
    public string[] flags;
}