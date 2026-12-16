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
        /// Случайно размещает мины и рифы.
        /// </summary>
        public bool PlaceRandomMinesAndReefs(int mineCount, int reefCount)
        {
            Random random = new Random();

            int minesPlaced = 0;
            int reefsPlaced = 0;
            int attempts = 0;
            int maxAttempts = Width * Height * 10;

            while (minesPlaced < mineCount && attempts < maxAttempts)
            {
                int x = random.Next(Width);
                int y = random.Next(Height);

                if (PlaceMine(x, y))
                    minesPlaced++;

                attempts++;
            }

            attempts = 0;

            while (reefsPlaced < reefCount && attempts < maxAttempts)
            {
                int x = random.Next(Width);
                int y = random.Next(Height);

                if (PlaceReef(x, y))
                    reefsPlaced++;

                attempts++;
            }

            return minesPlaced == mineCount &&
                   reefsPlaced == reefCount;
        }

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

        public bool AreAllShipsDestroyed()
        {
            return Ships.Count > 0 && GetAliveShipsCount() == 0;
        }

        public void Clear()
        {
            Ships.Clear();
            Initialize();
        }
    }
}
