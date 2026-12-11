using System;
using System.Collections.Generic; 
using System.Text.RegularExpressions;
using UnityEngine;

public static class TooltipFormatter
{
    public static readonly Dictionary<string, string> ManualShorthands = new()
    {
        { "[hp]", "<b><color=#eb3440>Life</b></color>" },
        { "[mp]", "<b><color=#2da0e3>Mana</b></color>" },
        { "[ap]", "<b><color=#e37242>Action Points</b></color>" },
        { "[rp]", "<b><color=#51e0cd>Reaction Points</b></color>" },
    };
    private static readonly Regex shorthandRegex = new(@"\[[^\[\]]+\]", RegexOptions.Compiled);

    public static string Parse(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        Dictionary<string, Passive> dictionary = new(StringComparer.OrdinalIgnoreCase);

        foreach (var passive in Passive.AllEffects)
        {
            if (string.IsNullOrWhiteSpace(passive.shorthand)) continue;

            dictionary[passive.shorthand.Trim()] = passive;
        }

        List<Passive> referenced = new();
        HashSet<Passive> found = new();

        string ReplaceTags(string input)
        {
            return shorthandRegex.Replace(input, match =>
            {
                if (!dictionary.TryGetValue(match.Value, out var passive))
                    return match.Value;

                if (found.Add(passive))
                    referenced.Add(passive); 

                return FormatName(passive);
            });
        }

        string result = ReplaceHardCodes(ReplaceTags(text));

        for (int i = 0; i < referenced.Count; i++)
        {
            Passive passive = referenced[i];

            if (string.IsNullOrWhiteSpace(passive.description)) continue;

            string description = ReplaceTags(passive.description);

            if (result.Contains(description)) continue;

            result += "\n\n- " + FormatName(passive) + "\n" + description;
        }

        return result;
    }

    private static string FormatName(Passive passive)
    {
        string hex = ColorUtility.ToHtmlStringRGB(passive.color);
        return $"<color=#{hex}><b>{passive.skillName}</b></color>";
    }
    private static string ReplaceHardCodes(string input)
    {
        foreach(var keyValuePair in ManualShorthands)
        {
            input = input.Replace(keyValuePair.Key, keyValuePair.Value);
        }

        return input ;
    }
}
