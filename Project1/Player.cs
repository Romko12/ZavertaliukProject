using Newtonsoft.Json;
using Project1.Entities;
using Project1.Entities.enemies;
using Project1.Entities.shopItems;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
namespace Project1
{
    public class Player : BaseCreature
    {
        [JsonProperty] public int skinIndex = 0;
        [JsonProperty] private int money = 0;
        [JsonProperty] private int HpotionCount = 0;
        [JsonProperty] private int DpotionCount = 0;
        [JsonProperty] private Boolean shieldEquipped = false;
        [JsonProperty] public int armorEquippedIndex = -1;
        [JsonProperty] public int swordEquippedIndex = -1;
        [JsonProperty] public List<int> itemInv = new List<int> {0, 0, 0, 0, 0, 0, 0, 0, 0};
        [JsonProperty] public List<int> enemiesDeferated = new List<int> {0, 0, 0, 0, 0};
        public Player(string name) : base(name, 0)
        {

            money = 0;
            HpotionCount = 0;
            DpotionCount = 0;
            shieldEquipped = false;
        }

        public void increaseMoney(int amount)
        {
            money += amount;
        }
        public void decreaseMoney(int amount)
        {
            money -= amount;
            if (money < 0)
            {
                money = 0;
            }
        }
        public int getMoney() => money;

        public void increaseHPotionCount(int potion1CountValue)
        {
            HpotionCount += potion1CountValue;
        }
        public void decreaseHPotionCount(int potion1CountValue)
        {
            HpotionCount -= potion1CountValue;
            if (HpotionCount < 0)
            {
                HpotionCount = 0;
            }
        }
        public int getHPotionCount() => HpotionCount;

        public void increaseDPotionCount(int potion2CountValue)
        {
            DpotionCount += potion2CountValue;
        }
        public void decreaseDPotionCount(int potion2CountValue)
        {
            DpotionCount -= potion2CountValue;
            if (DpotionCount < 0)
            {
                DpotionCount = 0;
            }
        }
        public int getDPotionCount() => DpotionCount;

        public void ToggleAditionalWeapon()
        {
            shieldEquipped = true;
        }

        public Image GetPlayerImage()
        {
            if (skinIndex == 1)
            {
                return Image.FromFile("Resources/Player/Player" + skinIndex + "Shield.png");
            }
            else if (skinIndex == 2)
            {
                return Image.FromFile("Resources/Player/Player" + skinIndex + "Sword.png");
            }
            else
            {
                return null;
            }
        }
    }
 }

