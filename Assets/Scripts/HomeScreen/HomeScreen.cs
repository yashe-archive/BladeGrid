using System.Collections;
using System.Collections.Generic;
using TopBar;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class HomeScreen : MonoBehaviour
{
    [SerializeField] private GameObject pagePrefab;
    [SerializeField] private List<Sprite> characterImage;
    [SerializeField] private GameObject pageParent;
    [SerializeField] private HorizontalScrollSnap scrollView;
    private List<GameObject> tempObjects;
    public ToggleGroup pageScroller;
    public GameObject scrollIconPrefab;
    public Button quitButton;
    public  PopUpButtonManager popupButtonManagerInstance;
    public GameObject popup;
    void Start()
    {
        var topBarInstance = FindObjectOfType<TopBarManager>().gameObject;
        tempObjects = new List<GameObject>();
        var characterData = PopulateData();
        foreach (var characterdata in characterData)
        {
            var page = Instantiate(pagePrefab, pageParent.transform);
            scrollView.AddChild(page);
            var tempObject = page.GetComponent<PageManager>();
            tempObject.characterName.text = characterdata.Value.characterName;
            tempObject.aliasName.text = characterdata.Value.aliasName;
            tempObject.timeRemaining.text = characterdata.Value.timeRemaining.ToString();
            for (int i = 0; i < characterdata.Value.skillCount; i++)
            {
                tempObject.skills[i].transform.GetChild(0).gameObject.SetActive(false);
            }
            for (int i = 0; i < characterdata.Value.starCount; i++)
            {
                tempObject.stars[i].gameObject.SetActive(true);
            }
            tempObjects.Add(tempObject.gameObject);
        }

        for (int i = 0; i < tempObjects.Count; i++)
        {
            tempObjects[i].GetComponent<PageManager>().characterImage.sprite = characterImage[i];
            Instantiate(scrollIconPrefab, pageScroller.transform);
           
        }
        quitButton.onClick.AddListener(delegate
        {
            popup.SetActive(true);
            TopBarManager.TopBarManagerInstance.gameObject.SetActive(false);
        });
        popupButtonManagerInstance.noButton.onClick.AddListener(delegate
        {
            TopBarManager.TopBarManagerInstance.gameObject.SetActive(true);
            popup.SetActive(false);
        });
        popupButtonManagerInstance.yesButton.onClick.AddListener(delegate
        {
            Application.Quit(0);
            Debug.Log("Application Quitting");
        });
    }
    
    private Dictionary<string,Pages> PopulateData()
    {
        Dictionary<string, Pages> characterData = new Dictionary<string, Pages>();
        characterData.Add("100000", new Pages()
        {
            characterName = "Lana Elenore",
            aliasName = "The Witch Doctor",
            equipmentEffect = new List<string>()
            {
                "10% chance of inflicting silence on hit", "+25% fire damage",
                "On death, heal all allies for 250 HP", "Negate the first 1 instance of damage",
                "5% chance to resist stun"
            },
            aboutHero =
                "A dragon witch who accidentally transported herself to another world while trying to teleport her way to a shop. She now occupies herself with V-Tubing, drawing and playing games. Beryl can come off as shy at first but opens up when around those she loves, making her funny and a joy to be around if you get to know her. While Beryl may be a bit slow in some areas, she excels in magic and potion making. Clearly, she isn’t that great with teleportation magic. Also, she doesn’t get along well with Marianne for reasons she doesn’t usually want to discuss. Due to her neurodivergence, Beryl can sometimes be perceived as awkward to other people, but she doesn’t let that phase her too much.",
            timeRemaining = 180,
            skillCount = 2,
            starCount = 3,
            skinCount = 1,
            limitbreakCount = 1,
            battlePower = 40000,
            attackPower = 2000,
            specialAttackPower = 1000,
            magicPower = 5000,
            hpPower = 3038,
            defensePower = 2024,
            limitbreakpercentage = 75,
                

        }); characterData.Add("100001", new Pages()
        {
            characterName = "Beryl Vegha",
            aliasName = "The Witch Doctor",
            equipmentEffect = new List<string>()
            {
                "10% chance of inflicting silence on hit", "+25% fire damage",
                "On death, heal all allies for 250 HP", "Negate the first 1 instance of damage",
                "5% chance to resist stun"
            },
            aboutHero =
                "A dragon witch who accidentally transported herself to another world while trying to teleport her way to a shop. She now occupies herself with V-Tubing, drawing and playing games. Beryl can come off as shy at first but opens up when around those she loves, making her funny and a joy to be around if you get to know her. While Beryl may be a bit slow in some areas, she excels in magic and potion making. Clearly, she isn’t that great with teleportation magic. Also, she doesn’t get along well with Marianne for reasons she doesn’t usually want to discuss. Due to her neurodivergence, Beryl can sometimes be perceived as awkward to other people, but she doesn’t let that phase her too much.",
            timeRemaining = 180,
            skillCount = 4,
            starCount = 5,
            skinCount = 1,
            limitbreakCount = 1,
            battlePower = 40000,
            attackPower = 2000,
            specialAttackPower = 1000,
            magicPower = 5000,
            hpPower = 3038,
            defensePower = 2024,
            limitbreakpercentage = 75,
                

        });
        return characterData;
    }
  
}
public class Pages
{
      
        
    //Character Info
    public string characterName;
    public string aliasName;
    public List<string> equipmentEffect;
    public List<string>  limitedPeriodSummon;
    public string aboutHero;
        
    public int timeRemaining;
    public int skillCount;
    public int starCount;
    public int skinCount;
    public int limitbreakCount;
        
    public long battlePower;
    public long attackPower;
    public long specialAttackPower;
    public long magicPower;
    public long hpPower;
    public long defensePower;
        
    public float limitbreakpercentage;
        

}
