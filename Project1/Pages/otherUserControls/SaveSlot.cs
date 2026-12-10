using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project1.Pages.otherUserControls
{
    public partial class SaveSlot : UserControl
    {
        public int Index;
        private Form1 mainForm;

        public SaveSlot(Form1 mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
        }
        public void SetSave(string name, string info, Image preview)
        {
            lblSaveName.Text = name;
            lblSaveInfo.Text = info;
            pbPreview.Image = preview;
            this.mainForm.homePage.varplay = 1;
        }

        public void SetActive(bool active)
        {
            btnLoad.Enabled = active;
            btnDelete.Enabled = active;
            if (active)
            {
                lblSaveName.ForeColor = Color.White;
                lblSaveInfo.ForeColor = Color.White;
            }
            else
            {
                lblSaveName.ForeColor = Color.Gray;
                lblSaveInfo.ForeColor = Color.Gray;
            }
        }
    }
}