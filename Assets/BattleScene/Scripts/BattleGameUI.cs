using BattleScene.Scripts;
using TMPro;
using UnityEngine;

public class BattleGameUI : MonoBehaviour
{
    public TMP_Text gameOverText;
    public TMP_Text turnText;
    public GameObject resultPopupPrefab;
    private int _counter;
    
    private void Start()
    {
        TurnManager.Instance.GameEnded += InstanceOnGameEnded;
        TurnManager.Instance.TurnSwitched += InstanceOnTurnSwitched;
    }

    private void InstanceOnTurnSwitched(object sender, GameStringArgs e)
    {
        
        turnText.text = $"Round: {e.Counter}";
    }

    private void InstanceOnGameEnded(object sender, GameStringArgs e)
    {
        gameOverText.gameObject.SetActive(true);
        resultPopupPrefab.SetActive(true);
        gameOverText.text =   $"{e.StringValue} Wins in Round: {e.Counter}";
    }
}
