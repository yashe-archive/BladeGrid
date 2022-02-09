using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class SideBar : MonoBehaviour
{
    public Button settingsButton;
    public GameObject sceneTransition;
    public Animator sceneTransitionAnimation;
    void Start()
    {
         sceneTransition = FindObjectOfType<SceneTransition.SceneTransition>().gameObject;
         sceneTransitionAnimation = sceneTransition.GetComponent<Animator>();
         settingsButton.onClick.AddListener(delegate
         {
             StartCoroutine(SettingsButtonListener());
         });
    }

    private IEnumerator SettingsButtonListener()
    {
       // sceneTransitionAnimation.Play("TransitionBegin");
        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene("SettingsScene");
        //sceneTransitionAnimation.Play("TransitionEnd");
    }
    }

