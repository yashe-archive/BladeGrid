using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TopBar : MonoBehaviour
{
    [SerializeField] private GameObject topBar;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
      var playerData = PopulateData();
      
      var topBarInstance = topBar.GetComponent<TopBarManager>();
      foreach (var playerdata in playerData)
      {
          //Adding Player Data
          topBarInstance.playerTag.text = playerdata.Value.playerName;
          topBarInstance.playerLevel.text = $"Lvl. {playerdata.Value.playerLevel.ToString()}";
          //Adding currencies owned by player
          topBarInstance.currencyAmount.text = playerdata.Value.coinsOwned.ToString();
          topBarInstance.goldenShardAmount.text = playerdata.Value.goldenShardsOwned.ToString();
          topBarInstance.blueShardAmount.text = playerdata.Value.blueShardsOwned.ToString();
          topBarInstance.purpleShardAmount.text = playerdata.Value.purpleShardsOwned.ToString();
          
          //Adding value to the progess bar
          
          SetupProgressBar(topBarInstance.playerProgress,playerdata.Value.playerLevelProgress,playerdata.Value.playerMaxLevelProgress);
          
          //Adding Listeners to buttons
          
          topBarInstance.heroesButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("HeroesPage");
          });
          topBarInstance.summonButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("SummonPage");
          });
          topBarInstance.shopButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("ShopScreen");
          });
          topBarInstance.homeButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("HomeScreen");
          });
          topBarInstance.mailButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("MailPage");
          });
          topBarInstance.hamburgerButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("AchievementScreen");
          });
      }
    }

    //Data Structure to load player data from
    private Dictionary<string,PlayerInfo> PopulateData()
    {
        Dictionary<string, PlayerInfo> playerData = new Dictionary<string, PlayerInfo>();
        playerData.Add("10001",new PlayerInfo()
        {
            playerId = 1001,
            playerName = "ZhangTsun",
            playerFavoriteCharacter = "Lana Elenore",
            playerLevel = 18,
            playerLevelProgress = 25,
            playerMaxLevelProgress = 100,
            charactersOwned = 5,
            coinsOwned = 50000,
            blueShardsOwned = 5000,
            goldenShardsOwned = 500,
            purpleShardsOwned = 10000,
            ownedHeroes = new List<string>(){"100000,100001"}
        });
        return playerData;
    }
   private void SetupProgressBar(Slider slider,int currentvalue,int maxValue)
   {
       slider.maxValue = maxValue;
       slider.minValue = 0;
       slider.value = currentvalue;
   }
}
//Structure class for the data.
public class PlayerInfo
{
    public long playerId;
        
    public string playerName;
    public string playerFavoriteCharacter;
        
    public int playerLevel;
    public int playerLevelProgress;
    public int playerMaxLevelProgress;
        
    public int charactersOwned;

    public long coinsOwned;
    public long blueShardsOwned;
    public long goldenShardsOwned;
    public long purpleShardsOwned;
    public List<string> ownedHeroes;
}
