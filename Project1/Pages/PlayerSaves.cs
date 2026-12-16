using Newtonsoft.Json;
using Project1.Pages.otherUserControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Project1.Pages
{
    public partial class PlayerSaves : UserControl
    {
        private readonly List<SaveSlot> saveSlots = new List<SaveSlot>();
        private Form1 mainForm;
        private HeroAnimator _tankAnimator;
        private HeroAnimator _mageAnimator;

        public PlayerSaves(Form1 mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
            CreateSaveSlots();
            RefreshSlots();
            flowSaves.MouseEnter += FlowSaves_MouseEnter;
        }

        private string GetSaveFolder()
        {
            string folder = Path.Combine(Application.StartupPath, "Saves");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            return folder;
        }

        private string GetSavePath(int index)
        {
            return Path.Combine(GetSaveFolder(), "save" + index + ".json");
        }
        private static Image LoadGif(string folder, string file)
        {
            byte[] bytes = File.ReadAllBytes(Path.Combine(folder, file));
            return Image.FromStream(new MemoryStream(bytes));
        }

        private void CreateSaveSlots()
        {
            for (int i = 0; i < 9; i++)
            {
                SaveSlot slot = new SaveSlot(this.mainForm);
                slot.Index = i;

                slot.btnLoad.Click += LoadButton_Click;
                slot.btnDelete.Click += DeleteButton_Click;

                saveSlots.Add(slot);
                flowSaves.Controls.Add(slot);
            }
        }
        private void RefreshSlots()
        {
            string animDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "animations");
            Image tankIdle = LoadGif(animDir, "tank_idle.gif");
            Image mageIdle = LoadGif(animDir, "mage_idle.gif");

            for (int i = 0; i < saveSlots.Count; i++)
            {
                SaveSlot slot = saveSlots[i];
                string path = GetSavePath(i);

                if (File.Exists(path))
                {
                    string text = File.ReadAllText(path);
                    Player playerSave = JsonConvert.DeserializeObject<Player>(text);
                    string date = File.GetLastWriteTime(path).ToString("dd.MM.yyyy HH:mm");

                    Image playerImage = (playerSave.skinIndex == 2) ? mageIdle : tankIdle;

                    slot.SetSave("Save " + (i + 1),
                        "Money: " + playerSave.getMoney() + " | " + date, playerImage);
                    slot.btnLoad.Enabled = true;
                    slot.btnDelete.Enabled = true;
                }
                else
                {
                    slot.SetSave("Save " + (i + 1), "Empty slot", null);
                    slot.btnLoad.Enabled = false;
                    slot.btnDelete.Enabled = false;
                }
            }
        }
        private void CreateSaveButton_Click(object sender, EventArgs e)
        {
            int target = 0;

            for (int i = 0; i < saveSlots.Count; i++)
            {
                if (!File.Exists(GetSavePath(i)))
                {
                    target = i; 
                    break;
                }
            }

            string text = JsonConvert.SerializeObject(this.mainForm.player, Formatting.Indented);
            File.WriteAllText(GetSavePath(target), text);
            RefreshSlots();
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            SaveSlot slot = (SaveSlot)button.Parent;

            string text = File.ReadAllText(GetSavePath(slot.Index));
            Player loaded = JsonConvert.DeserializeObject<Player>(text);
            this.mainForm.player = loaded;
            this.mainForm.homePage.varplay = 1;
            this.mainForm.homePage.InvButton2.Enabled = true;
            MessageBox.Show("Save " + (slot.Index + 1) + " loaded");
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            SaveSlot slot = (SaveSlot)button.Parent;

            if (MessageBox.Show("Are u sure u want to delete save ?" + (slot.Index + 1) + "?", "Delete Save",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                File.Delete(GetSavePath(slot.Index));
                RefreshSlots();
            }
        }

        private void FlowSaves_MouseEnter(object sender, EventArgs e)
        {
            flowSaves.Focus();
        }
    }
}