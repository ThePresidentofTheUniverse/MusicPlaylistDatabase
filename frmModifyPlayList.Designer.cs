namespace MusicPlaylistDatabase
{
    partial class frmModifyPlayList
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmModifyPlayList));
            txtUpdateName = new TextBox();
            txtUpdatePicture = new TextBox();
            lblUpdateName = new Label();
            lblUpdateImage = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            picUpdatePicture = new PictureBox();
            btnSaveChanges = new Button();
            btnChangeImage = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)picUpdatePicture).BeginInit();
            SuspendLayout();
            // 
            // txtUpdateName
            // 
            txtUpdateName.Location = new Point(12, 44);
            txtUpdateName.Name = "txtUpdateName";
            txtUpdateName.Size = new Size(228, 23);
            txtUpdateName.TabIndex = 0;
            // 
            // txtUpdatePicture
            // 
            txtUpdatePicture.Location = new Point(12, 116);
            txtUpdatePicture.Name = "txtUpdatePicture";
            txtUpdatePicture.ReadOnly = true;
            txtUpdatePicture.Size = new Size(334, 23);
            txtUpdatePicture.TabIndex = 1;
            // 
            // lblUpdateName
            // 
            lblUpdateName.AutoSize = true;
            lblUpdateName.Location = new Point(12, 26);
            lblUpdateName.Name = "lblUpdateName";
            lblUpdateName.Size = new Size(145, 15);
            lblUpdateName.TabIndex = 2;
            lblUpdateName.Text = "Update playList name To...";
            // 
            // lblUpdateImage
            // 
            lblUpdateImage.AutoSize = true;
            lblUpdateImage.Location = new Point(12, 94);
            lblUpdateImage.Name = "lblUpdateImage";
            lblUpdateImage.Size = new Size(104, 15);
            lblUpdateImage.TabIndex = 3;
            lblUpdateImage.Text = "Update Image to...";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // picUpdatePicture
            // 
            picUpdatePicture.Location = new Point(246, 9);
            picUpdatePicture.Name = "picUpdatePicture";
            picUpdatePicture.Size = new Size(100, 100);
            picUpdatePicture.TabIndex = 4;
            picUpdatePicture.TabStop = false;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Location = new Point(220, 218);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(127, 23);
            btnSaveChanges.TabIndex = 5;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = true;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // btnChangeImage
            // 
            btnChangeImage.Location = new Point(12, 145);
            btnChangeImage.Name = "btnChangeImage";
            btnChangeImage.Size = new Size(112, 23);
            btnChangeImage.TabIndex = 6;
            btnChangeImage.Text = "Change Image...";
            btnChangeImage.UseVisualStyleBackColor = true;
            btnChangeImage.Click += btnChangeImage_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(12, 218);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += button1_Click;
            // 
            // frmModifyPlayList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(359, 253);
            ControlBox = false;
            Controls.Add(btnCancel);
            Controls.Add(btnChangeImage);
            Controls.Add(btnSaveChanges);
            Controls.Add(picUpdatePicture);
            Controls.Add(lblUpdateImage);
            Controls.Add(lblUpdateName);
            Controls.Add(txtUpdatePicture);
            Controls.Add(txtUpdateName);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmModifyPlayList";
            Text = "Modify PlayList";
            ((System.ComponentModel.ISupportInitialize)picUpdatePicture).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUpdateName;
        private TextBox txtUpdatePicture;
        private Label lblUpdateName;
        private Label lblUpdateImage;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private PictureBox picUpdatePicture;
        private Button btnSaveChanges;
        private Button btnChangeImage;
        private Button btnCancel;
    }
}