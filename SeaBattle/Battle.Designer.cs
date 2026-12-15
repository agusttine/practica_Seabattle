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
            this.newGameButton = new System.Windows.Forms.Button();
            this.difficultyBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.modeBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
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
            this.panel1.Controls.Add(this.newGameButton);
            this.panel1.Controls.Add(this.difficultyBox);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.modeBox);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1200, 138);
            this.panel1.TabIndex = 0;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(1019, 27);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(137, 38);
            this.saveButton.TabIndex = 7;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = true;
            // 
            // manualButton
            // 
            this.manualButton.Location = new System.Drawing.Point(834, 27);
            this.manualButton.Name = "manualButton";
            this.manualButton.Size = new System.Drawing.Size(179, 38);
            this.manualButton.TabIndex = 6;
            this.manualButton.Text = "Ручная расстановка";
            this.manualButton.UseVisualStyleBackColor = true;
            // 
            // autoButton
            // 
            this.autoButton.Location = new System.Drawing.Point(649, 27);
            this.autoButton.Name = "autoButton";
            this.autoButton.Size = new System.Drawing.Size(179, 38);
            this.autoButton.TabIndex = 5;
            this.autoButton.Text = "Авторасстановка";
            this.autoButton.UseVisualStyleBackColor = true;
            this.autoButton.Click += new System.EventHandler(this.AutoButton_Click);
            // 
            // newGameButton
            // 
            this.newGameButton.Location = new System.Drawing.Point(506, 27);
            this.newGameButton.Name = "newGameButton";
            this.newGameButton.Size = new System.Drawing.Size(137, 38);
            this.newGameButton.TabIndex = 4;
            this.newGameButton.Text = "Новая игра";
            this.newGameButton.UseVisualStyleBackColor = true;
            this.newGameButton.Click += new System.EventHandler(this.NewGameButton_Click);
            // 
            // difficultyBox
            // 
            this.difficultyBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.difficultyBox.FormattingEnabled = true;
            this.difficultyBox.Items.AddRange(new object[] {
            "Лёгкая",
            "",
            "Средняя",
            "",
            "Сложная"});
            this.difficultyBox.Location = new System.Drawing.Point(304, 37);
            this.difficultyBox.Name = "difficultyBox";
            this.difficultyBox.Size = new System.Drawing.Size(173, 28);
            this.difficultyBox.TabIndex = 3;
            this.difficultyBox.SelectedIndexChanged += new System.EventHandler(this.DifficultyBox_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(300, 14);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Сложность";
            // 
            // modeBox
            // 
            this.modeBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.modeBox.FormattingEnabled = true;
            this.modeBox.Items.AddRange(new object[] {
            "Классический",
            "",
            "Расширенный"});
            this.modeBox.Location = new System.Drawing.Point(55, 37);
            this.modeBox.Name = "modeBox";
            this.modeBox.Size = new System.Drawing.Size(173, 28);
            this.modeBox.TabIndex = 1;
            this.modeBox.SelectedIndexChanged += new System.EventHandler(this.ModeBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Режим";
            // 
            // playerBox
            // 
            this.playerBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.playerBox.Controls.Add(this.playerGrid);
            this.playerBox.Location = new System.Drawing.Point(24, 157);
            this.playerBox.Name = "playerBox";
            this.playerBox.Size = new System.Drawing.Size(571, 498);
            this.playerBox.TabIndex = 1;
            this.playerBox.TabStop = false;
            this.playerBox.Text = "Ваше поле";
            // 
            // playerGrid
            // 
            this.playerGrid.AllowUserToAddRows = false;
            this.playerGrid.AllowUserToDeleteRows = false;
            this.playerGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.playerGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playerGrid.Location = new System.Drawing.Point(3, 22);
            this.playerGrid.Name = "playerGrid";
            this.playerGrid.ReadOnly = true;
            this.playerGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.playerGrid.Size = new System.Drawing.Size(565, 473);
            this.playerGrid.TabIndex = 0;
            // 
            // computerBox
            // 
            this.computerBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.computerBox.Controls.Add(this.computerGrid);
            this.computerBox.Location = new System.Drawing.Point(617, 157);
            this.computerBox.Name = "computerBox";
            this.computerBox.Size = new System.Drawing.Size(571, 498);
            this.computerBox.TabIndex = 2;
            this.computerBox.TabStop = false;
            this.computerBox.Text = "Поле противника";
            // 
            // computerGrid
            // 
            this.computerGrid.AllowUserToAddRows = false;
            this.computerGrid.AllowUserToDeleteRows = false;
            this.computerGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.computerGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.computerGrid.Location = new System.Drawing.Point(3, 22);
            this.computerGrid.Name = "computerGrid";
            this.computerGrid.ReadOnly = true;
            this.computerGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.computerGrid.Size = new System.Drawing.Size(565, 473);
            this.computerGrid.TabIndex = 0;
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusLabel.Location = new System.Drawing.Point(0, 672);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(258, 20);
            this.statusLabel.TabIndex = 3;
            this.statusLabel.Text = "Выберите режим и начните игру!";
            // 
            // Battle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.computerBox);
            this.Controls.Add(this.playerBox);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Battle";
            this.Text = "Battle";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.playerBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.playerGrid)).EndInit();
            this.computerBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.computerGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button newGameButton;
        private System.Windows.Forms.ComboBox difficultyBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox modeBox;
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