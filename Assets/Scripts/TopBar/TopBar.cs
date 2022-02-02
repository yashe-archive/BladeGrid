using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TopBar : MonoBehaviour
{
    [SerializeField] private GameObject topBar;
    private Image mailButtonIcon;
    private Image achievementButtonImage;
    public List<Image> buttonIcons;
    public List<TextMeshProUGUI> buttonTexts;
    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
      var playerData = PopulateData();
      var topBarInstance = topBar.GetComponent<TopBarManager>();
      mailButtonIcon = topBarInstance.mailButton.GetComponent<Image>();
      achievementButtonImage = topBarInstance.hamburgerButton.GetComponent<Image>();
      FillList(buttonIcons,buttonTexts,topBarInstance);
      foreach (var playerdata in playerData)
      {
          //Adding Player Data
          topBarInstance.playerTag.text = playerdata.Value.PlayerName;
          topBarInstance.playerLevel.text = $"Lvl. {playerdata.Value.playerLevel.ToString()}";
          //Adding currencies owned by player
          topBarInstance.currencyAmount.text = playerdata.Value.coinsOwned.ToString();
          topBarInstance.goldenShardAmount.text = playerdata.Value.goldenShardsOwned.ToString();
          topBarInstance.blueShardAmount.text = playerdata.Value.blueShardsOwned.ToString();
          topBarInstance.purpleShardAmount.text = playerdata.Value.purpleShardsOwned.ToString();
          
          //Adding value to the progress bar
          
          SetupProgressBar(topBarInstance.playerProgress,playerdata.Value.playerLevelProgress,playerdata.Value.playerMaxLevelProgress);
          
          //Adding Listeners to buttons
          
          topBarInstance.heroesButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("HeroesPage");
              ResetColor(topBarInstance.heroesButtonIcon,topBarInstance.heroesButtonText,topBarInstance);
              ColorChange(topBarInstance.heroesButtonIcon,topBarInstance.heroesButtonText,topBarInstance);
          });
          topBarInstance.summonButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("SummonPage");
              ResetColor(topBarInstance.summonButtonIcon,topBarInstance.summonButtonText,topBarInstance);
              ColorChange(topBarInstance.summonButtonIcon,topBarInstance.summonButtonText,topBarInstance);
          });
          topBarInstance.shopButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("ShopScreen");
              ResetColor(topBarInstance.storeButtonIcon,topBarInstance.storeButtonText,topBarInstance);
              ColorChange(topBarInstance.storeButtonIcon,topBarInstance.storeButtonText,topBarInstance);
          });
          topBarInstance.homeButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("HomeScreen");
              ResetColor(topBarInstance.homeButtonIcon,topBarInstance.homeButtonText,topBarInstance);
              ColorChange(topBarInstance.homeButtonIcon,topBarInstance.homeButtonText,topBarInstance);
          });
          topBarInstance.friendsButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("FriendsScene");
              ResetColor(topBarInstance.friendsButtonIcon,topBarInstance.friendsButtonText,topBarInstance);
              ColorChange(topBarInstance.friendsButtonIcon,topBarInstance.friendsButtonText,topBarInstance);
          });
          topBarInstance.mailButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("MailPage");
              ColorChange(mailButtonIcon,null,topBarInstance);
          });
          topBarInstance.hamburgerButton.onClick.AddListener(delegate
          {
              SceneManager.LoadScene("AchievementScreen");
              ColorChange(achievementButtonImage,null,topBarInstance);
          });
      }
    }

    private void FillList(List<Image> buttonIcons, List<TextMeshProUGUI> buttonTexts,TopBarManager topbarInstance)
    {
        //Populating Icons List
        buttonIcons.Add(topbarInstance.homeButtonIcon);
        buttonIcons.Add(topbarInstance.storeButtonIcon);
        buttonIcons.Add(topbarInstance.heroesButtonIcon);
        buttonIcons.Add(topbarInstance.summonButtonIcon);
        buttonIcons.Add(topbarInstance.friendsButtonIcon);
        
        //Populating Text List
        buttonTexts.Add(topbarInstance.homeButtonText);
        buttonTexts.Add(topbarInstance.storeButtonText);
        buttonTexts.Add(topbarInstance.heroesButtonText);
        buttonTexts.Add(topbarInstance.summonButtonText);
        buttonTexts.Add(topbarInstance.friendsButtonText);
    }
    
    
    //Data Structure to load player data from
    private Dictionary<string,PlayerInfo> PopulateData()
    {
        Dictionary<string, PlayerInfo> playerData = new Dictionary<string, PlayerInfo>();
        playerData.Add("10001",new PlayerInfo()
        {
            PlayerId = 1001,
            PlayerName = "ZhangTsun",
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
   //Color Changing Function
   private void ColorChange(Image icon, TextMeshProUGUI text,TopBarManager topBarInstance)
   {

       icon.color = topBarInstance.colortoChange;
       if (text != null)
       {
           text.color = topBarInstance.colortoChange;
       }
      
   }
   
   //Resetting color function
   private void ResetColor(Graphic iconParameter, Graphic text,TopBarManager topBarInstance)
   {
       foreach (var icon in buttonIcons)
       {
           if (iconParameter.name != icon.name)
           {
               Debug.Log(true);
               iconParameter.color = topBarInstance.originalColor;
           }
       }

       foreach (var buttonText in buttonTexts)
       {
           if (text.name != buttonText.name)
           {
               text.color = topBarInstance.originalColor;
           }
       }
   }
}

//Structure class for the data.
public class PlayerInfo
{
    public long PlayerId;
        
    public string PlayerName;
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
