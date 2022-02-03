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
        yesButton.onClick.AddListener(delegate
        {
            SceneManager.LoadScene("HomeScreen");
        });
        noButton.onClick.AddListener(delegate
        {
            SceneManager.LoadScene("HomeScreen");
        });
    }
}
