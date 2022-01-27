using System.Collections.Generic;
using UnityEngine;

namespace Shop
{
    public class MonthlyShop : MonoBehaviour
    {
        public List<Sprite> demoItems;
        public GameObject itemPrefab;
        public GameObject itemContentParent;

        private void Start()
        {
            LoadShopItems();
        }

        private void LoadShopItems()
        {
            //Fetch Emails for Server and Parse
            var shopItems = ShopJson();

            var shopItemsList = new List<ShopItem>();

            foreach (var items in shopItems)
            {
                var temp = Instantiate(itemPrefab, itemContentParent.transform);
                var tempItem = temp.GetComponent<ShopItem>();
                tempItem.itemName.text = items.Value.ItemName;
                tempItem.itemCost.text = items.Value.ItemCost.ToString();
            
                //Load item for shop
                //tempItem.itemImage.sprite = items.Value.ItemImagePathLink;
                shopItemsList.Add(tempItem);
            }

            //Assigning sprites to shop items for MVP
            for (var i = 0; i < shopItemsList.Count; i++)
            {
                shopItemsList[i].itemImage.sprite = demoItems[i];
            }
        }

        private static Dictionary<string, ShopItems> ShopJson()
        {
            return new Dictionary<string, ShopItems>
            {
                {
                    "2876461763",
                    new ShopItems
                    {
                        ItemImagePathLink = "",
                        ItemName = "Erza Victoria (Hero)",
                        ItemCost = 500
                    }
                },

                {
                    "9763506580",
                    new ShopItems
                    {
                        ItemImagePathLink = "",
                        ItemName = "Random Essence Chest",
                        ItemCost = 200
                    }
                },

                {
                    "4106809106",
                    new ShopItems
                    {
                        ItemImagePathLink = "",
                        ItemName = "Limit Break Chest",
                        ItemCost = 200
                    }
                },
                {
                    "1206807106",
                    new ShopItems
                    {
                        ItemImagePathLink = "",
                        ItemName = "Experience Book (5,000 XP)",
                        ItemCost = 100
                    }
                },
                {
                    "3506801106",
                    new ShopItems
                    {
                        ItemImagePathLink = "",
                        ItemName = "Gold (1,000)",
                        ItemCost = 100
                    }
                },
            };
        }
    }
    public class ShopItems
    {
        public string ItemImagePathLink;
        public string ItemName;
        public int ItemCost;
    }
}