using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.Models
{
    /// <summary>
    /// Игровое поле.
    /// </summary>
    public class GameBoard
    {
        public int Width { get; private set; }
        public int Height { get; private set; }

        public Cell[,] Cells { get; private set; }

        public List<Ship> Ships { get; set; }

        public GameBoard(int width, int height)
        {
            if (width <= 0 || height <= 0)
                throw new ArgumentException("Размеры поля должны быть больше 0");

            Width = width;
            Height = height;

            Ships = new List<Ship>();

            Initialize();
        }

        /// <summary>
        /// Создаёт клетки игрового поля.
        /// </summary>
        public void Initialize()
        {
            Cells = new Cell[Height, Width];

            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Cells[y, x] = new Cell(x, y);
                }
            }
        }

        /// <summary>
        /// Возвращает клетку по координатам.
        /// </summary>
        public Cell GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return null;

            return Cells[y, x];
        }

        /// <summary>
        /// Размещает мину.
        /// </summary>
        public bool PlaceMine(int x, int y)
        {
            Cell cell = GetCell(x, y);

            if (cell == null || cell.HasShip ||
                cell.HasMine || cell.HasReef)
                return false;

            cell.HasMine = true;
            return true;
        }

        /// <summary>
        /// Размещает риф.
        /// </summary>
        public bool PlaceReef(int x, int y)
        {
            Cell cell = GetCell(x, y);

            if (cell == null || cell.HasShip ||
                cell.HasMine || cell.HasReef)
                return false;

            cell.HasReef = true;
            return true;
        }

        /// <summary>
        /// Подсчитывает количество непотопленных кораблей.
        /// </summary>
        public int GetAliveShipsCount()
        {
            int count = 0;

            foreach (Ship ship in Ships)
            {
                if (!ship.IsDestroyed)
                    count++;
            }

            return count;
        }

        /// <summary>
        /// Проверяет, уничтожены ли все корабли.
        /// </summary>
        public bool AreAllShipsDestroyed()
        {
            return Ships.Count > 0 && GetAliveShipsCount() == 0;
        }

        /// <summary>
        /// Очищает игровое поле.
        /// </summary>
        public void Clear()
        {
            Ships.Clear();
            Initialize();
        }
    }
}
