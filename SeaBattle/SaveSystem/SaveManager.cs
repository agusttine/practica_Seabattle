using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Serialization;
using System.Web.Script.Serialization;
using SeaBattle.GameLogic;

namespace SeaBattle.SaveSystem
{
    /// <summary>
    /// Управляет преобразованием игровых полей в данные сохранения.
    /// </summary>
    internal class SaveManager
    {
        public List<CellSaveData> GetCellsData(GameBoard board)
        {
            List<CellSaveData> result = new List<CellSaveData>();

            if (board == null)
                return result;

            for (int y = 0; y < board.Height; y++)
            {
                for (int x = 0; x < board.Width; x++)
                {
                    Cell cell = board.GetCell(x, y);
                    CellSaveData data = new CellSaveData();

                    data.X = x;
                    data.Y = y;
                    data.HasShip = cell.HasShip;
                    data.HasMine = cell.HasMine;
                    data.HasReef = cell.HasReef;
                    data.IsShot = cell.isShot;

                    if (cell.Ship != null)
                    {
                        data.ShipId = board.Ships.IndexOf(cell.Ship) + 1;
                        data.ShipSize = cell.Ship.Size;
                        data.ShipDamage =
                            cell.Ship.Size - cell.Ship.Health;
                    }

                    result.Add(data);
                }
            }

            return result;
        }

        public GameBoard RestoreBoard(
            int width,
            int height,
            List<CellSaveData> cellsData)
        {
            GameBoard board = new GameBoard(width, height);

            if (cellsData == null)
                return board;

            Dictionary<int, Ship> ships = new Dictionary<int, Ship>();
            Dictionary<int, int> damages = new Dictionary<int, int>();

            foreach (CellSaveData data in cellsData)
            {
                Cell cell = board.GetCell(data.X, data.Y);

                if (cell == null)
                    continue;

                cell.HasMine = data.HasMine;
                cell.HasReef = data.HasReef;
                cell.isShot = data.IsShot;

                if (data.HasShip && data.ShipId > 0 && data.ShipSize > 0)
                {
                    Ship ship;

                    if (!ships.ContainsKey(data.ShipId))
                    {
                        ship = new Ship(
                            "Корабль " + data.ShipId,
                            data.ShipSize);

                        ships.Add(data.ShipId, ship);
                        damages.Add(data.ShipId, data.ShipDamage);
                        board.Ships.Add(ship);
                    }
                    else
                    {
                        ship = ships[data.ShipId];
                    }

                    cell.HasShip = true;
                    cell.Ship = ship;
                    ship.Cells.Add(cell);
                }
            }

            foreach (KeyValuePair<int, Ship> item in ships)
            {
                item.Value.RestoreHealth(
                    item.Value.Size - damages[item.Key]);
            }

            return board;
        }

        public SaveData CreateSaveData(GameManager game, bool playerTurn)
        {
            if (game == null)
                return null;

            SaveData data = new SaveData();

            data.BoardWidth = game.Settings.BoardWidth;
            data.BoardHeight = game.Settings.BoardHeight;
            data.GameMode = (int)game.Settings.Mode;
            data.Difficulty = (int)game.Settings.Difficulty;
            data.GameOver = game.GameOver;
            data.Winner = game.Winner;
            data.PlayerTurn = playerTurn;

            data.PlayerCells = GetCellsData(game.PlayerBoard);
            data.ComputerCells = GetCellsData(game.ComputerBoard);

            return data;
        }

        public void SaveJson(SaveData data, string path)
        {
            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string json = serializer.Serialize(data);
            File.WriteAllText(path, json);
        }

        public SaveData LoadJson(string path)
        {
            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            string json = File.ReadAllText(path);
            return serializer.Deserialize<SaveData>(json);
        }

        public void SaveXml(SaveData data, string path)
        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(SaveData));

            using (FileStream stream =
                new FileStream(path, FileMode.Create))
            {
                serializer.Serialize(stream, data);
            }
        }

        public SaveData LoadXml(string path)
        {
            XmlSerializer serializer =
                new XmlSerializer(typeof(SaveData));

            using (FileStream stream =
                new FileStream(path, FileMode.Open))
            {
                return (SaveData)serializer.Deserialize(stream);
            }
        }
    }
}
