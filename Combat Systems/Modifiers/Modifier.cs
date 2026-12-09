using UnityEngine;

public enum Enum_BattleEvent_Modifier
{
    damageOut, damageIn,
    hitChance, dodgeChance,
    healingOut, healingIn,
    manaOut, manaIn,
    armorOut, armorIn, 
    initiative, 
    actionCost, reactionCost,
    criticalChance, criticalDamage,
    criticalEvade, criticalResist,
}
public enum ModifierScope
{
    Self,
    Allies,
    OtherAllies,
    Enemies,
    Everyone
}

[System.Serializable]
public class Modifier
{
    public int priority = 0;
    public ModifierScope scope = ModifierScope.Self;
    public enum Calculation { add, subtract, multiply, divide }
    public Calculation calculation = Calculation.multiply;
    public Enum_BattleEvent_Modifier modifier;
    public float weight = 1f; 
    public BattleCondition[] conditions;


    public float Parse(Enum_BattleEvent_Modifier effect, BattleCombatant owner, BattleCombatant afflicted, BattleEvent action, float input)
    {
        if (effect != modifier) return input;

        bool sameTeam = owner.hero.team.CompareAllied(afflicted.hero.team);

        bool valid = scope switch
        {
            ModifierScope.Self => owner == afflicted,
            ModifierScope.Allies => sameTeam,
            ModifierScope.OtherAllies => sameTeam && owner != afflicted,
            ModifierScope.Enemies => !sameTeam,
            ModifierScope.Everyone => true,
            _ => false
        };

        if (!valid) return input;

        foreach (var item in conditions)
            if (!item.RunCondition(owner, afflicted, action))
                return input;

        return calculation switch
        {
            Calculation.add => input + weight,
            Calculation.subtract => input - weight,
            Calculation.divide => input / weight,
            _ => input * weight,
        };
    } 
}
public struct ModifierEntry
{
    public BattleCombatant owner;
    public Modifier modifier;

    public ModifierEntry(BattleCombatant owner, Modifier modifier)
    {
        this.owner = owner;
        this.modifier = modifier;
    }
}