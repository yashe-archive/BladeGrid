using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace User {
    
    public class UserProfile : MonoBehaviour
    {
        public TextMeshProUGUI serverName;
        public TextMeshProUGUI serverVersion;
        public TextMeshProUGUI serverTime;
    
        public TextMeshProUGUI accountName;
        public TextMeshProUGUI accountId;
    
        public Button copyToClipBoard;
    
    
        private void Start()
        {
            //Setting default values
            serverName.text = "Odin";
            serverVersion.text = "1.0.0";
            serverTime.text = "08:00 (UTC -7)";
    
            accountName.text = "Zhang";
            accountId.text = "VIHjVibgZmhuSJrrjLO4vNTPGgk2";
            
            
            //Copy to clipboard functionality
            copyToClipBoard.onClick.AddListener(delegate
            {
                GUIUtility.systemCopyBuffer = accountId.text;
            });
        }
    }
    
}
