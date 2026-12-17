using Project1.Entities.shopItems;
using Project1.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;

namespace Project1.Pages
{
    public partial class ShopPage : UserControl
    {
        Form1 mainForm;
        private Player player;
        private readonly List<ShopItem> items = new List<ShopItem>();
        public ShopPage(Form1 mainForm, Player player)
        {
            InitializeComponent();

            items.Add(GenerateItems.GenerateItem("IronArmor", 0, 15));
            items.Add(GenerateItems.GenerateItem("GoldArmor", 50, 25));
            items.Add(GenerateItems.GenerateItem("DiamondArmor", 100, 35));
            items.Add(GenerateItems.GenerateItem("IronWeapon", 0, 15));
            items.Add(GenerateItems.GenerateItem("GoldWeapon", 50, 25));
            items.Add(GenerateItems.GenerateItem("DiamondWeapon", 100, 35));
            items.Add(GenerateItems.GenerateItem("HealingPotion", 15, 20));
            items.Add(GenerateItems.GenerateItem("DamagePotion", 15, 10));
            items.Add(GenerateItems.GenerateItem("Shield", 150, 0));

            Armor1PictureBox.Image = ItemsImages.ArmorImages[0];
            Armor2PictureBox.Image = ItemsImages.ArmorImages[1];
            Armor3PictureBox.Image = ItemsImages.ArmorImages[2];

            if (player.skinIndex == 1)
            {
                Weapon1PictureBox.Image = ItemsImages.WeaponImages[0];
                Weapon2PictureBox.Image = ItemsImages.WeaponImages[1];
                Weapon3PictureBox.Image = ItemsImages.WeaponImages[2];
            }
            else if (player.skinIndex == 2)
            {
                Weapon1PictureBox.Image = ItemsImages.WeaponImages[3];
                Weapon2PictureBox.Image = ItemsImages.WeaponImages[4];
                Weapon3PictureBox.Image = ItemsImages.WeaponImages[5];
            }
            Potion1PictureBox.Image = ItemsImages.PotionImages[0];
            Potion2PictureBox.Image = ItemsImages.PotionImages[1];
            ShieldpictureBox.Image = Properties.Resources.Shield;


            this.player = player;
            this.mainForm = mainForm;

            LoadVisual();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            this.mainForm.panelContent.Controls.Clear();
            this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
        }
        private void playerbuy(ShopItem item, int ItemPlace)
        {
            LoadVisual();
            player.decreaseMoney(item.GetPrice());
            if (ItemPlace == 6)
            {
                this.mainForm.player.increaseHPotionCount(1);
            }
            else if (ItemPlace == 7)
            {
                this.mainForm.player.increaseDPotionCount(1);
            }
            player.itemInv[ItemPlace] = 1;
            LoadVisual();
            this.mainForm.UpdateCountersUI();
        }



        private void LoadVisual()
        {
            shopVisualsLoader(items[0], Armor1Button, 0);
            shopVisualsLoader(items[1], Armor2Button, 1);
            shopVisualsLoader(items[2], Armor3Button, 2);
            shopVisualsLoader(items[3], Weapon1Button, 3);
            shopVisualsLoader(items[4], Weapon2Button, 4);
            shopVisualsLoader(items[5], Weapon3Button, 5);
            shopVisualsLoader(items[6], Potion1Button, 6);
            shopVisualsLoader(items[7], Potion2Button, 7);
            shopVisualsLoader(items[8], ShieldButton, 8);

        }
        private void shopVisualsLoader(ShopItem item, Button button, int ItemPlace /*1 - 6*/ )
        {
            if (ItemPlace == 6 || ItemPlace == 7)
            {
                button.Text = ("Buy" + items[ItemPlace].GetPrice() + "$");
            }
            else
            {
                if (this.mainForm.player.itemInv[ItemPlace] == 0)
                {
                    button.Text = "Buy" + item.GetPrice() + "$";
                }
                else
                {
                    button.Text = "Owned";
                    button.Enabled = false;
                }
            }
           if (player.getMoney() < item.GetPrice())
                button.Enabled = false;
            

        }

        private void Armor1Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[0], 0);
        }
        private void Armor2Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[1], 1);
        }
        private void Armor3Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[2], 2);
        }

        private void Weapon1Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[3], 3);
        }
        private void Weapon2Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[4], 4);
        }
        private void Weapon3Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[5], 5);
        }



        private void Potion1Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[6], 6);
        }

        private void Potion2Button_Click(object sender, EventArgs e)
        {
            playerbuy(items[7], 7);
        }

        private void ShieldButton_Click(object sender, EventArgs e)
        {
            playerbuy(items[8], 8);
        }

        private void GetMoneybutton_Click(object sender, EventArgs e)
        {
            player.increaseMoney(1000);
        }
    }
}
