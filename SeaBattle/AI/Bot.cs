using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.AI
{
    /// <summary>
    /// Управляет выстрелами компьютера.
    /// </summary>
    public class Bot
    {
        private Random random;
        private List<int[]> targetCells;

        public Bot()
        {
            random = new Random();
            targetCells = new List<int[]>();
        }

        /// <summary>
        /// Выбирает клетку для выстрела.
        /// </summary>
        public int[] GetShot(GameBoard board, Difficulty difficulty)
        {
            if (board == null)
                return null;

            // Средняя и сложная сложности используют поиск корабля
            if (difficulty != Difficulty.Easy && targetCells.Count > 0)
            {
                int[] target = GetTargetShot(board);

                if (target != null)
                    return target;
            }

            // Сложная сложность использует вероятностный поиск
            if (difficulty == Difficulty.Hard)
                return GetProbabilityShot(board);

            // Лёгкая и средняя сложности
            return GetRandomShot(board);
        }

        /// <summary>
        /// Выбирает случайную доступную клетку.
        /// </summary>
        public int[] GetRandomShot(GameBoard board)
        {
            List<int[]> availableCells = new List<int[]>();

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    Cell cell = board.Cells[y, x];

                    if (!cell.isShot && !cell.HasReef)
                    {
                        availableCells.Add(new int[] { x, y });
                    }
                }
            }

            if (availableCells.Count == 0)
                return null;

            return availableCells[random.Next(availableCells.Count)];
        }

        /// <summary>
        /// Рассчитывает вероятность расположения оставшихся кораблей.
        /// </summary>
        private int[] GetProbabilityShot(GameBoard board)
        {
            int[,] probability = new int[board.Height, board.Width];

            // Проверяем все оставшиеся корабли
            foreach (Ship ship in board.Ships)
            {
                if (ship.IsDestroyed)
                    continue;

                // Проверяем горизонтальные размещения
                for (int y = 0; y < board.Height; y++)
                {
                    for (int x = 0; x < board.Width; x++)
                    {
                        AddPlacementProbability(
                            board, ship, x, y, true, probability);
                    }
                }

                // Проверяем вертикальные размещения
                if (ship.Size > 1)
                {
                    for (int y = 0; y < board.Height; y++)
                    {
                        for (int x = 0; x < board.Width; x++)
                        {
                            AddPlacementProbability(
                                board, ship, x, y, false, probability);
                        }
                    }
                }
            }

            int bestScore = -1;
            List<int[]> bestCells = new List<int[]>();

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    Cell cell = board.Cells[y, x];

                    if (cell.isShot || cell.HasReef)
                        continue;

                    int score = probability[y, x];

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestCells.Clear();
                        bestCells.Add(new int[] { x, y });
                    }
                    else if (score == bestScore)
                    {
                        bestCells.Add(new int[] { x, y });
                    }
                }
            }

            if (bestCells.Count == 0)
                return null;

            // Если подходящих размещений не найдено,
            // выбираем случайную доступную клетку
            if (bestScore <= 0)
                return GetRandomShot(board);

            return bestCells[random.Next(bestCells.Count)];
        }

        /// <summary>
        /// Проверяет возможное расположение корабля
        /// и увеличивает вероятность его клеток.
        /// </summary>
        private void AddPlacementProbability(
            GameBoard board,
            Ship ship,
            int startX,
            int startY,
            bool horizontal,
            int[,] probability)
        {
            List<Cell> knownHits = new List<Cell>();

            // Находим уже обнаруженные части этого корабля
            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    Cell cell = board.Cells[y, x];

                    if (cell.isShot &&
                        cell.HasShip &&
                        cell.Ship == ship)
                    {
                        knownHits.Add(cell);
                    }
                }
            }

            bool valid = true;

            // Проверяем каждую клетку предполагаемого корабля
            for (int i = 0; i < ship.Size; i++)
            {
                int x = startX;
                int y = startY;

                if (horizontal)
                    x += i;
                else
                    y += i;

                if (x < 0 || x >= board.Width ||
                    y < 0 || y >= board.Height)
                {
                    valid = false;
                    break;
                }

                Cell cell = board.GetCell(x, y);

                if (cell.HasReef)
                {
                    valid = false;
                    break;
                }

                // Нельзя размещать корабль на уже проверенной клетке,
                // кроме обнаруженной части этого же корабля
                if (cell.isShot &&
                    !(cell.HasShip && cell.Ship == ship))
                {
                    valid = false;
                    break;
                }
            }

            if (!valid)
                return;

            // Предполагаемое размещение должно включать
            // все уже обнаруженные части корабля
            foreach (Cell hit in knownHits)
            {
                bool found = false;

                for (int i = 0; i < ship.Size; i++)
                {
                    int x = startX;
                    int y = startY;

                    if (horizontal)
                        x += i;
                    else
                        y += i;

                    if (hit.X == x && hit.Y == y)
                    {
                        found = true;
                        break;
                    }
                }

                if (!found)
                    return;
            }

            // Увеличиваем вероятность каждой клетки размещения
            for (int i = 0; i < ship.Size; i++)
            {
                int x = startX;
                int y = startY;

                if (horizontal)
                    x += i;
                else
                    y += i;

                probability[y, x]++;
            }
        }

        /// <summary>
        /// Добавляет соседние клетки после попадания.
        /// </summary>
        public void AddTargetCells(int x, int y, GameBoard board)
        {
            if (board == null)
                return;

            AddTarget(x - 1, y, board);
            AddTarget(x + 1, y, board);
            AddTarget(x, y - 1, board);
            AddTarget(x, y + 1, board);
        }

        /// <summary>
        /// Возвращает следующую подходящую клетку.
        /// </summary>
        private int[] GetTargetShot(GameBoard board)
        {
            while (targetCells.Count > 0)
            {
                int index = targetCells.Count - 1;
                int[] coordinates = targetCells[index];

                targetCells.RemoveAt(index);

                Cell cell = board.GetCell(
                    coordinates[0],
                    coordinates[1]);

                if (cell != null &&
                    !cell.isShot &&
                    !cell.HasReef)
                {
                    return coordinates;
                }
            }

            return null;
        }

        /// <summary>
        /// Добавляет клетку в список целей.
        /// </summary>
        private void AddTarget(int x, int y, GameBoard board)
        {
            Cell cell = board.GetCell(x, y);

            if (cell == null || cell.isShot || cell.HasReef)
                return;

            foreach (int[] target in targetCells)
            {
                if (target[0] == x && target[1] == y)
                    return;
            }

            targetCells.Add(new int[] { x, y });
        }
    }
}
