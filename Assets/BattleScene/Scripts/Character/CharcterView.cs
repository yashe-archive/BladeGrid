using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Class used to define all character prefab operations and references
/// This is the base class for all characters
/// </summary>
[RequireComponent(typeof(CharacterFSM))]
public class CharcterView : MonoBehaviour
{
    private int _health;
    private float _currentHealthPercentage;
    private int _playerIndex;
    private Vector2Int _origin;
    private int _attackValue;
    private PlayerTypeScriptableObject _playerTypeScriptableObjectObject;
    
    public Image healthBar;
    [SerializeField]private GameObject highlightSpriteRenderer;
    
    [HideInInspector]public bool inputEnabled;
    [HideInInspector]public bool turnFinished;
    [HideInInspector]public CharacterFSM characterFsm;


    public Grid<GridObject> AssignedGrid
    {
        get;
        private set;
    }
    public bool IsPlayerControlled
    {
        get;
        private set;
    }
    public int PlayerIndex
    {
        get => _playerIndex;
        set => _playerIndex = value;
    }
    
    public Vector2Int OriginPosition
    {
        get => _origin;
        set => _origin = value;
    }
    public float HealthPercentage => _currentHealthPercentage;
    public PlayerTypeScriptableObject PlayerTypeScriptableObject => _playerTypeScriptableObjectObject;
    public int AttackValue => _attackValue;
    public int HealthValue => _health;
    
    private void Awake()
    {
        characterFsm = GetComponent<CharacterFSM>();
    }

    private void Setup(PlayerTypeScriptableObject placedObjectTypeSo, Grid<GridObject> assignedGrid, Vector2Int origin,
        int health,int index,int attackValue = 1, bool isPlayerControlled = false)
    {
        _playerTypeScriptableObjectObject = placedObjectTypeSo;
        _origin = origin;
        _health = health;
        _attackValue = attackValue;
        AssignedGrid = assignedGrid;
        _playerIndex = index;
        IsPlayerControlled = isPlayerControlled;
        _currentHealthPercentage = (float)_health/_health;
    }
    public static CharcterView Create(Vector3 worldPosition, Vector2Int origin,
        PlayerTypeScriptableObject placedObjectTypeSo, Grid<GridObject> assignedGrid, int health,int index,int attackValue = 1, bool isPlayerControlled = false)
    {
        var placedObjectTransform = Instantiate(placedObjectTypeSo.prefab, worldPosition, Quaternion.identity);

        var placedObject = placedObjectTransform.GetComponent<CharcterView>();
        placedObject.Setup(placedObjectTypeSo, assignedGrid, origin, health, index,attackValue,isPlayerControlled);
        return placedObject;
    }

    public void MoveCharacter(Vector3 newPosition, Vector2Int destination)
    {
        gameObject.transform.position = newPosition;
        _origin = destination;
    }
    
    public void ReduceHealth(int damage)
    {
        _currentHealthPercentage = (float)(_health - damage) / _health;
        healthBar.fillAmount = _currentHealthPercentage;
        _health -= damage;
    }

}
