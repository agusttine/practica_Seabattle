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
    /// Управляет игровой логикой.
    /// </summary>
    public class GameManager
    {
        public GameBoard PlayerBoard { get; private set; }
        public GameBoard ComputerBoard { get; private set; }

        public GameSettings Settings { get; private set; }

        private Shooting shooting;
        private Bot bot;

        public bool GameOver { get; private set; }
        public string Winner { get; private set; }

        public GameManager()
        {
            shooting = new Shooting();
            Settings = new GameSettings();

            StartGame();
        }

        /// <summary>
        /// Создаёт новые игровые поля.
        /// </summary>
        public void StartGame()
        {
            PlayerBoard = new GameBoard(
                Settings.BoardWidth,
                Settings.BoardHeight);

            ComputerBoard = new GameBoard(
                Settings.BoardWidth,
                Settings.BoardHeight);

            bot = new Bot();

            GameOver = false;
            Winner = "";
        }

        /// <summary>
        /// Устанавливает игровой режим.
        /// </summary>
        public void SetGameMode(GameMode mode)
        {
            if (mode == GameMode.Classic)
                Settings.SetClassicMode();
            else
                Settings.SetExtendedMode();

            StartGame();
        }

        /// <summary>
        /// Устанавливает сложность компьютера.
        /// </summary>
        public void SetDifficulty(Difficulty difficulty)
        {
            Settings.Difficulty = difficulty;
        }

        /// <summary>
        /// Выполняет выстрел игрока.
        /// </summary>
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
        public string ComputerShoot()
        {
            if (GameOver)
                return "Игра уже закончена.";

            int[] coordinates = bot.GetShot(
                PlayerBoard,
                Settings.Difficulty);

            if (coordinates == null)
                return "Нет доступных клеток.";

            string result = shooting.Shoot(
                PlayerBoard,
                coordinates[0],
                coordinates[1]);

            if (result == "Попадание!" ||
                result == "Корабль уничтожен!")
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