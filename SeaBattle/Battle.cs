using SeaBattle.GameLogic;
using SeaBattle.Models;
using SeaBattle.SaveSystem;
using SeaBattle.Audio;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SeaBattle
{
    public partial class Battle : Form
    {
        private GameManager game;
        private AutomaticPlacement automaticPlacement;
        private ManualPlacement manualPlacement;

        private bool playerTurn;
        private bool manualMode;
        private bool endGameShown;
        private List<Ship> shipsToPlace;
        private int currentShipIndex;
        private ShipDirection currentDirection;

        private int modeIndex;
        private int difficultyIndex;

        private SaveManager saveManager = new SaveManager();
        private SoundManager soundManager = new SoundManager();

        public Battle(int modeIndex, int difficultyIndex)
        {
            InitializeComponent();

            this.Resize += Battle_Resize;
            this.modeIndex = modeIndex;
            this.difficultyIndex = difficultyIndex;

            automaticPlacement = new AutomaticPlacement();
            manualPlacement = new ManualPlacement();

            currentDirection = ShipDirection.Horizontal;
            manualMode = false;

            ConfigureGrid(playerGrid);
            ConfigureGrid(computerGrid);

            manualButton.Click += ManualButton_Click;
            autoButton.Click += AutoButton_Click;
            saveButton.Click += SaveButton_Click;

            playerGrid.CellMouseClick += PlayerGrid_CellMouseClick;
            computerGrid.CellMouseClick += ComputerGrid_CellMouseClick;

            StartNewGame();
        }

        /// <summary>
        /// Настраивает таблицу игрового поля.
        /// </summary>
        private void ConfigureGrid(DataGridView grid)
        {
            grid.Columns.Clear();
            grid.Rows.Clear();

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToResizeRows = false;

            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidth = 40;
            grid.ColumnHeadersVisible = false;

            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            grid.SelectionMode = DataGridViewSelectionMode.CellSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            grid.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            grid.DefaultCellStyle.Font =
                new Font("Arial", 12, FontStyle.Bold);

            grid.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.RowTemplate.Height = 28;
        }

        /// <summary>
        /// Создаёт строки и столбцы игрового поля.
        /// </summary>
        private void CreateBoardGrid(DataGridView grid, int size)
        {
            grid.Columns.Clear();
            grid.Rows.Clear();

            for (int x = 0; x < size; x++)
            {
                DataGridViewTextBoxColumn column =
                    new DataGridViewTextBoxColumn();

                column.Width = 30;
                column.SortMode =
                    DataGridViewColumnSortMode.NotSortable;

                grid.Columns.Add(column);
            }

            grid.Rows.Add(size);

            for (int y = 0; y < size; y++)
            {
                grid.Rows[y].Height = 28;
                grid.Rows[y].HeaderCell.Value = (y + 1).ToString();
            }
            ResizeBothGrids();
        }

        /// <summary>
        /// Начинает новую игру с настройками из стартового меню.
        /// </summary>
        private void StartNewGame()
        {
            endGameShown = false;

            saveButton.Enabled = false;

            game = new GameManager();

            manualMode = false;
            playerTurn = true;

            if (modeIndex == 0)
                game.Settings.SetClassicMode();
            else if (modeIndex == 1)
                game.Settings.SetExtendedMode();
            else
                game.Settings.SetMinesAndReefsMode();

            game.SetGameMode(game.Settings.Mode);

            SetDifficulty();

            int size = game.Settings.BoardWidth;

            CreateBoardGrid(playerGrid, size);
            CreateBoardGrid(computerGrid, size);

            bool playerPlaced = automaticPlacement.PlaceAllShips(
                game.PlayerBoard,
                game.Settings.ShipSizes);

            bool computerPlaced = automaticPlacement.PlaceAllShips(
                game.ComputerBoard,
                game.Settings.ShipSizes);

            if (!playerPlaced || !computerPlaced)
            {
                MessageBox.Show("Не удалось расставить корабли.");
                return;
            }

            if (game.Settings.Mode == GameMode.MinesAndReefs)
            {
                bool playerHazards =
                    game.PlayerBoard.PlaceRandomMinesAndReefs(10, 15);

                bool computerHazards =
                    game.ComputerBoard.PlaceRandomMinesAndReefs(10, 15);

                if (!playerHazards || !computerHazards)
                {
                    MessageBox.Show("Не удалось разместить мины и рифы.");
                    return;
                }
            }

            playerTurn = true;

            RenderBoards();

            statusLabel.Text =
                "Ваш ход. Выберите клетку противника.";

            saveButton.Enabled = true;
        }

        /// <summary>
        /// Устанавливает сложность игры.
        /// </summary>
        private void SetDifficulty()
        {
            if (difficultyIndex == 1)
                game.SetDifficulty(Difficulty.Medium);
            else if (difficultyIndex == 2)
                game.SetDifficulty(Difficulty.Hard);
            else
                game.SetDifficulty(Difficulty.Easy);
        }

        /// <summary>
        /// Отображает состояние игровых полей.
        /// </summary>
        private void RenderBoards()
        {
            if (game == null)
                return;

            // Поле игрока
            for (int y = 0; y < game.PlayerBoard.Height; y++)
            {
                for (int x = 0; x < game.PlayerBoard.Width; x++)
                {
                    Cell cell = game.PlayerBoard.Cells[y, x];

                    if (y >= playerGrid.Rows.Count ||
                        x >= playerGrid.Columns.Count)
                        continue;

                    DataGridViewCell view = playerGrid.Rows[y].Cells[x];

                    view.Value = "";
                    view.Style.BackColor = Color.LightBlue;
                    view.Style.ForeColor = Color.Black;

                    if (cell.HasReef)
                    {
                        view.Value = "⛰︎";
                        view.Style.BackColor = Color.DarkGreen;
                        view.Style.ForeColor = Color.White;
                    }
                    else if (cell.HasMine)
                    {
                        view.Value = "⚠︎";
                        view.Style.BackColor = Color.DarkOrange;
                        view.Style.ForeColor = Color.White;
                    }
                    else if (cell.HasShip && !cell.isShot)
                    {
                        view.Value = "■";
                        view.Style.BackColor = Color.Gray;
                    }
                    else if (cell.isShot && cell.HasShip)
                    {
                        view.Value = "X";
                        view.Style.BackColor = Color.IndianRed;
                    }
                    else if (cell.isShot)
                    {
                        view.Value = "•";
                        view.Style.BackColor = Color.LightGray;
                    }
                }
            }

            // Поле противника
            for (int y = 0; y < game.ComputerBoard.Height; y++)
            {
                for (int x = 0; x < game.ComputerBoard.Width; x++)
                {
                    Cell cell = game.ComputerBoard.Cells[y, x];

                    if (y >= computerGrid.Rows.Count ||
                        x >= computerGrid.Columns.Count)
                        continue;

                    DataGridViewCell view = computerGrid.Rows[y].Cells[x];

                    view.Value = "";
                    view.Style.BackColor = Color.LightBlue;
                    view.Style.ForeColor = Color.Black;

                    if (cell.isShot && cell.HasReef)
                    {
                        view.Value = "♟";
                        view.Style.BackColor = Color.DarkGreen;
                        view.Style.ForeColor = Color.White;
                    }
                    else if (cell.isShot && cell.HasMine)
                    {
                        view.Value = "●";
                        view.Style.BackColor = Color.DarkOrange;
                        view.Style.ForeColor = Color.White;
                    }
                    else if (cell.isShot && cell.HasShip)
                    {
                        view.Value = "X";
                        view.Style.BackColor = Color.IndianRed;
                    }
                    else if (cell.isShot)
                    {
                        view.Value = "•";
                        view.Style.BackColor = Color.LightGray;
                    }
                }
            }
            UpdateShipCounters();
            playerGrid.ClearSelection();
            computerGrid.ClearSelection();
        }

        /// <summary>
        /// Обрабатывает нажатие на поле игрока.
        /// </summary>
        private void PlayerGrid_CellMouseClick(
            object sender,
            DataGridViewCellMouseEventArgs e)
        {
            if (!manualMode)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (e.Button == MouseButtons.Right)
            {
                ChangeShipDirection();

                string direction =
                    currentDirection == ShipDirection.Horizontal
                    ? "горизонтальное"
                    : "вертикальное";

                statusLabel.Text =
                    "Направление изменено: " + direction;

                return;
            }

            if (e.Button != MouseButtons.Left)
                return;

            if (currentShipIndex >= shipsToPlace.Count)
                return;

            int x = e.ColumnIndex;
            int y = e.RowIndex;

            Ship ship = shipsToPlace[currentShipIndex];

            bool placed = manualPlacement.PlaceShip(
                game.PlayerBoard,
                ship,
                x,
                y,
                currentDirection);

            if (!placed)
            {
                statusLabel.Text =
                    "Нельзя разместить корабль здесь!";

                return;
            }

            currentShipIndex++;

            RenderBoards();

            if (currentShipIndex >= shipsToPlace.Count)
            {
                FinishManualPlacement();
                return;
            }

            string directionText =
                currentDirection == ShipDirection.Horizontal
                ? "горизонтально"
                : "вертикально";

            statusLabel.Text =
                "Разместите корабль размером "
                + shipsToPlace[currentShipIndex].Size
                + " клеток. Направление: "
                + directionText
                + ". Правая кнопка мыши — изменить направление.";
        }

        /// <summary>
        /// Обрабатывает нажатие на поле противника.
        /// </summary>
        private void ComputerGrid_CellMouseClick(
            object sender,
            DataGridViewCellMouseEventArgs e)
        {
            if (game == null || manualMode || !playerTurn)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            int x = e.ColumnIndex;
            int y = e.RowIndex;

            Cell cell = game.ComputerBoard.GetCell(x, y);

            statusLabel.Text =
                "Нажата клетка: X = " + (x + 1) +
                ", Y = " + (y + 1);

            if (cell == null)
                return;

            if (cell.isShot)
            {
                statusLabel.Text += " — уже проверена";
                return;
            }

            //soundManager.PlayShot();

            string result = game.PlayerShoot(x, y);

            if (result == "Промах!")
                soundManager.PlayMiss();
            else if (result.Contains("уничтож") ||
                     result.Contains("потоп"))
                soundManager.PlayDestroy();
            else
                soundManager.PlayHit();

            RenderBoards();

            statusLabel.Text += " — " + result;

            if (game.GameOver)
            {
                EndGame();
                return;
            }

            if (result == "Промах!")
            {
                playerTurn = false;
                ComputerTurn();
            }
        }

        /// <summary>
        /// Выполняет ход компьютера.
        /// </summary>
        private void ComputerTurn()
        {
            int attempts = 0;

            int maxAttempts =
                game.PlayerBoard.Width * game.PlayerBoard.Height;

            while (!game.GameOver && attempts < maxAttempts)
            {
                attempts++;

                //soundManager.PlayShot();

                string result = game.ComputerShoot();

                if (result == "Промах!")
                    soundManager.PlayMiss();
                else if (result.Contains("уничтож") ||
                         result.Contains("потоп"))
                    soundManager.PlayDestroy();
                else if (result != "Нет доступных клеток.")
                    soundManager.PlayHit();

                RenderBoards();

                if (game.GameOver)
                {
                    EndGame();
                    return;
                }

                if (result == "Промах!")
                {
                    playerTurn = true;
                    statusLabel.Text =
                        "Компьютер промахнулся. Ваш ход.";

                    return;
                }

                if (result == "Нет доступных клеток.")
                {
                    playerTurn = true;
                    statusLabel.Text =
                        "Компьютер больше не может стрелять.";

                    return;
                }
            }
        }

        /// <summary>
        /// Показывает победителя.
        /// </summary>
        private void EndGame()
        {
            if (!game.GameOver || endGameShown)
                return;

            endGameShown = true;

            string message;

            if (game.Winner == "Игрок")
                message = "Поздравляем! Ты победил!";
            else
                message = "Ты проиграл! Компьютер победил.";

            DialogResult result = MessageBox.Show(
                message + "\n\nДа — новая игра.\nНет — вернуться в меню.",
                "Конец игры",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                StartNewGame();
            }
            else
            {
                Close();
            }
        }

        /// <summary>
        /// Начинает ручную расстановку кораблей.
        /// </summary>
        private void ManualButton_Click(object sender, EventArgs e)
        {
            game = new GameManager();

            if (modeIndex == 0)
                game.SetGameMode(GameMode.Classic);
            else if (modeIndex == 1)
                game.SetGameMode(GameMode.Extended);
            else
                game.SetGameMode(GameMode.MinesAndReefs);

            SetDifficulty();

            int size = game.Settings.BoardWidth;

            CreateBoardGrid(playerGrid, size);
            CreateBoardGrid(computerGrid, size);

            game.PlayerBoard.Clear();

            shipsToPlace = new List<Ship>();

            foreach (int shipSize in game.Settings.ShipSizes)
            {
                shipsToPlace.Add(new Ship("Корабль", shipSize));
            }

            currentShipIndex = 0;
            currentDirection = ShipDirection.Horizontal;
            manualMode = true;

            manualButton.Enabled = false;
            playerTurn = false;

            statusLabel.Text =
                "Ручная расстановка. Первый корабль: "
                + shipsToPlace[currentShipIndex].Size
                + " клеток. Направление: горизонтальное.";

            RenderBoards();
        }

        /// <summary>
        /// Выполняет автоматическую расстановку.
        /// </summary>
        private void AutoButton_Click(object sender, EventArgs e)
        {
            StartNewGame();

            statusLabel.Text =
                "Корабли расставлены автоматически.";
        }

        /// <summary>
        /// Завершает ручную расстановку.
        /// </summary>
        private void FinishManualPlacement()
        {
            bool computerPlaced = automaticPlacement.PlaceAllShips(
                game.ComputerBoard,
                game.Settings.ShipSizes);

            if (!computerPlaced)
            {
                MessageBox.Show(
                    "Не удалось расставить корабли компьютера.");

                manualMode = true;
                return;
            }

            if (game.Settings.Mode == GameMode.MinesAndReefs)
            {
                bool playerHazards =
                    game.PlayerBoard.PlaceRandomMinesAndReefs(10, 15);

                bool computerHazards =
                    game.ComputerBoard.PlaceRandomMinesAndReefs(10, 15);

                if (!playerHazards || !computerHazards)
                {
                    MessageBox.Show(
                        "Не удалось разместить мины и рифы.");

                    manualMode = true;
                    return;
                }
            }

            manualMode = false;
            playerTurn = true;

            saveButton.Enabled = true;

            RenderBoards();

            statusLabel.Text =
                "Все корабли размещены. Ваш ход!";
        }

        /// <summary>
        /// Сохраняет текущую игру в JSON или XML.
        /// </summary>
        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (game == null || manualMode)
                return;

            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter =
                "JSON файлы (*.json)|*.json|XML файлы (*.xml)|*.xml";

            dialog.FilterIndex = 1;
            dialog.DefaultExt = "json";
            dialog.AddExtension = true;
            dialog.FileName = "SeaBattleSave";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                SaveData data =
                    saveManager.CreateSaveData(game, playerTurn);

                if (dialog.FilterIndex == 1)
                    saveManager.SaveJson(data, dialog.FileName);
                else
                    saveManager.SaveXml(data, dialog.FileName);

                MessageBox.Show(
                    "Игра успешно сохранена.",
                    "Морской бой");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить игру: " + ex.Message,
                    "Ошибка сохранения");
            }
        }

        /// <summary>
        /// Загружает игру из файла, выбранного в стартовом меню.
        /// </summary>
        public void OpenLoadDialog(string fileName)
        {
            try
            {
                SaveData data;

                string extension =
                    Path.GetExtension(fileName).ToLower();

                if (extension == ".json")
                    data = saveManager.LoadJson(fileName);
                else if (extension == ".xml")
                    data = saveManager.LoadXml(fileName);
                else
                {
                    MessageBox.Show(
                        "Выбран неподдерживаемый формат файла.");

                    return;
                }

                if (data == null ||
                    data.BoardWidth <= 0 ||
                    data.BoardHeight <= 0 ||
                    data.PlayerCells == null ||
                    data.ComputerCells == null)
                {
                    MessageBox.Show(
                        "Файл сохранения повреждён или заполнен неверно.");

                    return;
                }

                if (data.GameMode < 0 || data.GameMode > 2 ||
                    data.Difficulty < 0 || data.Difficulty > 2)
                {
                    MessageBox.Show(
                        "Некорректные настройки сохранения.");

                    return;
                }

                modeIndex = data.GameMode;
                difficultyIndex = data.Difficulty;

                GameBoard playerBoard = saveManager.RestoreBoard(
                    data.BoardWidth,
                    data.BoardHeight,
                    data.PlayerCells);

                GameBoard computerBoard = saveManager.RestoreBoard(
                    data.BoardWidth,
                    data.BoardHeight,
                    data.ComputerCells);

                game.SetGameMode((GameMode)data.GameMode);
                game.SetDifficulty((Difficulty)data.Difficulty);

                game.RestoreState(
                    playerBoard,
                    computerBoard,
                    data.GameOver,
                    data.Winner);

                playerTurn = data.PlayerTurn;
                manualMode = false;

                CreateBoardGrid(playerGrid, data.BoardWidth);
                CreateBoardGrid(computerGrid, data.BoardWidth);

                RenderBoards();

                saveButton.Enabled = !game.GameOver;

                if (game.GameOver)
                    statusLabel.Text =
                        "Игра завершена. Победитель: " + game.Winner;
                else if (playerTurn)
                    statusLabel.Text =
                        "Игра загружена. Ваш ход.";
                else
                    statusLabel.Text =
                        "Игра загружена. Ход компьютера.";

                MessageBox.Show(
                    "Игра успешно загружена.",
                    "Морской бой");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить игру: " + ex.Message,
                    "Ошибка загрузки");
            }
        }

        /// <summary>
        /// Меняет направление ручной расстановки.
        /// </summary>
        private void ChangeShipDirection()
        {
            if (currentDirection == ShipDirection.Horizontal)
                currentDirection = ShipDirection.Vertical;
            else
                currentDirection = ShipDirection.Horizontal;
        }
        private void ResizeGameGrid(DataGridView grid)
        {
            if (grid.ColumnCount == 0 || grid.RowCount == 0)
                return;

            int cellWidth = grid.ClientSize.Width / grid.ColumnCount;
            int cellHeight = grid.ClientSize.Height / grid.RowCount;

            int cellSize = Math.Min(cellWidth, cellHeight);

            if (cellSize <= 0)
                return;

            for (int i = 0; i < grid.ColumnCount; i++)
            {
                grid.Columns[i].Width = cellSize;
            }

            for (int i = 0; i < grid.RowCount; i++)
            {
                grid.Rows[i].Height = cellSize;
            }
        }
        private void UpdateShipCounters()
        {
            playerShipsLabel.Text =
                "Твои корабли (в палубах): " + game.PlayerBoard.GetAliveShipsCount();

            computerShipsLabel.Text =
                "Корабли противника (в палубах): " + game.ComputerBoard.GetAliveShipsCount();
        }

        private void ResizeBothGrids()
        {
            ResizeGameGrid(playerGrid);
            ResizeGameGrid(computerGrid);
        }
        private void Battle_Resize(object sender, EventArgs e)
        {
            ResizeBothGrids();
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
