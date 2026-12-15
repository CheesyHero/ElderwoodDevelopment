using System.Collections.Generic; 
using UnityEngine;

[System.Serializable]
public class Unit
{
    public string note;
    [Range(1, 5)]
    public int maxPlacements = 2;
    public int leaderIndex = 0;
    public Team team = new();
    public List<Hero> heroes = new();
    public Vector3[] debugTestSettings = new Vector3[] 
    { new(-1, -1, -1), new(-1, -1, -1)};

    public int[][] placements = new int[2][];
    private int cooldown = -1;
    public int Cooldown { get { return cooldown; } }
    [SerializeField] private List<Passive> teamEffects = new();
    public Passive[] Effects { get { return teamEffects.ToArray(); } } 
    public void ClearAllEffects() => teamEffects.Clear();
    public void AddEffect(Passive condition)
    {
        if(teamEffects.Contains(condition)) return;
        teamEffects.Add(condition);
    }
    public int UsedPlacements
    {
        get
        {
            int total = 0;
            foreach (var hero in heroes)
                total += hero.heroClass.size;

            return total;
        }
    } 
    public int RemainingPlacements => maxPlacements - UsedPlacements; 
    public bool AtCapacity => UsedPlacements >= maxPlacements;
    public bool IsLegendary(Hero hero) => hero.heroClass.rarity == RarityOptions.Legendary; 
    public int LegendaryIndex => heroes.FindIndex(IsLegendary);
    public bool HasLegendary => LegendaryIndex >= 0;

    public bool CanAddHero(Hero hero) =>
        hero.heroClass.size <= RemainingPlacements &&
        (!IsLegendary(hero) || !HasLegendary);

    public bool CanRemoveHero(Hero hero) =>
        heroes.Contains(hero) &&
        !IsLegendary(hero) &&
        !hero.heroClass.unitLocked;

    public Unit()
    {
        placements = new int[2][];
        for (int i = 0; i < placements.Length; i++)
        { placements[i] = new int[] { -1, -1, -1 }; }
    }
    public Unit(Team team = null)
    {
        if (team == null) team = new();

        placements = new int[2][];
        for (int i = 0; i < placements.Length; i++)
        { placements[i] = new int[] { -1, -1, -1 }; }

        this.team = team;
    } 
    public Hero Leader()
    {
        CorrectLeaderIndex();
        return heroes.Count > 0 ? heroes[leaderIndex] : null;
    } 
    public void SetAsLeasder(Hero hero)
    {
        if (HasLegendary || !heroes.Contains(hero)) return;

        leaderIndex = IndexOf(hero);
    } 
    public int GetMoves()
    {
        Hero leader = Leader();
        return leader != null ? leader.heroClass.leaderTraits.maxMoves : 3;
    }
    public int IndexOf(Hero hero)
    {
        if(heroes.Contains(hero))
            return heroes.IndexOf(hero);

        else return -1;
    } 
    public override string ToString()
    {
        if (heroes == null || heroes.Count == 0)
            return base.ToString();

        if (leaderIndex < 0 || leaderIndex >= heroes.Count || heroes[leaderIndex] == null)
            return $"{team} : No Leader";

        return $"{heroes[leaderIndex].characterName}";
    }
    public void Refresh(float percent, bool mana, bool mitigate)
    {
        cooldown = 0;
        foreach (var hero in heroes)
            hero.Refresh(percent, mana, mitigate);
    }
    public void Initialize(bool loadDebug)
    {
        foreach (var item in heroes)
        {
            item.team = team;
            item.Initialize();
        }

        maxPlacements = Mathf.Max(maxPlacements, UsedPlacements);
        CorrectLeaderIndex();

        if (loadDebug)
            LoadDebugTest();
        else
            UpdateDebugTestSettingsFromPlacements();
    }

    public void AddHero(Hero hero)
    {
        if (hero == null || heroes.Contains(hero)) return;

        if (!CanAddHero(hero))
        {
            Debug.LogWarning($"{this} cannot accommodate {hero}");
            return;
        }

        heroes.Add(hero);
        CorrectLeaderIndex();
    }
    public void RemoveHero(Hero hero)
    {
        if (!CanRemoveHero(hero)) return;

        int removedIndex = heroes.IndexOf(hero);

        for (int x = 0; x < placements.Length; x++)
            for (int y = 0; y < placements[x].Length; y++)
                if (placements[x][y] == removedIndex)
                    placements[x][y] = -1;

        if (removedIndex < leaderIndex)
            leaderIndex--;
        else if (removedIndex == leaderIndex)
            leaderIndex = 0;

        heroes.RemoveAt(removedIndex);

        for (int x = 0; x < placements.Length; x++)
            for (int y = 0; y < placements[x].Length; y++)
                if (placements[x][y] > removedIndex)
                    placements[x][y]--;

        UpdateDebugTestSettingsFromPlacements();
    }
    private void CorrectLeaderIndex()
    {
        if (HasLegendary)
            leaderIndex = LegendaryIndex;
        else if (leaderIndex >= heroes.Count || leaderIndex < 0)
            leaderIndex = 0;
    }

    public Hero GetFromPlacement(int x, int y)
    {
        //Debug.Log($"Searching unit for existing unit at ({x},{y}) with result result {placements[x][y]}");

        if (placements[x][y] < heroes.Count)
            return placements[x][y] >= 0 ? heroes[placements[x][y]] : null;
        else return null;
    }
    public Hero ExtractHeroFromIndex(int x, int y, bool clear)
    {
        try
        {
            Hero extract = heroes[placements[x][y]];

            if (clear && !CanRemoveHero(extract))
                return null;

            ClearIndex(x, y, clear);
            return extract;
        }
        catch
        {
            return null;
        }
    }
    public void SwapIndexes(int x1, int y1, int x2, int y2)
    {
        try
        {
            (placements[x2][y2], placements[x1][y1]) = (placements[x1][y1], placements[x2][y2]);
            UpdateDebugTestSettingsFromPlacements();
        }
        catch
        { return; }
    }
    public void ClearIndex(int x, int y, bool removeHero)
    {
        ClearIndex(x, y, removeHero, true);
    } 
    private void ClearIndex(int x, int y, bool removeHero, bool updateDebug)
    {
        try
        {
            if (removeHero)
            {
                Hero hero = GetFromPlacement(x, y);

                if (!CanRemoveHero(hero)) return;

                RemoveHero(hero);
                return;
            }

            placements[x][y] = -1;

            if (updateDebug)
                UpdateDebugTestSettingsFromPlacements();
        }
        catch
        {
            return;
        }
    }
    public void PlaceHero(Hero hero, int x, int y)
    {
        AddHero(hero);

        int heroIndex = heroes.IndexOf(hero);
        if (heroIndex < 0) return;

        PlaceHero(heroIndex, x, y);
    }

    public void PlaceHero(int heroIndex, int x, int y)
    {
        PlaceHero(heroIndex, x, y, true);
    }

    private void PlaceHero(int heroIndex, int x, int y, bool updateDebug)
    {
        if (IndexIsPlaced(heroIndex))
        {
            (int row, int col) = GetPlacementOf(heroIndex);
            ClearIndex(row, col, false, false);
        }

        if (heroIndex >= -1 && heroIndex < heroes.Count)
        {
            try { placements[x][y] = heroIndex; }
            catch { return; }
        }
        else if (heroIndex == -1)
        {
            placements[x][y] = -1;
        }

        if (updateDebug)
            UpdateDebugTestSettingsFromPlacements();
    }
    public bool IndexIsPlaced(int heroIndex)
    {
        for (int x = 0; x <  placements.Length; x++) 
            for(int y = 0; y < placements[x].Length; y++)
            {
                //Debug.Log($"UNIT PLACEMENT: Desired hero index of {heroIndex} is checking placement ({x},{y})");
                if (placements[x][y] == heroIndex)
                    return true;
            }

        return false;
    }
    public (int, int) GetPlacementOf(Hero check)
    {
        if (heroes.Contains(check))
            return GetPlacementOf(heroes.IndexOf(check));

        else return (-99, -99);
    }
    public (int, int) GetPlacementOf(int heroIndex)
    {
        for (int x = 0; x < placements.Length; x++)
            for (int y = 0; y < placements[x].Length; y++)
                if (placements[x][y] == heroIndex)
                    return new (x, y);

        return (-99, -99);
    }
    public void ExchangeWithOtherUnit(Hero ourHero, Hero otherPull, Unit otherUnit)
    {
        (int x, int y) ourPos = GetPlacementOf(heroes.IndexOf(ourHero));
        (int x, int y) otherPos = otherUnit.GetPlacementOf(otherUnit.heroes.IndexOf(otherPull));

        Debug.Log($"Attempting to swap units between {this} @ ({ourHero}) and {otherUnit} @ ({otherPull})");
        ExchangeWithOtherUnit(ourPos.x, ourPos.y, otherUnit, otherPos.x, otherPos.y); 
    }
    public void ExchangeWithOtherUnit(int x1, int y1, Unit otherUnit, int x2, int y2)
    {
        if (otherUnit == null) return;

        if (otherUnit == this)
        {
            SwapIndexes(x1, y1, x2, y2);
            return;
        }

        Hero ourHero = GetFromPlacement(x1, y1);
        Hero otherHero = otherUnit.GetFromPlacement(x2, y2);

        if (ourHero == null || otherHero == null) return;

        if (!CanRemoveHero(ourHero) || !otherUnit.CanRemoveHero(otherHero))
            return;

        if (UsedPlacements - ourHero.heroClass.size + otherHero.heroClass.size > maxPlacements)
            return;

        if (otherUnit.UsedPlacements - otherHero.heroClass.size + ourHero.heroClass.size > otherUnit.maxPlacements)
            return;

        RemoveHero(ourHero);
        otherUnit.RemoveHero(otherHero);

        PlaceHero(otherHero, x1, y1);
        otherUnit.PlaceHero(ourHero, x2, y2);

        UpdateDebugTestSettingsFromPlacements();
        otherUnit.UpdateDebugTestSettingsFromPlacements();
    }

    public void LoadDebugTest()
    {
        if (debugTestSettings == null || debugTestSettings.Length != 2)
            return;

        int[][] requested = GetRequestedPlacements();

        ClearPlacements();
        PlaceRequestedHeroes(requested);
        PlaceRemainingHeroes();

        UpdateDebugTestSettingsFromPlacements();
    }

    // Convert the input Vector3[] into an int[][].
    private int[][] GetRequestedPlacements()
    {
        int[][] requested = new int[debugTestSettings.Length][];

        for (int x = 0; x < requested.Length; x++)
            requested[x] = GetVector3AsArray(debugTestSettings[x]);

        return requested;
    }

    // Reset every placement to empty.
    private void ClearPlacements()
    {
        for (int x = 0; x < placements.Length; x++)
            for (int y = 0; y < placements[x].Length; y++)
                placements[x][y] = -1;
    }

    // Place heroes in their requested positions.
    // Duplicate hero indices randomly select one position.
    private void PlaceRequestedHeroes(int[][] requested)
    {
        for (int heroIndex = 0; heroIndex < heroes.Count; heroIndex++)
        {
            List<(int x, int y)> candidates = new();

            for (int x = 0; x < requested.Length; x++)
            {
                for (int y = 0; y < requested[x].Length; y++)
                {
                    if (requested[x][y] == heroIndex)
                        candidates.Add((x, y));
                }
            }

            if (candidates.Count == 0)
                continue;

            var position = candidates[Random.Range(0, candidates.Count)];

            placements[position.x][position.y] = heroIndex;
        }
    }

    // Place any heroes without positions into random empty slots.
    private void PlaceRemainingHeroes()
    {
        List<(int x, int y)> available = new();

        for (int x = 0; x < placements.Length; x++)
        {
            for (int y = 0; y < placements[x].Length; y++)
            {
                if (placements[x][y] == -1)
                    available.Add((x, y));
            }
        }

        Shuffle(available);

        for (int heroIndex = 0; heroIndex < heroes.Count; heroIndex++)
        {
            if (IndexIsPlaced(heroIndex))
                continue;

            if (available.Count == 0)
                break;

            var position = available[0];
            available.RemoveAt(0);

            placements[position.x][position.y] = heroIndex;
        }
    }
    public void UpdateDebugTestSettingsFromPlacements()
    {
        if (placements == null || placements.Length != 2)
            return;

        CorrectLeaderIndex();

        if (debugTestSettings == null || debugTestSettings.Length != placements.Length)
            debugTestSettings = new Vector3[placements.Length];

        for (int x = 0; x < placements.Length; x++)
            debugTestSettings[x] = GetArrayAsVector3(placements[x]);
    }
    private void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int randomIndex = Random.Range(i, list.Count);
            (list[i], list[randomIndex]) = (list[randomIndex], list[i]);
        }
    }


    public void ViewDebugTestPlacements()
    {
        if (debugTestSettings.Length != 2) return;

        Debug.Log($"Unit with {heroes.Count} heroes is setting debug placements...");
        for (int x = 0; x < placements.Length; x++) // horizontal
            for (int y = 0; y < placements[x].Length; y++) // vertical 
                debugTestSettings[x] = GetArrayAsVector3(placements[x]); 
    }
    public static int[] GetVector3AsArray(Vector3 input)
    {
        return new int[] { (int)input.x, (int)input.y, (int)input.z };
    }
    public static Vector3 GetArrayAsVector3(int[] input)
    {
        return new Vector3(input[0], input[1], input[2]);
    }

    public bool IsAlive()
    {
        if (cooldown > 0) return false;

        for (int x = 0; x < placements.Length; x++)
            for (int y = 0; y < placements[x].Length; y++)
            {
                int idx = placements[x][y];
                if (idx >= 0 && idx < heroes.Count)
                    if (heroes[idx].health.IsAlive)
                        return true;
            }

        return false;
    } 
    public bool IsDefeated()
    {
        if (cooldown > 0) return true;

        for (int x = 0; x < placements.Length; x++)
            for (int y = 0; y < placements[x].Length; y++)
            {
                int idx = placements[x][y];
                if (idx >= 0 && idx < heroes.Count)
                    if (heroes[idx].health.IsAlive)
                        return false;
            }

        return true;
    }
    public float GetTotalHealthPercent()
    {
        if (heroes.Count <= 0) return 0;

        float current = 0, max = 0;
        foreach(var hero in heroes)
        {
            current += hero.health.health_current;
            max += hero.health.health_max;
        }

        return current / max;
    }
    public void TickCooldown(int count = 1)
    {
        if (cooldown <= 0) return;

        cooldown -= count;
        if(cooldown <= 0) 
            Refresh(1, true, false); 
    }
    public void StartCooldown(int time = 3)
    {
        cooldown = time;
    }

    public int GetTotalEXP()
    {
        int expTotal = 0;
        foreach (var item in heroes)
            expTotal += item.GetReward();

        return expTotal;
    }

    public void GrantEXP(float exp)
    { 
        foreach (var item in heroes)
            item.GainExperience(Mathf.CeilToInt(exp)); 
    }
    public Unit Copy(Team team)
    {
        Unit copy = new()
        {
            maxPlacements = this.maxPlacements,
            leaderIndex = this.leaderIndex,
            team = team,
            cooldown = this.cooldown
        };

        foreach (var hero in heroes)
            copy.heroes.Add(hero.Copy());

        copy.placements = new int[placements.Length][];
        for (int x = 0; x < placements.Length; x++)
        {
            copy.placements[x] = new int[placements[x].Length]; 
            for (int i = 0; i < placements[x].Length; i++) 
                copy.placements[x][i] = placements[x][i]; 
        }

        copy.debugTestSettings = (Vector3[])debugTestSettings.Clone();

        return copy;
    }

    public float GetTotalKOs()
    {
        int total = 0;
        foreach(var item in heroes)
            if(item.health.IsDead)
                total++;

        return total;
    }

    public void RefreshCooldown()
    {
        cooldown = 0;
        Refresh(1, true, false);
    }

    public UnitSaveData ExportSaveData(List<Hero> party)
    {
        UnitSaveData data = new()
        {
            note = note,
            maxPlacements = maxPlacements,
            leaderIndex = leaderIndex,
            cooldown = cooldown,
            placements = new int[placements.Length][]
        };

        foreach (var hero in heroes)
            data.heroIndices.Add(party.IndexOf(hero));

        for (int x = 0; x < placements.Length; x++)
            data.placements[x] = (int[])placements[x].Clone();

        foreach (var effect in teamEffects)
            data.teamEffects.Add(effect.name);

        return data;
    }
    public void LoadSaveData(UnitSaveData data, List<Hero> party, Team team)
    {
        this.team = team;

        note = data.note;
        maxPlacements = data.maxPlacements;
        leaderIndex = data.leaderIndex;
        cooldown = data.cooldown;

        heroes.Clear();

        foreach (int index in data.heroIndices)
            heroes.Add(party[index]);

        maxPlacements = Mathf.Max(maxPlacements, UsedPlacements);

        placements = new int[data.placements.Length][]; 

        for (int x = 0; x < placements.Length; x++)
            placements[x] = (int[])data.placements[x].Clone();

        teamEffects.Clear();

        foreach (string effect in data.teamEffects)
            teamEffects.Add(Resources.Load<Passive>($"Statuses/{effect}"));

        UpdateDebugTestSettingsFromPlacements();
    }
}

[System.Serializable]
public class Row_Unit
{
    public Hero[] collumn = new Hero[3];
}

[System.Serializable]
public class UnitSaveData
{
    public string note;
    public int maxPlacements;
    public int leaderIndex;
    public int cooldown;

    public List<int> heroIndices = new();
    public int[][] placements;

    public List<string> teamEffects = new();
}
