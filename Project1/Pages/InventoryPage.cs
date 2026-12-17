using Project1.Entities.shopItems;
using Project1.Pages;
using Project1.Pages.Inventory_user_controls;
using Project1.Pages.otherUserControls;
using Project1.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace Project1.Pages
{

    public partial class InventoryPage : UserControl
    {
        Form1 mainForm;
        private Player player;
        private HeroAnimator _animator;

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

            items.Add(GenerateItems.GenerateItem("IronWeapon", 0, 15));
            items.Add(GenerateItems.GenerateItem("GoldWeapon", 50, 25));
            items.Add(GenerateItems.GenerateItem("DiamondWeapon", 100, 35));

            items.Add(GenerateItems.GenerateItem("HealingPotion", 15, 20));
            items.Add(GenerateItems.GenerateItem("DamagePotion", 15, 10));

            items.Add(GenerateItems.GenerateItem("Shield", 150, 0));

            HPotionpictureBox3.Image = Properties.Resources.HealPotion;
            DPotionpictureBox4.Image = Properties.Resources.DamagePotion;

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "animations");
            _animator = new HeroAnimator(PlayerPictureBox, folder, mainForm);
            loadTexturesAndInfo();
        }

        private void loadTexturesAndInfo()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                int index = slots[i].Index;

                slots[i].lblName.Text = items[index].GetName();

                if (index >= 3 && index <= 5)
                {
                    slots[i].lblInfo.Text = "Damage: " + items[index].GetDamage() + " MaxDamage: " +
                        Math.Round(items[index].GetDamage() * 1.5);
                }
                else if (index == 8)
                {
                    slots[i].lblInfo.Text = "Activates Shield which gives you ability to dodge attacks";
                }
                else
                {
                    slots[i].lblInfo.Text = "Defense: " + items[index].GetDefense();
                }

                slots[i].Visible = player.itemInv[index] == 1;

                bool equipped =
                    player.armorEquippedIndex == index ||
                    player.swordEquippedIndex == index ||
                    (index == 8 && player.IsShieldEquipped());

                slots[i].SetActive(!equipped);

                if (equipped)
                {
                    if (index == 8)
                    {
                        slots[i].btnEquip.Text = "Unequip";
                        slots[i].btnEquip.Enabled = true;
                    }
                    else
                    {
                        slots[i].btnEquip.Text = "Equipped";
                        slots[i].btnEquip.Enabled = false;
                    }
                }
                else
                {
                    slots[i].btnEquip.Text = "Equip";
                    slots[i].btnEquip.Enabled = true;
                }

                if (player.shieldEquipped)
                {
                    ShieldPictureBox.Image = Properties.Resources.Shield;
                }
            }

            pictureBox1.Image = player.armorEquippedIndex >= 0
                ? ItemsImages.ArmorImages[player.armorEquippedIndex]
                : null;

            pictureBox2.Image = null;

            if (player.swordEquippedIndex >= 3 &&
                player.swordEquippedIndex <= 5)
            {
                int weaponIndex = player.swordEquippedIndex - 3;

                if (player.skinIndex == 1)
                    pictureBox2.Image = ItemsImages.WeaponImages[weaponIndex];

                else if (player.skinIndex == 2)
                    pictureBox2.Image = ItemsImages.WeaponImages[weaponIndex + 3];
            }
        }

        private readonly List<ItemSlot> slots = new List<ItemSlot>();
        private void CreateSlots()
        {
            for (int i = 0; i < 7; i++)
            {
                ItemSlot slot = new ItemSlot();

                slot.Index = (i == 6) ? 8 : i;

                slot.Width = 400;
                slot.Margin = new Padding(0, 0, 0, 4);

                Image itemImage = null;

                if (i <= 2)
                {
                    itemImage = ItemsImages.ArmorImages[i];
                }
                else if (i <= 5)
                {
                    int weaponIndex = i - 3;

                    if (player.skinIndex == 1)
                        itemImage = ItemsImages.WeaponImages[weaponIndex];

                    else if (player.skinIndex == 2)
                        itemImage = ItemsImages.WeaponImages[weaponIndex + 3];
                }
                else
                {
                    itemImage = Properties.Resources.Shield;
                }

                slot.SetItem("Item " + slot.Index, 10 * i, 100 * i, itemImage);

                slot.btnEquip.Click += EquipButton_Click;

                slots.Add(slot);
                flowItems.Controls.Add(slot);
            }
        }
        private void EquipButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            ItemSlot slot = (ItemSlot)button.Parent;

            if (slot.Index == 8)
            {
                bool newState = !player.IsShieldEquipped();

                player.SetShieldEquipped(newState);

                if (newState)
                {
                    ShieldPictureBox.Image = Properties.Resources.Shield;
                    slot.SetActive(false);
                    button.Text = "Unequip";
                }
                else
                {
                    ShieldPictureBox.Image = null;
                    slot.SetActive(true);
                    button.Text = "Equip";
                }

                button.Enabled = true;
                return;
            }

            if (slot.Index >= 0 && slot.Index <= 2)
            {
                for (int i = 0; i <= 2; i++)
                {
                    if (player.armorEquippedIndex == i)
                        Unequip(slots[i]);
                }
            }

            else if (slot.Index >= 3 && slot.Index <= 5)
            {
                for (int i = 3; i <= 5; i++)
                {
                    if (player.swordEquippedIndex == i)
                        Unequip(slots[i - 3 + 3]);
                }
            }

            EquipItem(items[slot.Index], slot);

            slot.SetActive(false);
            button.Enabled = false;
            button.Text = "Equipped";

            if (slot.Index <= 2)
            {
                pictureBox1.Image = ItemsImages.ArmorImages[slot.Index];
            }
            else if (slot.Index >= 3 && slot.Index <= 5)
            {
                int weaponIndex = slot.Index - 3;

                if (player.skinIndex == 1)
                    pictureBox2.Image = ItemsImages.WeaponImages[weaponIndex];

                else if (player.skinIndex == 2)
                    pictureBox2.Image = ItemsImages.WeaponImages[weaponIndex + 3];
            }
        }

        public void EquipItem(ShopItem item, ItemSlot slot)
        {
            if (slot.Index >= 0 && slot.Index <= 2)
            {
                player.setDefense(item.GetDefense());
                player.armorEquippedIndex = slot.Index;
            }
            else if (slot.Index >= 3 && slot.Index <= 5)
            {
                player.setAttack(item.GetDamage());
                player.swordEquippedIndex = slot.Index;
            }
        }

        private void Unequip(ItemSlot slot)
        {
            slot.SetActive(true);

            slot.btnEquip.Enabled = true;
            slot.btnEquip.Text = "Equip";

            if (slot.Index >= 0 && slot.Index <= 2)
            {
                player.setDefense(0);
                player.armorEquippedIndex = -1;

                pictureBox1.Image = null;
            }
            else if (slot.Index >= 3 && slot.Index <= 5)
            {
                player.setAttack(0);
                player.swordEquippedIndex = -1;

                pictureBox2.Image = null;
            }
            else if (slot.Index == 8)
            {
                player.SetShieldEquipped(false);
                ShieldPictureBox.Image = null;
            }
        }

        private void ShopButton_Click(object sender, EventArgs e)
        {
            this.mainForm.panelContent.Controls.Clear();
            this.mainForm.panelContent.Controls.Add(new ShopPage(this.mainForm, this.player));
        }

    }
}
