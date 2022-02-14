using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using UnityEngine;

/// <summary>
/// For MVP:
/// Used to spawn grid and character objects
/// *For Testing*
/// </summary>
    public class BattleManager : MonoBehaviour
    {
        public static BattleManager Instance;
        public Grid<GridObject> _playerGrid
        {
            get;
            private set;
        }
        public Grid<GridObject> _enemyGrid
        {
            get;
            private set;
        }
        public bool showDebugGrid = true;
        
        [SerializeField] private List<PlayerTypeScriptableObject> playerTypeScriptableObjects;
        private PlayerTypeScriptableObject _playerTypeScriptableObject;
        private PlayerTypeScriptableObject _enemyTypeScriptableObject;

        public List<CharcterView> PlayerControlledCharacters
        {
            get;
            private set;
        }
        
        public List<CharcterView> EnemyControlledCharacters
        {
            get;
            private set;
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(this);
            }
            
            _playerGrid = new Grid<GridObject>(4, 4, 15f, Vector3.zero,
                (Grid<GridObject> g, int x, int y) => new GridObject(g, x, y),showDebugGrid);;
            _enemyGrid = new Grid<GridObject>(4, 4, 15f, Vector3.right * 100f, 
                (Grid<GridObject> g, int x, int y) => new GridObject(g,x,y),showDebugGrid);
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
            SpawnPlayerCharacters(2, _playerGrid, _playerTypeScriptableObject, playerSpawnPoints, out var tempList, true);
            PlayerControlledCharacters = tempList;
            
            var enemySpawnPoints = new List<Vector2Int>()
            {
                new Vector2Int(3,0),
                new Vector2Int(3,3)
            };
            SpawnPlayerCharacters(2, _enemyGrid, _enemyTypeScriptableObject,enemySpawnPoints, out tempList);
            EnemyControlledCharacters = tempList;

        }
        
        //Spawning 2 Characters at neighbouring positions for MVP 
        private static void SpawnPlayerCharacters(int count, Grid<GridObject> grid,
            PlayerTypeScriptableObject playerTypeScriptableObject, List<Vector2Int> spawnPoints,
            out List<CharcterView> tempList, bool isPlayerControlled = false)
        {
            tempList = new List<CharcterView>();
            for (var i = 0; i < count; i++)
            {
                var placedObjectWorldPosition =
                    grid.GetWorldPosition(spawnPoints[i].x, spawnPoints[i].y);
                
                var placedObject = CharcterView.Create(placedObjectWorldPosition, spawnPoints[i],
                    playerTypeScriptableObject,grid,2,i,1, isPlayerControlled);
                
                var gridObject = grid.GetGridObject(spawnPoints[i].x, spawnPoints[i].y);
                gridObject.SetPlacedObject(placedObject);
                
                tempList.Add(placedObject);
            }
        }
    }
