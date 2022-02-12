using System;
using System.Collections;
using System.Collections.Generic;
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
    public Button backButton;
    public PopUpButtonManager popUpButtonManagerInstance;
    public GameObject popup;
    public List<HealthBarScript> characterInfoList;
    private void Start()
    {
        //var sceneTransitionAnimation = sceneTransitionInstance.gameObject.GetComponent<Animator>();
        //  var topBarInstance = FindObjectOfType<TopBarManager>().gameObject;
        Time.timeScale = 1f;
        TurnManagerEvents.Instance.GameEnded += InstanceOnGameEnded;
        TurnManagerEvents.Instance.TurnSwitched += InstanceOnTurnSwitched;
        TurnManagerEvents.Instance.CharacterDamaged += InstanceOnCharacterDamaged;
        backButton.onClick.AddListener(delegate
        {
            Time.timeScale = 0f;
            popup.SetActive(true);
        });
        popUpButtonManagerInstance.yesButton.onClick.AddListener(delegate
        {
            StartCoroutine(YesButtonListener());
        });
        popUpButtonManagerInstance.noButton.onClick.AddListener(delegate
        {
            StartCoroutine(NoButtonListener());
        });
    }

    private void InstanceOnCharacterDamaged(object sender, CharacterHealthArgs e)
    {
        if (GameTurnView.Instance.CurrentTurn == TurnType.Enemy)
        {
            var gb = characterInfoList.Find(a => a.healthBarIndex == e.index);
            if (gb != null)
            {
                gb.healthDisplay.value = e.hpPercentage;
            }
        }
    }

    private IEnumerator YesButtonListener()
    {
        //  sceneTransitionAnimation.Play("TransitionBegin");
        // yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene("HomeScreen");
        yield break;
    }

    private IEnumerator NoButtonListener()
    {
        Time.timeScale = 1f;
        popup.SetActive(false);
        yield break;
    }
    private void InstanceOnTurnSwitched(object sender, GameStringArgs e)
    {
        turnText.text = $"Round: {e.counter}";
    }

    private void InstanceOnGameEnded(object sender, GameStringArgs e)
    {
        gameOverText.gameObject.SetActive(true);
        resultPopupPrefab.SetActive(true);
        gameOverText.text =   $"{e.StringValue} Wins in Round: {e.counter}";
    }
}
