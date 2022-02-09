using System;
using System.Collections;
using System.Collections.Generic;
using TopBar;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PopUpButtonManager : MonoBehaviour
{
    public Button yesButton;
    public Button noButton;

    private void Start()
    {
     //   var sceneTransitionInstance = FindObjectOfType<SceneTransition.SceneTransition>();
//        var sceneTransitionAnimation = sceneTransitionInstance.gameObject.GetComponent<Animator>();
      //  var topBarInstance = FindObjectOfType<TopBarManager>().gameObject;
        yesButton.onClick.AddListener(delegate
        {
            StartCoroutine(YesButtonListener(null));
        });
        /*noButton.onClick.AddListener(delegate
        {
            StartCoroutine(NoButtonListener(topBarInstance));
        });*/
    }

    private IEnumerator YesButtonListener(Animator sceneTransitionAnimation)
    {
        if (sceneTransitionAnimation != null)
        {
            //  sceneTransitionAnimation.Play("TransitionBegin");
        }
        yield return new WaitForSeconds(0.2f);
        Application.Quit(0);
        Debug.Log("Application Quitting");
    }

    private IEnumerator NoButtonListener(GameObject topBarInstance)
    {
        if (!topBarInstance.activeInHierarchy)
        {
            topBarInstance.SetActive(true);
        }
        this.gameObject.SetActive(false);
        yield break;
    }
}
