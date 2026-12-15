using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.AI
{
    /// <summary>
    /// Отвечает за действия компьютерного противника.
    /// </summary>
    public class Bot
    {
        private Random random;
        private List<int[]> targetCells;

        /// <summary>
        /// Создает компьютерного противника.
        /// </summary>
        public Bot()
        {
            random = new Random();
            targetCells = new List<int[]>();
        }

        /// <summary>
        /// Выбирает клетку для выстрела.
        /// </summary>
        /// <param name="board">Поле игрока.</param>
        /// <returns>Координаты выбранной клетки.</returns>
        public int[] GetShot(GameBoard board)
        {
            if (board == null)
                return null;

            while (targetCells.Count > 0)
            {
                int index = targetCells.Count - 1;
                int[] cell = targetCells[index];
                targetCells.RemoveAt(index);

                if (!board.Cells[cell[1], cell[0]].isShot)
                    return cell;
            }

            return GetRandomShot(board);
        }

        /// <summary>
        /// Выбирает случайную клетку.
        /// </summary>
        /// <param name="board">Игровое поле.</param>
        /// <returns>Координаты клетки.</returns>
        public int[] GetRandomShot(GameBoard board)
        {
            if (board == null)
                return null;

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

            int index = random.Next(availableCells.Count);

            return availableCells[index];
        }

        /// <summary>
        /// Добавляет соседние клетки после попадания.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="board">Игровое поле.</param>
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
        /// Добавляет клетку в список целей.
        /// </summary>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="board">Игровое поле.</param>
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
