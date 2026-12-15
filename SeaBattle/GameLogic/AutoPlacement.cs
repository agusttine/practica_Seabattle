using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.GameLogic
{
    /// <summary>
    /// Выполняет автоматическую расстановку кораблей.
    /// </summary>
    public class AutomaticPlacement
    {
        private ShipPlacement placement;
        private Random random;

        public AutomaticPlacement()
        {
            placement = new ShipPlacement();
            random = new Random();
        }

        /// <summary>
        /// Расставляет корабли заданных размеров.
        /// </summary>
        public bool PlaceAllShips(GameBoard board, List<int> shipSizes)
        {
            if (board == null || shipSizes == null)
                return false;

            board.Clear();

            foreach (int size in shipSizes)
            {
                bool placed = false;

                for (int i = 0; i < 1000; i++)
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

        /// <summary>
        /// Расставляет стандартный классический флот.
        /// </summary>
        public bool PlaceAllShips(GameBoard board)
        {
            List<int> sizes = new List<int>
            {
                4, 3, 3, 2, 2, 2, 1, 1, 1, 1
            };

            return PlaceAllShips(board, sizes);
        }
    }
}
