using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class HeroesPage : MonoBehaviour
{
    public GameObject pagePrefab;
    public GameObject pageParentPrefab;
    public GameObject skinprefab;
    public List<Sprite> characterImageList;
    void Start()
    {
        List<GameObject> tempObjectsList=new List<GameObject>();
        var charactersData = PopulateData();
        foreach (var characterData in charactersData)
        {
            var tempObject = Instantiate(pagePrefab, pageParentPrefab.transform);
            var tempObjectScript = tempObject.GetComponent<HeroesPageScript>();
            tempObjectScript.characterName.text = characterData.Value.characterName;
            tempObjectScript.characterType.text = characterData.Value.characterType;
            tempObjectScript.characterWeapon.text = characterData.Value.weaponType;
            tempObjectScript.characterLevel.text = $"lvl. {characterData.Value.characterLevel.ToString()}";
            tempObjectScript.battlePower.text = characterData.Value.battlePower.ToString();
            tempObjectScript.attackStat.text = characterData.Value.attackPower.ToString();
            tempObjectScript.specialAttackStat.text = characterData.Value.specialAttackPower.ToString();
            tempObjectScript.magicStat.text = characterData.Value.magicPower.ToString();
            tempObjectScript.hpStat.text = characterData.Value.hpPower.ToString();
            tempObjectScript.defenseStat.text = characterData.Value.defensePower.ToString();
            SetupProgressBar(tempObjectScript.limitBreakBar,characterData.Value.limitbreakcurrentvalue,characterData.Value.limitbreakmaxvalue);
            for (int i=0;i<characterData.Value.equipmentEffects.Count;i++)
            {
               var equipmentEffectInstance= Instantiate(tempObjectScript.equipmentEffects, tempObjectScript.equipmentEffectParent.transform);
               equipmentEffectInstance.GetComponent<LimitedSummonsTextReference>().textReference.text =
                   characterData.Value.equipmentEffects[i];
            }

            for (int i = 0; i < characterData.Value.starCount; i++)
            {
                tempObjectScript.stars[i].gameObject.SetActive(true);
            }

            for (int i = 0; i < characterData.Value.skillCount; i++)
            {
                tempObjectScript.skills[i].GetComponent<SkillLocked>().skillLockReference.SetActive(false);
            }

            for (int i = 0; i < characterData.Value.skinCount; i++)
            {
                var skin = Instantiate(skinprefab, tempObjectScript.skinHolderParent.transform);
                skin.transform.SetParent(tempObjectScript.skinHolderParent.transform, false);
                tempObjectScript.skins.Add(skin);
            }

            for (int i = 0; i < characterData.Value.skinUnlockedCount; i++)
            {
                var skinLock = tempObjectScript.skins[i].GetComponent<SkinComponentReferences>().skinLockReference;
                skinLock.SetActive(false);
            }

            for (int i = 0; i < characterData.Value.limitBreakCount; i++)
            {
                Debug.Log(i);
                tempObjectScript.limitBreakItems[i].GetComponent<LimitBreakIconsChildReference>().element.gameObject.SetActive(true);
                tempObjectScript.limitBreakItems[i].GetComponent<LimitBreakIconsChildReference>().lockIcon.gameObject.SetActive(false);
            }
            tempObjectsList.Add(tempObject);
            for (int i = 0; i < tempObjectsList.Count; i++)
            {
                tempObjectsList[i].gameObject.GetComponent<HeroesPageScript>().characterImage.sprite = characterImageList[i];
            }
        }
    }

    public Dictionary<string, CharacterInfo> PopulateData()
    {
        Dictionary<string, CharacterInfo> characterData = new Dictionary<string, CharacterInfo>();
        characterData.Add("1643695484",new CharacterInfo
        {
            characterName = "Lana Elenore",
            characterType = "Melee",
            weaponType = "Axe",
            starCount = 3,
            characterLevel = 19,
            limitbreakcurrentvalue = 70,
            limitbreakmaxvalue = 100,
            limitBreakCount = 2,
            skillCount = 4,
            skinCount = 4,
            skinUnlockedCount = 2,
            battlePower = 23028,
            attackPower = 5000,
            specialAttackPower = 4000,
            magicPower = 6000,
            hpPower = 2000,
            defensePower = 1000,
            equipmentEffects = new List<string>()
            {
                "10% chance of inflicting silence on hit",
                "+25% fire damage",
                "On death, heal all allies for 250 HP",
                "Negate the first 1 instance of damage",
                "5% chance to resist stun"
            }
        });
        return characterData;
    }
    public void SetupProgressBar(Slider slider,int currentValue, int maxValue)
    {
        slider.minValue = 0;
        slider.maxValue = maxValue;
        slider.value = currentValue;
    }
}

public class CharacterInfo
{
    public string characterName;
    public string characterType;
    public string weaponType;

    public int starCount;
    public int characterLevel;
    public int limitbreakcurrentvalue;
    public int limitbreakmaxvalue;
    public int limitBreakCount;
    public int skillCount;
    public int skinCount;
    public int skinUnlockedCount;
    public int battlePower;

    public int attackPower;
    public int specialAttackPower;
    public int magicPower;
    public int hpPower;
    public int defensePower;
    public List<string> equipmentEffects;
}
