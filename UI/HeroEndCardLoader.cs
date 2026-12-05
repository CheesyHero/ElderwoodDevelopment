using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public class HeroEndCardLoader : MonoBehaviour
{
    public TextMeshProUGUI text;
    public Image icon;

    [SerializeField] private Material teamColorMaterial;

    private Material materialInstance;

    public void LoadMVP(Hero hero, Dictionary<string, float> records)
    {
        text.text = $"<color=#FFD700><b><u>Most Valuable Hero</u></b></color>\n";
        text.text += $"<size=32><color=#FFE5B4><b>{hero.characterName}</b></color></size>\n";
        text.text += "<size=24>";

        foreach (var stat in records.OrderByDescending(s => s.Value * GetStatWeight(s.Key)).Take(3))
            text.text += $"<color=#FFD700><b>{stat.Value:N0}</b></color> <color=#DDDDDD>{stat.Key.ToLower()}</color>\n";

        text.text = text.text.TrimEnd() + "</size>";

        LoadArt(hero);
    }

    public void LoadHero(Hero hero, KeyValuePair<string, float> stat)
    {
        string title = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(stat.Key.ToLower());

        text.text = $"<color=#D4C5A3><u>Most {title}</u></color>\n";
        text.text += $"<size=28><color=#FFE5B4><b>{hero.characterName}</b></color></size>\n";
        text.text += $"<size=24><color=#FFD700><b>{stat.Value:N0}</b></color> <color=#DDDDDD>{stat.Key.ToLower()}</color></size>";

        LoadArt(hero);
    }

    private void LoadArt(Hero hero)
    {
        icon.sprite = hero.heroClass.actorImage;

        if (!materialInstance)
            materialInstance = new Material(teamColorMaterial);

        materialInstance.SetTexture("_MaskTex", hero.heroClass.colorMask != null ? hero.heroClass.colorMask : Texture2D.blackTexture);

        materialInstance.SetColor("_TeamColor", hero.team.teamColor);
        materialInstance.SetColor("_ArmorColor", hero.equipment.armor.color);
        materialInstance.SetColor("_WeaponColor", hero.equipment.weapon.color);

        icon.material = materialInstance;
    }

    private void OnDestroy()
    {
        if (materialInstance)
            Destroy(materialInstance);
    }

    private static readonly Dictionary<string, float> statWeights = new(System.StringComparer.OrdinalIgnoreCase)
{
    { "damage dealt", 1f },
    { "damage taken", 0.5f },
    { "healing done", 1f },
    { "enemies defeated", 100f },
    { "battles won", 150f },
    { "bases captured", 300f }
};

    private float GetStatWeight(string stat)
    {
        return statWeights.TryGetValue(stat, out float weight) ? weight : 1f;
    }
}