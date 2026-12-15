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
        /// <summary>
        /// Устанавливает классический режим.
        /// </summary>
        public void SetClassicMode()
        {
            Mode = GameMode.Classic;
            BoardWidth = 12;
            BoardHeight = 12;

            ShipSizes = new List<int>
            {
                4,
                3, 3,
                2, 2, 2,
                1, 1, 1, 1
            };
        }

        /// <summary>
        /// Устанавливает расширенный режим.
        /// </summary>
        public void SetExtendedMode()
        {
            Mode = GameMode.Extended;
            BoardWidth = 17;
            BoardHeight = 17;

            ShipSizes = new List<int>
            {
                6,
                5, 5,
                4, 4,
                3, 3, 3,
                2, 2, 2,
                1, 1, 1, 1
            };
        }
        /// <summary>
        /// Устанавливает режим с минами и рифами.
        /// </summary>
        public void SetMinesAndReefsMode()
        {
            Mode = GameMode.MinesAndReefs;

            BoardWidth = 17;
            BoardHeight = 17;

            ShipSizes = new List<int>
            {
                6,
                5, 5,
                4, 4,
                3, 3, 3,
                2, 2, 2,
                1, 1, 1, 1
            };
        }
    }
}
