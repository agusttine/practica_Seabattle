using SeaBattle.GameLogic;
using SeaBattle.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SeaBattle
{
    public partial class Battle : Form
    {
        private GameManager game;
        private AutomaticPlacement automaticPlacement;
        private bool playerTurn;
        public Battle()
        {
            InitializeComponent();
            automaticPlacement = new AutomaticPlacement();

            // Настройка списков
            if (modeBox.Items.Count == 0)
            {
                modeBox.Items.Add("Классический");
                modeBox.Items.Add("Расширенный");
            }

            if (difficultyBox.Items.Count == 0)
            {
                difficultyBox.Items.Add("Лёгкая");
                difficultyBox.Items.Add("Средняя");
                difficultyBox.Items.Add("Сложная");
            }

            modeBox.DropDownStyle = ComboBoxStyle.DropDownList;
            difficultyBox.DropDownStyle = ComboBoxStyle.DropDownList;

            if (modeBox.SelectedIndex == -1)
                modeBox.SelectedIndex = 0;

            if (difficultyBox.SelectedIndex == -1)
                difficultyBox.SelectedIndex = 0;

            // Настройка таблиц
            ConfigureGrid(playerGrid);
            ConfigureGrid(computerGrid);

            // Подключение кнопок
            newGameButton.Click += NewGameButton_Click;
            autoButton.Click += AutoButton_Click;

            modeBox.SelectedIndexChanged += ModeBox_SelectedIndexChanged;
            difficultyBox.SelectedIndexChanged += DifficultyBox_SelectedIndexChanged;

            computerGrid.CellMouseClick += ComputerGrid_CellMouseClick;

            manualButton.Enabled = false;
            saveButton.Enabled = false;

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
            grid.RowHeadersVisible = true;
            grid.RowHeadersWidth = 40;
            grid.ColumnHeadersVisible = false;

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
        }

        /// <summary>
        /// Начинает новую игру.
        /// </summary>
        private void StartNewGame()
        {
            game = new GameManager();

            if (modeBox.SelectedIndex == 1)
                game.SetGameMode(GameMode.Extended);
            else
                game.SetGameMode(GameMode.Classic);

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

            playerTurn = true;

            RenderBoards();

            statusLabel.Text =
                "Ваш ход. Выберите клетку противника.";
        }

        /// <summary>
        /// Устанавливает сложность игры.
        /// </summary>
        private void SetDifficulty()
        {
            if (difficultyBox.SelectedIndex == 1)
                game.SetDifficulty(Difficulty.Medium);
            else if (difficultyBox.SelectedIndex == 2)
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

                    if (cell.HasShip && !cell.isShot)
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

                    if (cell.isShot && cell.HasShip)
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

            playerGrid.ClearSelection();
            computerGrid.ClearSelection();
        }

        /// <summary>
        /// Обрабатывает нажатие на поле противника.
        /// </summary>

        private void ComputerGrid_CellMouseClick(
            object sender,
            DataGridViewCellMouseEventArgs e)
        {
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

            string result = game.PlayerShoot(x, y);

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

                string result = game.ComputerShoot();

                RenderBoards();

                if (game.GameOver)
                {
                    EndGame();
                    return;
                }

                if (result == "Промах!")
                {
                    playerTurn = true;
                    statusLabel.Text = "Компьютер промахнулся. Ваш ход.";
                    return;
                }

                if (result == "Нет доступных клеток.")
                {
                    playerTurn = true;
                    statusLabel.Text = "Компьютер больше не может стрелять.";
                    return;
                }
            }
        }

        /// <summary>
        /// Показывает победителя.
        /// </summary>
        private void EndGame()
        {
            playerTurn = false;

            statusLabel.Text = "Победитель: " + game.Winner;

            MessageBox.Show(
                "Победитель: " + game.Winner,
                "Морской бой");
        }

        private void NewGameButton_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void AutoButton_Click(object sender, EventArgs e)
        {
            StartNewGame();
            statusLabel.Text = "Корабли расставлены автоматически.";
        }

        private void ModeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (modeBox.SelectedIndex >= 0)
                StartNewGame();
        }

        private void DifficultyBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (game != null)
            {
                SetDifficulty();
                statusLabel.Text = "Сложность изменена.";
            }
        }
    }
}
