namespace SudokuNOOB;

public partial class Form1 : Form
{
    private TextBox[,] sudokuCells = new TextBox[9, 9];
    private int[,] solutionBoard = new int[9, 9];
    private int[,] initialBoard = new int[9, 9];
    private int hintsRemaining = 3;
    private int mistakesRemaining = 3;
    private string currentDifficulty = "Trung Bình";
    private Random random = new Random();
    
    // Timer variables
    private int elapsedSeconds = 0;
    private bool isGameActive = false;

    public Form1()
    {
        InitializeComponent();
      
        // Đảm bảo encoding UTF-8 cho form
        this.Text = "Sudoku NOOB - Giải Thuật Tô Màu Đồ Thị";
        
        InitializeSudokuGrid();
UpdateStatusLabels();
        cmbDifficulty.SelectedIndex = 1; // Mặc định: Trung Bình
        
        // Bo góc cho các panel
        ApplyRoundedCorners();
  
        // Tạo game mới khi khởi động
GenerateNewGame();
    }

    private void ApplyRoundedCorners()
    {
        // Tạo hiệu ứng đổ bóng cho các panel
      panelSudokuGrid.Paint += (s, e) =>
        {
    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
     };
     
     panelControls.Paint += (s, e) =>
     {
  e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 };
  
panelStatus.Paint += (s, e) =>
        {
   e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
      };
    }

    private void InitializeSudokuGrid()
    {
        int cellSize = 62;
        int padding = 4;

        for (int row = 0; row < 9; row++)
        {
     for (int col = 0; col < 9; col++)
  {
    TextBox cell = new TextBox();

        int x = col * (cellSize + padding) + padding + 5;
      int y = row * (cellSize + padding) + padding + 5;

     if (col >= 3) x += 8;
    if (col >= 6) x += 8;
     if (row >= 3) y += 8;
 if (row >= 6) y += 8;

  cell.Location = new Point(x, y);
     cell.Size = new Size(cellSize, cellSize);
           
                cell.Font = new Font("Bahnschrift", 20F, FontStyle.Bold);
       cell.TextAlign = HorizontalAlignment.Center;
   cell.MaxLength = 1;

       int blockRow = row / 3;
       int blockCol = col / 3;
     if ((blockRow + blockCol) % 2 == 0)
          {
   cell.BackColor = Color.FromArgb(255, 255, 255);
    }
else
    {
     cell.BackColor = Color.FromArgb(240, 244, 247);
            }

     cell.BorderStyle = BorderStyle.FixedSingle;
                cell.ForeColor = Color.FromArgb(52, 73, 94);

  cell.KeyPress += (sender, e) =>
       {
    if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
          {
            e.Handled = true;
       }
       if (e.KeyChar == '0')
        {
            e.Handled = true;
      }
        };
           
           // Kiểm tra đáp án khi người dùng nhập
          cell.TextChanged += (sender, e) =>
  {
       TextBox? tb = sender as TextBox;
              if (tb != null && !string.IsNullOrEmpty(tb.Text) && !tb.ReadOnly)
         {
          // Bắt đầu đếm thời gian khi người chơi nhập số đầu tiên
  if (!isGameActive)
 {
     StartTimer();
        }
  
           // Tìm vị trí của ô
           for (int r = 0; r < 9; r++)
   {
          for (int c = 0; c < 9; c++)
    {
    if (sudokuCells[r, c] == tb)
         {
    int enteredValue = int.Parse(tb.Text);
        if (solutionBoard[r, c] != enteredValue)
           {
     // Sai rồi!
   mistakesRemaining--;
        UpdateStatusLabels();
     
   if (mistakesRemaining <= 0)
        {
      StopTimer();
            MessageBox.Show($"❌ Bạn đã sai quá 3 lần!\n\n⏱️ Thời gian: {FormatTime(elapsedSeconds)}\n\n🎮 Game Over!",
              "Thua rồi!", MessageBoxButtons.OK, MessageBoxIcon.Error);
          GenerateNewGame();
    }
  else
        {
     tb.Text = "";
      MessageBox.Show($"❌ Sai rồi! Bạn còn {mistakesRemaining} lượt sai.",
    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
          }
                else
         {
               // Đúng rồi!
            tb.ReadOnly = true;
       tb.ForeColor = Color.FromArgb(39, 174, 96); // Màu xanh lá

     // Kiểm tra xem đã thắng chưa
            if (CheckWin())
        {
     StopTimer();
  MessageBox.Show($"🎉 Chúc mừng! Bạn đã chiến thắng!\n\n⏱️ Thời gian hoàn thành: {FormatTime(elapsedSeconds)}\n✨ Hoàn hảo!",
     "Chiến thắng!", MessageBoxButtons.OK, MessageBoxIcon.Information);
   }
               }
   return;
          }
       }
              }
     }
     };

cell.Enter += (sender, e) =>
      {
     TextBox? tb = sender as TextBox;
        if (tb != null && !tb.ReadOnly)
               {
          tb.BackColor = Color.FromArgb(52, 152, 219);
             tb.ForeColor = Color.White;
      }
       };

      cell.Leave += (sender, e) =>
          {
            TextBox? tb = sender as TextBox;
     if (tb != null)
      {
       for (int r = 0; r < 9; r++)
               {
     for (int c = 0; c < 9; c++)
      {
            if (sudokuCells[r, c] == tb)
            {
        int bRow = r / 3;
         int bCol = c / 3;
          if ((bRow + bCol) % 2 == 0)
        {
    tb.BackColor = Color.FromArgb(255, 255, 255);
           }
      else
      {
    tb.BackColor = Color.FromArgb(240, 244, 247);
}
   
            if (tb.ReadOnly)
       {
            tb.ForeColor = Color.FromArgb(52, 73, 94);
   }
        else
          {
      tb.ForeColor = Color.FromArgb(41, 128, 185);
        }
         }
    }
        }
     }
           };

  cell.MouseEnter += (sender, e) =>
      {
      TextBox? tb = sender as TextBox;
          if (tb != null && !tb.Focused)
     {
               tb.Cursor = Cursors.Hand;
        }
                };

          sudokuCells[row, col] = cell;
        panelSudokuGrid.Controls.Add(cell);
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
        lblTimer.Text = $"⏱️ Thời gian: {FormatTime(elapsedSeconds)}";
}

    private string FormatTime(int totalSeconds)
    {
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        return $"{minutes:D2}:{seconds:D2}";
    }

    private bool CheckWin()
    {
     for (int row = 0; row < 9; row++)
        {
            for (int col = 0; col < 9; col++)
      {
     if (string.IsNullOrEmpty(sudokuCells[row, col].Text))
      {
               return false;
    }
 }
        }
        return true;
    }

    private void GenerateNewGame()
    {
        // Reset timer
 ResetTimer();
        
 // Reset
        hintsRemaining = 3;
        mistakesRemaining = 3;
UpdateStatusLabels();
        
        // Tạo solution board đầy đủ
        GenerateCompleteSudoku();
 
        // Sao chép sang initial board
   Array.Copy(solutionBoard, initialBoard, solutionBoard.Length);
        
        // Xóa một số ô dựa theo độ khó
        int cellsToRemove = GetCellsToRemove();
        RemoveNumbers(cellsToRemove);
        
    // Hiển thị lên UI
        DisplayBoard();
    }

    private void GenerateCompleteSudoku()
  {
        // Reset board
    for (int i = 0; i < 9; i++)
        {
      for (int j = 0; j < 9; j++)
        {
          solutionBoard[i, j] = 0;
  }
        }
        
        // Điền số vào các ô theo thuật toán backtracking
        FillBoard(0, 0);
    }

    private bool FillBoard(int row, int col)
    {
        // Nếu đã điền hết cột, chuyển sang hàng tiếp theo
     if (col == 9)
   {
            row++;
            col = 0;
        }
        
      // Nếu đã điền hết bảng
        if (row == 9)
        {
          return true;
        }
        
    // Tạo list số từ 1-9 và shuffle
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        ShuffleList(numbers);
        
    // Thử từng số
  foreach (int num in numbers)
        {
     if (IsValidPlacement(row, col, num))
   {
         solutionBoard[row, col] = num;
                
        if (FillBoard(row, col + 1))
       {
       return true;
             }
          
        solutionBoard[row, col] = 0;
            }
        }
        
return false;
    }

    private bool IsValidPlacement(int row, int col, int num)
    {
        // Kiểm tra hàng
   for (int c = 0; c < 9; c++)
     {
            if (solutionBoard[row, c] == num)
    {
       return false;
        }
        }
        
        // Kiểm tra cột
 for (int r = 0; r < 9; r++)
        {
     if (solutionBoard[r, col] == num)
            {
      return false;
            }
        }
     
        // Kiểm tra khối 3x3
        int startRow = (row / 3) * 3;
        int startCol = (col / 3) * 3;
   for (int r = startRow; r < startRow + 3; r++)
        {
    for (int c = startCol; c < startCol + 3; c++)
            {
 if (solutionBoard[r, c] == num)
    {
      return false;
   }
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
       int value = list[k];
     list[k] = list[n];
    list[n] = value;
    }
    }

    private int GetCellsToRemove()
    {
        return currentDifficulty switch
        {
       "Dễ" => 30,
       "Trung Bình" => 40,
         "Khó" => 50,
     "Chuyên Gia" => 55,
    _ => 40
        };
    }

    private void RemoveNumbers(int count)
    {
        List<(int row, int col)> positions = new List<(int, int)>();
      
        for (int row = 0; row < 9; row++)
        {
         for (int col = 0; col < 9; col++)
      {
    positions.Add((row, col));
            }
   }
        
        ShufflePositions(positions);
        
        for (int i = 0; i < count && i < positions.Count; i++)
   {
            int row = positions[i].row;
            int col = positions[i].col;
       initialBoard[row, col] = 0;
        }
    }

    private void ShufflePositions(List<(int row, int col)> list)
    {
      int n = list.Count;
        while (n > 1)
        {
         n--;
       int k = random.Next(n + 1);
    var value = list[k];
        list[k] = list[n];
   list[n] = value;
        }
    }

private void DisplayBoard()
    {
        for (int row = 0; row < 9; row++)
        {
   for (int col = 0; col < 9; col++)
        {
 if (initialBoard[row, col] != 0)
        {
      sudokuCells[row, col].Text = initialBoard[row, col].ToString();
        sudokuCells[row, col].ReadOnly = true;
           sudokuCells[row, col].ForeColor = Color.FromArgb(52, 73, 94);
            sudokuCells[row, col].Font = new Font("Bahnschrift", 20F, FontStyle.Bold);
        }
     else
         {
     sudokuCells[row, col].Text = "";
        sudokuCells[row, col].ReadOnly = false;
  sudokuCells[row, col].ForeColor = Color.FromArgb(41, 128, 185);
   }
              
    int blockRow = row / 3;
            int blockCol = col / 3;
 if ((blockRow + blockCol) % 2 == 0)
{
        sudokuCells[row, col].BackColor = Color.FromArgb(255, 255, 255);
            }
                else
     {
      sudokuCells[row, col].BackColor = Color.FromArgb(240, 244, 247);
   }
            }
  }
    }

    private void UpdateStatusLabels()
    {
        lblHintsRemaining.Text = $"💡 Gợi ý còn lại: {hintsRemaining}";
        lblMistakesRemaining.Text = $"❌ Lượt sai: {3 - mistakesRemaining}/3";
        lblDifficulty.Text = $"📈 Độ khó: {currentDifficulty}";
    }

    private void btnSolve_Click(object sender, EventArgs e)
    {
        // Giải Sudoku bằng thuật toán tô màu đồ thị
     MessageBox.Show("✨ Chức năng giải sẽ được thêm vào sau!\n\n💡 Sử dụng thuật toán tô màu đồ thị để giải Sudoku nhanh chóng.",
         "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnHint_Click(object sender, EventArgs e)
    {
        if (hintsRemaining > 0)
      {
         // Bắt đầu timer nếu chưa bắt đầu
       if (!isGameActive)
     {
      StartTimer();
 }
    
      // Tìm một ô trống ngẫu nhiên và điền đáp án đúng
  List<(int row, int col)> emptyCells = new List<(int, int)>();
    
            for (int row = 0; row < 9; row++)
            {
    for (int col = 0; col < 9; col++)
      {
        if (string.IsNullOrEmpty(sudokuCells[row, col].Text) && !sudokuCells[row, col].ReadOnly)
 {
         emptyCells.Add((row, col));
        }
  }
       }
  
       if (emptyCells.Count > 0)
            {
                int index = random.Next(emptyCells.Count);
      int hintRow = emptyCells[index].row;
       int hintCol = emptyCells[index].col;
                
          sudokuCells[hintRow, hintCol].Text = solutionBoard[hintRow, hintCol].ToString();
    sudokuCells[hintRow, hintCol].ReadOnly = true;
 sudokuCells[hintRow, hintCol].ForeColor = Color.FromArgb(241, 196, 15);
     
     hintsRemaining--;
 UpdateStatusLabels();
        
     if (CheckWin())
            {
         StopTimer();
    MessageBox.Show($"🎉 Chúc mừng! Bạn đã chiến thắng!\n\n⏱️ Thời gian hoàn thành: {FormatTime(elapsedSeconds)}\n✨ Hoàn hảo!",
        "Chiến thắng!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
       else
      {
       MessageBox.Show($"💡 Đã điền số {solutionBoard[hintRow, hintCol]} vào ô ({hintRow + 1}, {hintCol + 1})!\n\n✅ Bạn còn {hintsRemaining} lượt gợi ý.",
      "Gợi ý", MessageBoxButtons.OK, MessageBoxIcon.Information);
   }
            }
   else
         {
            MessageBox.Show("✅ Không còn ô trống nào để gợi ý!",
    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
  }
        else
        {
       MessageBox.Show("⚠️ Bạn đã hết lượt gợi ý!\n\n📋 Mỗi màn chơi chỉ có 3 lượt gợi ý.",
 "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnNewGame_Click(object sender, EventArgs e)
    {
        DialogResult result = MessageBox.Show(
 "🎮 Bạn có chắc muốn chơi lại?\n\n⚠️ Tiến trình hiện tại sẽ bị mất!",
            "Xác nhận",
            MessageBoxButtons.YesNo,
          MessageBoxIcon.Question);
  
  if (result == DialogResult.Yes)
        {
    GenerateNewGame();
   MessageBox.Show($"✨ Đã tạo màn chơi mới!\n\n📊 Độ khó: {currentDifficulty}\n💡 3 lượt gợi ý\n❌ Tối đa 3 lần sai\n\n🎯 Chúc bạn may mắn!",
                "Màn Chơi Mới", MessageBoxButtons.OK, MessageBoxIcon.Information);
   }
    }

    private void cmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
    {
      string oldDifficulty = currentDifficulty;
  currentDifficulty = cmbDifficulty.SelectedItem?.ToString() ?? "Trung Bình";
     UpdateStatusLabels();
        
        if (oldDifficulty != currentDifficulty)
        {
            DialogResult result = MessageBox.Show(
      $"🎯 Đổi độ khó sang: {currentDifficulty}\n\n🔄 Tạo màn chơi mới?",
             "Thay đổi độ khó",
        MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
     
 if (result == DialogResult.Yes)
     {
        GenerateNewGame();
            }
        }
    }

    private void panelStatus_Paint(object sender, PaintEventArgs e)
    {
        // Paint event handler
    }
}
