using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SeaBattle
{
    public partial class SettingsForm : Form
    {
        string[] modes =
               {
            "Классический",
            "Расширенный",
            "Мины и рифы"
        };

        string[] difficulties =
        {
            "Лёгкая",
            "Средняя",
            "Сложная"
        };

        public SettingsForm()
        {
            InitializeComponent();

            volumeTrackBar.Minimum = 0;
            volumeTrackBar.Maximum = 100;
            volumeTrackBar.Value = GameOptions.Volume;

            UpdateLabels();

            volumeTrackBar.Scroll += VolumeTrackBar_Scroll;

            modeLeftButton.Click += ModeLeftButton_Click;
            modeRightButton.Click += ModeRightButton_Click;

            difficultyLeftButton.Click += DifficultyLeftButton_Click;
            difficultyRightButton.Click += DifficultyRightButton_Click;

            backButton.Click += BackButton_Click;
        }

        private void UpdateLabels()
        {
            modeLabel.Text = modes[GameOptions.ModeIndex];

            difficultyLabel.Text =
                difficulties[GameOptions.DifficultyIndex];

            volumeLabel.Text =
                "Громкость: " + volumeTrackBar.Value + "%";
        }

        private void ModeLeftButton_Click(object sender, EventArgs e)
        {
            GameOptions.ModeIndex--;

            if (GameOptions.ModeIndex < 0)
                GameOptions.ModeIndex = 2;

            UpdateLabels();
        }

        private void ModeRightButton_Click(object sender, EventArgs e)
        {
            GameOptions.ModeIndex++;

            if (GameOptions.ModeIndex > 2)
                GameOptions.ModeIndex = 0;

            UpdateLabels();
        }

        private void DifficultyLeftButton_Click(object sender, EventArgs e)
        {
            GameOptions.DifficultyIndex--;

            if (GameOptions.DifficultyIndex < 0)
                GameOptions.DifficultyIndex = 2;

            UpdateLabels();
        }

        private void DifficultyRightButton_Click(object sender, EventArgs e)
        {
            GameOptions.DifficultyIndex++;

            if (GameOptions.DifficultyIndex > 2)
                GameOptions.DifficultyIndex = 0;

            UpdateLabels();
        }

        private void VolumeTrackBar_Scroll(object sender, EventArgs e)
        {
            volumeLabel.Text =
                "Громкость: " + volumeTrackBar.Value + "%";
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            GameOptions.Volume = volumeTrackBar.Value;
            Close();
        }
    }
}
