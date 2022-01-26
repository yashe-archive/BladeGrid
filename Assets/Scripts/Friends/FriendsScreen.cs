using System.Collections.Generic;
using UnityEngine;

namespace Friends {
    
    
    public class FriendsScreen : MonoBehaviour
    {
       public List<Sprite> demoItems;
        public GameObject itemPrefab;
        public GameObject itemContentParent;
    
        private void Start()
        {
            //Fetch Emails for Server and Parse
            var friendItems = FriendJson();
    
            var friendItemsList = new List<FriendItem>();
    
            foreach (var items in friendItems)
            {
                var temp = Instantiate(itemPrefab, itemContentParent.transform);
                var tempItem = temp.GetComponent<FriendItem>();
                tempItem.friendName.text = items.Value.FriendName;
                tempItem.friendXp.text = items.Value.FriendXp;
                tempItem.friendActivity.text = items.Value.FriendActivity;
                tempItem.friendLevel.text = items.Value.FriendLevel.ToString();
                
                //Load Profile Picture of friend
                //tempItem.friendProfilePicture.sprite = items.Value.FriendProfilePicture;
                
               friendItemsList.Add(tempItem);
            }
    
            //Assigning sprites to shop items for MVP
            for (var i = 0; i < friendItemsList.Count; i++)
            {
                friendItemsList[i].friendProfilePicture.sprite = demoItems[i];
            }
            
        }
    
        private static Dictionary<string, FriendItems> FriendJson()
        {
            return new Dictionary<string, FriendItems>
            {
                {
                    "2876461763",
                    new FriendItems
                    {
                        FriendName = "Frizzor",
                        FriendXp = "55,320",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Online",
                        FriendLevel = 20
                    }
                },
    
                {
                    "9763506580",
                    new FriendItems
                    {
                        FriendName = "BigBoss",
                        FriendXp = "46,231",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Online",
                        FriendLevel = 15
                    }
                },
    
                {
                    "4106809106",
                    new FriendItems
                    {
                        FriendName = "Hades",
                        FriendXp = "48,201",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Online",
                        FriendLevel = 18
                    }
                },
                {
                    "1206807107",
                    new FriendItems
                    {
                        FriendName = "Rib",
                        FriendXp = "55,100",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Offline 12h ago",
                        FriendLevel = 20
                    }
                },
                {
                    "3506801108",
                    new FriendItems
                    {
                        FriendName = "Dark",
                        FriendXp = "54,099",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Offline 3d ago",
                        FriendLevel = 20
                    }
                },
                {
                    "3506801109",
                    new FriendItems
                    {
                        FriendName = "Dark",
                        FriendXp = "54,099",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Offline 3d ago",
                        FriendLevel = 20
                    }
                },
                {
                    "3506801105",
                    new FriendItems
                    {
                        FriendName = "Dark",
                        FriendXp = "54,099",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Offline 3d ago",
                        FriendLevel = 20
                    }
                },
                {
                    "3506801104",
                    new FriendItems
                    {
                        FriendName = "Dark",
                        FriendXp = "54,099",
                        FriendProfilePicture = "ProfilePicture",
                        FriendActivity = "Offline 3d ago",
                        FriendLevel = 20
                    }
                }
            };
        }
    }
    public class FriendItems
    {
        public string FriendName;
        public string FriendXp;
        public string FriendProfilePicture;
        public string FriendActivity;
        public int FriendLevel;
        
    }
    
}
