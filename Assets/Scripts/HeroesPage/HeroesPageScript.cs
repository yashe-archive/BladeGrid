using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroesPageScript : MonoBehaviour
{
    // Start is called before the first frame update
    public TextMeshProUGUI characterName;
    public TextMeshProUGUI characterLevel;
    public TextMeshProUGUI characterType;
    public TextMeshProUGUI characterWeapon;
    public TextMeshProUGUI battlePower;
    public TextMeshProUGUI attackStat;
    public TextMeshProUGUI specialAttackStat;
    public TextMeshProUGUI magicStat;
    public TextMeshProUGUI hpStat;
    public TextMeshProUGUI defenseStat;

    public List<Image> stars;
    public Slider limitBreakBar;

    public Image characterImage;
    
    public List<GameObject> limitBreakItems;
    public List<GameObject> skills;
    public List<GameObject> skins=new List<GameObject>();
    public GameObject weaponParent;
    public List<GameObject> artifactParents;

    public GameObject skinHolderParent;
    public ScrollRect skinDisplayHeader;
    public GameObject skillParent;
    public GameObject equipmentEffectParent;
    public GameObject equipmentEffects;
}
