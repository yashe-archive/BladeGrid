using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Script to manage highlight tile game object spawning
/// Currently for MVP:
/// Instantiates 'n' number of highlight tiles based on the list of Vector3 positions received via Event Args 'TileDirectionArgs'
/// Destroys all previous instantiated tiles when TileSelectionEvent is raised
/// TODO: Change to Object Pooling for Main Game
/// </summary>
public class HighlightTileGridScript : MonoBehaviour
{
    public Transform prefab;
    private List<Transform> tileList = new List<Transform>();

    public void Awake()
    {
        TurnManagerEvents.instance.TileSelectionChanged += OnSelectionChanged;
    }

    private void OnSelectionChanged(object sender, TileDirectionArgs e)
    {
        DestroyAllTiles();
        foreach (var direction in e.PossibleDirections)
        {
            RefreshVisual(direction);
        }
    }

    private void DestroyAllTiles()
    {
        foreach (var tile in tileList)
        {
            Destroy(tile.gameObject);
        }
        tileList.Clear();
    }
    
    private void RefreshVisual(Vector3 direction)
    {
        var tile = Instantiate(prefab, Vector3.zero, Quaternion.identity);
        tile.parent = transform;
        tile.localPosition = direction;
        tile.localEulerAngles = Vector3.zero;
        tileList.Add(tile);
    }
}
