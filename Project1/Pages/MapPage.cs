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

namespace Project1.Pages
{
    public partial class MapPage : UserControl
    {
        public int MapEnemyVal;
        private Form1 mainForm;
        private Player player;

        private readonly string[] _enemyGifFiles =
        {
            "enemy1.gif",
            "enemy2.gif",
            "enemy3.gif",
            "enemy4.gif",
            "Boss.gif"
        };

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
            InitEnemyButtonsVisual();
        }

        private void InitEnemyButtonsVisual()
        {
            Button[] buttons = { Enemy1Button, Enemy2Button, Enemy3Button, Enemy4Button, BossButton };

            if (this.player.enemyRevealed == null || this.player.enemyRevealed.Length < 5)
            {
                this.player.enemyRevealed = new bool[5];
            }

            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = buttons[i];
                btn.Text = "";
                btn.ImageAlign = ContentAlignment.MiddleCenter;
                btn.BackgroundImage = null;

                if (this.player.enemyRevealed[i])
                {
                    SetButtonGif(btn, _enemyGifFiles[i]);
                }
                else
                {
                    int w = Math.Max(16, btn.ClientSize.Width - 12);
                    int h = Math.Max(16, btn.ClientSize.Height - 12);
                    btn.Image = FitStaticImage(Properties.Resources.Unknown, w, h);
                }
            }
        }

        private Image FitStaticImage(Image img, int width, int height)
        {
            if (img == null || width <= 0 || height <= 0)
            {
                return img;
            }

            return new Bitmap(img, new Size(width, height));
        }

        private void SetButtonGif(Button btn, string gifFile)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "animations");
            if (!Directory.Exists(folder))
            {
                folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "animations");
            }

            string path = Path.Combine(folder, gifFile);
            if (!File.Exists(path))
            {
                return;
            }

            Image gif = Image.FromStream(new MemoryStream(File.ReadAllBytes(path)));
            btn.BackgroundImage = null;
            btn.Image = gif;
            btn.ImageAlign = ContentAlignment.MiddleCenter;
            btn.Text = "";
        }

        private void StartEnemyFight(Button btn, int enemyIndex)
        {
            this.player.enemyRevealed[enemyIndex] = true;
            SetButtonGif(btn, _enemyGifFiles[enemyIndex]);

            if (this.mainForm.player.armorEquippedIndex < 0 || this.mainForm.player.swordEquippedIndex < 0)
            {
                MessageBox.Show("Please equip both armor and a sword before fighting!", "Loadout Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
                return;
            }

            MapEnemyVal = enemyIndex;
            this.mainForm.panelContent.Controls.Clear();
            this.mainForm.fightPage = new FightPage(this.mainForm.player, this.mainForm);
            this.mainForm.panelContent.Controls.Add(this.mainForm.fightPage);
        }

        private void Enemy1Button_Click(object sender, EventArgs e) => StartEnemyFight(Enemy1Button, 0);
        private void Enemy2Button_Click(object sender, EventArgs e) => StartEnemyFight(Enemy2Button, 1);
        private void Enemy3Button_Click(object sender, EventArgs e) => StartEnemyFight(Enemy3Button, 2);
        private void Enemy4Button_Click(object sender, EventArgs e) => StartEnemyFight(Enemy4Button, 3);
        private void BossButton_Click(object sender, EventArgs e) => StartEnemyFight(BossButton, 4);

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