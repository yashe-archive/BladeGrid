using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Achievement
{
    public class AchievementChild : MonoBehaviour
    {
        public TextMeshProUGUI achievementTitle;
        public TextMeshProUGUI achievementDescription;
        public Image achievementBadge;
        public TextMeshProUGUI rewardValueText;
        public TextMeshProUGUI progressText;
        public GameObject checkMark;
        
        
        public void SetupProgressBar(int currentValue, int maxValue)
        {
            progressText.text = currentValue + "/" + maxValue;

            checkMark.gameObject.SetActive(currentValue == maxValue);
        }
    }
}
