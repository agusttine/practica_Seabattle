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
        /// коорд. клетки по горизонтали
        /// </summary>
        public int X {  get; set; }
        /// <summary>
        /// коорд. клетки по вертикали
        /// </summary>
        public int Y { get; set; }
        /// <summary>
        /// показывает находится ли корабль в клетке
        /// </summary>
        public bool HasShip { get; set; }
        /// <summary>
        /// была ли клектка обстрелена
        /// </summary>
        public bool isShot { get; set; }
        /// <summary>
        /// корабль, которому принадлежит клетка
        /// </summary>
        public Ship Ship { get; set; }
        /// <summary>
        /// создает новую клетку
        /// </summary>
        /// <param name="x">коорд. х</param>
        /// <param name="y">коорд. у</param>
        public Cell(int x, int y)
        {
            if (x < 0 || y < 0)
                throw new System.ArgumentException("Координаты не могут быть отрицательными");
             X = x; Y = y;
            HasShip = false;
            isShot = false;
            Ship = null;
        }
    }
}
