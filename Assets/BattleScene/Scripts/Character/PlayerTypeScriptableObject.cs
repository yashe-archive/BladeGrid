using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Scriptable object class to define the character view
/// </summary>
[CreateAssetMenu()]
public class PlayerTypeScriptableObject : ScriptableObject
{
    public string nameString;
    public Transform prefab;
    public Transform visual;
    public int width;
    public int height;
    
    //To work with all sort of cell size combo
    public List<Vector2Int> GetGridPositionList(Vector2Int offset)
    {
        var gridPositionList = new List<Vector2Int>();
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                gridPositionList.Add(offset + new Vector2Int(x, y));
            }
        }
        return gridPositionList;
    }
}
