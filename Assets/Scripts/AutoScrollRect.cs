using UnityEngine;
using System.Collections;
using UnityEngine.UI.Extensions;

public class AutoScrollRect : MonoBehaviour
{

    private bool _mouseOver;
    public HorizontalScrollSnap scrollRect;
    [SerializeField] private float scrollDelay = 5f;
   
    
    private void Awake()
    {
        scrollRect = GetComponent<HorizontalScrollSnap>();
        StartCoroutine(StartAutoScroll());
    }
    

    private IEnumerator StartAutoScroll()
    {
        while (!_mouseOver)
        {
            yield return new WaitForSecondsRealtime(scrollDelay);
            if (scrollRect == null) continue;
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


    // private void Update()
    // {
    //
    //     // Track a single touch as a direction control.
    //     if (Input.touchCount <= 0) return;
    //     var touch = Input.GetTouch(0);
    //
    //     // Handle finger movements based on TouchPhase
    //     switch (touch.phase)
    //     {
    //         //When a touch has first been detected, change the message and record the starting position
    //         case TouchPhase.Began:
    //             // Record initial touch position.
    //             _mouseOver = true;
    //             break;
    //
    //         //Determine if the touch is a moving touch
    //         case TouchPhase.Moved:
    //             // Determine direction by comparing the current touch position with the initial one
    //             break;
    //
    //         case TouchPhase.Ended:
    //             // Report that the touch has ended when it ends
    //             _mouseOver = false;
    //             _coroutineOne ??= StartCoroutine(StartAutoScroll());
    //             break;
    //         case TouchPhase.Stationary:
    //         case TouchPhase.Canceled:
    //             break;
    //         default:
    //             throw new ArgumentOutOfRangeException();
    //     }
    //}
}
