using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TopBar
{
    public class TopBarManager : MonoBehaviour
    {
        [SerializeField] private GameObject topBar;
        private Image _mailButtonIcon;
        private Image _achievementButtonImage;
        public List<Image> buttonIcons;
        public List<TextMeshProUGUI> buttonTexts;
        public Canvas sceneTransitionPrefab;
        public Animator animatorController;
        public static TopBarManager TopBarManagerInstance;
        private void Awake()
        {
            var topBarInstances = FindObjectsOfType<TopBarManager>();
            foreach (var topBarInstance in topBarInstances)
            {
                if (topBarInstance != this)
                {
                    Destroy(topBarInstance.gameObject);
                }
                else
                {
                    TopBarManagerInstance = this;
                }
            }
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            var playerData = PopulateData();
            var topBarVariables = topBar.GetComponent<TopBarVariables>(); 
            animatorController = sceneTransitionPrefab.GetComponent<Animator>();
            FillList(topBarVariables);
            _mailButtonIcon = topBarVariables.mailButton.GetComponent<Image>();
            _achievementButtonImage = topBarVariables.hamburgerButton.GetComponent<Image>();

            foreach (var keyValuePair in playerData)
            {
                //Adding Player Data
                topBarVariables.playerTag.text = keyValuePair.Value.PlayerName;
                topBarVariables.playerLevel.text = $"Lvl. {keyValuePair.Value.PlayerLevel.ToString()}";
                //Adding currencies owned by player
                topBarVariables.currencyAmount.text = keyValuePair.Value.CoinsOwned.ToString();
                topBarVariables.goldenShardAmount.text = keyValuePair.Value.GoldenShardsOwned.ToString();
                topBarVariables.blueShardAmount.text = keyValuePair.Value.BlueShardsOwned.ToString();
                topBarVariables.purpleShardAmount.text = keyValuePair.Value.PurpleShardsOwned.ToString();

                //Adding value to the progress bar

                SetupProgressBar(topBarVariables.playerProgress, keyValuePair.Value.PlayerLevelProgress,
                    keyValuePair.Value.PlayerMaxLevelProgress);
            }
            //Adding Listeners to buttons
            topBarVariables.playButton.onClick.AddListener(delegate
            {
                StartCoroutine(PageLoader("BattleScene"));
            });
            topBarVariables.heroesButton.onClick.AddListener(delegate
                {
                    StartCoroutine(PageLoader("HeroesPage"));
                    ResetColor(topBarVariables);
                    ColorChange(topBarVariables.heroesButtonIcon,topBarVariables.heroesButtonText,topBarVariables);
                });
                topBarVariables.summonButton.onClick.AddListener(delegate
                {
                    StartCoroutine(PageLoader("SummonPage"));
                    ResetColor(topBarVariables);
                    ColorChange(topBarVariables.summonButtonIcon,topBarVariables.summonButtonText,topBarVariables);
                });
                topBarVariables.shopButton.onClick.AddListener(delegate
                {
                    StartCoroutine(PageLoader("ShopScreen"));
                    ResetColor(topBarVariables);
                    ColorChange(topBarVariables.storeButtonIcon,topBarVariables.storeButtonText,topBarVariables);
                });
                topBarVariables.homeButton.onClick.AddListener(delegate
                {
                    StartCoroutine(PageLoader("HomeScreen"));
                    ResetColor(topBarVariables);
                    ColorChange(topBarVariables.homeButtonIcon,topBarVariables.homeButtonText,topBarVariables);
                });
                topBarVariables.friendsButton.onClick.AddListener(delegate
                {
                    StartCoroutine(PageLoader("FriendsScene"));
                    ResetColor(topBarVariables);
                    ColorChange(topBarVariables.friendsButtonIcon,topBarVariables.friendsButtonText,topBarVariables);
                });
                topBarVariables.mailButton.onClick.AddListener(delegate
                {
                    StartCoroutine(PageLoader("MailPage"));
                    ResetColor(topBarVariables);
                    ColorChange(_mailButtonIcon,null,topBarVariables);
                });
                topBarVariables.hamburgerButton.onClick.AddListener(delegate
                {
                    StartCoroutine(PageLoader("AchievementScreen"));
                    ResetColor(topBarVariables);
                    ColorChange(_achievementButtonImage,null,topBarVariables);
                });
                topBarVariables.userProfileButton.onClick.AddListener(delegate
                {
                    ResetColor(topBarVariables);
                    StartCoroutine(PageLoader("SettingsScene"));
                });
            }

        private IEnumerator PageLoader(string pageName)
        {
           
            //animatorController.Play("CrossFadeBegin");
          //  animatorController.Play("TransitionBegin");
          SceneManager.LoadScene(pageName);
          //animatorController.Play("CrossFadeEnd");
          //  animatorController.Play("TransitionEnd");
            if (pageName == "BattleScene")
            {
               gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
            }
            yield break;
        }


        private void FillList(TopBarVariables topBarVariables)
        {
            //Populating Icons List
            buttonIcons.Add(topBarVariables.homeButtonIcon);
            buttonIcons.Add(topBarVariables.storeButtonIcon);
            buttonIcons.Add(topBarVariables.heroesButtonIcon);
            buttonIcons.Add(topBarVariables.summonButtonIcon);
            buttonIcons.Add(topBarVariables.friendsButtonIcon);
            
        
            //Populating Text List
            buttonTexts.Add(topBarVariables.homeButtonText);
            buttonTexts.Add(topBarVariables.storeButtonText);
            buttonTexts.Add(topBarVariables.heroesButtonText);
            buttonTexts.Add(topBarVariables.summonButtonText);
            buttonTexts.Add(topBarVariables.friendsButtonText);
        }
    
    
        //Data Structure to load player data from
        private static Dictionary<string,PlayerInfo> PopulateData()
        {
            var playerData = new Dictionary<string, PlayerInfo>
            {
                {
                    "10001", new PlayerInfo()
                    {
                        PlayerId = 1001,
                        PlayerName = "ZhangTsun",
                        PlayerFavoriteCharacter = "Lana Elenore",
                        PlayerLevel = 18,
                        PlayerLevelProgress = 25,
                        PlayerMaxLevelProgress = 100,
                        CharactersOwned = 5,
                        CoinsOwned = 50000,
                        BlueShardsOwned = 5000,
                        GoldenShardsOwned = 500,
                        PurpleShardsOwned = 10000,
                        OwnedHeroes = new List<string>() { "100000,100001" }
                    }
                }
            };
            return playerData;
        }
        private static void SetupProgressBar(Slider slider,int currentValue,int maxValue)
        {
            slider.maxValue = maxValue;
            slider.minValue = 0;
            slider.value = currentValue;
        }
        //Color Changing Function
        private static void ColorChange(Graphic icon, Graphic text,TopBarVariables topBarVariables)
        {
            icon.color = topBarVariables.colorToChange;
            if (text != null)
            {
                text.color = topBarVariables.colorToChange;
            }
        }
   
        //Resetting color function
        private void ResetColor(TopBarVariables topBarVariables)
        {
            foreach (var icon in buttonIcons)
            {
                icon.color = topBarVariables.originalColor;
            }
            _mailButtonIcon.color = topBarVariables.originalColor;
            _achievementButtonImage.color = topBarVariables.originalColor;

            foreach (var buttonText in buttonTexts)
            {
                buttonText.color = topBarVariables.originalColor;
            }
        }
    }

//Structure class for the data.
    public class PlayerInfo
    {
        public long PlayerId;
        public string PlayerName;
        public string PlayerFavoriteCharacter;
        public int PlayerLevel;
        public int PlayerLevelProgress;
        public int PlayerMaxLevelProgress;
        public int CharactersOwned;

        public long CoinsOwned;
        public long BlueShardsOwned;
        public long GoldenShardsOwned;
        public long PurpleShardsOwned;
        public List<string> OwnedHeroes;
    }
}