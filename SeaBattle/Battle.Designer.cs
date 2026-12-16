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
            this.panel1 = new System.Windows.Forms.Panel();
            this.saveButton = new System.Windows.Forms.Button();
            this.manualButton = new System.Windows.Forms.Button();
            this.autoButton = new System.Windows.Forms.Button();
            this.playerBox = new System.Windows.Forms.GroupBox();
            this.playerGrid = new System.Windows.Forms.DataGridView();
            this.computerBox = new System.Windows.Forms.GroupBox();
            this.computerGrid = new System.Windows.Forms.DataGridView();
            this.statusLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.playerBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.playerGrid)).BeginInit();
            this.computerBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.computerGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.saveButton);
            this.panel1.Controls.Add(this.manualButton);
            this.panel1.Controls.Add(this.autoButton);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1200, 138);
            this.panel1.TabIndex = 0;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(851, 53);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(137, 38);
            this.saveButton.TabIndex = 7;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = true;
            // 
            // manualButton
            // 
            this.manualButton.Location = new System.Drawing.Point(535, 53);
            this.manualButton.Name = "manualButton";
            this.manualButton.Size = new System.Drawing.Size(179, 38);
            this.manualButton.TabIndex = 6;
            this.manualButton.Text = "Ручная расстановка";
            this.manualButton.UseVisualStyleBackColor = true;
            this.manualButton.Click += new System.EventHandler(this.ManualButton_Click);
            // 
            // autoButton
            // 
            this.autoButton.Location = new System.Drawing.Point(235, 53);
            this.autoButton.Name = "autoButton";
            this.autoButton.Size = new System.Drawing.Size(179, 38);
            this.autoButton.TabIndex = 5;
            this.autoButton.Text = "Авторасстановка";
            this.autoButton.UseVisualStyleBackColor = true;
            this.autoButton.Click += new System.EventHandler(this.AutoButton_Click);
            // 
            // playerBox
            // 
            this.playerBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.playerBox.Controls.Add(this.playerGrid);
            this.playerBox.Location = new System.Drawing.Point(24, 182);
            this.playerBox.Name = "playerBox";
            this.playerBox.Size = new System.Drawing.Size(571, 567);
            this.playerBox.TabIndex = 1;
            this.playerBox.TabStop = false;
            this.playerBox.Text = "Ваше поле";
            // 
            // playerGrid
            // 
            this.playerGrid.AllowUserToAddRows = false;
            this.playerGrid.AllowUserToDeleteRows = false;
            this.playerGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.playerGrid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.playerGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.playerGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playerGrid.Location = new System.Drawing.Point(3, 22);
            this.playerGrid.Name = "playerGrid";
            this.playerGrid.ReadOnly = true;
            this.playerGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.playerGrid.Size = new System.Drawing.Size(565, 542);
            this.playerGrid.TabIndex = 0;
            // 
            // computerBox
            // 
            this.computerBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.computerBox.Controls.Add(this.computerGrid);
            this.computerBox.Location = new System.Drawing.Point(617, 182);
            this.computerBox.Name = "computerBox";
            this.computerBox.Size = new System.Drawing.Size(571, 567);
            this.computerBox.TabIndex = 2;
            this.computerBox.TabStop = false;
            this.computerBox.Text = "Поле противника";
            // 
            // computerGrid
            // 
            this.computerGrid.AllowUserToAddRows = false;
            this.computerGrid.AllowUserToDeleteRows = false;
            this.computerGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.computerGrid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.computerGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.computerGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.computerGrid.Location = new System.Drawing.Point(3, 22);
            this.computerGrid.Name = "computerGrid";
            this.computerGrid.ReadOnly = true;
            this.computerGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.computerGrid.Size = new System.Drawing.Size(565, 542);
            this.computerGrid.TabIndex = 0;
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(476, 154);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(258, 20);
            this.statusLabel.TabIndex = 3;
            this.statusLabel.Text = "Выберите режим и начните игру!";
            // 
            // Battle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 761);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.computerBox);
            this.Controls.Add(this.playerBox);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimumSize = new System.Drawing.Size(1216, 800);
            this.Name = "Battle";
            this.Text = "Battle";
            this.panel1.ResumeLayout(false);
            this.playerBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.playerGrid)).EndInit();
            this.computerBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.computerGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button manualButton;
        private System.Windows.Forms.Button autoButton;
        private System.Windows.Forms.GroupBox playerBox;
        private System.Windows.Forms.GroupBox computerBox;
        private System.Windows.Forms.DataGridView playerGrid;
        private System.Windows.Forms.DataGridView computerGrid;
        private System.Windows.Forms.Label statusLabel;
    }
}