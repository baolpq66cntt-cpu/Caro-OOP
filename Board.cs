namespace CaroOOP
{
    // Lớp quản lý bàn cờ
    public class Board
    {
        public int Size { get; private set; }

        private char[,] cells;

        public Board(int size)
        {
            Size = size;
            cells = new char[size, size];
            Reset();
        }

        // Khởi tạo hoặc làm mới bàn cờ
        public void Reset()
        {
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    cells[r, c] = '.';
                }
            }
        }

        // Kiểm tra vị trí có nằm trong bàn cờ không
        public bool IsInside(int r, int c)
        {
            return r >= 0 && r < Size &&
                   c >= 0 && c < Size;
        }

        // Kiểm tra ô còn trống không
        public bool IsEmpty(int r, int c)
        {
            return IsInside(r, c) && cells[r, c] == '.';
        }

        // Đặt quân cờ
        public void PlaceMark(int r, int c, char symbol)
        {
            if (IsEmpty(r, c))
            {
                cells[r, c] = symbol;
            }
        }

        // Lấy ký hiệu tại một ô
        public char GetCell(int r, int c)
        {
            if (!IsInside(r, c))
                return '.';

            return cells[r, c];
        }

        // Kiểm tra bàn cờ đã đầy chưa
        public bool IsFull()
        {
            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    if (cells[r, c] == '.')
                        return false;
                }
            }

            return true;
        }
    }
}
