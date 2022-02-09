using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BattleScene.Scripts
{
    public class BattleManager : MonoBehaviour
    {
        private Grid<GridObject> _playerGrid;
        private Grid<GridObject> _enemyGrid;
        public bool showDebugGrid = true;
        
        public List<PlayerTypeScriptableObject> playerTypeScriptableObjects;
        private PlayerTypeScriptableObject _playerTypeScriptableObject;
        private PlayerTypeScriptableObject _enemyTypeScriptableObject;

        private List<PlayerCharacter> _playerControlledCharacters;
        private List<PlayerCharacter> _enemyControlledCharacters;

        private void Start()
        {
            _playerGrid = new Grid<GridObject>(4, 4, 15f, Vector3.zero,
                (Grid<GridObject> g, int x, int y) => new GridObject(g, x, y),showDebugGrid);;
            
            _enemyGrid = new Grid<GridObject>(4, 4, 15f, Vector3.right * 75f, 
                (Grid<GridObject> g, int x, int y) => new GridObject(g,x,y),showDebugGrid);
            
            //TODO: Change to Prefab Selection
            _playerTypeScriptableObject = playerTypeScriptableObjects[0];
            _enemyTypeScriptableObject = playerTypeScriptableObjects[1];
            
            TestSpawning();
        }

        private void TestSpawning()
        {
            //Position will be confined the grid limits. In this case 0 and 3
            var playerSpawnPoints = new List<Vector2Int>()
            {
                new Vector2Int(0,0),
                new Vector2Int(1,1) 
            };

            _playerControlledCharacters = new List<PlayerCharacter>();
            SpawnPlayerCharacters(2, _playerGrid, _playerTypeScriptableObject, playerSpawnPoints, out _playerControlledCharacters);
            
            var enemySpawnPoints = new List<Vector2Int>()
            {
                new Vector2Int(3,0),
                new Vector2Int(3,3)
            };
            _enemyControlledCharacters = new List<PlayerCharacter>();
            SpawnPlayerCharacters(2, _enemyGrid, _enemyTypeScriptableObject,enemySpawnPoints, out _enemyControlledCharacters);
            
            TurnManager.Instance.SetPlayerList(_playerControlledCharacters, _playerGrid);
            TurnManager.Instance.SetEnemyList(_enemyControlledCharacters, _enemyGrid);
            TurnManager.Instance.StartPlayerTurn();
        }
        
        //Spawning 2 Characters at neighbouring positions for MVP 
        private void SpawnPlayerCharacters(int count, Grid<GridObject> grid,
            PlayerTypeScriptableObject playerTypeScriptableObject, List<Vector2Int> spawnPoints,
            out List<PlayerCharacter> tempList)
        {
            tempList = new List<PlayerCharacter>();
            for (var i = 0; i < count; i++)
            {
                var placedObjectWorldPosition =
                    grid.GetWorldPosition(spawnPoints[i].x, spawnPoints[i].y);
                var placedObject = PlayerCharacter.Create(placedObjectWorldPosition, spawnPoints[i],
                    playerTypeScriptableObject,1);
                var gridObject = grid.GetGridObject(spawnPoints[i].x, spawnPoints[i].y);
                gridObject.SetPlacedObject(placedObject);
                
                tempList.Add(placedObject);
            }
        }
    }
}
