namespace SeaBattle
{
    partial class SettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            this.volumeTrackBar = new System.Windows.Forms.TrackBar();
            this.volumeLabel = new System.Windows.Forms.Label();
            this.modeLabel = new System.Windows.Forms.Label();
            this.difficultyLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.modeLeftButton = new System.Windows.Forms.PictureBox();
            this.difficultyLeftButton = new System.Windows.Forms.PictureBox();
            this.backButton = new System.Windows.Forms.PictureBox();
            this.modeRightButton = new System.Windows.Forms.PictureBox();
            this.difficultyRightButton = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.volumeTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.modeLeftButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.difficultyLeftButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.backButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.modeRightButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.difficultyRightButton)).BeginInit();
            this.SuspendLayout();
            // 
            // volumeTrackBar
            // 
            resources.ApplyResources(this.volumeTrackBar, "volumeTrackBar");
            this.volumeTrackBar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.volumeTrackBar.LargeChange = 10;
            this.volumeTrackBar.Maximum = 100;
            this.volumeTrackBar.Name = "volumeTrackBar";
            this.volumeTrackBar.TickFrequency = 10;
            this.volumeTrackBar.Value = 70;
            // 
            // volumeLabel
            // 
            resources.ApplyResources(this.volumeLabel, "volumeLabel");
            this.volumeLabel.BackColor = System.Drawing.Color.Transparent;
            this.volumeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.volumeLabel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.volumeLabel.ForeColor = System.Drawing.Color.Black;
            this.volumeLabel.Name = "volumeLabel";
            // 
            // modeLabel
            // 
            resources.ApplyResources(this.modeLabel, "modeLabel");
            this.modeLabel.BackColor = System.Drawing.Color.Transparent;
            this.modeLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.modeLabel.ForeColor = System.Drawing.Color.Black;
            this.modeLabel.Name = "modeLabel";
            // 
            // difficultyLabel
            // 
            resources.ApplyResources(this.difficultyLabel, "difficultyLabel");
            this.difficultyLabel.BackColor = System.Drawing.Color.Transparent;
            this.difficultyLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.difficultyLabel.ForeColor = System.Drawing.Color.Black;
            this.difficultyLabel.Name = "difficultyLabel";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // modeLeftButton
            // 
            resources.ApplyResources(this.modeLeftButton, "modeLeftButton");
            this.modeLeftButton.BackColor = System.Drawing.Color.Transparent;
            this.modeLeftButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.modeLeftButton.Image = global::SeaBattle.Properties.Resources.left_right;
            this.modeLeftButton.Name = "modeLeftButton";
            this.modeLeftButton.TabStop = false;
            this.modeLeftButton.Click += new System.EventHandler(this.ModeLeftButton_Click);
            // 
            // difficultyLeftButton
            // 
            resources.ApplyResources(this.difficultyLeftButton, "difficultyLeftButton");
            this.difficultyLeftButton.BackColor = System.Drawing.Color.Transparent;
            this.difficultyLeftButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.difficultyLeftButton.Image = global::SeaBattle.Properties.Resources.left_right;
            this.difficultyLeftButton.Name = "difficultyLeftButton";
            this.difficultyLeftButton.TabStop = false;
            this.difficultyLeftButton.Click += new System.EventHandler(this.DifficultyLeftButton_Click);
            // 
            // backButton
            // 
            resources.ApplyResources(this.backButton, "backButton");
            this.backButton.BackColor = System.Drawing.Color.Transparent;
            this.backButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.backButton.Image = global::SeaBattle.Properties.Resources.back_edited;
            this.backButton.Name = "backButton";
            this.backButton.TabStop = false;
            this.backButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // modeRightButton
            // 
            resources.ApplyResources(this.modeRightButton, "modeRightButton");
            this.modeRightButton.BackColor = System.Drawing.Color.Transparent;
            this.modeRightButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.modeRightButton.Image = global::SeaBattle.Properties.Resources.right;
            this.modeRightButton.Name = "modeRightButton";
            this.modeRightButton.TabStop = false;
            this.modeRightButton.Click += new System.EventHandler(this.ModeRightButton_Click);
            // 
            // difficultyRightButton
            // 
            resources.ApplyResources(this.difficultyRightButton, "difficultyRightButton");
            this.difficultyRightButton.BackColor = System.Drawing.Color.Transparent;
            this.difficultyRightButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.difficultyRightButton.Image = global::SeaBattle.Properties.Resources.right;
            this.difficultyRightButton.Name = "difficultyRightButton";
            this.difficultyRightButton.TabStop = false;
            this.difficultyRightButton.Click += new System.EventHandler(this.DifficultyRightButton_Click);
            // 
            // SettingsForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SeaBattle.Properties.Resources.battle;
            this.Controls.Add(this.difficultyRightButton);
            this.Controls.Add(this.modeRightButton);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.difficultyLeftButton);
            this.Controls.Add(this.modeLeftButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.difficultyLabel);
            this.Controls.Add(this.modeLabel);
            this.Controls.Add(this.volumeLabel);
            this.Controls.Add(this.volumeTrackBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SettingsForm";
            ((System.ComponentModel.ISupportInitialize)(this.volumeTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.modeLeftButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.difficultyLeftButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.backButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.modeRightButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.difficultyRightButton)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TrackBar volumeTrackBar;
        private System.Windows.Forms.Label volumeLabel;
        private System.Windows.Forms.Label modeLabel;
        private System.Windows.Forms.Label difficultyLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox modeLeftButton;
        private System.Windows.Forms.PictureBox difficultyLeftButton;
        private System.Windows.Forms.PictureBox backButton;
        private System.Windows.Forms.PictureBox modeRightButton;
        private System.Windows.Forms.PictureBox difficultyRightButton;
    }
}