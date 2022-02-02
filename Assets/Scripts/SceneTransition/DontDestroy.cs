using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = System.Object;

public class DontDestroy : MonoBehaviour
{
    // Start is called before the first frame update
    private void Awake()
    {
        var transitionInstances = FindObjectsOfType<DontDestroy>();
        foreach (var transitionInstance in transitionInstances)
        {
            if (transitionInstance != this)
            {
               Destroy(transitionInstance.gameObject);
            }
        }
        DontDestroyOnLoad(this.gameObject);
    }
}
