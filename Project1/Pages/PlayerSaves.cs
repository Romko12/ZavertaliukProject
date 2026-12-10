using Newtonsoft.Json;
using Project1.Pages.otherUserControls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Project1.Pages
{
    public partial class PlayerSaves : UserControl
    {
        private readonly List<SaveSlot> saveSlots = new List<SaveSlot>();
        private Form1 mainForm;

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
            for (int i = 0; i < saveSlots.Count; i++)
            {
                SaveSlot slot = saveSlots[i];
                string path = GetSavePath(i);

                if (File.Exists(path))
                {
                    string text = File.ReadAllText(path);
                    Player playerSave = JsonConvert.DeserializeObject<Player>(text);
                    string date = File.GetLastWriteTime(path).ToString("dd.MM.yyyy HH:mm");

                    slot.SetSave("Save " + (i + 1),
                        "Money: " + playerSave.getMoney() + " | " + date, null);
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
            for (int i = 0; i < saveSlots.Count; i++)
            {
                string path = GetSavePath(i);
                string text = JsonConvert.SerializeObject(this.mainForm.player, Formatting.Indented);
                File.WriteAllText(path, text);
                RefreshSlots();
                return;
            }
        }

        private void LoadButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            SaveSlot slot = (SaveSlot)button.Parent;

            string text = File.ReadAllText(GetSavePath(slot.Index));
            Player loaded = JsonConvert.DeserializeObject<Player>(text);
            this.mainForm.player = loaded;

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