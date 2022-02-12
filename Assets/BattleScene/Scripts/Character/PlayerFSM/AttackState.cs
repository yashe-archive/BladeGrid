using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BattleScene.Scripts;
using RobustFSM.Base;
using UnityEngine;

public class AttackState : BState
{ 
    private bool _mouseSelectionActive;
    private AttackAction _attackAction;
    private Grid<GridObject> _attackingGrid;
    private Grid<GridObject> _currentGrid;
    private AsyncProcessor _asyncProcessor;
    private static readonly System.Random Random = new System.Random();
    private PlayerCharacter PlayerCharacter => ((CharacterFSM)SuperMachine).Owner;

    public override void Enter()
    {
        base.Enter();

        _attackingGrid = GameTurnView.Instance.AttackingGrid;
        _currentGrid = PlayerCharacter.AssignedGrid;
        _attackAction = new AttackAction(_attackingGrid, PlayerCharacter);
        _asyncProcessor = GameTurnView.Instance.asyncProcessor;
        HighlightTiles();
    }

    public override void Execute()
    {
        base.Execute();

        if (_mouseSelectionActive && Input.GetMouseButtonDown(0))
        {
            var pos = Mouse3D.GetMouseWorldPosition();

            if (pos != Vector3.zero)
            {
                AttackCharacterAtTile(pos);
            }
        }
    }


    private void AttackCharacterAtTile(Vector3 position)
    {
        _mouseSelectionActive = false;
        var enemyDestroyed = false;
        
        var tempList = new List<Vector3>() {position};
        TurnManagerEvents.Instance.OnTileSelectionChanged(tempList);
        
        _attackingGrid.GetXZ(position, out var x, out var z);
        var enemyCoord = _attackingGrid.ValidateGridPosition( new Vector2Int(x, z));
        var enemy = _attackingGrid.GetGridObject(enemyCoord.x, enemyCoord.y).GetPlacedObject();
        
        _attackAction.AttackEnemy(enemy, () =>
        {
            var playerCharacterAnimation = PlayerCharacter.GetComponent<CharacterAnimationHandler>();
            playerCharacterAnimation.PlayAnimation(AnimationType.Attack, position,
                () =>
                {
                    if (enemy.GetHealthValue() == 0)
                    {
                        GameTurnView.Instance.GetAttackedList().Remove(enemy);
                        _attackAction.RemoveCharacterFromGrid(enemyCoord);
                        GameTurnView.DestroyCharacter(enemy.gameObject);
                    }
                    
                    if (!_attackAction.CheckIfCharactersRemaining())
                    {
                        TurnManagerEvents.Instance.OnGameEnded(GameTurnView.Instance.CurrentTurn.ToString(),GameTurnView.Instance.Counter);
                    }
                    
                    playerCharacterAnimation.PlayAnimation(AnimationType.Move,
                        _currentGrid.GetWorldPosition(PlayerCharacter.GetOriginValue().x,
                            PlayerCharacter.GetOriginValue().y), () => 
                        {
                            TurnManagerEvents.Instance.OnTileSelectionChanged(new List<Vector3>());
                            PlayerCharacter.turnFinished = true;
                            Machine.ChangeState<IdleState>();
                        });
                });
        } );
    }

    private void HighlightTiles()
    {
        var tilePos = new List<Vector3>();
        _attackAction.BeginAttackAction(out tilePos, () =>
        {
            TurnManagerEvents.Instance.OnTileSelectionChanged(tilePos);
            if (PlayerCharacter.IsPlayerControlled)
            {
                _mouseSelectionActive = true;
                return;
            }

            var index = Random.Next(tilePos.Count);
            var attackTilePos = tilePos[index];
            _asyncProcessor.StartCoroutine(WaitForSeconds(() =>
            {
                AttackCharacterAtTile(attackTilePos);
            }));
        });
    }

    private static IEnumerator WaitForSeconds(Action callback)
    {
        yield return new WaitForSeconds(1f);
        callback();
    }
}
