using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public enum TurnType
{
    Player,
    Enemy
}

/// <summary>
/// This script is used to handle the all battleManger references and flags
/// -Handles the Game Turn Finite State Machine
/// -Contains all references required by other components
/// </summary>
[RequireComponent(typeof(GameTurnFSM))]
[RequireComponent(typeof(AsyncProcessor))]
public class GameTurnView : MonoBehaviour
{
    public static GameTurnView Instance;

    private TurnType _currentTurn = TurnType.Player;

    public Button AttackButton;
    public int Counter
    {
        get;
        private set;
    }
    
    public bool GameOver
    {
        get;
        private set;
    }
    public TurnType CurrentTurn
    {
        get => _currentTurn;
        set
        {
            _currentTurn = value;
            if (_currentTurn == TurnType.Player)
                Counter++;
            TurnManagerEvents.instance.OnTurnSwitched(_currentTurn.ToString(),Counter);
            UpdateAttackingGrid();
        }
    }

    public CharcterView CurrentPlayer
    {
        get;
        set;
    }
    public Grid<GridObject> AttackingGrid {
        get;
        private set;
    }

    public bool InputEnabled
    {
        get => CurrentPlayer.inputEnabled;
        set => CurrentPlayer.inputEnabled = value;
    }
     
    [HideInInspector]public AsyncProcessor asyncProcessor;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        asyncProcessor = GetComponent<AsyncProcessor>();
    }

    private void Start()
    {
        GameOver = false;
        TurnManagerEvents.instance.GameEnded += InstanceOnGameEnded;
    }

    private void InstanceOnGameEnded(object sender, GameStringArgs e)
    {
        GameOver = true;
    }
    
    private void UpdateAttackingGrid()
    {
        AttackingGrid = _currentTurn switch
        {
            TurnType.Player => BattleManager.Instance._enemyGrid,
            TurnType.Enemy => BattleManager.Instance._playerGrid,
            _ => AttackingGrid
        };
    }
    
    public List<CharcterView> GetPlayerCharactersList()
    {
        return _currentTurn == TurnType.Enemy ? BattleManager.Instance.EnemyControlledCharacters : BattleManager.Instance.PlayerControlledCharacters;
    }
    
    public List<CharcterView> GetAttackedList()
    {
        return _currentTurn == TurnType.Enemy ? BattleManager.Instance.PlayerControlledCharacters : BattleManager.Instance.EnemyControlledCharacters;
    }

    public static void DestroyCharacter(GameObject playerCharacter)
    {
        Destroy(playerCharacter);
    }
    
}
