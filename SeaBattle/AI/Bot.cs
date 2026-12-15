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

        /// <summary>
        /// Создает компьютерного противника.
        /// </summary>
        public Bot()
        {
            random = new Random();
        }

        /// <summary>
        /// Выбирает случайную клетку для выстрела.
        /// </summary>
        /// <param name="board">Поле противника.</param>
        /// <returns>Координаты выбранной клетки.</returns>
        public int[] GetRandomShot(GameBoard board)
        {
            if (board == null)
                return null;

            int x;
            int y;

            do
            {
                x = random.Next(board.Width);
                y = random.Next(board.Height);

            } while (board.Cells[y, x].isShot);

            return new int[] { x, y };
        }
    }
}
