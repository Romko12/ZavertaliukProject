using Project1.Entities.shopItems;
using Project1.Pages;
using Project1.Pages.Inventory_user_controls;
using Project1.Services;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Project1.Pages
{

    public partial class InventoryPage : UserControl
    {
        Form1 mainForm;
        private Player player;

        public List<ShopItem> items = new List<ShopItem>();
        public InventoryPage(Player player, Form1 mainForm)
        {
            this.player = player;
            InitializeComponent();
            CreateSlots();
            HPotionLabel.Text = player.getHPotionCount().ToString();
            DPotionLabel.Text = player.getDPotionCount().ToString();
            this.mainForm = mainForm;
            slots[0].Visible = false;
            slots[1].Visible = false;
            slots[2].Visible = false;
            slots[3].Visible = false;
            slots[4].Visible = false;
            slots[5].Visible = false;
            slots[6].Visible = false;

            items.Add(GenerateItems.GenerateItem("IronArmor", 0, 15));
            items.Add(GenerateItems.GenerateItem("GoldArmor", 50, 25));
            items.Add(GenerateItems.GenerateItem("DiamondArmor", 100, 35));
            items.Add(GenerateItems.GenerateItem("IronSword", 0, 15));
            items.Add(GenerateItems.GenerateItem("GoldSword", 50, 25));
            items.Add(GenerateItems.GenerateItem("DiamondSword", 100, 35));
            items.Add(GenerateItems.GenerateItem("Shield", 25, 0));
            items.Add(GenerateItems.GenerateItem("HealingPotion", 15, 20));
            items.Add(GenerateItems.GenerateItem("DamagePotion", 15, 10));

            loadTexturesAndInfo();
        }

        private void loadTexturesAndInfo()
        {
            for (int i = 0; i < 7; i++ )
            {
                slots[i].lblName.Text = items[i].GetName();

                if (items[i].GetName().Contains("Sword"))
                    slots[i].lblInfo.Text = "Damage: " + items[i].GetDamage() + " MaxDamage: " + Math.Round(items[i].GetDamage() * 1.5);
                else
                    slots[i].lblInfo.Text = "Defense: " + items[i].GetDefense();

                if (player.itemInv[i] == 1)
                {
                    slots[i].Visible = true;
                }
            }
        }

        private readonly List<ItemSlot> slots = new List<ItemSlot>();
        private void CreateSlots()
        {
            for (int i = 0; i < 7; i++)
            {
                ItemSlot slot = new ItemSlot();
                slot.Index = i;
                slot.Width = 400;
                slot.Margin = new Padding(0, 0, 0, 4);

                slot.SetItem("Item " + i, 10 * i, 100 * i, null);
                slot.btnEquip.Click += EquipButton_Click;

                slots.Add(slot);
                flowItems.Controls.Add(slot);
            }
        }
        private void EquipButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            ItemSlot slot = (ItemSlot)button.Parent; 
            slots[slot.Index].SetActive(false); 
            button.Enabled = false;
            if (slot.Index <= 2)
            {
                for (int i = 0; i <= 2; i++)
                {
                    if (i != slot.Index)
                    {
                        Unequip(slots[i]);
                    }
                }
            }
            else if (slot.Index <= 5)
            {
                for (int i = 3; i <= 5; i++)
                {
                    if (i != slot.Index)
                    {
                        Unequip(slots[i]);
                    }
                }
            }

            EquipItem(this.items[slot.Index], slot);
            button.Text = "Equipped";
        }

        private void Unequip(ItemSlot slot)
        {
            slots[slot.Index].SetActive(true);
            slot.btnEquip.Enabled = true;
            if (slot.Index <= 3)
            {
                player.setDefense(0);
            }
            else if (slot.Index <= 6)
            {
                player.setAttack(0);
            }
            else
            {

            }   
        }

        private void ShopButton_Click(object sender, EventArgs e)
        {
            this.mainForm.panelContent.Controls.Clear();
            this.mainForm.panelContent.Controls.Add(new ShopPage(this.mainForm, this.player));
        }
        public void EquipItem(ShopItem item, ItemSlot slot)
        {
            if (item.GetName().Contains("Armor"))
            {
                player.setDefense(item.GetDefense());
                player.armorEquippedIndex = slot.Index;
            }
            else if (item.GetName().Contains("Sword"))
            {
                player.setAttack(item.GetDamage());
                player.swordEquippedIndex = slot.Index;
            }
        }
    }
}
