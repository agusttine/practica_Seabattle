namespace SeaBattle
{
    partial class Battle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Battle));
            this.statusLabel = new System.Windows.Forms.Label();
            this.computerBox = new System.Windows.Forms.GroupBox();
            this.computerGrid = new System.Windows.Forms.DataGridView();
            this.playerBox = new System.Windows.Forms.GroupBox();
            this.playerGrid = new System.Windows.Forms.DataGridView();
            this.playerShipsLabel = new System.Windows.Forms.Label();
            this.computerShipsLabel = new System.Windows.Forms.Label();
            this.autoButton = new System.Windows.Forms.PictureBox();
            this.manualButton = new System.Windows.Forms.PictureBox();
            this.saveButton = new System.Windows.Forms.PictureBox();
            this.backButton = new System.Windows.Forms.PictureBox();
            this.computerBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.computerGrid)).BeginInit();
            this.playerBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.playerGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.autoButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.manualButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.backButton)).BeginInit();
            this.SuspendLayout();
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.BackColor = System.Drawing.Color.Transparent;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusLabel.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusLabel.ForeColor = System.Drawing.Color.White;
            this.statusLabel.Location = new System.Drawing.Point(0, 738);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(287, 23);
            this.statusLabel.TabIndex = 10;
            this.statusLabel.Text = "Выберите режим и начните игру!";
            // 
            // computerBox
            // 
            this.computerBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.computerBox.BackColor = System.Drawing.Color.Transparent;
            this.computerBox.Controls.Add(this.computerGrid);
            this.computerBox.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.computerBox.Location = new System.Drawing.Point(613, 139);
            this.computerBox.Name = "computerBox";
            this.computerBox.Size = new System.Drawing.Size(583, 570);
            this.computerBox.TabIndex = 9;
            this.computerBox.TabStop = false;
            this.computerBox.Text = "Поле противника";
            // 
            // computerGrid
            // 
            this.computerGrid.AllowUserToAddRows = false;
            this.computerGrid.AllowUserToDeleteRows = false;
            this.computerGrid.AllowUserToResizeColumns = false;
            this.computerGrid.AllowUserToResizeRows = false;
            this.computerGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.computerGrid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.computerGrid.EnableHeadersVisualStyles = false;
            this.computerGrid.Location = new System.Drawing.Point(6, 22);
            this.computerGrid.Name = "computerGrid";
            this.computerGrid.ReadOnly = true;
            this.computerGrid.RowHeadersVisible = false;
            this.computerGrid.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.computerGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.computerGrid.Size = new System.Drawing.Size(571, 548);
            this.computerGrid.TabIndex = 0;
            // 
            // playerBox
            // 
            this.playerBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.playerBox.BackColor = System.Drawing.Color.Transparent;
            this.playerBox.Controls.Add(this.playerGrid);
            this.playerBox.Font = new System.Drawing.Font("Impact", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.playerBox.Location = new System.Drawing.Point(20, 139);
            this.playerBox.Name = "playerBox";
            this.playerBox.Size = new System.Drawing.Size(583, 570);
            this.playerBox.TabIndex = 8;
            this.playerBox.TabStop = false;
            this.playerBox.Text = "Ваше поле";
            // 
            // playerGrid
            // 
            this.playerGrid.AllowUserToAddRows = false;
            this.playerGrid.AllowUserToDeleteRows = false;
            this.playerGrid.AllowUserToResizeColumns = false;
            this.playerGrid.AllowUserToResizeRows = false;
            this.playerGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.playerGrid.ColumnHeadersVisible = false;
            this.playerGrid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playerGrid.Location = new System.Drawing.Point(6, 22);
            this.playerGrid.Name = "playerGrid";
            this.playerGrid.ReadOnly = true;
            this.playerGrid.RowHeadersVisible = false;
            this.playerGrid.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.playerGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.playerGrid.Size = new System.Drawing.Size(571, 548);
            this.playerGrid.TabIndex = 0;
            // 
            // playerShipsLabel
            // 
            this.playerShipsLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.playerShipsLabel.AutoSize = true;
            this.playerShipsLabel.BackColor = System.Drawing.Color.Transparent;
            this.playerShipsLabel.Font = new System.Drawing.Font("Impact", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.playerShipsLabel.Location = new System.Drawing.Point(14, 100);
            this.playerShipsLabel.Name = "playerShipsLabel";
            this.playerShipsLabel.Size = new System.Drawing.Size(115, 34);
            this.playerShipsLabel.TabIndex = 14;
            this.playerShipsLabel.Text = "корабли";
            // 
            // computerShipsLabel
            // 
            this.computerShipsLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.computerShipsLabel.AutoSize = true;
            this.computerShipsLabel.BackColor = System.Drawing.Color.Transparent;
            this.computerShipsLabel.Font = new System.Drawing.Font("Impact", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.computerShipsLabel.Location = new System.Drawing.Point(607, 100);
            this.computerShipsLabel.Name = "computerShipsLabel";
            this.computerShipsLabel.Size = new System.Drawing.Size(115, 34);
            this.computerShipsLabel.TabIndex = 15;
            this.computerShipsLabel.Text = "корабли";
            // 
            // autoButton
            // 
            this.autoButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.autoButton.BackColor = System.Drawing.Color.Transparent;
            this.autoButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.autoButton.Image = global::SeaBattle.Properties.Resources.image_18_12_26_12_52_2;
            this.autoButton.Location = new System.Drawing.Point(153, 12);
            this.autoButton.Name = "autoButton";
            this.autoButton.Size = new System.Drawing.Size(218, 91);
            this.autoButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.autoButton.TabIndex = 16;
            this.autoButton.TabStop = false;
            this.autoButton.Click += new System.EventHandler(this.AutoButton_Click);
            // 
            // manualButton
            // 
            this.manualButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.manualButton.BackColor = System.Drawing.Color.Transparent;
            this.manualButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.manualButton.Image = global::SeaBattle.Properties.Resources.image_18_12_26_12_52_3;
            this.manualButton.Location = new System.Drawing.Point(474, 12);
            this.manualButton.Name = "manualButton";
            this.manualButton.Size = new System.Drawing.Size(218, 91);
            this.manualButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.manualButton.TabIndex = 17;
            this.manualButton.TabStop = false;
            this.manualButton.Click += new System.EventHandler(this.ManualButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.saveButton.BackColor = System.Drawing.Color.Transparent;
            this.saveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveButton.Image = global::SeaBattle.Properties.Resources.image_18_12_26_12_52_4;
            this.saveButton.Location = new System.Drawing.Point(806, 12);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(218, 91);
            this.saveButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.saveButton.TabIndex = 18;
            this.saveButton.TabStop = false;
            this.saveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.Transparent;
            this.backButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backButton.Image = global::SeaBattle.Properties.Resources.back_edited;
            this.backButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.backButton.Location = new System.Drawing.Point(4, 0);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(101, 97);
            this.backButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.backButton.TabIndex = 19;
            this.backButton.TabStop = false;
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // Battle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SeaBattle.Properties.Resources.battle;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1200, 761);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.manualButton);
            this.Controls.Add(this.autoButton);
            this.Controls.Add(this.computerShipsLabel);
            this.Controls.Add(this.playerShipsLabel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.computerBox);
            this.Controls.Add(this.playerBox);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimumSize = new System.Drawing.Size(1216, 800);
            this.Name = "Battle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Время сражаться до конца!";
            this.computerBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.computerGrid)).EndInit();
            this.playerBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.playerGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.autoButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.manualButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.backButton)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.GroupBox computerBox;
        private System.Windows.Forms.DataGridView computerGrid;
        private System.Windows.Forms.GroupBox playerBox;
        private System.Windows.Forms.DataGridView playerGrid;
        private System.Windows.Forms.Label playerShipsLabel;
        private System.Windows.Forms.Label computerShipsLabel;
        private System.Windows.Forms.PictureBox autoButton;
        private System.Windows.Forms.PictureBox manualButton;
        private System.Windows.Forms.PictureBox saveButton;
        private System.Windows.Forms.PictureBox backButton;
    }
}