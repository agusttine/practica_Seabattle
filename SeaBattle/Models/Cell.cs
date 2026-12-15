using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.Models
{
    public class Cell
    {
        /// <summary>
        /// Координата клетки по горизонтали.
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// Координата клетки по вертикали.
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// Показывает, находится ли корабль в клетке.
        /// </summary>
        public bool HasShip { get; set; }

        /// <summary>
        /// Показывает, была ли клетка обстреляна.
        /// </summary>
        public bool isShot { get; set; }

        /// <summary>
        /// Корабль, которому принадлежит клетка.
        /// </summary>
        public Ship Ship { get; set; }

        /// <summary>
        /// Показывает, находится ли в клетке мина.
        /// </summary>
        public bool HasMine { get; set; }

        /// <summary>
        /// Показывает, находится ли в клетке риф.
        /// </summary>
        public bool HasReef { get; set; }

        /// <summary>
        /// Создаёт новую клетку.
        /// </summary>
        public Cell(int x, int y)
        {
            if (x < 0 || y < 0)
                throw new System.ArgumentException(
                    "Координаты не могут быть отрицательными");

            X = x;
            Y = y;

            HasShip = false;
            isShot = false;
            Ship = null;

            HasMine = false;
            HasReef = false;
        }
    }
}
