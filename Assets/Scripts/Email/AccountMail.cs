using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Email {
    
    public class AccountMail : MonoBehaviour
    {
        public GameObject emailHeaderPrefab;
        public GameObject emailContentGameObject;
        public GameObject emailListScrollContent;
        private void Start()
        {
            SetupEmails();
        }

        private void SetupEmails()
        {
            //Fetch Emails for Server and Parse
            var emails = EmailJson();
            
            var emailsList = new List<GameObject>();
            
            foreach (var email in emails)
            {
                var tempObj = Instantiate(emailHeaderPrefab, emailListScrollContent.transform);
                var emailInbox = tempObj.GetComponent<EmailInbox>();
                emailInbox.emailSubject.text = email.Value.Subject;
                emailInbox.emailTimeStamp.text = DateTimeOffset.FromUnixTimeMilliseconds(email.Value.TimeStamp).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");
                emailInbox.giftIcon.gameObject.SetActive(!string.IsNullOrEmpty(email.Value.Attachment));
                
                tempObj.GetComponent<Button>().onClick.AddListener(delegate
                {
                    var emailContent = emailContentGameObject.GetComponent<EmailContent>();
                    emailContent.emailSubject.text = email.Value.Subject;
                    emailContent.emailTextContent.text = email.Value.Content;
                    emailContent.emailTimeStamp.text = DateTimeOffset.FromUnixTimeMilliseconds(email.Value.TimeStamp).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");
                    emailContent.giftAttachments.gameObject.SetActive(!string.IsNullOrEmpty(email.Value.Attachment));
                });
                emailsList.Add(tempObj);
            }
            
            //Get first email to auto click/open
            var firstEmail = emailsList[0].GetComponent<Button>();
            firstEmail.Select();
            firstEmail.onClick.Invoke();
        }
        
        private static Dictionary<string, Email> EmailJson()
        {
            return new Dictionary<string, Email>
            {
                {
                    "2876461763",
                    new Email
                    {
                        Subject = "100th Day Anniversary",
                        Content = "On our 100th Anniversary we invite you to celebrate. Enjoy the gifts sent by us with Love",
                        Attachment = "10x Regular Gacha Crystals",
                        TimeStamp =  1643199556000
                    }
                },
    
                {
                    "9763506580",
                    new Email
                    {
                        Subject = "Server Maintenance",
                        Content = "Be Advised, There is an upcoming server maintenance due, During the time players may feel some glitches or crashes in the game but the gameplay will never stop.",
                        Attachment = string.Empty,
                        TimeStamp =  1643199556000
                    }
                },
    
                {
                    "4106809106", new Email
                    {
                        Subject = "Daily Reward",
                        Content = "Claim your daily reward before it expires",
                        Attachment = "100 Gold",
                        TimeStamp =  1643199556000
                    }
                },
                {
                    "1206807106",
                    new Email
                    {
    
                        Subject = "Happy Birthday",
                        Content = "Happy Birthday User, Please accept our gift and Many Happy returns of the day",
                        Attachment = "5000 Gold",
                        TimeStamp =  1643199556000
                    }
                },
                {
                    "3506801106",
                    new Email
                    {
                        Subject = "Halloween Event",
                        Content = "Celebrate Halloween by playing new game mode, Spooky Forest and win 0.5x more than the XP you earn",
                        Attachment = string.Empty,
                        TimeStamp =  1643199556000
                    }
                },
                {
                    "4236239106",
                    new Email
                    {
    
                        Subject = "Banned!!!",
                        Content = "You have been banned for toxic behaviour and mass report for the community, We don't take things lightly here.",
                        Attachment = string.Empty,
                        TimeStamp =  1643199556000
                    }
                },
                {
                    "451234549106",
                    new Email
                    {
                        Subject = "New Summon",
                        Content = "New Summon character is out now, Go on the summon tab on top left and try your luck on them",
                        Attachment = string.Empty,
                        TimeStamp =  1643199556000
                    }
                },
                {
                    "3763104791",
                    new Email
                    {
                        Subject = "Congratulations",
                        Content = "Your luck is impeccable because you, just unlocked a special summon character now don't wait and try them on the field",
                        Attachment = string.Empty,
                        TimeStamp =  1643199556000
                    }
                }
            };
        }
    }
    public class Email
    {
        public string From = "devs@cryptobloades.io";
        public string Subject;
        public string Content;
        public string Attachment;
        public long TimeStamp;
    }
    
}
