using BattleScene.Scripts;
using TMPro;
using UnityEngine;

public class BattleGameUI : MonoBehaviour
{
    public TMP_Text gameOverText;
    public TMP_Text turnText;
    private int _counter;
    
    private void Start()
    {
        TurnManager.Instance.GameEnded += InstanceOnGameEnded;
        TurnManager.Instance.TurnSwitched += InstanceOnTurnSwitched;
    }

    private void InstanceOnTurnSwitched(object sender, GameStringArgs e)
    {
        _counter++;
        turnText.text = e.StringValue + "'s Turn " + _counter;
    }

    private void InstanceOnGameEnded(object sender, GameStringArgs e)
    {
        gameOverText.gameObject.SetActive(true);
        gameOverText.text += "\n" + e.StringValue + " Wins";
    }
}
