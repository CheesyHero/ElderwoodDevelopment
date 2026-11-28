using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Hero", menuName = "NMD/Encounters/HeroGenerator")]
public class HeroGenerator : ScriptableObject
{
    public bool useRecommendedSkills = false;
    public Hero hero;

    public Hero Copy(Team team)
    {
        var copy = hero.Copy();

        if(hero.characterName == "") 
            copy.RollName(true);

        copy.team = team;

        // copy.Initialize();
        if (hero.plan.skills.Count > 0)
            copy.plan = hero.plan;

        else if (useRecommendedSkills)
            copy.plan.GenerateSkillFresh(copy, true);

        return copy;
    }
}
