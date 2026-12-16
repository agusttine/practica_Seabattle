using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SeaBattle.Audio;

namespace SeaBattle
{
    public partial class StartForm : Form
    {
        private SoundManager soundManager = new SoundManager();

        public StartForm()
        {
            InitializeComponent();
            soundManager.PlayMusic();
            modeBox.Items.Add("Классический");
            modeBox.Items.Add("Расширенный");
            modeBox.Items.Add("Мины и рифы");

            difficultyBox.Items.Add("Лёгкая");
            difficultyBox.Items.Add("Средняя");
            difficultyBox.Items.Add("Сложная");

            modeBox.SelectedIndex = 0;
            difficultyBox.SelectedIndex = 0;
        }

        private void newGameButton_Click(object sender, EventArgs e)
        {
            Battle battle = new Battle(
                modeBox.SelectedIndex,
                difficultyBox.SelectedIndex);

            Hide();
            battle.ShowDialog();
            Show();
        }

        private void loadButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter =
                "Файлы сохранения (*.json;*.xml)|*.json;*.xml";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            Battle battle = new Battle(
                modeBox.SelectedIndex,
                difficultyBox.SelectedIndex);

            battle.Shown += (s, args) =>
            {
                battle.OpenLoadDialog(dialog.FileName);
            };

            Hide();
            battle.ShowDialog();
            Show();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            soundManager.StopMusic();
            Close();
        }
    }
}
