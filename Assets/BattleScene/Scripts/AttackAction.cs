using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BattleScene.Scripts
{
    public class AttackAction 
    {
        // private Grid<GridObject> _currentGrid;
        private Grid<GridObject> _opposingGrid;
        private PlayerCharacter _currentPlayer;
        private List<Vector3> occupiedTiles = new List<Vector3>();

        public AttackAction(Grid<GridObject> opposingGrid, PlayerCharacter currentPlayer)
        {
            _currentPlayer = currentPlayer;
            _opposingGrid = opposingGrid;
        }

        public void BeginAttackAction(out List<Vector3> occupiedTilePos, Action callback)
        {
            occupiedTilePos = occupiedTiles;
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
                    occupiedTiles.Add(enemyPos);
                }
            }

            callback();
        }
        
        public void AttackEnemy(Vector2Int enemyCoord, out bool enemyDestroyed, Action callback)
        {
            var attackValue = _currentPlayer.GetAttackValue();
            var temp = _opposingGrid.GetGridObject(enemyCoord.x, enemyCoord.y).GetPlacedObject();
            temp.ReduceHealth(attackValue);
            
            enemyDestroyed = temp.GetHealthValue() == 0;
            
            callback();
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
}
