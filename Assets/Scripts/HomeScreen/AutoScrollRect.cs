using UnityEngine;
using System.Collections;
using UnityEngine.UI.Extensions;

public class AutoScrollRect : MonoBehaviour
{
    
    public HorizontalScrollSnap scrollRect;
    [SerializeField] private float scrollDelay = 5f;
   
    
    private void Awake()
    {
        scrollRect = GetComponent<HorizontalScrollSnap>();
        StartCoroutine(StartAutoScroll());
    }
    

    private IEnumerator StartAutoScroll()
    {
        yield return new WaitForSecondsRealtime(scrollDelay);
        if (scrollRect == null) yield break;
        if (scrollRect.CurrentPage != scrollRect.ChildObjects.Length - 1)
        {
            scrollRect.NextScreen();
        }
        else
        {
            scrollRect.GoToScreen(0);
        }
        
    }
    
}
