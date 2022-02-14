using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Class used to handle all Attack Related Operations
/// </summary>
    public class AttackAction 
    {
        private readonly Grid<GridObject> _opposingGrid;
        private readonly CharcterView _currentPlayer;
        private readonly List<Vector3> _occupiedTiles = new List<Vector3>();

        public AttackAction(Grid<GridObject> opposingGrid, CharcterView currentPlayer)
        {
            _currentPlayer = currentPlayer;
            _opposingGrid = opposingGrid;
        }

        public void BeginAttackAction(out List<Vector3> occupiedTilePos, Action callback)
        {
            occupiedTilePos = _occupiedTiles;
            HighlightAttackGridTiles(callback);
        }

        private void HighlightAttackGridTiles(Action callback)
        {
            foreach (var gridObject in GetGridValues(_opposingGrid))
            {
                var canMove = _opposingGrid.GetGridObject(gridObject.x, gridObject.y).CanMove();
                if (!canMove)
                {
                    var enemyPos = _opposingGrid.GetWorldPosition(gridObject.x, gridObject.y);
                    _occupiedTiles.Add(enemyPos);
                }
            }

            callback();
        }
        
        public void AttackEnemy(CharcterView enemy)
        {
            var attackValue = _currentPlayer.AttackValue;
            enemy.ReduceHealth(attackValue);
        }

        public void RemoveCharacterFromGrid(Vector2Int enemyCoord)
        {
            _opposingGrid.GetGridObject(enemyCoord.x, enemyCoord.y).ClearPlacedObject();
        }
        
        public bool CheckIfCharactersRemaining()
        {
            foreach (var gridValue in GetGridValues(_opposingGrid))
            {
                var gridObject = _opposingGrid.GetGridObject(gridValue.x, gridValue.y).CanMove();
                if (!gridObject)
                {
                    return true;
                }
            }
            return false;
        }

        private static List<Vector2Int> GetGridValues(Grid<GridObject> grid)
        {
            var gridPositionList = new List<Vector2Int>();
            for (var x = 0; x < grid.GetWidth(); x++)
            {
                for (var y = 0; y < grid.GetHeight(); y++)
                {
                    gridPositionList.Add(new Vector2Int(x, y));
                }
            }

            return gridPositionList;
        }
    }

