using BattleScene.Scripts;
using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    public GameObject Text;
    public Text turnText;

    private void Start()
    {
        TurnManagerEvents.Instance.GameEnded += InstanceOnGameEnded;
        TurnManagerEvents.Instance.TurnSwitched += InstanceOnTurnSwitched;
    }

    private void InstanceOnTurnSwitched(object sender, GameStringArgs e)
    {
        turnText.text = e.StringValue + "'s Turn";
    }

    private void InstanceOnGameEnded(object sender, GameStringArgs e)
    {
        Text.SetActive(true);
        Text.GetComponent<Text>().text += "\n" + e.StringValue + " Wins";
    }
}
