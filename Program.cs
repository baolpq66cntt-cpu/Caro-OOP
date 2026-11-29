using System;

namespace CaroOOP
{
    // ===== LỚP NGƯỜI CHƠI =====
    // Lưu tên và ký hiệu quân cờ (X hoặc O)
    class Player
    {
        public string Name;
        public char Symbol;

        public Player(string name, char symbol)
        {
            Name = name;
            Symbol = symbol;
        }
    }

    // ===== LỚP BÀN CỜ =====
    // Quản lý các ô trên bàn cờ ('.' là ô trống)
    class Board
    {
        public int Size;
        private char[,] cells;

        public Board(int size)
        {
            Size = size;
            cells = new char[size, size];
            Reset();
        }

        // Xóa hết quân, đưa các ô về trống
        public void Reset()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    cells[r, c] = '.';
        }

        // Tọa độ có nằm trong bàn cờ không
        public bool IsInside(int r, int c)
        {
            return r >= 0 && r < Size && c >= 0 && c < Size;
        }

        // Ô có đang trống không
        public bool IsEmpty(int r, int c)
        {
            return cells[r, c] == '.';
        }

        // Đặt quân vào ô
        public void PlaceMark(int r, int c, char symbol)
        {
            cells[r, c] = symbol;
        }

        // Lấy ký hiệu đang có ở ô (nếu ngoài bàn cờ thì trả về '.')
        public char GetCell(int r, int c)
        {
            if (!IsInside(r, c)) return '.';
            return cells[r, c];
        }

        // Bàn cờ đã đầy chưa
        public bool IsFull()
        {
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    if (cells[r, c] == '.')
                        return false;
            return true;
        }

        // In bàn cờ ra màn hình
        public void Print()
        {
            Console.Write("    ");
            for (int c = 0; c < Size; c++)
                Console.Write("{0,3}", c + 1);
            Console.WriteLine();

            for (int r = 0; r < Size; r++)
            {
                Console.Write("{0,3} ", r + 1);
                for (int c = 0; c < Size; c++)
                    Console.Write("{0,3}", cells[r, c]);
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    // ===== LỚP TRÒ CHƠI =====
    // Quản lý lượt chơi, kiểm tra thắng/hòa
    class Game
    {
        private Board board;
        private Player[] players;
        private int current = 0;          // 0 = người chơi 1, 1 = người chơi 2
        private const int WinLength = 5;  // 5 quân liên tiếp thì thắng

        public Game(Player p1, Player p2)
        {
            board = new Board(15);
            players = new Player[] { p1, p2 };
        }

        // Chạy một ván cờ
        public void Play()
        {
            while (true)
            {
                Console.Clear();
                board.Print();

                Player p = players[current];
                Console.Write("Lượt của {0} ({1}). Nhập hàng và cột (ví dụ 8 8): ", p.Name, p.Symbol);
                string? line = Console.ReadLine();
                if (line == null) return;

                // Tách chuỗi nhập thành 2 số
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int row, col;
                if (parts.Length != 2 || !int.TryParse(parts[0], out row) || !int.TryParse(parts[1], out col))
                {
                    Console.WriteLine("Nhập sai! Hãy nhập 2 số cách nhau bằng dấu cách. Nhấn Enter để nhập lại.");
                    Console.ReadLine();
                    continue;
                }

                // Đổi sang chỉ số bắt đầu từ 0
                row--;
                col--;

                if (!board.IsInside(row, col))
                {
                    Console.WriteLine("Ô nằm ngoài bàn cờ! Nhấn Enter để nhập lại.");
                    Console.ReadLine();
                    continue;
                }

                if (!board.IsEmpty(row, col))
                {
                    Console.WriteLine("Ô này đã có quân! Nhấn Enter để nhập lại.");
                    Console.ReadLine();
                    continue;
                }

                // Nước đi hợp lệ: đặt quân
                board.PlaceMark(row, col, p.Symbol);

                if (CheckWin(row, col, p.Symbol))
                {
                    Console.Clear();
                    board.Print();
                    Console.WriteLine("*** {0} ({1}) THẮNG! ***", p.Name, p.Symbol);
                    return;
                }

                if (board.IsFull())
                {
                    Console.Clear();
                    board.Print();
                    Console.WriteLine("*** Bàn cờ đã đầy, HÒA! ***");
                    return;
                }

                // Đổi lượt
                current = 1 - current;
            }
        }

        // Kiểm tra quân vừa đặt có tạo đủ 5 quân liên tiếp không
        private bool CheckWin(int row, int col, char symbol)
        {
            // 4 hướng: ngang, dọc, chéo \, chéo /
            int[] dr = { 0, 1, 1, 1 };
            int[] dc = { 1, 0, 1, -1 };

            for (int i = 0; i < 4; i++)
            {
                int count = 1; // tính luôn quân vừa đặt
                count += CountDirection(row, col, dr[i], dc[i], symbol);
                count += CountDirection(row, col, -dr[i], -dc[i], symbol);

                if (count >= WinLength)
                    return true;
            }
            return false;
        }

        // Đếm số quân cùng loại liên tiếp theo một hướng
        private int CountDirection(int row, int col, int dr, int dc, char symbol)
        {
            int count = 0;
            int r = row + dr;
            int c = col + dc;

            while (board.IsInside(r, c) && board.GetCell(r, c) == symbol)
            {
                count++;
                r += dr;
                c += dc;
            }
            return count;
        }
    }

    // ===== CHƯƠNG TRÌNH CHÍNH =====
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("===== CỜ CARO 2 NGƯỜI CHƠI =====");
            Console.Write("Tên người chơi 1 (X, đi trước): ");
            string name1 = Console.ReadLine() ?? "";
            Console.Write("Tên người chơi 2 (O): ");
            string name2 = Console.ReadLine() ?? "";

            if (name1.Trim() == "") name1 = "Người chơi 1";
            if (name2.Trim() == "") name2 = "Người chơi 2";

            Player p1 = new Player(name1, 'X');
            Player p2 = new Player(name2, 'O');

            string again;
            do
            {
                Game game = new Game(p1, p2); // mỗi ván là một Game mới
                game.Play();

                Console.Write("Chơi lại? (c = chơi lại, phím khác = thoát): ");
                again = (Console.ReadLine() ?? "").Trim().ToLower();
            }
            while (again == "c");

            Console.WriteLine("Tạm biệt!");
        }
    }
}
