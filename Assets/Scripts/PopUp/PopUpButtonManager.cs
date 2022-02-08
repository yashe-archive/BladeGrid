using System;
using System.Collections;
using System.Collections.Generic;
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
        var sceneTransitionInstance = FindObjectOfType<SceneTransition.SceneTransition>();
        var sceneTransitionAnimation = sceneTransitionInstance.gameObject.GetComponent<Animator>();
        yesButton.onClick.AddListener(delegate
        {
            StartCoroutine(YesButtonListener(sceneTransitionAnimation));
        });
        noButton.onClick.AddListener(delegate
        {
            StartCoroutine(NoButtonListener());
        });
    }

    private IEnumerator YesButtonListener(Animator sceneTransitionAnimation)
    {
        sceneTransitionAnimation.Play("TransitionBegin");
        yield return new WaitForSeconds(2f);
        Application.Quit(0);
        Debug.Log("Application Quitting");
    }

    private IEnumerator NoButtonListener()
    {
        this.gameObject.SetActive(false);
        yield break;
    }
}
