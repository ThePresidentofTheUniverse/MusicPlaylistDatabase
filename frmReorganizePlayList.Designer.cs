namespace MusicPlaylistDatabase
{
    partial class frmReorganizePlayList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReorganizePlayList));
            lstCurrentOrder = new ListBox();
            lstNewOrder = new ListBox();
            btnBackToCurrent = new Button();
            btnSendTonew = new Button();
            btnSaveChanges = new Button();
            lblCurrentOrder = new Label();
            lblNewOrder = new Label();
            btnSendUpwards = new Button();
            btnSendDownWards = new Button();
            SuspendLayout();
            // 
            // lstCurrentOrder
            // 
            lstCurrentOrder.FormattingEnabled = true;
            lstCurrentOrder.ItemHeight = 15;
            lstCurrentOrder.Location = new Point(12, 37);
            lstCurrentOrder.Name = "lstCurrentOrder";
            lstCurrentOrder.Size = new Size(300, 289);
            lstCurrentOrder.TabIndex = 0;
            // 
            // lstNewOrder
            // 
            lstNewOrder.FormattingEnabled = true;
            lstNewOrder.ItemHeight = 15;
            lstNewOrder.Location = new Point(399, 37);
            lstNewOrder.Name = "lstNewOrder";
            lstNewOrder.Size = new Size(300, 289);
            lstNewOrder.TabIndex = 1;
            // 
            // btnBackToCurrent
            // 
            btnBackToCurrent.Location = new Point(318, 172);
            btnBackToCurrent.Name = "btnBackToCurrent";
            btnBackToCurrent.Size = new Size(75, 75);
            btnBackToCurrent.TabIndex = 2;
            btnBackToCurrent.Text = "←";
            btnBackToCurrent.UseVisualStyleBackColor = true;
            btnBackToCurrent.Click += btnBackToCurrent_Click;
            // 
            // btnSendTonew
            // 
            btnSendTonew.Location = new Point(318, 78);
            btnSendTonew.Name = "btnSendTonew";
            btnSendTonew.Size = new Size(75, 75);
            btnSendTonew.TabIndex = 3;
            btnSendTonew.Text = "→";
            btnSendTonew.UseVisualStyleBackColor = true;
            btnSendTonew.Click += btnSendTonew_Click;
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Location = new Point(583, 332);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.Size = new Size(112, 24);
            btnSaveChanges.TabIndex = 4;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.UseVisualStyleBackColor = true;
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // lblCurrentOrder
            // 
            lblCurrentOrder.AutoSize = true;
            lblCurrentOrder.Location = new Point(12, 19);
            lblCurrentOrder.Name = "lblCurrentOrder";
            lblCurrentOrder.Size = new Size(83, 15);
            lblCurrentOrder.TabIndex = 5;
            lblCurrentOrder.Text = "Current Order:";
            // 
            // lblNewOrder
            // 
            lblNewOrder.AutoSize = true;
            lblNewOrder.Location = new Point(399, 19);
            lblNewOrder.Name = "lblNewOrder";
            lblNewOrder.Size = new Size(64, 15);
            lblNewOrder.TabIndex = 6;
            lblNewOrder.Text = "New Order";
            // 
            // btnSendUpwards
            // 
            btnSendUpwards.Location = new Point(713, 78);
            btnSendUpwards.Name = "btnSendUpwards";
            btnSendUpwards.Size = new Size(75, 75);
            btnSendUpwards.TabIndex = 7;
            btnSendUpwards.Text = "↑";
            btnSendUpwards.UseVisualStyleBackColor = true;
            btnSendUpwards.Click += btnSendUpwards_Click;
            // 
            // btnSendDownWards
            // 
            btnSendDownWards.Location = new Point(713, 172);
            btnSendDownWards.Name = "btnSendDownWards";
            btnSendDownWards.Size = new Size(75, 75);
            btnSendDownWards.TabIndex = 8;
            btnSendDownWards.Text = "↓";
            btnSendDownWards.UseVisualStyleBackColor = true;
            btnSendDownWards.Click += btnSendDownWards_Click;
            // 
            // frmReorganizePlayList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 375);
            Controls.Add(btnSendDownWards);
            Controls.Add(btnSendUpwards);
            Controls.Add(lblNewOrder);
            Controls.Add(lblCurrentOrder);
            Controls.Add(btnSaveChanges);
            Controls.Add(btnSendTonew);
            Controls.Add(btnBackToCurrent);
            Controls.Add(lstNewOrder);
            Controls.Add(lstCurrentOrder);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmReorganizePlayList";
            Text = "Reorganize PlayList";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstCurrentOrder;
        private ListBox lstNewOrder;
        private Button btnBackToCurrent;
        private Button btnSendTonew;
        private Button btnSaveChanges;
        private Label lblCurrentOrder;
        private Label lblNewOrder;
        private Button btnSendUpwards;
        private Button btnSendDownWards;
    }
}