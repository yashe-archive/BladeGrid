using UnityEngine;

namespace BattleScene.Scripts
{
    public class GridObject
    {
        private Grid<GridObject> grid;
        private int x;
        private int y;
        private PlayerCharacter _playerCharacter;

        public GridObject(Grid<GridObject> grid, int x, int y)
        {
            this.grid = grid;
            this.x = x;
            this.y = y;
            _playerCharacter = null;
        }

        public void SetPlacedObject(PlayerCharacter playerCharacter)
        {
            this._playerCharacter = playerCharacter;
            grid.TriggerGridObjectChanged(x, y);
        }

        public void ClearPlacedObject()
        {
            _playerCharacter = null;
            grid.TriggerGridObjectChanged(x, y);
        }

        public PlayerCharacter GetPlacedObject()
        {
            return _playerCharacter;
        }

        public override string ToString()
        {
            return x + ", " + y + "\n" + _playerCharacter;
        }

        public bool CanMove()
        {
            return _playerCharacter == null;
        }
    }
}
