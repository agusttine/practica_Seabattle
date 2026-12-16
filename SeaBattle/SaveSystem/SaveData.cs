using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.SaveSystem
{
    /// <summary>
    /// Хранит данные сохраненной игры.
    /// </summary>
    public class SaveData
    {
        public int BoardWidth { get; set; }
        public int BoardHeight { get; set; }

        public int GameMode { get; set; }
        public int Difficulty { get; set; }

        public bool GameOver { get; set; }
        public string Winner { get; set; }
        public bool PlayerTurn { get; set; }

        public List<CellSaveData> PlayerCells { get; set; }
        public List<CellSaveData> ComputerCells { get; set; }

        public SaveData()
        {
            PlayerCells = new List<CellSaveData>();
            ComputerCells = new List<CellSaveData>();
            Winner = "";
        }
    }

    public class CellSaveData
    {
        public int X { get; set; }
        public int Y { get; set; }

        public bool HasShip { get; set; }
        public bool HasMine { get; set; }
        public bool HasReef { get; set; }
        public bool IsShot { get; set; }

        public int ShipId { get; set; }
        public int ShipSize { get; set; }
        public int ShipDamage { get; set; }
    }

}
