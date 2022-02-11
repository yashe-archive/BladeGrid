using System;
using System.Collections;
using System.Collections.Generic;
using BattleScene.Scripts;
using RobustFSM.Base;
using UnityEngine;

public class PlayerTurn : BState
{
    private List<PlayerCharacter> _playerList = new List<PlayerCharacter>();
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
        if (Owner.CurrentPlayer == null || !Owner.InputEnabled) return;
        if(!Owner.CurrentPlayer.IsPlayerControlled) return;
        
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Owner.InputEnabled = false;
            Owner.CurrentPlayer.characterFsm.ChangeState<AttackState>();
        }
    }

    private void CycleThroughList(List<PlayerCharacter> characters,int index, Action callback)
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
