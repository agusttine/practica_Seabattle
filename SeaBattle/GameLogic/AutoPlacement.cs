using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.GameLogic
{
    /// <summary>
    /// Отвечает за автоматическую расстановку кораблей.
    /// </summary>
    public class AutoPlacement
    {
        private ShipPlacement placement;
        private Random random;

        /// <summary>
        /// Создает систему автоматической расстановки.
        /// </summary>
        public AutoPlacement()
        {
            placement = new ShipPlacement();
            random = new Random();
        }

        /// <summary>
        /// Автоматически размещает все корабли на поле.
        /// </summary>
        /// <param name="board">Игровое поле.</param>
        /// <returns>True, если все корабли размещены.</returns>
        public bool PlaceAllShips(GameBoard board)
        {
            if (board == null)
                return false;

            board.Clear();

            foreach (int size in new int[] { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 })
            {
                bool placed = false;

                for (int attempt = 0; attempt < 1000; attempt++)
                {
                    int x = random.Next(board.Width);
                    int y = random.Next(board.Height);

                    ShipDirection direction;

                    if (random.Next(2) == 0)
                        direction = ShipDirection.Horizontal;
                    else
                        direction = ShipDirection.Vertical;

                    Ship ship = new Ship("Корабль", size);

                    if (placement.PlaceShip(board, ship, x, y, direction))
                    {
                        placed = true;
                        break;
                    }
                }

                if (!placed)
                {
                    board.Clear();
                    return false;
                }
            }

            return true;
        }
    }
}
