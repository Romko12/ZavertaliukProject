using Project1.Entities.enemies;
using Project1.Entities.shopItems;
using Project1.Pages;
using Project1.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Project1.Services.console;
using static Project1.Services.GenerateEnemies;
namespace Project1.Pages
{
    public partial class FightPage : UserControl
    {
        private Player player;
        private Form1 mainForm;
        private HeroAnimator _animator;
        private List<Enemy> enemies = new List<Enemy>();
        private List<ShopItem> items = new List<ShopItem>();
        private ShieldTimingController shield;
        private int pendingEnemyDamage = 0;


        public FightPage(Player player, Form1 mainForm)
        {
            this.player = player;
            InitializeComponent();
            richTextBox.Text = "\n\n\n";
            richTextBox.ForeColor = System.Drawing.Color.Aqua;

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "animations");
            _animator = new HeroAnimator(PlayerPictureBox, folder, mainForm);

            enemies.Add(GenerateEnemy("Random One", 30, 45));
            enemies.Add(GenerateEnemy("Killer", 40, 130));
            enemies.Add(GenerateEnemy("Fire arm", 55, 145));
            enemies.Add(GenerateEnemy("Saitama", 65, 300));
            enemies.Add(GenerateEnemy("immortal", 80, 500));


            items.Add(GenerateItems.GenerateItem("IronArmor", 0, 15));
            items.Add(GenerateItems.GenerateItem("GoldArmor", 50, 25));
            items.Add(GenerateItems.GenerateItem("DiamondArmor", 100, 35));
            items.Add(GenerateItems.GenerateItem("IronWeapon", 0, 15));
            items.Add(GenerateItems.GenerateItem("GoldWeapon", 50, 25));
            items.Add(GenerateItems.GenerateItem("DiamondWeapon", 100, 35));
            items.Add(GenerateItems.GenerateItem("HealingPotion", 15, 20));
            items.Add(GenerateItems.GenerateItem("DamagePotion", 15, 10));

            Potion1Button.Image = Properties.Resources.LittleHealPotion;
            Potion1Button.Text = "";
            Potion2Button.Image = Properties.Resources.LittleDamagePotion;
            Potion2Button.Text = "";
            LowDamageButton.Image = Properties.Resources.LowDamage;
            LowDamageButton.Text = "";
            HightDamageButton.Image = Properties.Resources.HighDamage;
            HightDamageButton.Text = "";

            this.mainForm = mainForm;
            LoadEnemyIdle();
            InitShieldController();
            UpdateUI();
        }
        private void PlayerAttack(double damageMultiplier)
        {
            player.CheckCritical(this.mainForm, this.mainForm.fightPage.richTextBox);
            int damage = (int)Math.Round(player.getAttack() * damageMultiplier);
            enemies[mainForm.mapPage.GetMapEnemyVal()].decreaseHp(damage);
            this.mainForm.console.writeDamage(richTextBox, 1, damage);
            if (enemies[mainForm.mapPage.GetMapEnemyVal()].getHp() <= 0)
            {
                player.increaseMoney(enemies[mainForm.mapPage.GetMapEnemyVal()].getReward());
                player.enemiesDeferated[mainForm.mapPage.GetMapEnemyVal()] = 1;
                this.mainForm.UpdateCountersUI();
                MessageBox.Show("You have defeated the enemy!");
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(this.mainForm.homePage);
            }
        }

        private void EnemyAttack()
        {
            if (shield != null && shield.IsActive)
                return;

            int enemyIndex = mainForm.mapPage.GetMapEnemyVal();
            Enemy currentEnemy = enemies[enemyIndex];

            bool LowRoundEnabled = false;
            if (enemyIndex == 0)
            {
                LowRoundEnabled = true;
            }

            currentEnemy.CheckCritical(this.mainForm, this.mainForm.fightPage.richTextBox);
            currentEnemy.checkEnemyRandomMove( this.mainForm.fightPage.richTextBox, currentEnemy, player, mainForm, LowRoundEnabled);

            int baseDamage = currentEnemy.getAttack() - player.getDefense();
            if (baseDamage < 0)
            {
                baseDamage = 0;
            }

            if (!player.shieldEquipped)
            {
                ApplyEnemyDamageToPlayer(baseDamage);
                return;
            }

            pendingEnemyDamage = baseDamage;
            shield.StartTiming();
        }

        private void ApplyEnemyDamageToPlayer(int damage)
        {
            player.decreaseHp(damage);
            this.mainForm.console.writeDamage(richTextBox, 2, damage);

            if (player.getHp() <= 0)
            {
                MessageBox.Show("You have been defeated!");
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(this.mainForm.homePage);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (shield != null && shield.IsActive && keyData == Keys.Space)
            {
                shield.HandleKeyDown(new KeyEventArgs(keyData));
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void InitShieldController()
        {
            shield = new ShieldTimingController(
                panelBar,
                panelPerfectZone,
                panelCursor,
                timerDodge,
                dodgeRatio =>
                {
                    double damageMultiplier = 1.0 - dodgeRatio;
                    int finalDamage = (int)Math.Round(
                        pendingEnemyDamage * damageMultiplier,
                        MidpointRounding.AwayFromZero
                    );

                    if (finalDamage < 0)
                        finalDamage = 0;

                    ApplyEnemyDamageToPlayer(finalDamage);
                    UpdateUI();
                },
                cursorSpeed: 5
            );
        }



        private void LowDamageButton_Click(object sender, EventArgs e)
        {
            PlayerAttack(1);
            EnemyAttack();
            _animator.PlayOnce(1, 800);
            UpdateUI();
        }

        private void HightDamageButton_Click(object sender, EventArgs e)
        {
            PlayerAttack(1.5);
            EnemyAttack();
            _animator.PlayOnce(2, 1400);
            UpdateUI();
        }



        public void usePotion(int potionType)
        {
            if (potionType == 1 && player.getHPotionCount() > 0)
            {
                player.increaseHp(20);
                player.decreaseHPotionCount(1);
                mainForm.console.writeNewLine(richTextBox, "You used a healing potion for 20 HP!", 0);
            }
            else if (potionType == 2 && player.getDPotionCount() > 0)
            {
                player.setAttack(player.getAttack() + 5);
                player.decreaseDPotionCount(1);
                mainForm.console.writeNewLine(richTextBox, "You used a damage potion for 5 extra damage!", 0);
            }
            else
            {
                MessageBox.Show("You don't have any potions of this type!", "No Potions Available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            UpdateUI();
            this.mainForm.UpdateCountersUI();
        }
        private void Potion1Button_Click(object sender, EventArgs e)
        {
            usePotion(1);
            _animator.PlayOnce(3, 850);
        }

        private void Potion2Button_Click(object sender, EventArgs e)
        {
            usePotion(2);
            _animator.PlayOnce(3, 850);
        }

        private void LoadEnemyIdle()
        {
            int idx = mainForm.mapPage.GetMapEnemyVal();
            string file = "enemy1.gif";

            if (idx == 1) file = "enemy2.gif";
            else if (idx == 2) file = "enemy3.gif";
            else if (idx == 3) file = "enemy4.gif";
            else if (idx == 4) file = "Boss.gif";

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path = Path.Combine(baseDir, "animations", file);

            if (!File.Exists(path))
                path = Path.Combine(baseDir, "..", "..", "animations", file);

            if (File.Exists(path))
                EnemyPictureBox.Image = Image.FromStream(new MemoryStream(File.ReadAllBytes(path)));
        }

        public void UpdateUI()
        {
            progressBar1.Value = this.mainForm.player.getHp();
            progressBar2.Value = enemies[mainForm.mapPage.GetMapEnemyVal()].getHp();
            if (player.armorEquippedIndex >= 0)
            {
                player.setDefense(items[player.armorEquippedIndex].GetDefense());
            }
            if (player.swordEquippedIndex >= 0)
            {
                player.setAttack(items[player.swordEquippedIndex].GetDamage());
            }

            if (mainForm.mapPage.GetMapEnemyVal() == 0)
            {
                enemies[mainForm.mapPage.GetMapEnemyVal()].setAttack(30);
            }
            else if (mainForm.mapPage.GetMapEnemyVal() == 1)
            {
                enemies[mainForm.mapPage.GetMapEnemyVal()].setAttack(40);
            }
            else if (mainForm.mapPage.GetMapEnemyVal() == 2)
            {
                enemies[mainForm.mapPage.GetMapEnemyVal()].setAttack(55);
            }
            else if (mainForm.mapPage.GetMapEnemyVal() == 3)
            {
                enemies[mainForm.mapPage.GetMapEnemyVal()].setAttack(65);
            }
            else if (mainForm.mapPage.GetMapEnemyVal() == 4)
            {
                enemies[mainForm.mapPage.GetMapEnemyVal()].setAttack(80);
            }

        }
    }
}
