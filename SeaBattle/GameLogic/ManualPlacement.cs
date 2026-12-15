using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.GameLogic
{
    /// <summary>
    /// Отвечает за ручную расстановку кораблей.
    /// </summary>
    public class ManualPlacement
    {
        private ShipPlacement placement;

        /// <summary>
        /// Создает систему ручной расстановки.
        /// </summary>
        public ManualPlacement()
        {
            placement = new ShipPlacement();
        }

        /// <summary>
        /// Размещает выбранный корабль на поле.
        /// </summary>
        /// <param name="board">Игровое поле.</param>
        /// <param name="ship">Выбранный корабль.</param>
        /// <param name="x">Координата X.</param>
        /// <param name="y">Координата Y.</param>
        /// <param name="direction">Направление корабля.</param>
        /// <returns>True, если корабль размещен.</returns>
        public bool PlaceShip(GameBoard board, Ship ship,
            int x, int y, ShipDirection direction)
        {
            return placement.PlaceShip(board, ship, x, y, direction);
        }
    }
}
