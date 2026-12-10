namespace Project1.Pages.otherUserControls
{
    partial class SaveSlot
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.lblSaveName = new System.Windows.Forms.Label();
            this.lblSaveInfo = new System.Windows.Forms.Label();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // pbPreview
            // 
            this.pbPreview.BackColor = System.Drawing.Color.Black;
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Location = new System.Drawing.Point(3, 3);
            this.pbPreview.Name = "pbPreview";
            this.pbPreview.Size = new System.Drawing.Size(54, 54);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPreview.TabIndex = 0;
            this.pbPreview.TabStop = false;
            // 
            // lblSaveName
            // 
            this.lblSaveName.AutoSize = true;
            this.lblSaveName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblSaveName.ForeColor = System.Drawing.Color.White;
            this.lblSaveName.Location = new System.Drawing.Point(66, 6);
            this.lblSaveName.Name = "lblSaveName";
            this.lblSaveName.Size = new System.Drawing.Size(49, 20);
            this.lblSaveName.TabIndex = 1;
            this.lblSaveName.Text = "Save";
            // 
            // lblSaveInfo
            // 
            this.lblSaveInfo.AutoSize = true;
            this.lblSaveInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSaveInfo.ForeColor = System.Drawing.Color.White;
            this.lblSaveInfo.Location = new System.Drawing.Point(68, 34);
            this.lblSaveInfo.Name = "lblSaveInfo";
            this.lblSaveInfo.Size = new System.Drawing.Size(35, 15);
            this.lblSaveInfo.TabIndex = 2;
            this.lblSaveInfo.Text = "Інфо";
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.Gainsboro;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.ForeColor = System.Drawing.Color.Black;
            this.btnLoad.Location = new System.Drawing.Point(671, 9);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(134, 43);
            this.btnLoad.TabIndex = 3;
            this.btnLoad.Text = "Import Character";
            this.btnLoad.UseCompatibleTextRendering = true;
            this.btnLoad.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Gainsboro;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Rockwell", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.Black;
            this.btnDelete.Location = new System.Drawing.Point(825, 9);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(141, 43);
            this.btnDelete.TabIndex = 4;
            this.btnDelete.Text = "Delete save";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // SaveSlot
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.Controls.Add(this.pbPreview);
            this.Controls.Add(this.lblSaveName);
            this.Controls.Add(this.lblSaveInfo);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnDelete);
            this.Font = new System.Drawing.Font("Rockwell", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "SaveSlot";
            this.Size = new System.Drawing.Size(984, 60);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.Label lblSaveName;
        private System.Windows.Forms.Label lblSaveInfo;
        public System.Windows.Forms.Button btnLoad;
        public System.Windows.Forms.Button btnDelete;
    }
}