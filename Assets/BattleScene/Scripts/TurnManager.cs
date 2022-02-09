using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BattleScene.Scripts
{
    public enum InputType
    {
        None,
        Move,
        Attack
    }

    public enum TurnType
    {
        Player,
        Enemy
    }
    
    public class TurnManager : MonoBehaviour
    {
        public static TurnManager Instance;
        
        private static readonly System.Random Random = new System.Random();
        public event EventHandler<TileDirectionArgs> TileSelectionChanged;
        public event EventHandler<GameStringArgs> GameEnded;
        public event EventHandler<GameStringArgs> TurnSwitched;
        
        private List<PlayerCharacter> _playerControlledCharacters = new List<PlayerCharacter>();
        private List<PlayerCharacter> _enemyControlledCharacters = new List<PlayerCharacter>();
        
        private bool _mainInputReceived;
        private bool _selectInput;
        private bool _mouseSelectionActive;
        private bool _gameOver;
        
        private TurnType _currentTurn = TurnType.Player;
        private PlayerCharacter _currentPlayer;
        private Grid<GridObject> _currentGrid;
        private Grid<GridObject> _attackingGrid;

        private Grid<GridObject> _playerGrid;
        private Grid<GridObject> _enemyGrid;
        
        private InputType _input;
        private int _roundCounter = 1;

        public void SetPlayerList(List<PlayerCharacter> playerCharacters, Grid<GridObject> playerGrid)
        {
            _playerControlledCharacters = playerCharacters;
            _playerGrid = playerGrid;
        }
        
        public void SetEnemyList(List<PlayerCharacter> enemyCharacters, Grid<GridObject> enemyGrid)
        {
            _enemyControlledCharacters = enemyCharacters;
            _enemyGrid = enemyGrid;
        }

        private void Awake()
        {
            Instance = this;
        }

        public void StartPlayerTurn()
        {
            _currentGrid = _playerGrid;
            _currentTurn = TurnType.Player;
            _roundCounter++;
            OnTurnSwitched(_currentTurn.ToString(),_roundCounter);
            SetTurn(_currentTurn,0, () =>
            {
                if (!_gameOver)
                {
                    StartEnemyTurn();
                }
            });
        }

        public void StartEnemyTurn()
        {
            _currentGrid = _enemyGrid;
            _currentTurn = TurnType.Enemy;
            OnTurnSwitched(_currentTurn.ToString(),_roundCounter);
            SetTurn(_currentTurn,0, () =>
            {
                if (!_gameOver)
                {
                    StartPlayerTurn();
                }
            });
            
        }

        private void SetTurn(TurnType turnType, int index, Action callback)
        {
            var tempList = new List<PlayerCharacter>();
            switch (turnType)
            {
                case TurnType.Player:
                    tempList = _playerControlledCharacters;
                    break;
                case TurnType.Enemy:
                    tempList = _enemyControlledCharacters;
                    break;
            }
            if (index < tempList.Count)
            {
                var player = tempList[index];
                _currentPlayer = player;
                player.SetSelectedState();
                _selectInput = true;
                if (turnType == TurnType.Player)
                {
                    MoveFunction();
                    _input = InputType.Move;
                }
                StartCoroutine(WaitForPlayerInput(() =>
                {
                    player.SetNormalState();
                    index++;
                    SetTurn(turnType,index, callback);
                }));
            }
            else
            {
                callback();
            }
        }

        private void Update()
        {
            if (_selectInput)
            {
                if (_currentTurn == TurnType.Player)
                {
                    if (Input.GetKeyDown(KeyCode.Q))
                    {
                        //Attack
                        _input = InputType.Attack;
                        AttackFunction();
                    }
                }
                else
                {
                    GetRandomInput();
                }
            }

            if (_mouseSelectionActive && Input.GetMouseButtonDown(0))
            {
                var pos = Mouse3D.GetMouseWorldPosition();

                if (pos != Vector3.zero)
                {
                    switch (_input)
                    {
                        case InputType.Attack:
                            AttackEnemy(Mouse3D.GetMouseWorldPosition());
                            AttackEnemy(pos);
                            break;
                        case InputType.Move:
                            MoveCharacterToTile(Mouse3D.GetMouseWorldPosition());
                            MoveCharacterToTile(pos);
                            break;
                    }
                }
            }
        }

        public void MoveFunction()
        {
            var moveAction = new MoveAction(_currentGrid, _currentPlayer);
            var allMovableTilePos = new List<Vector3>();
            moveAction.BeginMoveAction(out allMovableTilePos,() =>
            {
                OnTileSelectionChanged(allMovableTilePos);
                switch (_currentTurn)
                {
                    case TurnType.Player:
                        _mouseSelectionActive = true;
                        break;
                    case TurnType.Enemy:
                    {
                        int index = Random.Next(allMovableTilePos.Count);
                        var moveTilePos = allMovableTilePos[index];
                        StartCoroutine(WaitForAnimationToFinish(() =>
                        {
                            MoveCharacterToTile(moveTilePos);
                        }));
                        break;
                    }
                }
            });
        }

        private void MoveCharacterToTile(Vector3 position)
        {
            _selectInput = false;
            _mouseSelectionActive = false;
            var moveAction = new MoveAction(_currentGrid, _currentPlayer);
            
            var currentPlayerAnimator = _currentPlayer.GetComponent<CharacterAnimationHandler>();
            moveAction.MoveCharacter(position, () =>
            {
                // currentPlayerAnimator.PlayAnimation(AnimationType.Move,position,
                //     () =>
                //     {
                        OnTileSelectionChanged(new List<Vector3>());
            
                        _mainInputReceived = true;
                    // });
            });
        }

        public void AttackFunction()
        {
            Debug.Log("Called");
            OnTileSelectionChanged(new List<Vector3>());
            _selectInput = false;
            _attackingGrid = _currentTurn switch
            {
                TurnType.Player => _enemyGrid,
                TurnType.Enemy => _playerGrid,
                _ => _attackingGrid
            };
            var attackAction = new AttackAction(_attackingGrid, _currentPlayer);
            var allActiveTilePos = new List<Vector3>();
            attackAction.BeginAttackAction(out allActiveTilePos, () =>
            {
                OnTileSelectionChanged(allActiveTilePos);
                switch (_currentTurn)
                {
                    case TurnType.Player:
                        _mouseSelectionActive = true;
                        break;
                    case TurnType.Enemy:
                    {
                        var index = Random.Next(allActiveTilePos.Count);
                        var attackTilePos = allActiveTilePos[index];
                        StartCoroutine(WaitForAnimationToFinish(() =>
                        {
                            AttackEnemy(attackTilePos);
                        }));
                        break;
                    }
                }
            });
        }

        private List<PlayerCharacter> GetAttackedList()
        {
            return _currentTurn == TurnType.Enemy ? _playerControlledCharacters : _enemyControlledCharacters;
        }

        private void AttackEnemy(Vector3 enemyPos)
        {
            _mouseSelectionActive = false;
            _attackingGrid.GetXZ(enemyPos, out var x, out var z);
            var enemyCoord = _attackingGrid.ValidateGridPosition( new Vector2Int(x, z));
            var attackAction = new AttackAction(_attackingGrid, _currentPlayer);
            var enemyDestroyed = false;
            
            attackAction.AttackEnemy(enemyCoord, out enemyDestroyed, () =>
            {
                var currentPlayerAnimator = _currentPlayer.GetComponent<CharacterAnimationHandler>();
                currentPlayerAnimator.PlayAnimation(AnimationType.Attack, enemyPos,
                    () =>
                    {
                        //Destroy the enemy game object id HP = 0 
                        if (enemyDestroyed)
                        {
                            var temp = _attackingGrid.GetGridObject(enemyCoord.x, enemyCoord.y).GetPlacedObject();
                            GetAttackedList().Remove(temp);
                            attackAction.RemoveCharacterFromGrid(enemyCoord);
                            Destroy(temp.gameObject);
                        }
                        
                        //Check Game Over
                        if (!attackAction.CheckIfCharactersRemaining())
                        {
                            _gameOver = true;
                            OnGameEnded(_currentTurn.ToString());
                        }
                        //Play Attack Aniamtion
                        currentPlayerAnimator.PlayAnimation(AnimationType.Move,
                            _currentGrid.GetWorldPosition(_currentPlayer.GetOriginValue().x,
                                _currentPlayer.GetOriginValue().y),
                            () =>
                            {
                            });
                        OnTileSelectionChanged(new List<Vector3>());
                        _mainInputReceived = true;
                    });
            } );
        }
        
        private void GetRandomInput()
        {
            _selectInput = false;
            var randomProbability = UnityEngine.Random.Range(0f, 1f);
            if (randomProbability <= 0.5f)
            {
                _input = InputType.Move;
                MoveFunction();
            }
            else
            {
                _input = InputType.Attack;
                AttackFunction();
            }
        }

        private IEnumerator WaitForAnimationToFinish(Action callback)
        {
            yield return new WaitForSeconds(2f);
            callback();
        }
        
        private IEnumerator WaitForPlayerInput(Action callback)
        {
            yield return new WaitUntil(() => _mainInputReceived);
            _mainInputReceived = false;
            _input = InputType.None;
            callback();
        }
        
        protected virtual void OnTileSelectionChanged(List<Vector3> directions)
        {
            TileSelectionChanged?.Invoke(this, new TileDirectionArgs(directions));
        }

        protected virtual void OnGameEnded(string winner)
        {
            GameEnded?.Invoke(this, new GameStringArgs(winner,_roundCounter));
        }

        protected virtual void OnTurnSwitched(string turn,int counter)
        {
            TurnSwitched?.Invoke(this, new GameStringArgs(turn,counter));
        }
    }

    public class GameStringArgs : EventArgs
    {
        public readonly string stringValue;
        public readonly int counter;

        public GameStringArgs(string stringValue,int counter)
        {
            this.stringValue = stringValue;
            this.counter = counter;
        }
    }
    public class TileDirectionArgs : EventArgs
    {
        public List<Vector3> PossibleDirections { get; }

        public TileDirectionArgs(List<Vector3> directions)
        {
            PossibleDirections = directions;
        }
    }
}
