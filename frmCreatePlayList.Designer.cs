namespace MusicPlaylistDatabase
{
    partial class frmCreatePlayList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCreatePlayList));
            btnCreatePlayList = new Button();
            txtPlayListName = new TextBox();
            btnFileDialougeOpener = new Button();
            txtShowFilePath = new TextBox();
            lblPlayListName = new Label();
            lblSelectAnImage = new Label();
            picShowSelectedImage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picShowSelectedImage).BeginInit();
            SuspendLayout();
            // 
            // btnCreatePlayList
            // 
            btnCreatePlayList.Location = new Point(302, 118);
            btnCreatePlayList.Name = "btnCreatePlayList";
            btnCreatePlayList.Size = new Size(100, 23);
            btnCreatePlayList.TabIndex = 0;
            btnCreatePlayList.Text = "Create Playlist";
            btnCreatePlayList.UseVisualStyleBackColor = true;
            btnCreatePlayList.Click += btnCreatePlayList_Click;
            // 
            // txtPlayListName
            // 
            txtPlayListName.Location = new Point(12, 36);
            txtPlayListName.Name = "txtPlayListName";
            txtPlayListName.Size = new Size(198, 23);
            txtPlayListName.TabIndex = 1;
            // 
            // btnFileDialougeOpener
            // 
            btnFileDialougeOpener.Location = new Point(12, 118);
            btnFileDialougeOpener.Name = "btnFileDialougeOpener";
            btnFileDialougeOpener.Size = new Size(115, 23);
            btnFileDialougeOpener.TabIndex = 2;
            btnFileDialougeOpener.Text = "Select a File...";
            btnFileDialougeOpener.UseVisualStyleBackColor = true;
            btnFileDialougeOpener.Click += btnFileDialougeOpener_Click;
            // 
            // txtShowFilePath
            // 
            txtShowFilePath.Location = new Point(12, 89);
            txtShowFilePath.Name = "txtShowFilePath";
            txtShowFilePath.ReadOnly = true;
            txtShowFilePath.Size = new Size(284, 23);
            txtShowFilePath.TabIndex = 3;
            // 
            // lblPlayListName
            // 
            lblPlayListName.AutoSize = true;
            lblPlayListName.Location = new Point(12, 18);
            lblPlayListName.Name = "lblPlayListName";
            lblPlayListName.Size = new Size(85, 15);
            lblPlayListName.TabIndex = 4;
            lblPlayListName.Text = "PlayList Name:";
            // 
            // lblSelectAnImage
            // 
            lblSelectAnImage.AutoSize = true;
            lblSelectAnImage.Location = new Point(12, 71);
            lblSelectAnImage.Name = "lblSelectAnImage";
            lblSelectAnImage.Size = new Size(226, 15);
            lblSelectAnImage.TabIndex = 5;
            lblSelectAnImage.Text = "Select an Image To Represent the PlayList:";
            // 
            // picShowSelectedImage
            // 
            picShowSelectedImage.Location = new Point(302, 12);
            picShowSelectedImage.Name = "picShowSelectedImage";
            picShowSelectedImage.Size = new Size(100, 100);
            picShowSelectedImage.TabIndex = 6;
            picShowSelectedImage.TabStop = false;
            // 
            // frmCreatePlayList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(407, 157);
            Controls.Add(picShowSelectedImage);
            Controls.Add(lblSelectAnImage);
            Controls.Add(lblPlayListName);
            Controls.Add(txtShowFilePath);
            Controls.Add(btnFileDialougeOpener);
            Controls.Add(txtPlayListName);
            Controls.Add(btnCreatePlayList);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmCreatePlayList";
            Text = "Create PlayList";
            ((System.ComponentModel.ISupportInitialize)picShowSelectedImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCreatePlayList;
        private TextBox txtPlayListName;
        private Button btnFileDialougeOpener;
        private TextBox txtShowFilePath;
        private Label lblPlayListName;
        private Label lblSelectAnImage;
        private PictureBox picShowSelectedImage;
    }
}