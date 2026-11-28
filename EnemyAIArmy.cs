
using UnityEngine;

public class EnemyAIArmy : Army
{
    [Header("AI Settings")]
    [Min(0)] public int spawnsPerTurn = 1;
    [Min(0)] public int spawnsOnTurnOne = 1;
    [Min(1)] public int cooldownTicks = 1;
    [Min(1)] public int maxUnits = 3;
    [Min(1)] public int minUnits = 2;

    public override void StartTurn()
    {
        if (defeated) return;

        foreach (var item in units)
            item.TickCooldown(cooldownTicks);

        GainCommandPoints(1);
        DrawOnTurnStart();
    }

    public int CountSpawnedUnits()
    {
        int count = 0;

        foreach (var unit in HexWalker.activeWalkers)
        {
            if (!unit || !unit.isActiveAndEnabled) continue;

            if (unit.Army == this && unit.unitIndex >= 0)
                count++;
        }

        return count;
    }

    public bool HasMaxUnits()
    {
        return CountSpawnedUnits() >= maxUnits;
    }
}
