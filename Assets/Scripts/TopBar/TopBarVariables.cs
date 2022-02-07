using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopBar
{
    public class TopBarVariables : MonoBehaviour
    {
        public TextMeshProUGUI playerTag;
        public TextMeshProUGUI playerLevel;
        public TextMeshProUGUI blueShardAmount;
        public TextMeshProUGUI purpleShardAmount;
        public TextMeshProUGUI goldenShardAmount;
        public TextMeshProUGUI currencyAmount;

        public Color colorToChange;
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
        public Button userProfileButton;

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
}
