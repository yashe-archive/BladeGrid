using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace User {
    
    public class UserProfile : MonoBehaviour
    {
        [Header("Top Bar")]
        public Image accountProfilePictureTopBar;
        public TextMeshProUGUI accountNameTopBar;
        public Slider accountLevelSliderTopBar;
        public TextMeshProUGUI accountLevelNumberTopBar;
        
        
        [Header("Settings Menu")]
        public Image accountProfilePicture;
        public TextMeshProUGUI serverName;
        public TextMeshProUGUI serverVersion;
        public TextMeshProUGUI serverTime;
    
        public TextMeshProUGUI accountName;
        public TextMeshProUGUI accountId;
        public Button copyToClipBoard;
    
    
        private void Start()
        {
            Debug.LogError(SceneManager.GetActiveScene().name);
            if (SceneManager.GetActiveScene().name == "SettingsScene")
            {
                SetupSettingsScreen();
            }
        }

        private void SetupSettingsScreen()
        {
            //Setting default values
            serverName.text = "Odin";
            serverVersion.text = "1.0.0";
            serverTime.text = "08:00 (UTC -7)";
    
            accountName.text = "Zhang";
            accountId.text = "VIHjVibgZmhuSJrrjLO4vNTPGgk2";
           // accountProfilePicture = "Assign Some Picture";
            
            //Copy to clipboard functionality
            copyToClipBoard.onClick.AddListener(delegate
            {
                GUIUtility.systemCopyBuffer = accountId.text;
            });
        }
    }
    
}
