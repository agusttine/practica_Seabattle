using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SeaBattle.Models
{   /// <summary>
    /// Хранит настройки текущей игры.
    /// </summary>
    public class GameSettings
    {
        /// <summary>
        /// Выбранный режим игры.
        /// </summary>
        public GameMode Mode { get; set; }

        /// <summary>
        /// Уровень сложности компьютерного противника.
        /// </summary>
        public Difficulty Difficulty { get; set; }

        /// <summary>
        /// Ширина игрового поля.
        /// </summary>
        public int BoardWidth { get; set; }

        /// <summary>
        /// Высота игрового поля.
        /// </summary>
        public int BoardHeight { get; set; }

        /// <summary>
        /// Громкость фоновой музыки от 0 до 100.
        /// </summary>
        public int MusicVolume { get; set; }

        /// <summary>
        /// Показывает, включен ли звук.
        /// </summary>
        public bool SoundEnabled { get; set; }

        /// <summary>
        /// Размеры кораблей в игровом флоте.
        /// </summary>
        public List<int> ShipSizes { get; set; }

        /// <summary>
        /// Создает настройки с начальными значениями.
        /// </summary>
        public GameSettings()
        {
            Mode = GameMode.Classic;
            Difficulty = Difficulty.Easy;

            BoardWidth = 12;
            BoardHeight = 12;
            MusicVolume = 50;
            SoundEnabled = true;

            ShipSizes = new List<int>();
        }
    }
}
