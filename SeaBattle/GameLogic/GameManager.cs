using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.GameLogic
{
    /// <summary>
    /// Управляет ходом игры.
    /// </summary>
    public class GameManager
    {
        /// <summary>
        /// Игровое поле игрока.
        /// </summary>
        public GameBoard PlayerBoard { get; private set; }

        /// <summary>
        /// Игровое поле компьютера.
        /// </summary>
        public GameBoard ComputerBoard { get; private set; }

        /// <summary>
        /// Система обработки выстрелов.
        /// </summary>
        private Shooting shooting;

        /// <summary>
        /// Показывает, закончилась ли игра.
        /// </summary>
        public bool GameOver { get; private set; }

        /// <summary>
        /// Победитель игры.
        /// </summary>
        public string Winner { get; private set; }

        /// <summary>
        /// Создает новую игровую партию.
        /// </summary>
        public GameManager()
        {
            shooting = new Shooting();
            StartGame();
        }

        /// <summary>
        /// Создает новые игровые поля.
        /// </summary>
        public void StartGame()
        {
            PlayerBoard = new GameBoard(12, 12);
            ComputerBoard = new GameBoard(12, 12);

            GameOver = false;
            Winner = "";
        }

        /// <summary>
        /// Выполняет выстрел игрока по полю компьютера.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <returns>Результат выстрела.</returns>
        public string PlayerShoot(int x, int y)
        {
            if (GameOver)
                return "Игра уже закончена.";

            string result = shooting.Shoot(ComputerBoard, x, y);

            if (ComputerBoard.AreAllShipsDestroyed())
            {
                GameOver = true;
                Winner = "Игрок";
            }

            return result;
        }

        /// <summary>
        /// Выполняет выстрел компьютера по полю игрока.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <returns>Результат выстрела.</returns>
        public string ComputerShoot(int x, int y)
        {
            if (GameOver)
                return "Игра уже закончена.";

            string result = shooting.Shoot(PlayerBoard, x, y);

            if (PlayerBoard.AreAllShipsDestroyed())
            {
                GameOver = true;
                Winner = "Компьютер";
            }

            return result;
        }
    }
}
