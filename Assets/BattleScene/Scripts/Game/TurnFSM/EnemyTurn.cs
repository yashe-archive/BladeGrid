using System;
using System.Collections;
using System.Collections.Generic;
using RobustFSM.Base;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// This State handles Enemy Turn
/// For MVP:
/// -Cycle through all enemy characters and select a random input(50-50 chance)
/// -Else Change Character State to the randomly selected Input
/// -Change to PlayerState once the enemy list is fully traversed and GameOverFlag is false
/// - If GameOver flag is true change to GamOverState
/// </summary>
public class EnemyTurn : BState
{ 
    private List<CharcterView> enemyList = new List<CharcterView>();
    private AsyncProcessor _asyncProcessor;
    
    private GameTurnView Owner => ((GameTurnFSM)SuperMachine).Owner;


    public override void Enter()
    {
        base.Enter();

        Owner.CurrentTurn = TurnType.Enemy;
        enemyList = Owner.GetPlayerCharactersList();
        _asyncProcessor = GameTurnView.Instance.asyncProcessor;
        _asyncProcessor.StartCoroutine(WaitForSeconds(() =>
        {
            CycleThroughList(enemyList, 0, () =>
            {
                if (!Owner.GameOver)
                    Machine.ChangeState<PlayerTurn>();
                else
                    Machine.ChangeState<GameOverState>();
            });
        }));
    }

    private void CycleThroughList(List<CharcterView> characters,int index, Action callback)
    {
        if (index < characters.Count && !Owner.GameOver)
        {
            Owner.CurrentPlayer = characters[index];
            GetRandomInput();
            _asyncProcessor.StartCoroutine(WaitForInput(() =>
            {
                index++;
                CycleThroughList(characters,index,callback);
            }));
        }
        else
        {
            callback();
        }
    }
    
    private void GetRandomInput()
    {
        var randomProbability = Random.Range(0f, 1f);
        
        if (randomProbability <= 0.5f)
        {
            Owner.CurrentPlayer.characterFsm.ChangeState<MoveState>();
        }
        else
        {
            Owner.CurrentPlayer.characterFsm.ChangeState<AttackState>();
        }
    }

    private IEnumerator WaitForSeconds(Action callback)
    {
        yield return new WaitForSeconds(1f);
        callback();
    }
    private IEnumerator WaitForInput(Action callback)
    {
        yield return new WaitUntil(() => Owner.CurrentPlayer.turnFinished);
        Owner.CurrentPlayer.turnFinished = false;
        callback();
    }
}
