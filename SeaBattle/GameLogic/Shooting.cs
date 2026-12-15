using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.GameLogic
{
    /// <summary>
    /// Отвечает за обработку выстрелов.
    /// </summary>
    public class Shooting
    {
        /// <summary>
        /// Выполняет выстрел по указанной клетке.
        /// </summary>
        /// <param name="board">Игровое поле.</param>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <returns>Результат выстрела.</returns>
        public string Shoot(GameBoard board, int x, int y)
        {
            if (board == null)
                return "Игровое поле не задано.";

            Cell cell = board.GetCell(x, y);

            if (cell == null)
                return "Неверные координаты.";

            if (cell.isShot)
                return "В эту клетку уже стреляли.";

            cell.isShot = true;

            if (!cell.HasShip)
                return "Промах!";

            cell.Ship.TakeDamage();

            if (cell.Ship.IsDestroyed)
                return "Корабль уничтожен!";

            return "Попадание!";
        }
    }
}
