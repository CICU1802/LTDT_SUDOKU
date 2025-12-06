#nullable disable

namespace SudokuNOOB
{
    /// <summary>
    /// Đại diện cho một bước trong quá trình giải Sudoku
    /// </summary>
    public class SudokuStep
    {
        public int Buoc { get; set; }
        public string ToaDo { get; set; }
        public string HanhDong { get; set; }
        public string GiaTri { get; set; }
        public string UngVien { get; set; }
        public string KetQua { get; set; }
    }
}