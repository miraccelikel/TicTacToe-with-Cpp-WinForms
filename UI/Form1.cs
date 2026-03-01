using System;
using System.Drawing;
using System.Windows.Forms;

namespace TicTacToe
{
    public partial class Form1 : Form
    {
        private TableLayoutPanel grid;
        private Button[,] buttons = new Button[3, 3];
        private Button restartButton;

        public Form1()
        {
            InitializeComponent();
            InitializeLayout();
            Engine.InitializeBoard();
        }

        private void InitializeLayout()
        {
            this.Text = "Tic Tac Toe";
            this.MinimumSize = new Size(400, 450);

            // Main layout container
            TableLayoutPanel mainLayout = new TableLayoutPanel();
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.RowCount = 2;
            mainLayout.ColumnCount = 1;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 85));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 15));
            this.Controls.Add(mainLayout);

            // Game grid
            grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.RowCount = 3;
            grid.ColumnCount = 3;

            for (int i = 0; i < 3; i++)
            {
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            }

            mainLayout.Controls.Add(grid, 0, 0);

            // Create buttons
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Font = new Font("Arial", 36, FontStyle.Bold);
                    btn.Tag = $"{i},{j}";
                    btn.Click += Button_Click;

                    buttons[i, j] = btn;
                    grid.Controls.Add(btn, j, i);
                }
            }

            // Restart button
            restartButton = new Button();
            restartButton.Text = "Restart Game";
            restartButton.Dock = DockStyle.Fill;
            restartButton.Font = new Font("Arial", 14, FontStyle.Bold);
            restartButton.Click += RestartButton_Click;

            mainLayout.Controls.Add(restartButton, 0, 1);
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button b = sender as Button;

            if (b.Text != "") return;

            string[] pos = b.Tag.ToString().Split(',');
            int row = int.Parse(pos[0]);
            int col = int.Parse(pos[1]);

            if (Engine.MakeMove(row, col))
            {
                b.Text = "X";

                int winner = Engine.CheckWinner();
                if (winner != 0)
                {
                    ShowWinner(winner);
                    return;
                }

                int orow = 0, ocol = 0;
                Engine.GetBestMove(ref orow, ref ocol);

                if (orow != -1)
                    buttons[orow, ocol].Text = "O";

                winner = Engine.CheckWinner();
                if (winner != 0)
                {
                    ShowWinner(winner);
                }
            }
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            Engine.InitializeBoard();

            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    buttons[i, j].Text = "";
        }

        private void ShowWinner(int winner)
        {
            string message = winner switch
            {
                1 => "X won!",
                2 => "O won!",
                3 => "Draw!",
                _ => ""
            };

            MessageBox.Show(message);
        }
    }
}