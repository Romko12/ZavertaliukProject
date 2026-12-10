using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1.Pages
{
    public partial class MapPage : UserControl
    {
        public int MapEnemyVal;
        private Form1 mainForm;
        private Player player;

        public MapPage(Form1 mainForm, Player player)
        {
            InitializeComponent();
            Enemy2Button.Enabled = false;
            Enemy3Button.Enabled = false;
            Enemy4Button.Enabled = false;
            BossButton.Enabled = false;
            this.mainForm = mainForm;
            this.player = player;
            EnableEnemyButtons();
        }

        private void Enemy1Button_Click(object sender, EventArgs e)
        {
            if (this.mainForm.player.armorEquippedIndex < 0 || this.mainForm.player.swordEquippedIndex < 0)
            {
                MessageBox.Show("Please equip both armor and a sword before fighting!", "Loadout Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
            }
            else
            {
                MapEnemyVal = 0;
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.fightPage = new FightPage(this.mainForm.player, this.mainForm);
                this.mainForm.panelContent.Controls.Add(this.mainForm.fightPage);
            }
        }

        private void Enemy2Button_Click(object sender, EventArgs e)
        {
            if (this.mainForm.player.armorEquippedIndex < 0 || this.mainForm.player.swordEquippedIndex < 0)
            {
                MessageBox.Show("Please equip both armor and a sword before fighting!", "Loadout Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
            }
            else
            {
                MapEnemyVal = 1;
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.fightPage = new FightPage(this.mainForm.player, this.mainForm);
                this.mainForm.panelContent.Controls.Add(this.mainForm.fightPage);
            }
        }

        private void Enemy3Button_Click(object sender, EventArgs e)
        {
            if (this.mainForm.player.armorEquippedIndex < 0 || this.mainForm.player.swordEquippedIndex < 0)
            {
                MessageBox.Show("Please equip both armor and a sword before fighting!", "Loadout Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
            }
            else
            {
                MapEnemyVal = 2;
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.fightPage = new FightPage(this.mainForm.player, this.mainForm);
                this.mainForm.panelContent.Controls.Add(this.mainForm.fightPage);
            }
        }

        private void Enemy4Button_Click(object sender, EventArgs e)
        {
            if (this.mainForm.player.armorEquippedIndex < 0 || this.mainForm.player.swordEquippedIndex < 0)
            {
                MessageBox.Show("Please equip both armor and a sword before fighting!", "Loadout Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
            }
            else
            {
                MapEnemyVal = 3;
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.fightPage = new FightPage(this.mainForm.player, this.mainForm);
                this.mainForm.panelContent.Controls.Add(this.mainForm.fightPage);
            }
        }

        private void BossButton_Click(object sender, EventArgs e)
        {
            if (this.mainForm.player.armorEquippedIndex < 0 || this.mainForm.player.swordEquippedIndex < 0)
            {
                MessageBox.Show("Please equip both armor and a sword before fighting!", "Loadout Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
            }
            else
            {
                MapEnemyVal = 4;
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.fightPage = new FightPage(this.mainForm.player, this.mainForm);
                this.mainForm.panelContent.Controls.Add(this.mainForm.fightPage);
            }
        }

        public int GetMapEnemyVal() => MapEnemyVal;

        private void EnableEnemyButtons()
        {
            if (this.mainForm.player.enemiesDeferated[0] == 1)
            { 
                Enemy2Button.Enabled = true;
            }
            if (this.mainForm.player.enemiesDeferated[1] == 1)
            {
                Enemy3Button.Enabled = true;
            }
            if (this.mainForm.player.enemiesDeferated[2] == 1)
            {
                Enemy4Button.Enabled = true;
            }
            if (this.mainForm.player.enemiesDeferated[3] == 1)
            {
                BossButton.Enabled = true;
            }
            player.setHp(player.getMaxHp());
        }
    }
}
