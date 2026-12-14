using UnityEngine;

[System.Serializable]
public class Map_DiscardPhase : State
{  
    public override void Initialize(StateMachine load)
    {
        StateID = "map_discard_phase";
        parent = load; 
    }

    public override void Enter()
    {
        Debug.Log($"{parent.name} entered {StateID} state");

        var d = EnemyArmyManager.CurrentTurnArmy().deck;
        if (d != null) d.RequireDiscards(d.handOverflow);
    }

    public override void Exit()
    {

    }

    public override void Next()
    {
        parent.ChangeState("map_turn_end");
    }

    public override void Update()
    {
        var d = EnemyArmyManager.CurrentTurnArmy().deck;
        if (d == null || d.handOverflow <= 0)
            Next();
    }

}
