using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Achievement
{
   public class AchievementParent : MonoBehaviour
   {
      public TextMeshProUGUI achievementTitle;
      public TextMeshProUGUI achievementProgressText;
      public int totalProgress;
      public int userProgress;
      public Slider achievementProgressSlider;

      private void Start()
      {
         achievementProgressSlider.onValueChanged.AddListener(UpdateProgressText);
      }

      private void UpdateProgressText(float value)
      {
         achievementProgressText.text = Mathf.RoundToInt(value * 100) + "%";
      }
      
      public void SetupProgressBar(int currentValue, int maxValue)
      {
         achievementProgressSlider.minValue = 0;
         achievementProgressSlider.maxValue = maxValue;
         achievementProgressSlider.value = currentValue;

         var progress = (float)currentValue / maxValue * 100;
         achievementProgressText.text = progress + "%";
      }
   }
}
