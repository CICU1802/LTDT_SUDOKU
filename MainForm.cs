#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SudokuNOOB
{
    public partial class MainForm : Form
    {
        private readonly Color ColorSuccess = Color.LightGreen;
        private readonly Color ColorBacktrack = Color.LightPink;
        private readonly Color ColorTextNormal = Color.FromArgb(52, 73, 94);
        private readonly Color ColorTextSolved = Color.Blue;

        private TextBox[,] sudokuCells = new TextBox[9, 9];
        private int[,] solutionBoard = new int[9, 9];
        private int[,] initialBoard = new int[9, 9];
        private List<SudokuStep> stepHistory = new List<SudokuStep>();

        private int hintsRemaining = 3;
        private int mistakesRemaining = 3;
        private string currentDifficulty = "Trung Bình";
        private bool isGameActive = false;
        private bool isAutoSolving = false;
        private int elapsedSeconds = 0;
        private int stepCount = 0;
        private Random random = new Random();

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
            InitializeSudokuGrid();
            StartNewGame();

            trackBarSpeed.Scroll += (s, e) =>
            {
                lblSpeedValue.Text = $"Tốc độ: {trackBarSpeed.Value} ms";
            };
        }

        #region 1. KHỞI TẠO GIAO DIỆN

        private void SetupUI()
        {
            this.Text = "Sudoku NOOB - Giải Thuật Tô Màu Đồ Thị";
            cmbDifficulty.SelectedIndex = 1;
            UpdateStatusLabels();
            btnViewLogs.Visible = false;
        }

        private void InitializeSudokuGrid()
        {
            panelSudokuGrid.Controls.Clear();
            int cellSize = 62;
            int padding = 4;

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var cell = CreateSingleCell(r, c, cellSize, padding);
                    sudokuCells[r, c] = cell;
                    panelSudokuGrid.Controls.Add(cell);
                }
            }
        }

        private TextBox CreateSingleCell(int row, int col, int size, int padding)
        {
            TextBox cell = new TextBox();
            int x = col * (size + padding) + padding + 5 + (col >= 3 ? 8 : 0) + (col >= 6 ? 8 : 0);
            int y = row * (size + padding) + padding + 5 + (row >= 3 ? 8 : 0) + (row >= 6 ? 8 : 0);

            cell.Location = new Point(x, y);
            cell.Size = new Size(size, size);
            cell.Font = new Font("Bahnschrift", 20F, FontStyle.Bold);
            cell.TextAlign = HorizontalAlignment.Center;
            cell.MaxLength = 1;
            cell.BorderStyle = BorderStyle.FixedSingle;
            cell.ForeColor = ColorTextNormal;

            bool isDarker = ((row / 3) + (col / 3)) % 2 != 0;
            cell.BackColor = isDarker ? Color.FromArgb(240, 244, 247) : Color.White;

            cell.KeyPress += Cell_KeyPress;
            cell.TextChanged += Cell_TextChanged;
            cell.Enter += Cell_Enter;
            cell.Leave += Cell_Leave;

            return cell;
        }

        #endregion

        #region 2. LOGIC GIẢI THUẬT (CORE SOLVER)

        private async void btnSolve_Click(object sender, EventArgs e)
        {
            ToggleControls(false);
            PrepareSolverState();

            int[,] board = GetCurrentBoard();
            SudokuGraphSolver solver = new SudokuGraphSolver();
            bool isSolved = await solver.SolveVisualAsync(board, OnSolverStep);

            FinishSolverState(isSolved);
            ToggleControls(true);
        }

        private async Task OnSolverStep(int r, int c, int val, string type, string message, string candidates)
        {
            if (type != "ANALYSIS" && type != "FAIL")
            {
                int delay = trackBarSpeed.Value;
                if (delay > 0) await Task.Delay(delay);
            }

            stepCount++;
            RecordStep(stepCount, r, c, val, type, message, candidates);
            UpdateCellVisual(r, c, val, type);
        }

        private void RecordStep(int step, int r, int c, int val, string type, string msg, string candidates)
        {
            string hanhDong = "";
            string giaTri = "";

            switch (type)
            {
                case "SUCCESS":
                    hanhDong = "Điền số";
                    giaTri = val.ToString();
                    break;
                case "ANALYSIS":
                    hanhDong = "Phân tích";
                    giaTri = "---";
                    break;
                case "DELETE":
                    hanhDong = "Xóa";
                    giaTri = val.ToString();
                    break;
                case "BACKTRACK_END":
                    hanhDong = "Quay lui";
                    giaTri = "---";
                    break;
                default:
                    hanhDong = "Khác";
                    giaTri = val.ToString();
                    break;
            }

            stepHistory.Add(new SudokuStep
            {
                Buoc = step,
                ToaDo = $"Hàng {r + 1} - Cột {c + 1}",
                HanhDong = hanhDong,
                GiaTri = giaTri,
                UngVien = candidates,
                KetQua = msg
            });
        }

        private void UpdateCellVisual(int r, int c, int val, string type)
        {
            var cell = sudokuCells[r, c];

            if (type == "DELETE" || type == "BACKTRACK_END")
            {
                cell.BackColor = ColorBacktrack;
                cell.Text = "";
            }
            else if (type == "SUCCESS")
            {
                cell.Text = val.ToString();
                cell.ForeColor = ColorTextSolved;
                cell.BackColor = ColorSuccess;
            }
        }

        private void ToggleControls(bool enable)
        {
            btnSolve.Enabled = enable;
            btnNewGame.Enabled = enable;
            btnHint.Enabled = enable;
            cmbDifficulty.Enabled = enable;
        }

        private void PrepareSolverState()
        {
            isAutoSolving = true;
            stepHistory.Clear();
            stepCount = 0;
            btnViewLogs.Visible = false;
        }

        private int[,] GetCurrentBoard()
        {
            int[,] board = new int[9, 9];
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (int.TryParse(sudokuCells[r, c].Text, out int n))
                    {
                        board[r, c] = n;
                    }
                    else
                    {
                        board[r, c] = 0;
                    }
                }
            }
            return board;
        }

        private void FinishSolverState(bool isSolved)
        {
            isAutoSolving = false;
            CleanUpBoardColors();
            btnViewLogs.Visible = true;
            btnViewLogs.Text = $"📜 XEM {stepHistory.Count} BƯỚC";

            if (isSolved)
            {
                StopTimer();
                MessageBox.Show($"✨ ĐÃ GIẢI XONG!\nTổng số bước: {stepCount}", "Thành công");
            }
            else
            {
                MessageBox.Show("❌ KHÔNG TÌM ĐƯỢC LỜI GIẢI!", "Thất bại");
            }
        }

        private void CleanUpBoardColors()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    var cell = sudokuCells[r, c];
                    if (cell.BackColor != Color.FromArgb(240, 244, 247))
                    {
                        cell.BackColor = Color.White;
                    }
                }
            }
        }

        private void btnViewLogs_Click(object sender, EventArgs e)
        {
            LogForm logForm = new LogForm(stepHistory);
            logForm.ShowDialog();
        }

        #endregion

        #region 3. GAME LOGIC

        private void Cell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            if (e.KeyChar == '0')
            {
                e.Handled = true;
            }
        }

        private void Cell_TextChanged(object sender, EventArgs e)
        {
            if (isAutoSolving) return;

            TextBox tb = sender as TextBox;
            if (tb == null || string.IsNullOrEmpty(tb.Text) || tb.ReadOnly) return;

            if (!isGameActive) StartTimer();

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (sudokuCells[r, c] == tb)
                    {
                        CheckUserInput(r, c, tb);
                        return;
                    }
                }
            }
        }

        private void CheckUserInput(int r, int c, TextBox tb)
        {
            if (int.TryParse(tb.Text, out int val))
            {
                if (solutionBoard[r, c] != val)
                {
                    mistakesRemaining--;
                    UpdateStatusLabels();

                    if (mistakesRemaining <= 0)
                    {
                        StopTimer();
                        MessageBox.Show($"❌ Game Over!", "Thua cuộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        StartNewGame();
                    }
                    else
                    {
                        MessageBox.Show($"❌ Sai rồi! Còn {mistakesRemaining} lượt.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        tb.Text = "";
                    }
                }
                else
                {
                    tb.ReadOnly = true;
                    tb.ForeColor = Color.FromArgb(39, 174, 96);

                    if (CheckWin())
                    {
                        StopTimer();
                        MessageBox.Show($"🎉 Chiến thắng!", "Chúc mừng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void Cell_Enter(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            if (!tb.ReadOnly)
            {
                tb.BackColor = Color.FromArgb(52, 152, 219);
                tb.ForeColor = Color.White;
            }
        }

        private void Cell_Leave(object sender, EventArgs e)
        {
            var tb = (TextBox)sender;
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (sudokuCells[r, c] == tb)
                    {
                        bool isDarker = ((r / 3) + (c / 3)) % 2 != 0;
                        tb.BackColor = isDarker ? Color.FromArgb(240, 244, 247) : Color.White;
                        tb.ForeColor = tb.ReadOnly ? ColorTextNormal : Color.FromArgb(41, 128, 185);
                    }
                }
            }
        }

        private void StartNewGame()
        {
            GenerateNewGame();
        }

        private void GenerateNewGame()
        {
            ResetTimer();
            hintsRemaining = 3;
            mistakesRemaining = 3;
            UpdateStatusLabels();

            GenerateCompleteSudoku();
            Array.Copy(solutionBoard, initialBoard, solutionBoard.Length);
            RemoveNumbers(GetCellsToRemove());
            DisplayBoard();

            btnViewLogs.Visible = false;
        }

        private void GenerateCompleteSudoku()
        {
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    solutionBoard[i, j] = 0;
                }
            }
            FillBoard(0, 0);
        }

        private bool FillBoard(int row, int col)
        {
            if (col == 9)
            {
                row++;
                col = 0;
            }
            if (row == 9) return true;

            List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            ShuffleList(nums);

            foreach (int num in nums)
            {
                if (IsValidPlacement(row, col, num))
                {
                    solutionBoard[row, col] = num;
                    if (FillBoard(row, col + 1)) return true;
                    solutionBoard[row, col] = 0;
                }
            }
            return false;
        }

        private bool IsValidPlacement(int row, int col, int num)
        {
            for (int c = 0; c < 9; c++)
            {
                if (solutionBoard[row, c] == num) return false;
            }

            for (int r = 0; r < 9; r++)
            {
                if (solutionBoard[r, col] == num) return false;
            }

            int startR = (row / 3) * 3;
            int startC = (col / 3) * 3;

            for (int r = startR; r < startR + 3; r++)
            {
                for (int c = startC; c < startC + 3; c++)
                {
                    if (solutionBoard[r, c] == num) return false;
                }
            }
            return true;
        }

        private void ShuffleList(List<int> list)
        {
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                int val = list[k];
                list[k] = list[n];
                list[n] = val;
            }
        }

        private int GetCellsToRemove() => currentDifficulty switch
        {
            "Dễ" => 30,
            "Trung Bình" => 40,
            "Khó" => 50,
            "Chuyên Gia" => 55,
            _ => 40
        };

        private void RemoveNumbers(int count)
        {
            List<(int, int)> pos = new List<(int, int)>();
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    pos.Add((r, c));
                }
            }

            int n = pos.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                var v = pos[k];
                pos[k] = pos[n];
                pos[n] = v;
            }

            for (int i = 0; i < count && i < pos.Count; i++)
            {
                initialBoard[pos[i].Item1, pos[i].Item2] = 0;
            }
        }

        private void DisplayBoard()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (initialBoard[r, c] != 0)
                    {
                        sudokuCells[r, c].Text = initialBoard[r, c].ToString();
                        sudokuCells[r, c].ReadOnly = true;
                        sudokuCells[r, c].ForeColor = ColorTextNormal;
                    }
                    else
                    {
                        sudokuCells[r, c].Text = "";
                        sudokuCells[r, c].ReadOnly = false;
                        sudokuCells[r, c].ForeColor = Color.FromArgb(41, 128, 185);
                    }

                    bool isDarker = ((r / 3) + (c / 3)) % 2 != 0;
                    sudokuCells[r, c].BackColor = isDarker ? Color.FromArgb(240, 244, 247) : Color.White;
                }
            }
        }

        private void btnHint_Click(object sender, EventArgs e)
        {
            if (hintsRemaining > 0)
            {
                if (!isGameActive) StartTimer();

                List<(int, int)> empty = new List<(int, int)>();
                for (int r = 0; r < 9; r++)
                {
                    for (int c = 0; c < 9; c++)
                    {
                        if (string.IsNullOrEmpty(sudokuCells[r, c].Text))
                        {
                            empty.Add((r, c));
                        }
                    }
                }

                if (empty.Count > 0)
                {
                    var cell = empty[random.Next(empty.Count)];
                    sudokuCells[cell.Item1, cell.Item2].Text = solutionBoard[cell.Item1, cell.Item2].ToString();
                    sudokuCells[cell.Item1, cell.Item2].ForeColor = Color.Orange;
                    hintsRemaining--;
                    UpdateStatusLabels();
                }
            }
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Chơi lại từ đầu?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                StartNewGame();
            }
        }

        private void cmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            string old = currentDifficulty;
            currentDifficulty = cmbDifficulty.SelectedItem?.ToString() ?? "Trung Bình";

            if (old != currentDifficulty)
            {
                if (MessageBox.Show("Đổi độ khó sẽ reset game?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    StartNewGame();
                }
            }
        }

        private void StartTimer()
        {
            elapsedSeconds = 0;
            isGameActive = true;
            gameTimer.Start();
            UpdateTimerDisplay();
        }

        private void StopTimer()
        {
            isGameActive = false;
            gameTimer.Stop();
        }

        private void ResetTimer()
        {
            StopTimer();
            elapsedSeconds = 0;
            UpdateTimerDisplay();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (isGameActive)
            {
                elapsedSeconds++;
                UpdateTimerDisplay();
            }
        }

        private void UpdateTimerDisplay()
        {
            lblTimer.Text = $"⏱️ {elapsedSeconds / 60:D2}:{elapsedSeconds % 60:D2}";
        }

        private void UpdateStatusLabels()
        {
            lblHintsRemaining.Text = $"💡 Gợi ý: {hintsRemaining}";
            lblMistakesRemaining.Text = $"❌ Sai: {3 - mistakesRemaining}/3";
            lblDifficulty.Text = $"📈 {currentDifficulty}";
        }

        private bool CheckWin()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    if (string.IsNullOrEmpty(sudokuCells[r, c].Text)) return false;
                }
            }
            return true;
        }

        #endregion
    }
}