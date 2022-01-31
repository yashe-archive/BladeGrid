using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PageManager: MonoBehaviour
{
    public Image characterImage;
    public TextMeshProUGUI characterName;
    
    public TextMeshProUGUI aliasName;
    public Image aliasIcon;
    
    public TextMeshProUGUI timeRemaining;
    
    public GameObject skillDisplayParent;
    public List<GameObject> skills;

    public GameObject limitedSummonHeader;
    public GameObject starDisplayParent;
    public List<Image> stars;

}
