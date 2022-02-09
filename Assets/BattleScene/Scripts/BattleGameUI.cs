using System.Data;
using BattleScene.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleGameUI : MonoBehaviour
{
    public TMP_Text gameOverText;
    public TMP_Text turnText;
    public GameObject resultPopupPrefab;
    private int _roundCounter;
    public Button backButton;
    public PopUpButtonManager popUpButtonManagerInstance;
    public GameObject popup;
    private void Start()
    {
        TurnManager.Instance.GameEnded += InstanceOnGameEnded;
        TurnManager.Instance.TurnSwitched += InstanceOnTurnSwitched;
        backButton.onClick.AddListener(delegate
        {
            Time.timeScale = 0f;
            popup.SetActive(true);
        });
        popUpButtonManagerInstance.yesButton.onClick.AddListener(delegate
        {
            SceneManager.LoadScene("HomeScreen");
        });
        popUpButtonManagerInstance.noButton.onClick.AddListener(delegate
        {
            popup.SetActive(false);
            Time.timeScale = 1f;
        });
    }

    private void InstanceOnTurnSwitched(object sender, GameStringArgs e)
    {
        
        turnText.text = $"Round: {e.counter}";
    }

    private void InstanceOnGameEnded(object sender, GameStringArgs e)
    {
        gameOverText.gameObject.SetActive(true);
        resultPopupPrefab.SetActive(true);
        gameOverText.text =   $"{e.stringValue} Wins in Round: {e.counter}";
    }
}
