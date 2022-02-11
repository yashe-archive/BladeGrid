using System.Collections;
using System.Collections.Generic;
using Assets.RobustFSM.Mono;
using UnityEngine;

public class CharacterFSM : MonoFSM<PlayerCharacter>
{
    public override void AddStates()
    {
        base.AddStates();
        
        AddState<MoveState>();
        AddState<AttackState>();
        AddState<IdleState>();
        
        SetInitialState<IdleState>();
    }
}
