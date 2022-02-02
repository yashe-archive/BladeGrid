using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TopBarManager : MonoBehaviour
{
    public TextMeshProUGUI playerTag;
    public TextMeshProUGUI playerLevel;
    public TextMeshProUGUI blueShardAmount;
    public TextMeshProUGUI purpleShardAmount;
    public TextMeshProUGUI goldenShardAmount;
    public TextMeshProUGUI currencyAmount;

    public Color colortoChange;
    public Color originalColor=Color.white;
    public Slider playerProgress;
    
    public Image favoriteAvatarImage;

    public Button playButton;
    public Button homeButton;
    public Button heroesButton;
    public Button friendsButton;
    public Button shopButton;
    public Button summonButton;
    public Button mailButton;
    public Button hamburgerButton;

    public Image homeButtonIcon;
    public Image summonButtonIcon;
    public Image storeButtonIcon;
    public Image heroesButtonIcon;
    public Image friendsButtonIcon;

    public TextMeshProUGUI homeButtonText;
    public TextMeshProUGUI summonButtonText;
    public TextMeshProUGUI storeButtonText;
    public TextMeshProUGUI heroesButtonText;
    public TextMeshProUGUI friendsButtonText;
    
}
