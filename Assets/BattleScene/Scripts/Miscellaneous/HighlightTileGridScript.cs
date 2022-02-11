using System;
using System.Collections;
using System.Collections.Generic;
using BattleScene.Scripts;
using UnityEngine;

public class HighlightTileGridScript : MonoBehaviour
{
    public Transform prefab;
    private List<Transform> tileList = new List<Transform>();

    public void Awake()
    {
        TurnManagerEvents.Instance.TileSelectionChanged += OnSelectionChanged;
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
