namespace Project1.Pages
{
    partial class PlayerSaves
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
            this.flowSaves = new System.Windows.Forms.FlowLayoutPanel();
            this.CreateSaveButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // flowSaves
            // 
            this.flowSaves.AutoScroll = true;
            this.flowSaves.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowSaves.Location = new System.Drawing.Point(0, 97);
            this.flowSaves.Name = "flowSaves";
            this.flowSaves.Size = new System.Drawing.Size(984, 396);
            this.flowSaves.TabIndex = 0;
            this.flowSaves.WrapContents = false;
            // 
            // CreateSaveButton
            // 
            this.CreateSaveButton.Font = new System.Drawing.Font("Rockwell", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CreateSaveButton.Location = new System.Drawing.Point(352, 20);
            this.CreateSaveButton.Name = "CreateSaveButton";
            this.CreateSaveButton.Size = new System.Drawing.Size(281, 59);
            this.CreateSaveButton.TabIndex = 1;
            this.CreateSaveButton.Text = "Create save";
            this.CreateSaveButton.UseVisualStyleBackColor = true;
            this.CreateSaveButton.Click += new System.EventHandler(this.CreateSaveButton_Click);
            // 
            // PlayerSaves
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Controls.Add(this.CreateSaveButton);
            this.Controls.Add(this.flowSaves);
            this.Font = new System.Drawing.Font("Rockwell", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "PlayerSaves";
            this.Size = new System.Drawing.Size(984, 493);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowSaves;
        private System.Windows.Forms.Button CreateSaveButton;
    }
}
