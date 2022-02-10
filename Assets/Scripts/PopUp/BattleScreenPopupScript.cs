using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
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
            SceneManager.LoadScene("HomeScreen");
        });
        noButton.onClick.AddListener(delegate
        {
            Time.timeScale = 1f;
            gameObject.SetActive(false);
        });
    }
}
