using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SeaBattle.AI;

namespace SeaBattle.GameLogic
{
    /// <summary>
    /// Управляет ходом и настройками игры.
    /// </summary>
    public class GameManager
    {
        private Bot bot;
        /// <summary>
        /// Игровое поле игрока.
        /// </summary>
        public GameBoard PlayerBoard { get; private set; }

        /// <summary>
        /// Игровое поле компьютера.
        /// </summary>
        public GameBoard ComputerBoard { get; private set; }

        /// <summary>
        /// Настройки текущей игры.
        /// </summary>
        public GameSettings Settings { get; private set; }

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
            bot = new Bot();
            Settings = new GameSettings();

            StartGame();
        }

        /// <summary>
        /// Начинает игру с выбранными настройками.
        /// </summary>
        public void StartGame()
        {
            PlayerBoard = new GameBoard(
                Settings.BoardWidth,
                Settings.BoardHeight);

            ComputerBoard = new GameBoard(
                Settings.BoardWidth,
                Settings.BoardHeight);

            GameOver = false;
            Winner = "";
        }

        /// <summary>
        /// Выбирает режим игры.
        /// </summary>
        /// <param name="mode">Выбранный режим.</param>
        public void SetGameMode(GameMode mode)
        {
            if (mode == GameMode.Classic)
                Settings.SetClassicMode();
            else if (mode == GameMode.Extended)
                Settings.SetExtendedMode();

            StartGame();
        }

        /// <summary>
        /// Изменяет уровень сложности компьютера.
        /// </summary>
        /// <param name="difficulty">Уровень сложности.</param>
        public void SetDifficulty(Difficulty difficulty)
        {
            Settings.Difficulty = difficulty;
        }

        /// <summary>
        /// Выполняет выстрел игрока.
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
        /// Выполняет выстрел компьютера.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <returns>Результат выстрела.</returns>
        public string ComputerShoot(int x, int y)
        {
            if (GameOver)
                return "Игра уже закончена.";

            int[] coordinates = bot.GetShot(PlayerBoard);

            if (coordinates == null)
                return "Нет доступных клеток.";

            string result = shooting.Shoot(
                PlayerBoard,
                coordinates[0],
                coordinates[1]);

            if (result == "Попадание!")
            {
                bot.AddTargetCells(
                    coordinates[0],
                    coordinates[1],
                    PlayerBoard);
            }

            if (PlayerBoard.AreAllShipsDestroyed())
            {
                GameOver = true;
                Winner = "Компьютер";
            }

            return result;
        }
    }
}