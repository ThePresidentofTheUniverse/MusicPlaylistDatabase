namespace MusicPlaylistDatabase
{
    partial class frmMusicPlayList
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMusicPlayList));
            picPlayListImage = new PictureBox();
            btnOpenPlayList = new Button();
            btnModifyPlayList = new Button();
            btnCreateNewPlayList = new Button();
            btnNextPlayListRight = new Button();
            btnNextPlayListLeft = new Button();
            txtPlayListName = new TextBox();
            btnSettings = new Button();
            ((System.ComponentModel.ISupportInitialize)picPlayListImage).BeginInit();
            SuspendLayout();
            // 
            // picPlayListImage
            // 
            picPlayListImage.ErrorImage = (Image)resources.GetObject("picPlayListImage.ErrorImage");
            picPlayListImage.InitialImage = (Image)resources.GetObject("picPlayListImage.InitialImage");
            picPlayListImage.Location = new Point(91, 57);
            picPlayListImage.Name = "picPlayListImage";
            picPlayListImage.Size = new Size(200, 200);
            picPlayListImage.TabIndex = 0;
            picPlayListImage.TabStop = false;
            // 
            // btnOpenPlayList
            // 
            btnOpenPlayList.Location = new Point(124, 263);
            btnOpenPlayList.Name = "btnOpenPlayList";
            btnOpenPlayList.Size = new Size(127, 23);
            btnOpenPlayList.TabIndex = 1;
            btnOpenPlayList.Text = "Open PlayList";
            btnOpenPlayList.UseVisualStyleBackColor = true;
            btnOpenPlayList.Click += btnOpenPlayList_Click;
            // 
            // btnModifyPlayList
            // 
            btnModifyPlayList.Location = new Point(124, 292);
            btnModifyPlayList.Name = "btnModifyPlayList";
            btnModifyPlayList.Size = new Size(127, 23);
            btnModifyPlayList.TabIndex = 2;
            btnModifyPlayList.Text = "Modify PlayList...";
            btnModifyPlayList.UseVisualStyleBackColor = true;
            btnModifyPlayList.Click += btnModifyPlayList_Click;
            // 
            // btnCreateNewPlayList
            // 
            btnCreateNewPlayList.Location = new Point(112, 326);
            btnCreateNewPlayList.Name = "btnCreateNewPlayList";
            btnCreateNewPlayList.Size = new Size(148, 23);
            btnCreateNewPlayList.TabIndex = 3;
            btnCreateNewPlayList.Text = "+ Create New PlayList";
            btnCreateNewPlayList.UseVisualStyleBackColor = true;
            btnCreateNewPlayList.Click += btnCreateNewPlayList_Click;
            // 
            // btnNextPlayListRight
            // 
            btnNextPlayListRight.Location = new Point(319, 117);
            btnNextPlayListRight.Name = "btnNextPlayListRight";
            btnNextPlayListRight.Size = new Size(34, 67);
            btnNextPlayListRight.TabIndex = 4;
            btnNextPlayListRight.Text = ">";
            btnNextPlayListRight.UseVisualStyleBackColor = true;
            btnNextPlayListRight.Click += btnNextPlayListRight_Click;
            // 
            // btnNextPlayListLeft
            // 
            btnNextPlayListLeft.Location = new Point(25, 117);
            btnNextPlayListLeft.Name = "btnNextPlayListLeft";
            btnNextPlayListLeft.Size = new Size(34, 67);
            btnNextPlayListLeft.TabIndex = 5;
            btnNextPlayListLeft.Text = "<";
            btnNextPlayListLeft.UseVisualStyleBackColor = true;
            btnNextPlayListLeft.Click += btnNextPlayListLeft_Click;
            // 
            // txtPlayListName
            // 
            txtPlayListName.Location = new Point(91, 28);
            txtPlayListName.Name = "txtPlayListName";
            txtPlayListName.ReadOnly = true;
            txtPlayListName.Size = new Size(200, 23);
            txtPlayListName.TabIndex = 7;
            txtPlayListName.Text = "No PlayList Found!";
            txtPlayListName.TextAlign = HorizontalAlignment.Center;
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(12, 326);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(75, 23);
            btnSettings.TabIndex = 8;
            btnSettings.Text = "&Settings";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // frmMusicPlayList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 361);
            Controls.Add(btnSettings);
            Controls.Add(txtPlayListName);
            Controls.Add(btnNextPlayListLeft);
            Controls.Add(btnNextPlayListRight);
            Controls.Add(btnCreateNewPlayList);
            Controls.Add(btnModifyPlayList);
            Controls.Add(btnOpenPlayList);
            Controls.Add(picPlayListImage);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMusicPlayList";
            Text = "POTU's Music Player";
            Load += frmMusicPlayList_Load;
            ((System.ComponentModel.ISupportInitialize)picPlayListImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPlayListImage;
        private Button btnOpenPlayList;
        private Button btnModifyPlayList;
        private Button btnCreateNewPlayList;
        private Button btnNextPlayListRight;
        private Button btnNextPlayListLeft;
        private TextBox txtPlayListName;
        private Button btnSettings;
    }
}
