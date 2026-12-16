using Project1;
using Project1.Entities.shopItems;
using Project1.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1.Pages
{
    public partial class charactercreation : UserControl
    {
        Form1 mainForm;
        Player player;
        private HeroAnimator _tankAnimator;
        private HeroAnimator _mageAnimator;
        public charactercreation(Form1 mainForm, Player player)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            this.player = player;




            string animDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "animations");
            _tankAnimator = new HeroAnimator(TankPictureBox, animDir, mainForm);
            _mageAnimator = new HeroAnimator(MagePictureBox, animDir, mainForm);

            _tankAnimator.ShowWarriorIdleOnce();
            _mageAnimator.ShowMageIdleOnce();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a name");
                return;
            }

            if (PlayerImgVarRadioButton1.Checked)
            {
                this.mainForm.player.skinIndex = 1;
            }
            else if (PlayerImgVarRadioButton2.Checked)
            {
                this.mainForm.player.skinIndex = 2;
            }
            else
            {
                MessageBox.Show("Please select a skin");
                return;
            }
            this.mainForm.homePage.varplay = 1;
            this.mainForm.player.SetName(textBox1.Text);
            this.mainForm.MoneyCounterLabel.Text = this.mainForm.player.getMoney().ToString();
            this.mainForm.Item1CounterLabel.Text = this.mainForm.player.getHPotionCount().ToString();
            this.mainForm.Item2CounterLabel.Text = this.mainForm.player.getDPotionCount().ToString();
            MessageBox.Show("First, choose ur loadout ");
            this.mainForm.panelContent.Controls.Clear();
            this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));

        }
    }
}

    

