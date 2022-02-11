using System;
using System.Collections;
using BattleScene.Scripts;
using UnityEngine;
using UnityEngine.UI;


[RequireComponent(typeof(CharacterFSM))]
public class PlayerCharacter : MonoBehaviour
{
    private int _health;
    public GameObject highlightSpriteRenderer;
    private PlayerTypeScriptableObject _playerTypeScriptableObjectObject;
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
    
    private Vector2Int _origin;
    private int _attackValue;
    public bool inputEnabled;
    public bool turnFinished;
    public CharacterFSM characterFsm;
    public Image healthBar;
    public float currentHealthPercentage;
    public int playerIndex;
    public string characterTag;
    
    private void Awake()
    {
        characterFsm = GetComponent<CharacterFSM>();
    }

    private void Setup(PlayerTypeScriptableObject placedObjectTypeSo, Grid<GridObject> assignedGrid, Vector2Int origin,
        int health,int index, string name,int attackValue = 1, bool isPlayerControlled = false)
    {
        _playerTypeScriptableObjectObject = placedObjectTypeSo;
        _origin = origin;
        _health = health;
        _attackValue = attackValue;
        AssignedGrid = assignedGrid;
        playerIndex = index;
        IsPlayerControlled = isPlayerControlled;
        characterTag = name;
        currentHealthPercentage = (float)_health/_health;
    }

    public static PlayerCharacter Create(Vector3 worldPosition, Vector2Int origin,
        PlayerTypeScriptableObject placedObjectTypeSo, Grid<GridObject> assignedGrid, int health,int index, string name,int attackValue = 1, bool isPlayerControlled = false)
    {
        var placedObjectTransform = Instantiate(placedObjectTypeSo.prefab, worldPosition, Quaternion.identity);

        var placedObject = placedObjectTransform.GetComponent<PlayerCharacter>();
        placedObject.Setup(placedObjectTypeSo, assignedGrid, origin, health, index,name,attackValue,isPlayerControlled);
        return placedObject;
    }

    public PlayerCharacter MoveCharacter(Vector3 newPosition, Vector2Int destination)
    {
        gameObject.transform.position = newPosition;
        _origin = destination;
        return this;
    }
    
    public PlayerTypeScriptableObject GetPlayerScriptableObject()
    {
        return _playerTypeScriptableObjectObject;
    }

    public Vector2Int GetOriginValue()
    {
        return _origin;
    }
    
    public int GetAttackValue()
    {
        return _attackValue;
    }
    
    public int GetHealthValue()
    {
        return _health;
    }
    
    public void SetSelectedState()
    {
        highlightSpriteRenderer.SetActive(true);
    }

    public void SetNormalState()
    {
        highlightSpriteRenderer.SetActive(false);
    }

    public void ReduceHealth(int dp, Action callback)
    {
        StartCoroutine(WaitForSeconds(dp, callback));
    }

    private IEnumerator WaitForSeconds(int dp,Action callback)
    {
        yield return new WaitForSeconds(0.5f);
        currentHealthPercentage = (float)(_health - dp) / _health;
        healthBar.fillAmount = currentHealthPercentage;
        _health -= dp;
        Debug.Log(currentHealthPercentage);   
        TurnManagerEvents.Instance.OnCharacterDamaged(playerIndex, currentHealthPercentage);
        callback();
    }
    
    public void ChangeOriginPosition(Vector2Int origin)
    {
        _origin = origin;
    }
}
