using System;
using System.Collections;
using System.Collections.Generic;
using RobustFSM.Base;
using UnityEngine;
/// <summary>
/// This State handles the Movement Sequence
/// For MVP:
/// -Show all movable tile options
/// -if Player Turn- Allow player to use mouse to select the tile to move
/// -else EnemyTurn - Choose a random tile to move
/// -Trigger the Move Animation and move the character to new tile
/// -Change the OriginPosition for the character
/// </summary>
public class MoveState : BState
{
    private bool _mouseSelectionActive;
    private MoveAction _moveAction;
    private static readonly System.Random Random = new System.Random();
    private AsyncProcessor _asyncProcessor;

    private CharcterView PlayerCharacter => ((CharacterFSM)SuperMachine).Owner;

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
        PlayerCharacter.inputEnabled = false;
        _moveAction.MoveCharacter(position, () =>
        {
            TurnManagerEvents.instance.OnTileSelectionChanged(new List<Vector3>());
            PlayerCharacter.turnFinished = true;
            Machine.ChangeState<IdleState>();
        });
    }
    
    private void HighlightAllMovableTile()
    { 
        var allMovableTilePos = new List<Vector3>();
        _moveAction.BeginMoveAction(out allMovableTilePos,() =>
        {
            TurnManagerEvents.instance.OnTileSelectionChanged(allMovableTilePos);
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
