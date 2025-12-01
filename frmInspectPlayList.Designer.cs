namespace MusicPlaylistDatabase
{
    partial class frmInspectPlayList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInspectPlayList));
            picPlayListImage = new PictureBox();
            btnPlayPauseAudio = new Button();
            dgvSongList = new DataGridView();
            lblIgnore = new Label();
            lblIgnore2 = new Label();
            txtPlayListName = new TextBox();
            lblTimeDuration = new Label();
            lblTotalTracks = new Label();
            btnAddSongs = new Button();
            btnDeletePlayList = new Button();
            btnPrevSong = new Button();
            btnNextSong = new Button();
            txtCurrentSong = new TextBox();
            btnReOrganize = new Button();
            ((System.ComponentModel.ISupportInitialize)picPlayListImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSongList).BeginInit();
            SuspendLayout();
            // 
            // picPlayListImage
            // 
            picPlayListImage.Location = new Point(12, 12);
            picPlayListImage.Name = "picPlayListImage";
            picPlayListImage.Size = new Size(200, 200);
            picPlayListImage.TabIndex = 0;
            picPlayListImage.TabStop = false;
            // 
            // btnPlayPauseAudio
            // 
            btnPlayPauseAudio.Location = new Point(47, 277);
            btnPlayPauseAudio.Name = "btnPlayPauseAudio";
            btnPlayPauseAudio.Size = new Size(114, 23);
            btnPlayPauseAudio.TabIndex = 1;
            btnPlayPauseAudio.Text = "Start PlayList";
            btnPlayPauseAudio.UseVisualStyleBackColor = true;
            btnPlayPauseAudio.Click += btnPlayPauseAudio_Click;
            // 
            // dgvSongList
            // 
            dgvSongList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSongList.Location = new Point(218, 12);
            dgvSongList.Name = "dgvSongList";
            dgvSongList.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            dgvSongList.Size = new Size(805, 426);
            dgvSongList.TabIndex = 2;
            dgvSongList.UserDeletingRow += dgvSongList_UserDeletingRow;
            // 
            // lblIgnore
            // 
            lblIgnore.AutoSize = true;
            lblIgnore.Location = new Point(12, 244);
            lblIgnore.Name = "lblIgnore";
            lblIgnore.Size = new Size(90, 15);
            lblIgnore.TabIndex = 3;
            lblIgnore.Text = "PlayList Length:";
            // 
            // lblIgnore2
            // 
            lblIgnore2.AutoSize = true;
            lblIgnore2.Location = new Point(12, 259);
            lblIgnore2.Name = "lblIgnore2";
            lblIgnore2.Size = new Size(70, 15);
            lblIgnore2.TabIndex = 4;
            lblIgnore2.Text = "Total Tracks:";
            // 
            // txtPlayListName
            // 
            txtPlayListName.Location = new Point(12, 218);
            txtPlayListName.Name = "txtPlayListName";
            txtPlayListName.ReadOnly = true;
            txtPlayListName.Size = new Size(200, 23);
            txtPlayListName.TabIndex = 5;
            txtPlayListName.Text = "No PlayList Found!";
            txtPlayListName.TextAlign = HorizontalAlignment.Center;
            // 
            // lblTimeDuration
            // 
            lblTimeDuration.AutoSize = true;
            lblTimeDuration.Location = new Point(108, 244);
            lblTimeDuration.Name = "lblTimeDuration";
            lblTimeDuration.Size = new Size(92, 15);
            lblTimeDuration.TabIndex = 6;
            lblTimeDuration.Text = "No Time Found.";
            // 
            // lblTotalTracks
            // 
            lblTotalTracks.AutoSize = true;
            lblTotalTracks.Location = new Point(108, 259);
            lblTotalTracks.Name = "lblTotalTracks";
            lblTotalTracks.Size = new Size(98, 15);
            lblTotalTracks.TabIndex = 7;
            lblTotalTracks.Text = "No Tracks Found.";
            // 
            // btnAddSongs
            // 
            btnAddSongs.Location = new Point(47, 386);
            btnAddSongs.Name = "btnAddSongs";
            btnAddSongs.Size = new Size(114, 23);
            btnAddSongs.TabIndex = 8;
            btnAddSongs.Text = "Add Song(s)";
            btnAddSongs.UseVisualStyleBackColor = true;
            btnAddSongs.Click += btnAddSongs_Click;
            // 
            // btnDeletePlayList
            // 
            btnDeletePlayList.Location = new Point(47, 415);
            btnDeletePlayList.Name = "btnDeletePlayList";
            btnDeletePlayList.Size = new Size(114, 23);
            btnDeletePlayList.TabIndex = 9;
            btnDeletePlayList.Text = "Delete PlayList";
            btnDeletePlayList.UseVisualStyleBackColor = true;
            btnDeletePlayList.Click += btnDeletePlayList_Click;
            // 
            // btnPrevSong
            // 
            btnPrevSong.Location = new Point(382, 441);
            btnPrevSong.Name = "btnPrevSong";
            btnPrevSong.Size = new Size(34, 23);
            btnPrevSong.TabIndex = 13;
            btnPrevSong.Text = "<";
            btnPrevSong.UseVisualStyleBackColor = true;
            btnPrevSong.Click += btnPrevSong_Click;
            // 
            // btnNextSong
            // 
            btnNextSong.Location = new Point(813, 440);
            btnNextSong.Name = "btnNextSong";
            btnNextSong.Size = new Size(34, 23);
            btnNextSong.TabIndex = 14;
            btnNextSong.Text = ">";
            btnNextSong.UseVisualStyleBackColor = true;
            btnNextSong.Click += btnNextSong_Click;
            // 
            // txtCurrentSong
            // 
            txtCurrentSong.Location = new Point(466, 441);
            txtCurrentSong.Name = "txtCurrentSong";
            txtCurrentSong.ReadOnly = true;
            txtCurrentSong.Size = new Size(300, 23);
            txtCurrentSong.TabIndex = 15;
            txtCurrentSong.Text = "No Song Is Playing";
            txtCurrentSong.TextAlign = HorizontalAlignment.Center;
            // 
            // btnReOrganize
            // 
            btnReOrganize.Location = new Point(47, 329);
            btnReOrganize.Name = "btnReOrganize";
            btnReOrganize.Size = new Size(114, 23);
            btnReOrganize.TabIndex = 16;
            btnReOrganize.Text = "Re-Organize PlayList";
            btnReOrganize.UseVisualStyleBackColor = true;
            btnReOrganize.Click += btnReOrganize_Click;
            // 
            // frmInspectPlayList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 548);
            Controls.Add(btnReOrganize);
            Controls.Add(txtCurrentSong);
            Controls.Add(btnNextSong);
            Controls.Add(btnPrevSong);
            Controls.Add(btnDeletePlayList);
            Controls.Add(btnAddSongs);
            Controls.Add(lblTotalTracks);
            Controls.Add(lblTimeDuration);
            Controls.Add(txtPlayListName);
            Controls.Add(lblIgnore2);
            Controls.Add(lblIgnore);
            Controls.Add(dgvSongList);
            Controls.Add(btnPlayPauseAudio);
            Controls.Add(picPlayListImage);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmInspectPlayList";
            Text = "Inspect PlayList";
            ((System.ComponentModel.ISupportInitialize)picPlayListImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSongList).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPlayListImage;
        private Button btnPlayPauseAudio;
        private DataGridView dgvSongList;
        private Label lblIgnore;
        private Label lblIgnore2;
        private TextBox txtPlayListName;
        private Label lblTimeDuration;
        private Label lblTotalTracks;
        private Button btnAddSongs;
        private Button btnDeletePlayList;
        private Button btnPrevSong;
        private Button btnNextSong;
        private TextBox txtCurrentSong;
        private Button btnReOrganize;
    }
}