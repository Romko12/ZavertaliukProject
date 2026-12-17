namespace Project1.Pages
{
    partial class FightPage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.progressBar2 = new System.Windows.Forms.ProgressBar();
            this.LowDamageButton = new System.Windows.Forms.Button();
            this.HightDamageButton = new System.Windows.Forms.Button();
            this.Potion1Button = new System.Windows.Forms.Button();
            this.Potion2Button = new System.Windows.Forms.Button();
            this.EnemyPictureBox = new System.Windows.Forms.PictureBox();
            this.PlayerPictureBox = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.richTextBox = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelBar = new System.Windows.Forms.Panel();
            this.panelPerfectZone = new System.Windows.Forms.Panel();
            this.panelCursor = new System.Windows.Forms.Panel();
            this.timerDodge = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.EnemyPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PlayerPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(25, 12);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(199, 32);
            this.progressBar1.TabIndex = 8;
            // 
            // progressBar2
            // 
            this.progressBar2.Location = new System.Drawing.Point(759, 12);
            this.progressBar2.Name = "progressBar2";
            this.progressBar2.Size = new System.Drawing.Size(199, 32);
            this.progressBar2.TabIndex = 9;
            // 
            // LowDamageButton
            // 
            this.LowDamageButton.Location = new System.Drawing.Point(25, 440);
            this.LowDamageButton.Name = "LowDamageButton";
            this.LowDamageButton.Size = new System.Drawing.Size(43, 40);
            this.LowDamageButton.TabIndex = 10;
            this.LowDamageButton.Text = "low";
            this.LowDamageButton.UseVisualStyleBackColor = true;
            this.LowDamageButton.Click += new System.EventHandler(this.LowDamageButton_Click);
            // 
            // HightDamageButton
            // 
            this.HightDamageButton.Location = new System.Drawing.Point(74, 440);
            this.HightDamageButton.Name = "HightDamageButton";
            this.HightDamageButton.Size = new System.Drawing.Size(43, 40);
            this.HightDamageButton.TabIndex = 11;
            this.HightDamageButton.Text = "High";
            this.HightDamageButton.UseVisualStyleBackColor = true;
            this.HightDamageButton.Click += new System.EventHandler(this.HightDamageButton_Click);
            // 
            // Potion1Button
            // 
            this.Potion1Button.Location = new System.Drawing.Point(132, 440);
            this.Potion1Button.Name = "Potion1Button";
            this.Potion1Button.Size = new System.Drawing.Size(43, 40);
            this.Potion1Button.TabIndex = 12;
            this.Potion1Button.Text = "Heal";
            this.Potion1Button.UseVisualStyleBackColor = true;
            this.Potion1Button.Click += new System.EventHandler(this.Potion1Button_Click);
            // 
            // Potion2Button
            // 
            this.Potion2Button.Location = new System.Drawing.Point(181, 440);
            this.Potion2Button.Name = "Potion2Button";
            this.Potion2Button.Size = new System.Drawing.Size(43, 40);
            this.Potion2Button.TabIndex = 13;
            this.Potion2Button.Text = "Damage";
            this.Potion2Button.UseVisualStyleBackColor = true;
            this.Potion2Button.Click += new System.EventHandler(this.Potion2Button_Click);
            // 
            // EnemyPictureBox
            // 
            this.EnemyPictureBox.Location = new System.Drawing.Point(759, 50);
            this.EnemyPictureBox.Name = "EnemyPictureBox";
            this.EnemyPictureBox.Size = new System.Drawing.Size(199, 367);
            this.EnemyPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.EnemyPictureBox.TabIndex = 2;
            this.EnemyPictureBox.TabStop = false;
            // 
            // PlayerPictureBox
            // 
            this.PlayerPictureBox.Location = new System.Drawing.Point(25, 50);
            this.PlayerPictureBox.Name = "PlayerPictureBox";
            this.PlayerPictureBox.Size = new System.Drawing.Size(199, 367);
            this.PlayerPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PlayerPictureBox.TabIndex = 1;
            this.PlayerPictureBox.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::Project1.Properties.Resources.Fight_page;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(984, 493);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // richTextBox
            // 
            this.richTextBox.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.richTextBox.Location = new System.Drawing.Point(364, 50);
            this.richTextBox.Name = "richTextBox";
            this.richTextBox.Size = new System.Drawing.Size(258, 367);
            this.richTextBox.TabIndex = 15;
            this.richTextBox.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Rockwell", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(443, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 27);
            this.label1.TabIndex = 16;
            this.label1.Text = "Console";
            // 
            // panelBar
            // 
            this.panelBar.BackColor = System.Drawing.Color.DimGray;
            this.panelBar.Controls.Add(this.panelPerfectZone);
            this.panelBar.Controls.Add(this.panelCursor);
            this.panelBar.Location = new System.Drawing.Point(312, 438);
            this.panelBar.Name = "panelBar";
            this.panelBar.Size = new System.Drawing.Size(360, 20);
            this.panelBar.TabIndex = 17;
            this.panelBar.Visible = false;
            // 
            // panelPerfectZone
            // 
            this.panelPerfectZone.BackColor = System.Drawing.Color.LimeGreen;
            this.panelPerfectZone.Location = new System.Drawing.Point(168, 0);
            this.panelPerfectZone.Name = "panelPerfectZone";
            this.panelPerfectZone.Size = new System.Drawing.Size(24, 20);
            this.panelPerfectZone.TabIndex = 0;
            this.panelPerfectZone.Visible = false;
            // 
            // panelCursor
            // 
            this.panelCursor.BackColor = System.Drawing.Color.White;
            this.panelCursor.Location = new System.Drawing.Point(0, -3);
            this.panelCursor.Name = "panelCursor";
            this.panelCursor.Size = new System.Drawing.Size(10, 26);
            this.panelCursor.TabIndex = 1;
            this.panelCursor.Visible = false;
            // 
            // timerDodge
            // 
            this.timerDodge.Interval = 15;
            // 
            // FightPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panelBar);
            this.Controls.Add(this.richTextBox);
            this.Controls.Add(this.Potion2Button);
            this.Controls.Add(this.Potion1Button);
            this.Controls.Add(this.HightDamageButton);
            this.Controls.Add(this.LowDamageButton);
            this.Controls.Add(this.progressBar2);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.EnemyPictureBox);
            this.Controls.Add(this.PlayerPictureBox);
            this.Controls.Add(this.pictureBox1);
            this.Font = new System.Drawing.Font("Rockwell", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FightPage";
            this.Size = new System.Drawing.Size(984, 493);
            ((System.ComponentModel.ISupportInitialize)(this.EnemyPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PlayerPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox PlayerPictureBox;
        private System.Windows.Forms.PictureBox EnemyPictureBox;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.ProgressBar progressBar2;
        private System.Windows.Forms.Button LowDamageButton;
        private System.Windows.Forms.Button HightDamageButton;
        private System.Windows.Forms.Button Potion1Button;
        private System.Windows.Forms.Button Potion2Button;
        private System.Windows.Forms.RichTextBox richTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelBar;
        private System.Windows.Forms.Panel panelPerfectZone;
        private System.Windows.Forms.Panel panelCursor;
        private System.Windows.Forms.Timer timerDodge;
    }
}