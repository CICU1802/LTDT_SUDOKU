#nullable disable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SudokuNOOB
{
    public class SudokuGraphSolver
    {
        private Dictionary<int, List<int>> adjacencyList;
        private int[] nodeColors;
        private const int SIZE = 9;

        public delegate Task UpdateUICallback(int r, int c, int val, string type, string message, string candidates);

        public SudokuGraphSolver()
        {
            adjacencyList = new Dictionary<int, List<int>>();
            nodeColors = new int[SIZE * SIZE];
            BuildGraph();
        }

        private void BuildGraph()
        {
            for (int i = 0; i < 81; i++) adjacencyList[i] = new List<int>();
            for (int r = 0; r < SIZE; r++)
            {
                for (int c = 0; c < SIZE; c++)
                {
                    int u = r * SIZE + c;
                    for (int k = 0; k < SIZE; k++) if (k != c) AddEdge(u, r * SIZE + k);
                    for (int k = 0; k < SIZE; k++) if (k != r) AddEdge(u, k * SIZE + c);
                    int startR = (r / 3) * 3;
                    int startC = (c / 3) * 3;
                    for (int i = startR; i < startR + 3; i++)
                        for (int j = startC; j < startC + 3; j++)
                            if (i != r || j != c) AddEdge(u, i * SIZE + j);
                }
            }
        }

        private void AddEdge(int u, int v)
        {
            if (!adjacencyList[u].Contains(v)) adjacencyList[u].Add(v);
        }

        public async Task<bool> SolveVisualAsync(int[,] board, UpdateUICallback onUpdateUI)
        {
            for (int r = 0; r < SIZE; r++)
                for (int c = 0; c < SIZE; c++)
                    nodeColors[r * SIZE + c] = board[r, c];

            return await GraphColoringAsync(0, onUpdateUI);
        }

        private async Task<bool> GraphColoringAsync(int u, UpdateUICallback onUpdateUI)
        {
            // Điều kiện dừng: Đã điền hết 81 ô
            if (u == 81) return true;

            // Nếu ô đã có số đề bài cho, nhảy qua ô tiếp theo
            if (nodeColors[u] != 0) return await GraphColoringAsync(u + 1, onUpdateUI);

            int r = u / SIZE;
            int c = u % SIZE;

            // --- BƯỚC 1: PHÂN TÍCH (FORWARD CHECKING) ---
            // Tìm trước danh sách các số hợp lệ
            List<int> validCandidates = GetValidCandidates(u);
            string strCandidates = "{ " + string.Join(", ", validCandidates) + " }";

            // Báo cáo UI: "Tại ô này, tôi chỉ thấy các số sau là điền được..."
            await onUpdateUI(r, c, 0, "ANALYSIS", "Phân tích khả năng", strCandidates);

            // Nếu danh sách rỗng -> Bế tắc ngay lập tức (Cắt tỉa nhánh)
            if (validCandidates.Count == 0)
            {
                await onUpdateUI(r, c, 0, "BACKTRACK", "BẾ TẮC: Tập ứng viên rỗng!", "Empty");
                return false;
            }

            // --- BƯỚC 2: CHỈ THỬ CÁC SỐ TRONG DANH SÁCH ỨNG VIÊN ---
            // (Không chạy vòng lặp 1-9 nữa -> Tối ưu hóa tốc độ)
            foreach (int color in validCandidates)
            {
                // Gán màu (Chắc chắn hợp lệ tại chỗ vì đã lọc ở Bước 1)
                nodeColors[u] = color;

                // Cập nhật UI: "Thử số..." (Màu xanh)
                await onUpdateUI(r, c, color, "SUCCESS", $"Thử số {color} (Lấy từ tập ứng viên)", strCandidates);

                // Đệ quy
                if (await GraphColoringAsync(u + 1, onUpdateUI)) return true;

                // Nếu đệ quy trả về false -> Nghĩa là số này tuy hợp lệ tại đây nhưng gây chết ở tương lai
                // -> Quay lui
                nodeColors[u] = 0;
                await onUpdateUI(r, c, color, "BACKTRACK", $"Số {color} dẫn đến đường cụt -> Xóa", strCandidates);
            }

            return false;
        }

        // Hàm helper: Tìm tất cả các số có thể điền vào ô u
        private List<int> GetValidCandidates(int u)
        {
            List<int> candidates = new List<int>();
            // Vẫn dùng vòng lặp 1-9 ở đây nhưng chỉ để tính toán ngầm, không vẽ lên UI
            for (int color = 1; color <= 9; color++)
            {
                if (IsSafe(u, color)) candidates.Add(color);
            }
            return candidates;
        }

        private bool IsSafe(int u, int color)
        {
            foreach (int v in adjacencyList[u])
            {
                if (nodeColors[v] == color) return false;
            }
            return true;
        }

        public int[,] GetResult()
        {
            int[,] res = new int[SIZE, SIZE];
            for (int i = 0; i < 81; i++) res[i / SIZE, i % SIZE] = nodeColors[i];
            return res;
        }
    }
}