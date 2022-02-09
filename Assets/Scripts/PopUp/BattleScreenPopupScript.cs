using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class BattleScreenPopupScript : MonoBehaviour
{
    public Button yesButton;
    public Button noButton;
    void Start()
    {
        yesButton.onClick.AddListener(delegate
        {
            Application.Quit(0);
            Debug.Log("Application Quitting");
        });
        noButton.onClick.AddListener(delegate
        {
            gameObject.SetActive(false);
        });
    }
}
