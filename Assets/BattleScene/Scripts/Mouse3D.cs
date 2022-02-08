using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mouse3D : MonoBehaviour {
    private static Mouse3D Instance { get; set; }

    [SerializeField] private LayerMask mouseColliderLayerMask;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        //For Debug
        // var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        // if (Physics.Raycast(ray, out RaycastHit raycastHit, 999f, mouseColliderLayerMask))
        // {
        //     transform.position = raycastHit.point;
        // }
    }

    public static Vector3 GetMouseWorldPosition() => Instance.GetMouseWorldPosition_Instance();

    private Vector3 GetMouseWorldPosition_Instance()
    {
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            return Physics.Raycast(ray, out RaycastHit raycastHit, 999f, mouseColliderLayerMask)
                ? raycastHit.point
                : Vector3.zero;
        
       
        return GetMouseWorldPosition();
    }

}