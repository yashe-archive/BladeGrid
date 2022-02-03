using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    private int _health = 100;
    public GameObject highlightSpriteRenderer;
    private PlayerTypeScriptableObject _playerTypeScriptableObjectObject;
    private Vector2Int _origin;
    private int _attackValue;

    public void Setup(PlayerTypeScriptableObject placedObjectTypeSo, Vector2Int origin, int health, int attackValue = 1)
    {
        _playerTypeScriptableObjectObject = placedObjectTypeSo;
        _origin = origin;
        _health = health;
        _attackValue = attackValue;
    }

    public static PlayerCharacter Create(Vector3 worldPosition, Vector2Int origin,
        PlayerTypeScriptableObject placedObjectTypeSo, int health)
    {
        var placedObjectTransform = Instantiate(placedObjectTypeSo.prefab, worldPosition, Quaternion.identity);

        var placedObject = placedObjectTransform.GetComponent<PlayerCharacter>();
        placedObject.Setup(placedObjectTypeSo, origin, health);

        return placedObject;
    }

    public PlayerCharacter MoveCharacter(Vector3 newPosition, Vector2Int destintation,
        PlayerTypeScriptableObject placedObjectTypeSo)
    {
        gameObject.transform.position = newPosition;
        Setup(placedObjectTypeSo, destintation, _health );
        return gameObject.GetComponent<PlayerCharacter>();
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

    public void ReduceHealth(int dp)
    {
        _health -= dp;
    }
    
    public void ChangeOriginPosition(Vector2Int origin)
    {
        _origin = origin;
    }
}
