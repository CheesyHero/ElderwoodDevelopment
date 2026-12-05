
public static class LifetimeStatisticWriter
{
    public static void WriteStatistic(Hero hero, BattleEvent e)
    { 
        bool isSource = e?.source != null && e?.source.hero == hero;
        bool isOwner = e?.owner != null && e?.owner.hero == hero;
        bool isTarget = false;

        foreach (var combatant in e.targets)
        {
            if (combatant.hero == hero)
            {
                isTarget = true;
                break;
            }
        }

        switch (e.eventType)
        {
            // DAMAGE
            case Enum_BattleEvent_Type.onDamageDealt:
                if (isSource) hero.AddStatistic("damage dealt", e.value);
                break;

            case Enum_BattleEvent_Type.onDamageTaken:
                if (isTarget) hero.AddStatistic("damage taken", e.value);
                break;

            // HEALTH
            case Enum_BattleEvent_Type.onHealthGained:
                if (isSource) hero.AddStatistic("healing done", e.value);
                if (isTarget) hero.AddStatistic("healing received", e.value);
                break;

            case Enum_BattleEvent_Type.onHealthLost:
                if (isTarget) hero.AddStatistic("health lost", e.value);
                break;

            // SHIELD DAMAGE / BLOCKING
            case Enum_BattleEvent_Type.onShieldDamaged:
                if (isSource) hero.AddStatistic("shield damage dealt", e.value);
                break;

            case Enum_BattleEvent_Type.onDamageBlocked:
                if (isTarget) hero.AddStatistic("damage blocked", e.value);
                break;

            case Enum_BattleEvent_Type.onShieldGained:
                if (isSource) hero.AddStatistic("shields granted", e.value);
                if (isTarget) hero.AddStatistic("shields received", e.value);
                break;

            case Enum_BattleEvent_Type.onShieldBroken:
                if (isTarget) hero.AddStatistic("shields broken", 1);
                break;

            // MANA
            case Enum_BattleEvent_Type.onManaSpent:
                if (isSource) hero.AddStatistic("mana spent", e.value);
                break;

            case Enum_BattleEvent_Type.onManaLoss:
                if (isTarget) hero.AddStatistic("mana lost", e.value);
                break;

            case Enum_BattleEvent_Type.onManaGained:
                if (isTarget) hero.AddStatistic("mana gained", e.value);
                break;

            // MOVES
            case Enum_BattleEvent_Type.onMoveUsed:
                if (isSource) hero.AddStatistic("actions used", 1);
                break;

            case Enum_BattleEvent_Type.onReactionUsed:
                if (isSource) hero.AddStatistic("reactions used", 1);
                break;

            case Enum_BattleEvent_Type.onBeingTargeted:
                if (isTarget) hero.AddStatistic("times targeted", 1);
                break;

            case Enum_BattleEvent_Type.onAfterTargeted:
                if (isTarget) hero.AddStatistic("attacks received", 1);
                break;

            case Enum_BattleEvent_Type.onHit:
                if (isSource) hero.AddStatistic("hits landed", 1);
                break;

            case Enum_BattleEvent_Type.onMoveEvaded:
                if (isTarget) hero.AddStatistic("attacks evaded", 1);
                break;

            case Enum_BattleEvent_Type.onMoveMissed:
                if (isSource) hero.AddStatistic("attacks missed", 1);
                break;

            // BATTLE
            case Enum_BattleEvent_Type.onBattleStart:
                if (isOwner) hero.AddStatistic("battles participated", 1);
                break;

            case Enum_BattleEvent_Type.onBattleEnd:
                if (isOwner) hero.AddStatistic("battles completed", 1);
                break;

            case Enum_BattleEvent_Type.onTurnStart:
                if (isOwner) hero.AddStatistic("turns started", 1);
                break;

            case Enum_BattleEvent_Type.onTurnEnd:
                if (isOwner) hero.AddStatistic("turns completed", 1);
                break;

            case Enum_BattleEvent_Type.onRoundStart:
                if (isOwner) hero.AddStatistic("rounds started", 1);
                break;

            case Enum_BattleEvent_Type.onRoundEnd:
                if (isOwner) hero.AddStatistic("rounds completed", 1);
                break;

            // DEFEAT / REVIVAL
            case Enum_BattleEvent_Type.onDefeated:
                if (isSource) hero.AddStatistic("enemies defeated", 1);
                if (isTarget) hero.AddStatistic("times defeated", 1);
                break;

            case Enum_BattleEvent_Type.onRevived:
                if (isSource) hero.AddStatistic("allies revived", 1);
                if (isTarget) hero.AddStatistic("times revived", 1);
                break;

            // STATUS CONDITIONS
            case Enum_BattleEvent_Type.onStatusApplied:
                if (isSource) hero.AddStatistic("statuses applied", 1);
                if (isTarget) hero.AddStatistic("statuses received", 1);
                break;

            case Enum_BattleEvent_Type.onStatusRemoved:
                if (isSource) hero.AddStatistic("statuses removed", 1);
                if (isTarget) hero.AddStatistic("statuses cleansed", 1);
                break;

            case Enum_BattleEvent_Type.onStatusEffect:
                if (isTarget) hero.AddStatistic("status effects triggered", 1);
                break;

            // ATTRIBUTES
            case Enum_BattleEvent_Type.onAttributeBuffed:
                if (isSource) hero.AddStatistic("buffs applied", 1);
                if (isTarget) hero.AddStatistic("buffs received", 1);
                break;

            case Enum_BattleEvent_Type.onAttributeDebuff:
                if (isSource) hero.AddStatistic("debuffs applied", 1);
                if (isTarget) hero.AddStatistic("debuffs received", 1);
                break;
        }
    }
}
