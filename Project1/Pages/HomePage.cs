using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace Project1.Pages
{
    public partial class HomePage : UserControl
    {
        Form1 mainForm;
        Player player;
        public HomePage(Form1 mainForm, Player player)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            this.player = player;

        }
        public int varplay = 0;
        private void playButton_Click(object sender, EventArgs e)
        {

            if (this.varplay == 0)
            {
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.panelContent.Controls.Add(new charactercreation(this.mainForm, this.player));
            }
            else
            {
                this.mainForm.panelContent.Controls.Clear();
                this.mainForm.mapPage = new MapPage(this.mainForm, this.mainForm.player);
                this.mainForm.panelContent.Controls.Add(this.mainForm.mapPage);
            }
        }

        private void InvButton2_Click(object sender, EventArgs e)
        {
            this.mainForm.panelContent.Controls.Clear();
            this.mainForm.panelContent.Controls.Add(new InventoryPage(this.mainForm.player, this.mainForm));
        }

        private void SavesButton_Click(object sender, EventArgs e)
        {
            Pages.PlayerSaves savesPage = new Pages.PlayerSaves(this.mainForm);
            this.mainForm.panelContent.Controls.Clear();
            this.mainForm.panelContent.Controls.Add(savesPage);
        }

        private void QuitButton_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to quit?", "Quit", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}