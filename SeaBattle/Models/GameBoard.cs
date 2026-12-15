using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.Models
{
    /// <summary>
    /// Игровое поле
    /// </summary>
    public class GameBoard
    {
        /// <summary>
        /// Ширина
        /// </summary>
        public int Width { get; private set; }
        /// <summary>
        /// Высота
        /// </summary>
        public int Height { get; private set; }
        /// <summary>
        /// Двумерный массив клеток игрового поля
        /// </summary>
        public Cell[,] Cells { get; private set; }
        /// <summary>
        /// список кораблей на игровом поле
        /// </summary>
        public List<Ship> Ships { get; set; }
        /// <summary>
        /// Создает игровое поле
        /// </summary>
        /// <param name="width">ширина поля</param>
        /// <param name="height">высота поля</param>
        public GameBoard(int width, int height)
        {
            if (width <= 0 ||  height <= 0)
                throw new System.ArgumentException("Размеры поля должны быть больше 0");
            Width = width;
            Height = height;
            Ships = new List<Ship>();
            Initialize();
        }
        /// <summary>
        /// Создает клетки игорового поля
        /// </summary>
        public void Initialize()
        {
            Cells = new Cell[Height, Width];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Cells[y,x] = new Cell(x, y);
                }
            }
        }
        /// <summary>
        /// возвращает клетку по коородинатам
        /// </summary>
        /// <param name="x">коорд. х</param>
        /// <param name="y">коорд. у</param>
        /// <returns>клетка или null, если координаты не верны</returns>
        public Cell GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return null;

            return Cells[y, x];
        }

        /// <summary>
        /// Подсчитывает количество непотопленных кораблей.
        /// </summary>
        /// <returns>Количество оставшихся кораблей.</returns>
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
        /// <returns>True, если все корабли уничтожены.</returns>
        public bool AreAllShipsDestroyed()
        {
            return Ships.Count > 0 && GetAliveShipsCount() == 0;
        }

        /// <summary>
        /// Очищает игровое поле и список кораблей.
        /// </summary>
        public void Clear()
        {
            Ships.Clear();
            Initialize();
        }

    }
}
