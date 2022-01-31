using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SummonPageManager : MonoBehaviour
{
   public GameObject specialSummon;
   public GameObject limitedSummon;
   public GameObject regularSummon;
   public GameObject skillDisplayParent;
   public GameObject limitedSummonPeriodPrefab;
   public GameObject limitedSummonPeriodParent;
   public GameObject starDisplay;
   public List<GameObject> skills;

   public TextMeshProUGUI characterName;
   public TextMeshProUGUI aliasName;
   public TextMeshProUGUI timeRemaining;
   public TextMeshProUGUI aboutHero;

   public Image aliasIcon;
   public Image characterImage;
   public Image characterBackgroundImage;
   public List<Image> stars;
   
   
 public IEnumerator StartCountdown(long countdownValue)
   {
      var  currCountdownValue = countdownValue;
      while (currCountdownValue > 0)
      {
         timeRemaining.text = DateTimeOffset.FromUnixTimeSeconds(currCountdownValue).ToString("d'D 'h'H 'm'M 's'S'");
         yield return new WaitForSeconds(1f);
         currCountdownValue--;
      }
   }
}
