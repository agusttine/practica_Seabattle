using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.Models
{
    /// <summary>
    /// Направление размещения корабля.
    /// </summary>
    public enum ShipDirection
    {
        Horizontal,
        Vertical
    }

    /// <summary>
    /// Уровень сложности компьютерного противника.
    /// </summary>
    public enum Difficulty
    {
        Easy,
        Medium,
        Hard
    }

    /// <summary>
    /// Режим игры.
    /// </summary>
    public enum GameMode
    {
        Classic,
        Extended,
        MinesAndReefs
    }

    /// <summary>
    /// Тип клетки игрового поля.
    /// </summary>
    public enum CellType
    {
        Empty,
        Ship,
        Hit,
        Miss
    }
}
