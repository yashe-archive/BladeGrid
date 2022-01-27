using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Achievement
{
    public class AchievementScreen : MonoBehaviour
    {
        public GameObject achievementPrefab;
        public GameObject achievementMiniPrefab;
        public GameObject achievementScrollContent;
        public GameObject achievementMiniScrollContent;
        
        public List<Sprite> demoBadges; 

        private void Start()
        {
            SetupAchievements();
        }

        private void SetupAchievements()
        {
            //Fetch Emails for Server and Parse
            var achievements = AchievementJson();
            
            var achievementList = new List<GameObject>();
            
            foreach (var achievement in achievements)
            {
                var tempObj = Instantiate(achievementPrefab, achievementScrollContent.transform);
                var achievementParent = tempObj.GetComponent<AchievementParent>();
                achievementParent.achievementTitle.text = achievement.Value.AchievementTitle;
                achievementParent.userProgress = achievement.Value.UserProgress;
                achievementParent.totalProgress = achievement.Value.TotalProgress;

                achievementParent.SetupProgressBar(achievementParent.userProgress, achievementParent.totalProgress);
                
                tempObj.GetComponent<Button>().onClick.AddListener(delegate
                {
                    foreach (Transform child in achievementMiniScrollContent.transform )
                    {
                        Destroy(child.gameObject);
                    }

                    var tempList = new List<AchievementChild>();
                    foreach (var miniAchievement in achievement.Value.AchievementChildren)
                    {
                         var miniTempObj = Instantiate(achievementMiniPrefab, achievementMiniScrollContent.transform);
                         var achievementChild = miniTempObj.GetComponent<AchievementChild>();
                         achievementChild.achievementTitle.text = miniAchievement.Value.AchievementTitle;
                         achievementChild.achievementDescription.text = miniAchievement.Value.AchievementDescription;
                         achievementChild.rewardValueText.text = "x" + miniAchievement.Value.RewardValue;
                         achievementChild.SetupProgressBar(miniAchievement.Value.UserProgress, miniAchievement.Value.TotalProgress);
                         
                         //Load badge for achievement
                         //achievementChild.achievementBadge.sprite = miniAchievement.Value.AchievementBadgeLink;
                         tempList.Add(achievementChild);
                    }
                    //Assigning sprites to achievement items for MVP
                    for (var i = 0; i < tempList.Count; i++)
                    {
                        tempList[i].achievementBadge.sprite = demoBadges[i];
                    }

                });
                achievementList.Add(tempObj);
            }
            
            //Get first email to auto click/open
            var firstEmail = achievementList[0].GetComponent<Button>();
            firstEmail.Select();
            firstEmail.onClick.Invoke();
        }
        
        private static Dictionary<string, UserAchievementParent> AchievementJson()
        {
            return new Dictionary<string, UserAchievementParent>
            {
                {
                    "2876461761",
                    new UserAchievementParent
                    {
                        AchievementTitle = "The Hero's Journey",
                        UserProgress = 10,
                        TotalProgress = 100,
                        AchievementChildren = new Dictionary<string, UserAchievementChild>
                        {
                            { 
                                "2876461762", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Onward and Upward",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 1,
                                    TotalProgress = 1
                                   
                                }
                                
                            },
                            {
                                "2876461763", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Re-armed, Re-forged",
                                    AchievementDescription = "Ascend a weapon to Phase 2.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            },
                            {
                                "2876461764", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Hitherto Unknown",
                                    AchievementDescription = "Reach friendship 10 with 4 characters.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 5,
                                    UserProgress = 0,
                                    TotalProgress = 4
                                }
                            },
                            {
                                "2876461765", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Bounty of the Earth",
                                    AchievementDescription = "Collect 200 rewards from blossom of wealth or blossom of revelation.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 50,
                                    UserProgress = 5,
                                    TotalProgress = 200
                                }
                            },
                            {
                                "2876461766", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Echoing Sung",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 10,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            }

                        }
                    }
                },
                {
                    "2876461762",
                    new UserAchievementParent
                    {
                        AchievementTitle = "The city of Wind and Song",
                        UserProgress = 0,
                        TotalProgress = 100,
                        AchievementChildren = new Dictionary<string, UserAchievementChild>
                        {
                            { 
                                "2876461762", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Onward and Upward",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 1,
                                    TotalProgress = 1
                                   
                                }
                                
                            },
                            {
                                "2876461763", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Re-armed, Re-forged",
                                    AchievementDescription = "Ascend a weapon to Phase 2.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            },
                            {
                                "2876461764", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Hitherto Unknown",
                                    AchievementDescription = "Reach friendship 10 with 4 characters.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 5,
                                    UserProgress = 0,
                                    TotalProgress = 4
                                }
                            },
                            {
                                "2876461766", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Bounty of the Earth",
                                    AchievementDescription = "Collect 200 rewards from blossom of wealth or blossom of revelation.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 50,
                                    UserProgress = 5,
                                    TotalProgress = 200
                                }
                            },
                            {
                                "2876461767", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Echoing Sung",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 10,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            }

                        }
                    }
                },
                 {
                    "2876461763",
                    new UserAchievementParent
                    {
                        AchievementTitle = "Element Specialist",
                        UserProgress = 20,
                        TotalProgress = 100,
                        AchievementChildren = new Dictionary<string, UserAchievementChild>
                        {
                            { 
                                "2876461762", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Onward and Upward",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 1,
                                    TotalProgress = 1
                                   
                                }
                                
                            },
                            {
                                "2876461763", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Re-armed, Re-forged",
                                    AchievementDescription = "Ascend a weapon to Phase 2.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            },
                            {
                                "2876461764", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Hitherto Unknown",
                                    AchievementDescription = "Reach friendship 10 with 4 characters.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 5,
                                    UserProgress = 0,
                                    TotalProgress = 4
                                }
                            },
                            {
                                "2876461766", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Bounty of the Earth",
                                    AchievementDescription = "Collect 200 rewards from blossom of wealth or blossom of revelation.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 50,
                                    UserProgress = 5,
                                    TotalProgress = 200
                                }
                            },
                            {
                                "2876461767", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Echoing Sung",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 10,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            }

                        }
                    }
                },
                  {
                    "2876461764",
                    new UserAchievementParent
                    {
                        AchievementTitle = "Marksmanship",
                        UserProgress = 33,
                        TotalProgress = 100,
                        AchievementChildren = new Dictionary<string, UserAchievementChild>
                        {
                            { 
                                "2876461762", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Onward and Upward",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 1,
                                    TotalProgress = 1
                                   
                                }
                                
                            },
                            {
                                "2876461763", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Re-armed, Re-forged",
                                    AchievementDescription = "Ascend a weapon to Phase 2.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            },
                            {
                                "2876461764", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Hitherto Unknown",
                                    AchievementDescription = "Reach friendship 10 with 4 characters.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 5,
                                    UserProgress = 0,
                                    TotalProgress = 4
                                }
                            },
                            {
                                "2876461766", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Bounty of the Earth",
                                    AchievementDescription = "Collect 200 rewards from blossom of wealth or blossom of revelation.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 50,
                                    UserProgress = 5,
                                    TotalProgress = 200
                                }
                            },
                            {
                                "2876461767", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Echoing Sung",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 10,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            }

                        }
                    }
                  },
                  {
                    "2876461765",
                    new UserAchievementParent
                    {
                        AchievementTitle = "The Challenger",
                        UserProgress = 85,
                        TotalProgress = 100,
                        AchievementChildren = new Dictionary<string, UserAchievementChild>
                        {
                            { 
                                "2876461762", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Onward and Upward",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 1,
                                    TotalProgress = 1
                                   
                                }
                                
                            },
                            {
                                "2876461763", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Re-armed, Re-forged",
                                    AchievementDescription = "Ascend a weapon to Phase 2.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 1,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            },
                            {
                                "2876461764", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Hitherto Unknown",
                                    AchievementDescription = "Reach friendship 10 with 4 characters.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 5,
                                    UserProgress = 0,
                                    TotalProgress = 4
                                }
                            },
                            {
                                "2876461766", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Bounty of the Earth",
                                    AchievementDescription = "Collect 200 rewards from blossom of wealth or blossom of revelation.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 50,
                                    UserProgress = 5,
                                    TotalProgress = 200
                                }
                            },
                            {
                                "2876461767", 
                                new UserAchievementChild
                                {
                                    AchievementTitle = "Echoing Sung",
                                    AchievementDescription = "Ascend a character to Phase 2 for the first time.",
                                    AchievementBadgeLink = string.Empty,
                                    RewardValue = 10,
                                    UserProgress = 0,
                                    TotalProgress = 1
                                }
                            }

                        }
                    }
                  }
                
            };
        }
    }
    

    public class UserAchievementParent
    {
        public string AchievementTitle;
        public int UserProgress;
        public int TotalProgress;
        public Dictionary<string, UserAchievementChild> AchievementChildren;
    }
    public class UserAchievementChild
    {
        public string AchievementTitle;
        public string AchievementDescription;
        public string AchievementBadgeLink;
        public int RewardValue;
        public int UserProgress;
        public int TotalProgress;
    }
}
