using System.Collections;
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

        [Header("Scene Transition Reference")] 
        private GameObject _sceneTransitionReference;
        private Animator _sceneTransitionAnimator;

        [Header("Button Manager")]
        public Button copyToClipBoard;
        public Button logOutButton;
    
    
        private void Start()
        {
          //  _sceneTransitionReference = FindObjectOfType<SceneTransition.SceneTransition>().gameObject;
         //   _sceneTransitionAnimator = _sceneTransitionReference.GetComponent<Animator>();
            Debug.LogError(SceneManager.GetActiveScene().name);
            if (SceneManager.GetActiveScene().name == "SettingsScene")
            {
                SetupSettingsScreen();
            }
            logOutButton.onClick.AddListener(delegate
            {
                StartCoroutine(LogOutButtonListener());
            });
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

        private IEnumerator LogOutButtonListener()
        {
            //_sceneTransitionAnimator.Play("TransitionBegin");
          //  yield return new WaitForSeconds(0.2f);
            SceneManager.LoadScene("Login Scene");
            //yield return new WaitForSeconds(2f);
          //  _sceneTransitionAnimator.Play("TransitionEnd");
          yield break;
        }
    }
    
}
