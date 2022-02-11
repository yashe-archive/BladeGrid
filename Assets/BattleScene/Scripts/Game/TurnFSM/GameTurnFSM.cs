using System.Collections;
using System.Collections.Generic;
using Assets.RobustFSM.Mono;
using UnityEngine;

public class GameTurnFSM : MonoFSM<GameTurnView>
{

    public override void AddStates()
    {
        base.AddStates();
        AddState<PlayerTurn>();
        AddState<EnemyTurn>();
        AddState<GameOverState>();
        
        SetInitialState<PlayerTurn>();
    }
}
