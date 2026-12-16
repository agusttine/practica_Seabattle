using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.GameLogic
{
    /// <summary>
    /// Отвечает за размещение кораблей на игровом поле.
    /// </summary>
    public class ShipPlacement
    {
        /// <summary>
        /// Проверяет, можно ли разместить корабль.
        /// </summary>
        public bool CanPlaceShip(GameBoard board, Ship ship,
            int x, int y, ShipDirection direction)
        {
            if (board == null || ship == null)
                return false;

            if (ship.Size <= 0)
                return false;

            if (direction != ShipDirection.Horizontal &&
                direction != ShipDirection.Vertical)
                return false;

            for (int i = 0; i < ship.Size; i++)
            {
                int cellX = x;
                int cellY = y;

                if (direction == ShipDirection.Horizontal)
                    cellX += i;
                else
                    cellY += i;

                if (cellX < 0 || cellX >= board.Width ||
                    cellY < 0 || cellY >= board.Height)
                    return false;

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int checkX = cellX + dx;
                        int checkY = cellY + dy;

                        if (checkX < 0 || checkX >= board.Width ||
                            checkY < 0 || checkY >= board.Height)
                            continue;

                        Cell cell = board.GetCell(checkX, checkY);

                        if (cell.HasShip || cell.HasMine || cell.HasReef)
                            return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Размещает корабль на игровом поле.
        /// </summary>
        public bool PlaceShip(GameBoard board, Ship ship,
            int x, int y, ShipDirection direction)
        {
            if (!CanPlaceShip(board, ship, x, y, direction))
                return false;

            ship.Cells.Clear();

            for (int i = 0; i < ship.Size; i++)
            {
                int cellX = x;
                int cellY = y;

                if (direction == ShipDirection.Horizontal)
                    cellX += i;
                else
                    cellY += i;

                Cell cell = board.GetCell(cellX, cellY);

                cell.HasShip = true;
                cell.Ship = ship;

                ship.Cells.Add(cell);
            }

            if (!board.Ships.Contains(ship))
                board.Ships.Add(ship);

            return true;
        }
    }
}
