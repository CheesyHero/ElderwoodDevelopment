using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class MapNodeData
{
    public int id;
    public int depth;
    public Vector2 position;
    public MapNodeType type;
    public ArmyGenerator main;
    public int sceneIndex;
    public bool completed = false;
    public List<int> nextNodeIds = new();
    public List<Item> storeInventory = new();
    public List<CommandCard> cardMarket = new();
    public List<HeroClass> recruits = new();

    public Item GetStoreItem(int index)
    {
        if (index < 0 || index >= storeInventory.Count)
            return null;

        return storeInventory[index];
    }

    public Item TakeStoreItem(int index)
    {
        Item i = GetStoreItem(index);

        if (i == null) return null;
        else
        {
            storeInventory[index] = null;
            return i;
        }
    }

    public MapNodeSaveData ExportSaveData()
    {
        MapNodeSaveData data = new()
        {
            id = id,
            depth = depth,
            x = position.x,
            y = position.y,
            type = type,
            main = main.name,
            sceneIndex = sceneIndex,
            completed = completed,
            nextNodeIds = new(nextNodeIds)
        };

        if (storeInventory != null)
            foreach (var item in storeInventory)
                data.storeInventory.Add(item ? item.name : null);

        if (cardMarket != null)
            foreach (var card in cardMarket)
                data.cardMarket.Add(card ? card.name : null);

        if (recruits != null)
            foreach (var hero in recruits)
                data.recruits.Add(hero ? hero.name : null);

        return data;
    }

    public void LoadSaveData(MapNodeSaveData data)
    {
        id = data.id;
        depth = data.depth;
        position = new Vector2(data.x, data.y);
        type = data.type;
        main = GetArmyAsset(data.main);
        sceneIndex = data.sceneIndex;
        completed = data.completed;

        nextNodeIds = new(data.nextNodeIds);

        storeInventory = new();
        cardMarket = new();
        recruits = new();

        foreach (string item in data.storeInventory)
            storeInventory.Add(item != null ? Inventory.GetItemAsset(item) : null);

        foreach (string card in data.cardMarket)
            cardMarket.Add(card != null ? CardHandler.GetCardAsset(card) : null);

        foreach (string hero in data.recruits)
            recruits.Add(hero != null ? Hero.GetClassAsset(hero) : null);
    }

    public static ArmyGenerator GetArmyAsset(string assetName)
    {
        foreach (var army in Resources.LoadAll<ArmyGenerator>("Encounters"))
            if (army.name == assetName)
                return army;

        throw new Exception($"ArmyGenerator asset not found: {assetName}");
    }
}

public class MapNode : MonoBehaviour
{
    public MapNodeData data;
    public Image armyPreview;
    public Button button;

    private void Start()
    {
        if (armyPreview) armyPreview.color =
            data.completed ? GameManager.Player.team.teamColor : data.main.team.teamColor;
    }

    private void Update()
    {
        if (button && GameManager.Player)
            button.interactable = GameManager.Player.lastNode.nextNodeIds.Contains(data.id);
    }

    public Item GetStoreItem(int index)
    {
        return data.GetStoreItem(index);
    }

    public Item TakeStoreItem(int index)
    {
        return data.TakeStoreItem(index);
    }

    public void BUTTON_ClickMap()
    {
        if (data.completed) return;

        GameManager.LoadNewEncounter(data);
        SceneChanger.ChangeScenes(data.sceneIndex);

        GameManager.SaveGame(data.sceneIndex);
    }
}

[Serializable]
public class MapNodeSaveData
{
    public int id;
    public int depth;

    public float x;
    public float y;

    public MapNodeType type;
    public string main;
    public int sceneIndex;
    public bool completed;

    public List<int> nextNodeIds = new();

    public List<string> storeInventory = new();
    public List<string> cardMarket = new();
    public List<string> recruits = new();
}

[Serializable]
public class RunMapSaveData
{
    public int seed;
    public List<MapNodeSaveData> nodes = new();
    public List<MapEdgeData> edges = new();
}