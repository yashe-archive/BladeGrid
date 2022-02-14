using System;
using System.Collections;
using System.Collections.Generic;
using RobustFSM.Base;
using UnityEngine;
/// <summary>
/// This State handles the Attack Sequence
/// For MVP:
/// -Show all attacking tile options
/// -if Player Turn- Allow player to use mouse to select the tile to be attacked
/// -else EnemyTurn - Choose a random player character to attack
/// -Trigger the Attack Animation and damage the character selected to attack
/// -Raise Character Damage Event and GameOver Event(if applicable) 
/// </summary>
public class AttackState : BState
{ 
    private bool _mouseSelectionActive;
    private AttackAction _attackAction;
    private Grid<GridObject> _attackingGrid;
    private Grid<GridObject> _currentGrid;
    private AsyncProcessor _asyncProcessor;
    private static readonly System.Random Random = new System.Random();
    private CharcterView PlayerCharacter => ((CharacterFSM)SuperMachine).Owner;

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

        _attackingGrid.GetXZ(position, out var x, out var z);
        var enemyCoord = _attackingGrid.ValidateGridPosition(new Vector2Int(x, z));
        var enemy = _attackingGrid.GetGridObject(enemyCoord.x, enemyCoord.y).GetPlacedObject();

        var tempList = new List<Vector3>() {_attackingGrid.GetWorldPosition(enemyCoord.x, enemyCoord.y)};
        TurnManagerEvents.instance.OnTileSelectionChanged(tempList);

        _attackAction.AttackEnemy(enemy);

        var playerCharacterAnimation = PlayerCharacter.GetComponent<CharacterAnimationHandler>();
        playerCharacterAnimation.PlayAnimation(AnimationType.Attack, position,
            () =>
            {
                if (enemy.HealthValue <= 0)
                {
                    GameTurnView.Instance.GetAttackedList().Remove(enemy);
                    _attackAction.RemoveCharacterFromGrid(enemyCoord);
                    GameTurnView.DestroyCharacter(enemy.gameObject);
                }

                if (!_attackAction.CheckIfCharactersRemaining())
                {
                    TurnManagerEvents.instance.OnGameEnded(GameTurnView.Instance.CurrentTurn.ToString(),
                        GameTurnView.Instance.Counter);
                }

                playerCharacterAnimation.PlayAnimation(AnimationType.Move,
                    _currentGrid.GetWorldPosition(PlayerCharacter.OriginPosition.x,
                        PlayerCharacter.OriginPosition.y), () =>
                    {
                        TurnManagerEvents.instance.OnCharacterDamaged(enemy.PlayerIndex,
                            enemy.HealthPercentage);
                        TurnManagerEvents.instance.OnTileSelectionChanged(new List<Vector3>());
                        PlayerCharacter.turnFinished = true;
                        Machine.ChangeState<IdleState>();
                    });
            });
    }

    private void HighlightTiles()
    {
        var tilePos = new List<Vector3>();
        _attackAction.BeginAttackAction(out tilePos, () =>
        {
            TurnManagerEvents.instance.OnTileSelectionChanged(tilePos);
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
