using System;
using System.Collections;
using System.Collections.Generic;
using BattleScene.Scripts;
using RobustFSM.Base;
using UnityEngine;

public class MoveState : BState
{
    private bool _mouseSelectionActive;
    private MoveAction _moveAction;
    private static readonly System.Random Random = new System.Random();
    private AsyncProcessor _asyncProcessor;

    private PlayerCharacter PlayerCharacter => ((CharacterFSM)SuperMachine).Owner;

    public override void Enter()
    {
        base.Enter();

        var playerGrid = PlayerCharacter.AssignedGrid;
        _moveAction = new MoveAction(playerGrid, PlayerCharacter);
        PlayerCharacter.inputEnabled = true;
        _asyncProcessor = GameTurnView.Instance.asyncProcessor;
        HighlightAllMovableTile();
    }

    public override void Execute()
    {
        base.Execute();

        if (_mouseSelectionActive && Input.GetMouseButtonDown(0))
        {
            var pos = Mouse3D.GetMouseWorldPosition();
            
            if (pos != Vector3.zero)
            {
                MoveCharacterToTile(pos);
            }
        }
    }


    private void MoveCharacterToTile(Vector3 position)
    {
        _mouseSelectionActive = false;
        var tempList = new List<Vector3>() {position};
        TurnManagerEvents.Instance.OnTileSelectionChanged(tempList);
        PlayerCharacter.inputEnabled = false;
        _moveAction.MoveCharacter(position, () =>
        {
            TurnManagerEvents.Instance.OnTileSelectionChanged(new List<Vector3>());
            PlayerCharacter.turnFinished = true;
            Machine.ChangeState<IdleState>();
        });
    }
    
    private void HighlightAllMovableTile()
    { 
        var allMovableTilePos = new List<Vector3>();
        _moveAction.BeginMoveAction(out allMovableTilePos,() =>
        {
            TurnManagerEvents.Instance.OnTileSelectionChanged(allMovableTilePos);
            if (PlayerCharacter.IsPlayerControlled)
            {
                _mouseSelectionActive = true;
                return;
            }
            var index = Random.Next(allMovableTilePos.Count);
            var moveTilePos = allMovableTilePos[index];
            _asyncProcessor.StartCoroutine(WaitForSeconds(() =>
            {
                MoveCharacterToTile(moveTilePos);
            }));
        });
    }

    private static IEnumerator WaitForSeconds(Action callback)
    {
        yield return new WaitForSeconds(1f);
        callback();
    }
}
