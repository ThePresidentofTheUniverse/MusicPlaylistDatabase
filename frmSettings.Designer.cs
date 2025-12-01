namespace MusicPlaylistDatabase
{
    partial class frmSettings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSettings));
            txtDataBasePath = new TextBox();
            lblDataBaseFilePath = new Label();
            btnChangeFilePath = new Button();
            lblAboutThisProgram = new Label();
            SuspendLayout();
            // 
            // txtDataBasePath
            // 
            txtDataBasePath.Location = new Point(12, 31);
            txtDataBasePath.Name = "txtDataBasePath";
            txtDataBasePath.ReadOnly = true;
            txtDataBasePath.Size = new Size(529, 23);
            txtDataBasePath.TabIndex = 0;
            txtDataBasePath.TextAlign = HorizontalAlignment.Right;
            // 
            // lblDataBaseFilePath
            // 
            lblDataBaseFilePath.AutoSize = true;
            lblDataBaseFilePath.Location = new Point(12, 9);
            lblDataBaseFilePath.Name = "lblDataBaseFilePath";
            lblDataBaseFilePath.Size = new Size(137, 15);
            lblDataBaseFilePath.TabIndex = 1;
            lblDataBaseFilePath.Text = "FilePath to the DataBase:";
            // 
            // btnChangeFilePath
            // 
            btnChangeFilePath.Location = new Point(12, 60);
            btnChangeFilePath.Name = "btnChangeFilePath";
            btnChangeFilePath.Size = new Size(111, 23);
            btnChangeFilePath.TabIndex = 2;
            btnChangeFilePath.Text = "Update FilePath";
            btnChangeFilePath.UseVisualStyleBackColor = true;
            btnChangeFilePath.Click += btnChangeFilePath_Click;
            // 
            // lblAboutThisProgram
            // 
            lblAboutThisProgram.AutoSize = true;
            lblAboutThisProgram.Location = new Point(12, 121);
            lblAboutThisProgram.Name = "lblAboutThisProgram";
            lblAboutThisProgram.Size = new Size(116, 15);
            lblAboutThisProgram.TabIndex = 3;
            lblAboutThisProgram.Text = "About This Program:";
            // 
            // frmSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(563, 343);
            Controls.Add(lblAboutThisProgram);
            Controls.Add(btnChangeFilePath);
            Controls.Add(lblDataBaseFilePath);
            Controls.Add(txtDataBasePath);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmSettings";
            Text = "Settings";
            Load += Settings_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDataBasePath;
        private Label lblDataBaseFilePath;
        private Button btnChangeFilePath;
        private Label lblAboutThisProgram;
    }
}