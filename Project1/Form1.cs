using Project1.Entities.shopItems;
using Project1.Pages;
using Project1.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Project1.Services.console;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Project1
{
    public partial class Form1 : Form
    {
        public HomePage homePage = null;
        public Pages.MapPage mapPage;
        public Pages.FightPage fightPage;
        public InventoryPage inventoryPage;
        public Player player;
        public console console;
        public ShopPage shoppage;
        public List<Image> images = new List<Image>();
        Form1 mainForm;
        public Form1()
        {
            InitializeComponent();
            console = new console();
            List<Player> players = new List<Player>() { new Player("player1") };
            player = players[0];
            homePage = new HomePage(this, player);
            MoneyCounterLabel.Text = 0.ToString();
            Item1CounterLabel.Text = 0.ToString();
            Item2CounterLabel.Text = 0.ToString();
            this.panelContent.Controls.Clear();
            this.panelContent.Controls.Add(homePage);
            homePage.InvButton2.Enabled = false;
            MoneyCounterLabel.Text = 0.ToString();
            Item1CounterLabel.Text = 0.ToString();
            Item2CounterLabel.Text = 0.ToString();
            Item1PictureBox.Image = ItemsImages.PotionImages[0];
            Item2PictureBox.Image = ItemsImages.PotionImages[1];
            MoneyPictureBox.Image = Properties.Resources.Money;
            HomeButton.Text = "";
            HomeButton.Image = Properties.Resources.Home;
        }

        public void UpdateCountersUI()
        {
            MoneyCounterLabel.Text = player.getMoney().ToString();
            Item1CounterLabel.Text = player.getHPotionCount().ToString();
            Item2CounterLabel.Text = player.getDPotionCount().ToString();
        }
        private void HomeButton_Click(object sender, EventArgs e)
        {
            this.panelContent.Controls.Clear();
            this.panelContent.Controls.Add(homePage);
            if (this.player.skinIndex > 0)
            {
                homePage.InvButton2.Enabled = true;
            }
        }


    }
}
