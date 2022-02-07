using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Login {

    public class LoginScreen : MonoBehaviour
    {
        public TMP_Dropdown serverDropdown;
        private Dictionary<string, string> _availableServerLocationsList;
        public Button connect;
        public TextMeshProUGUI text;
        public Canvas sceneTransitionPrefab;
        public Button quitButton;

        // Start is called before the first frame update
        private void Start()
        {
            SetupLoginScreen();
        }

        private void SetupLoginScreen()
        {
            _availableServerLocationsList = new Dictionary<string, string>();
            PopulateAvailableServers(_availableServerLocationsList);
            serverDropdown.options.Clear();

            foreach (var option in _availableServerLocationsList)
            {
                serverDropdown.options.Add(new TMP_Dropdown.OptionData(option.Key));
            }

            serverDropdown.value = 0;
            serverDropdown.RefreshShownValue();

            //Connect button user click
            connect.onClick.RemoveAllListeners();
            connect.onClick.AddListener(AttemptToConnectToServer);
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitButtonListener);
        }

        private void AttemptToConnectToServer()
        {
            //Server Connection Code
            var serverName = serverDropdown.options[serverDropdown.value].text;
            var serverId = _availableServerLocationsList[serverName];
            text.text = "Connecting you to " + serverName + " " + serverId;
            //Move to next Screen
            StartCoroutine(SceneSwitch());
        }

        public void QuitButtonListener()
        {
            Debug.Log("Quitting Application");
            Application.Quit(0);
        }

        private void PopulateAvailableServers(IDictionary<string, string> serverLocationsList)
        {
            //API call to get the list and add it to the list
            //Demo Server 1 Pacific
            var server1 = new ServerLocations
            {
                ServerDisplayName = "Pacific",
                ServerIdentifier = "Server#84_745"
            };
            //Demo Server 2 Atlantic
            var server2 = new ServerLocations
            {
                ServerDisplayName = "Atlantic",
                ServerIdentifier = "Server#69_420"
            };

            //Demo Server 3 Nordic
            var server3 = new ServerLocations
            {
                ServerDisplayName = "Nordic",
                ServerIdentifier = "Server#34_239"
            };
            serverLocationsList.Add(server1.ServerDisplayName, server1.ServerIdentifier);
            serverLocationsList.Add(server2.ServerDisplayName, server2.ServerIdentifier);
            serverLocationsList.Add(server3.ServerDisplayName, server3.ServerIdentifier);
        }
        private IEnumerator SceneSwitch()
        {
            var animatorController = sceneTransitionPrefab.GetComponent<Animator>();
            yield return new WaitForSeconds(2f);
            //animatorController.Play("CrossFadeBegin);
            animatorController.Play("TransitionBegin");
            yield return new WaitForSeconds(2f);
            //animatorController.Play("CrossFadeEnd");
            SceneManager.LoadScene("HomeScreen");
        }
        
    }

    public class ServerLocations
    {
        public string ServerIdentifier;
        public string ServerDisplayName;
        // All other Relevant server details 
    }
    
}
