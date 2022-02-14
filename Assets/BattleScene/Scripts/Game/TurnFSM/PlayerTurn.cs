using System;
using System.Collections;
using System.Collections.Generic;
using RobustFSM.Base;
using UnityEngine;
/// <summary>
/// This State handles Player Turn
/// For MVP:
/// -Cycle through all playerControlled characters and wait for input
/// -Default input is movement
/// -If character's inputEnable flag is true wait for Player Input
/// -Else Change Character State to Selected Input
/// -Change to EnemyState once the player list is fully traversed and GameOverFlag is false
/// - If GameOver flag is true change to GamOverState
/// </summary>
public class PlayerTurn : BState
{
    private List<CharcterView> _playerList = new List<CharcterView>();
    private AsyncProcessor _asyncProcessor;
    
    private GameTurnView Owner => ((GameTurnFSM)SuperMachine).Owner;


    public override void Enter()
    {
        base.Enter();
        Owner.CurrentTurn = TurnType.Player;

        _playerList = Owner.GetPlayerCharactersList();
        _asyncProcessor = GameTurnView.Instance.asyncProcessor;
        Owner.AttackButton.onClick.RemoveAllListeners();
        _asyncProcessor.StartCoroutine(WaitForSeconds(() =>
        {
            
            CycleThroughList(_playerList, 0, () =>
            {
                if (!Owner.GameOver)
                    Machine.ChangeState<EnemyTurn>();
                else
                    Machine.ChangeState<GameOverState>();
            });
        }));
    }

    public override void Execute()
    {
        base.Execute();
        if (Owner.CurrentPlayer == null || !Owner.CurrentPlayer.IsPlayerControlled) return;
        if(!Owner.InputEnabled) return;
        
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Owner.InputEnabled = false;
            Owner.CurrentPlayer.characterFsm.ChangeState<AttackState>();
        }
    }

    private void CycleThroughList(List<CharcterView> characters,int index, Action callback)
    {
        if (index < characters.Count && !Owner.GameOver)
        {
            Owner.CurrentPlayer = characters[index];
            Owner.CurrentPlayer.characterFsm.ChangeState<MoveState>();
            Owner.AttackButton.onClick.AddListener(delegate
            {
                Owner.InputEnabled = false;
                Owner.CurrentPlayer.characterFsm.ChangeState<AttackState>();
            });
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
