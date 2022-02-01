using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class SummonPage : MonoBehaviour
{
    [SerializeField] private List<Sprite> characterImage;
    [SerializeField] private GameObject pageParent;
    [SerializeField] private GameObject pagePrefab;
    [SerializeField] private HorizontalScrollSnap scrollView;
    [SerializeField] private GameObject limitedSummonPrefab;
    [SerializeField] private GameObject limitedSummonParent; 
    private List<GameObject> tempObjects;
    public GameObject scrollIconPrefab;
    public ToggleGroup pageScrollBar;
    void Start()
    {
        tempObjects = new List<GameObject>();
        var characterData = PopulateData();
        foreach (var characterdata in characterData)
        {
            var page = Instantiate(pagePrefab, pageParent.transform);
            scrollView.AddChild(page);
            var tempObject = page.GetComponent<SummonPageManager>();
            tempObject.characterName.text = characterdata.Value.characterName;
            tempObject.aliasName.text = characterdata.Value.aliasName;
            tempObject.timeRemaining.text = characterdata.Value.timeRemaining.ToString();
            for (int i = 0; i < characterdata.Value.skillCount; i++)
            {
                tempObject.skills[i].transform.GetChild(0).gameObject.SetActive(false);
            }
            Debug.Log(characterdata.Value.limitedPeriodSummon.Count);
            for (int i = 0; i <characterdata.Value.limitedPeriodSummon.Count; i++)
            {  var limitedSummonText=Instantiate(limitedSummonPrefab,limitedSummonParent.transform);
                limitedSummonText.GetComponent<LimitedSummonsTextReference>().textReference.text =
                    characterdata.Value.limitedPeriodSummon[i];
            }
            for (int i = 0; i < characterdata.Value.starCount; i++)
            {
                tempObject.stars[i].gameObject.SetActive(true);
            }
            StartCoroutine(tempObject.StartCountdown(characterdata.Value.timeRemaining));
            tempObject.aboutHero.text = characterdata.Value.aboutHero;
            tempObjects.Add(tempObject.gameObject);
            for (int i = 0; i < tempObjects.Count; i++)
            {
                tempObjects[i].GetComponent<SummonPageManager>().characterImage.sprite = characterImage[i];
                Instantiate(scrollIconPrefab, pageScrollBar.transform);
            }
            
            
        }
        
    }

    private Dictionary<string,Summonpage> PopulateData()
    {
        Dictionary<string, Summonpage> characterData = new Dictionary<string, Summonpage>();
        characterData.Add("100000", new Summonpage()
        {
            characterName = "Lana Elenore",
            aliasName = "The Witch Doctor",
           limitedPeriodSummon = new List<string>()
           {
               "This hero is only available in limited summons.",
               "After the event, this hero will not be added to the hero summoning."
           },
            aboutHero =
                "A dragon witch who accidentally transported herself to another world while trying to teleport her way to a shop. She now occupies herself with V-Tubing, drawing and playing games. Beryl can come off as shy at first but opens up when around those she loves, making her funny and a joy to be around if you get to know her. While Beryl may be a bit slow in some areas, she excels in magic and potion making. Clearly, she isn’t that great with teleportation magic. Also, she doesn’t get along well with Marianne for reasons she doesn’t usually want to discuss. Due to her neurodivergence, Beryl can sometimes be perceived as awkward to other people, but she doesn’t let that phase her too much.",
            timeRemaining = 1644850884,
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
                

        }); characterData.Add("100001", new Summonpage()
        {
            characterName = "Beryl Vegha",
            aliasName = "The Witch Doctor",
            limitedPeriodSummon = new List<string>()
            {
                "This hero is only available in limited summons.",
                "After the event, this hero will not be added to the hero summoning."
            },
            aboutHero =
                "A dragon witch who accidentally transported herself to another world while trying to teleport her way to a shop. She now occupies herself with V-Tubing, drawing and playing games. Beryl can come off as shy at first but opens up when around those she loves, making her funny and a joy to be around if you get to know her. While Beryl may be a bit slow in some areas, she excels in magic and potion making. Clearly, she isn’t that great with teleportation magic. Also, she doesn’t get along well with Marianne for reasons she doesn’t usually want to discuss. Due to her neurodivergence, Beryl can sometimes be perceived as awkward to other people, but she doesn’t let that phase her too much.",
            timeRemaining = 1644850884,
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
public class Summonpage
{
      
        
    //Character Info
    public string characterName;
    public string aliasName;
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

