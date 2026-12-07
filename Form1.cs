using System;
using System.Drawing;
using System.Windows.Forms;

namespace CaroOOP
{
    public partial class Form1 : Form
    {
        private const int SIZE = 15;

        private Game game;

        private Button[,] buttons = new Button[SIZE, SIZE];

        private Label lblTurn;
        private Button btnNewGame;

        public Form1()
        {
            InitializeComponent();

            CreateInterface();
            CreateBoard();

            StartNewGame();
        }

        // Tạo giao diện chính
        private void CreateInterface()
        {
            Text = "Game Cờ Caro";
            Size = new Size(700, 680);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label();

            lblTitle.Text = "GAME CỜ CARO";
            lblTitle.Font = new Font("Arial", 20, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 45;

            lblTurn = new Label();

            lblTurn.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTurn.TextAlign = ContentAlignment.MiddleCenter;
            lblTurn.Dock = DockStyle.Top;
            lblTurn.Height = 35;

            btnNewGame = new Button();

            btnNewGame.Text = "Chơi mới";
            btnNewGame.Font = new Font("Arial", 10);
            btnNewGame.Size = new Size(100, 35);
            btnNewGame.Click += BtnNewGame_Click;

            Panel topPanel = new Panel();

            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 120;

            btnNewGame.Location = new Point(290, 80);

            topPanel.Controls.Add(btnNewGame);
            topPanel.Controls.Add(lblTurn);
            topPanel.Controls.Add(lblTitle);

            Controls.Add(topPanel);
        }

        // Tạo bàn cờ 15 x 15
        private void CreateBoard()
        {
            TableLayoutPanel table = new TableLayoutPanel();

            table.RowCount = SIZE;
            table.ColumnCount = SIZE;

            table.Dock = DockStyle.Fill;
            table.Padding = new Padding(5);

            for (int i = 0; i < SIZE; i++)
            {
                table.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100f / SIZE));

                table.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / SIZE));
            }

            for (int r = 0; r < SIZE; r++)
            {
                for (int c = 0; c < SIZE; c++)
                {
                    Button btn = new Button();

                    btn.Dock = DockStyle.Fill;
                    btn.Margin = new Padding(1);
                    btn.Font = new Font("Arial", 12, FontStyle.Bold);
                    btn.Tag = new Point(r, c);

                    btn.Click += Cell_Click;

                    buttons[r, c] = btn;

                    table.Controls.Add(btn, c, r);
                }
            }

            Controls.Add(table);

            table.BringToFront();

            // Đưa phần thông tin và nút chơi mới lên phía trên
            foreach (Control control in Controls)
            {
                if (control is Panel)
                    control.BringToFront();
            }
        }

        // Khởi tạo trò chơi
        private void StartNewGame()
        {
            Player p1 = new Player("Người chơi 1", 'X');
            Player p2 = new Player("Người chơi 2", 'O');

            game = new Game(p1, p2);

            UpdateTurn();
        }

        // Xử lý khi người chơi nhấn vào một ô
        private void Cell_Click(object sender, EventArgs e)
        {
            if (game.IsGameOver)
                return;

            Button btn = sender as Button;

            Point position = (Point)btn.Tag;

            int row = position.X;
            int col = position.Y;

            char symbol = game.CurrentPlayer.Symbol;

            string result = game.PlayMove(row, col);

            if (result == "invalid" || result == "occupied")
                return;

            btn.Text = symbol.ToString();

            if (symbol == 'X')
                btn.ForeColor = Color.Blue;
            else
                btn.ForeColor = Color.Red;

            if (result == "win")
            {
                lblTurn.Text = game.Winner.Name + " chiến thắng!";

                MessageBox.Show(
                    game.Winner.Name + " đã chiến thắng!",
                    "Kết quả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            if (result == "draw")
            {
                lblTurn.Text = "Trận đấu hòa!";

                MessageBox.Show(
                    "Bàn cờ đã đầy. Trận đấu hòa!",
                    "Kết quả",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            UpdateTurn();
        }

        // Cập nhật lượt chơi
        private void UpdateTurn()
        {
            lblTurn.Text = "Đến lượt: " +
                game.CurrentPlayer.Name +
                " (" + game.CurrentPlayer.Symbol + ")";
        }

        // Xử lý nút chơi mới
        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            StartNewGame();

            for (int r = 0; r < SIZE; r++)
            {
                for (int c = 0; c < SIZE; c++)
                {
                    buttons[r, c].Text = "";
                    buttons[r, c].ForeColor = Color.Black;
                }
            }
        }
    }
}
