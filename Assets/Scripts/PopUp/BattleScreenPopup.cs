using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleScreenPopup : MonoBehaviour
{
public Button returnHomeButton;

private void Start()
{
//    var sceneTransitionInstance = FindObjectOfType<SceneTransition.SceneTransition>();
//    var sceneTransitionAnimation = sceneTransitionInstance.gameObject.GetComponent<Animator>();
    returnHomeButton.onClick.AddListener(delegate
    {
        StartCoroutine(ButtonListener(null));
    });
}

private IEnumerator ButtonListener(Animator sceneTransitionAnimation)
{
    if (sceneTransitionAnimation!=null)
    {
        //  sceneTransitionAnimation.Play("TransitionBegin");
    }
    yield return new WaitForSeconds(0.2f);
    SceneManager.LoadScene("HomeScreen");
   // sceneTransitionAnimation.Play("TransitionEnd");
}
}
