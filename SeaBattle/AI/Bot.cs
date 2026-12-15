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
        /// Выбирает клетку для выстрела в зависимости от сложности.
        /// </summary>
        public int[] GetShot(GameBoard board, Difficulty difficulty)
        {
            if (board == null)
                return null;

            if (targetCells.Count > 0)
            {
                int[] target = GetTargetShot(board);

                if (target != null)
                    return target;
            }

            if (difficulty == Difficulty.Hard)
                return GetHardShot(board);

            return GetRandomShot(board);
        }

        /// <summary>
        /// Выбирает случайную непроверенную клетку.
        /// </summary>
        public int[] GetRandomShot(GameBoard board)
        {
            List<int[]> availableCells = new List<int[]>();

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    if (!board.Cells[y, x].isShot)
                        availableCells.Add(new int[] { x, y });
                }
            }

            if (availableCells.Count == 0)
                return null;

            return availableCells[random.Next(availableCells.Count)];
        }

        /// <summary>
        /// Выбирает клетку с наибольшим количеством непроверенных соседей.
        /// </summary>
        private int[] GetHardShot(GameBoard board)
        {
            List<int[]> bestCells = new List<int[]>();
            int bestScore = -1;

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    if (board.Cells[y, x].isShot)
                        continue;

                    int score = 0;

                    if (board.GetCell(x - 1, y) != null &&
                        !board.GetCell(x - 1, y).isShot)
                        score++;

                    if (board.GetCell(x + 1, y) != null &&
                        !board.GetCell(x + 1, y).isShot)
                        score++;

                    if (board.GetCell(x, y - 1) != null &&
                        !board.GetCell(x, y - 1).isShot)
                        score++;

                    if (board.GetCell(x, y + 1) != null &&
                        !board.GetCell(x, y + 1).isShot)
                        score++;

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

            return bestCells[random.Next(bestCells.Count)];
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
        /// Возвращает следующую подходящую соседнюю клетку.
        /// </summary>
        private int[] GetTargetShot(GameBoard board)
        {
            while (targetCells.Count > 0)
            {
                int index = targetCells.Count - 1;
                int[] cell = targetCells[index];

                targetCells.RemoveAt(index);

                if (!board.Cells[cell[1], cell[0]].isShot)
                    return cell;
            }

            return null;
        }

        /// <summary>
        /// Добавляет клетку в список целей.
        /// </summary>
        private void AddTarget(int x, int y, GameBoard board)
        {
            Cell cell = board.GetCell(x, y);

            if (cell == null || cell.isShot)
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
