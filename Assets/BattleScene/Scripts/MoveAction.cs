using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BattleScene.Scripts
{
    public class MoveAction
    {
        private Grid<GridObject> _currentGrid;
        private PlayerCharacter _currentPlayer;

        private List<Vector3> _movableTilesPos = new List<Vector3>();
        
        private List<Vector2Int> directionList = new List<Vector2Int>()
        {
            //Up
            new Vector2Int(0,1),
            //Down
            new Vector2Int(0,-1),
            //Right
            new Vector2Int(1,0),
            //Left
            new Vector2Int(-1,0),
            //Up-Right
            new Vector2Int(1,1),
            //Up-Left
            new Vector2Int(-1,1),
            //Bottom-Right
            new Vector2Int(1,-1),
            //Bottom-Left
            new Vector2Int(-1,-1)
        };

        public MoveAction(Grid<GridObject> currentGrid, PlayerCharacter currentPlayer)
        {
            _currentGrid = currentGrid;
            _currentPlayer = currentPlayer;
            _movableTilesPos.Clear();
        }

        public void BeginMoveAction(out List<Vector3> movableTileList,Action callback)
        {
            movableTileList = _movableTilesPos;
            HighLightAllMovableTiles(_currentPlayer.GetOriginValue(), callback);
        }

        private void HighLightAllMovableTiles(Vector2Int originPos, Action callback)
        {
            foreach (var direction in directionList)
            {
                var destGridPosition = _currentGrid.ValidateGridPosition(originPos + direction);
                
                var gridPositionList = _currentPlayer.GetPlayerScriptableObject()
                    .GetGridPositionList(destGridPosition);
                
                var canMove = gridPositionList.All(gridPosition =>
                    _currentGrid.GetGridObject(gridPosition.x, gridPosition.y).CanMove());

                if (!canMove) continue;
                
                var worldPos = _currentGrid.GetWorldPosition(destGridPosition.x, destGridPosition.y);
                var originWorldPos = _currentGrid.GetWorldPosition(originPos.x, originPos.y);
                if (!_movableTilesPos.Contains(worldPos) && worldPos != originWorldPos)
                {
                    _movableTilesPos.Add(worldPos);
                }
            }

            callback();
        }
        
        public void MoveCharacter(Vector3 newPos, Action callback)
        {
            _currentGrid.GetXZ(newPos, out var x, out var z);
            var newGridPosition =_currentGrid.ValidateGridPosition( new Vector2Int(x, z));
            
            var gridObject =
                _currentGrid.GetGridObject(_currentPlayer.GetOriginValue().x, _currentPlayer.GetOriginValue().y);
            
            gridObject.ClearPlacedObject();
            
            var newWorldPosition =
                _currentGrid.GetWorldPosition(newGridPosition.x, newGridPosition.y);
            
            var placedObject = _currentPlayer.MoveCharacter(newWorldPosition, newGridPosition,
                _currentPlayer.GetPlayerScriptableObject());
            
            gridObject = _currentGrid.GetGridObject(newGridPosition.x, newGridPosition.y);
            gridObject.SetPlacedObject(placedObject);
            
            _currentPlayer.ChangeOriginPosition(newGridPosition);

            callback();
        }
    }
}
