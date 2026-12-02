using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public class ResultsEndCardManager : MonoBehaviour
{
    public static bool victory = false;

    [SerializeField] bool debugRandomStats;
    [SerializeField] HeroEndCardLoader[] loaders;

    private Dictionary<string, Hero> highestStats = new();
    private HashSet<Hero> selectedHeroes = new();
    private HashSet<string> selectedStats = new();

    [Header("Results Title")]
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] Color victoryColor = Color.blue;
    [SerializeField] Color defeatColor = Color.red;

    private void Awake()
    {
        loaders = GetComponentsInChildren<HeroEndCardLoader>(true);
    }

    private void Start()
    {
        if (debugRandomStats && Application.isEditor)
            GenerateRandomStats();

        LoadResults();

        GameManager.ArchiveSave();
    }

    public void LoadResults()
    {
        selectedHeroes.Clear();
        selectedStats.Clear();

        LoadMVP();

        for (int i = 1; i < loaders.Length; i++)
        {
            FindHighestStats();

            if (highestStats.Count == 0)
            {
                loaders[i].gameObject.SetActive(false);
                continue;
            }

            var result = highestStats
                .OrderByDescending(x => x.Value.lifetimeSatatistics[x.Key])
                .First();

            Hero hero = result.Value;

            KeyValuePair<string, float> stat = new(result.Key, hero.lifetimeSatatistics[result.Key]);

            selectedHeroes.Add(hero);
            selectedStats.Add(result.Key);

            loaders[i].gameObject.SetActive(true);
            loaders[i].LoadHero(hero, stat);
        }
    }

    private void LoadMVP()
    {
        FindHighestStats();

        if (highestStats.Count == 0)
        {
            loaders[0].gameObject.SetActive(false);
            return;
        }

        var result = highestStats
            .GroupBy(x => x.Value)
            .OrderByDescending(x => x.Count())
            .ThenByDescending(x => x.Max(s => s.Value.lifetimeSatatistics[s.Key]))
            .First();

        Hero mvp = result.Key;

        Dictionary<string, float> records = result
            .OrderByDescending(x => mvp.lifetimeSatatistics[x.Key])
            .ToDictionary(x => x.Key, x => mvp.lifetimeSatatistics[x.Key]);

        selectedHeroes.Add(mvp);

        loaders[0].gameObject.SetActive(true);
        loaders[0].LoadMVP(mvp, records);
    }

    private void FindHighestStats()
    {
        highestStats.Clear();

        foreach (Hero hero in GameManager.Player.party)
        {
            if (selectedHeroes.Contains(hero)) continue;

            foreach (var stat in hero.lifetimeSatatistics)
            {
                if (stat.Value <= 0 || selectedStats.Contains(stat.Key))
                    continue;

                if (!highestStats.TryGetValue(stat.Key, out Hero current) ||
                    stat.Value > current.lifetimeSatatistics[stat.Key])
                {
                    highestStats[stat.Key] = hero;
                }
            }
        }
    }

    [ContextMenu("Generate Random Hero Stats")]
    public void GenerateRandomStats()
    {
        foreach (Hero hero in GameManager.Player.party)
        {
            hero.AddStatistic("damage dealt", Random.Range(0, 10000));
            hero.AddStatistic("damage received", Random.Range(0, 8000));
            hero.AddStatistic("health restored", Random.Range(0, 5000));
            hero.AddStatistic("shield generated", Random.Range(0, 5000));
            hero.AddStatistic("opponents defeated", Random.Range(0, 100));
            hero.AddStatistic("bases captured", Random.Range(0, 30));
            hero.AddStatistic("attacks evaded", Random.Range(0, 100));
            hero.AddStatistic("battles fought", Random.Range(0, 50));
        }
    }
    public void LoadTitle()
    {
        title.text = victory ? "Victory" : "Defeat";

        Color bottomColor = victory ? victoryColor : defeatColor;

        title.color = Color.white;
        title.enableVertexGradient = true;
        title.colorGradient = new VertexGradient(Color.white, Color.white, bottomColor, bottomColor);
    }
}