namespace CaroOOP
{
    // Lớp xử lý logic trò chơi
    public class Game
    {
        public Board Board { get; private set; }

        private Player[] players;
        private int current;

        private const int WinLength = 5;

        public bool IsGameOver { get; private set; }

        public Player CurrentPlayer
        {
            get { return players[current]; }
        }

        public Player Winner { get; private set; }

        public Game(Player p1, Player p2)
        {
            Board = new Board(15);

            players = new Player[] { p1, p2 };

            current = 0;
            IsGameOver = false;
            Winner = null;
        }

        // Xử lý một lượt đánh
        public string PlayMove(int row, int col)
        {
            if (IsGameOver)
                return "over";

            if (!Board.IsInside(row, col))
                return "invalid";

            if (!Board.IsEmpty(row, col))
                return "occupied";

            char symbol = CurrentPlayer.Symbol;

            Board.PlaceMark(row, col, symbol);

            if (CheckWin(row, col, symbol))
            {
                IsGameOver = true;
                Winner = CurrentPlayer;

                return "win";
            }

            if (Board.IsFull())
            {
                IsGameOver = true;
                return "draw";
            }

            // Chuyển lượt người chơi
            current = 1 - current;

            return "continue";
        }

        // Kiểm tra điều kiện chiến thắng
        private bool CheckWin(int row, int col, char symbol)
        {
            int[] dr = { 0, 1, 1, 1 };
            int[] dc = { 1, 0, 1, -1 };

            for (int i = 0; i < 4; i++)
            {
                int count = 1;

                count += CountDirection(
                    row, col, dr[i], dc[i], symbol);

                count += CountDirection(
                    row, col, -dr[i], -dc[i], symbol);

                if (count >= WinLength)
                    return true;
            }

            return false;
        }

        // Đếm số quân cờ liên tiếp theo một hướng
        private int CountDirection(
            int row, int col,
            int dr, int dc,
            char symbol)
        {
            int count = 0;

            int r = row + dr;
            int c = col + dc;

            while (Board.IsInside(r, c) &&
                   Board.GetCell(r, c) == symbol)
            {
                count++;

                r += dr;
                c += dc;
            }

            return count;
        }

        // Bắt đầu ván mới
        public void ResetGame()
        {
            Board.Reset();

            current = 0;
            IsGameOver = false;
            Winner = null;
        }
    }
}
