namespace SudokuNOOB;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        panelSudokuGrid = new Panel();
        panelControls = new Panel();
        lblDifficultyLabel = new Label();
        cmbDifficulty = new ComboBox();
        btnNewGame = new Button();
        btnHint = new Button();
        btnSolve = new Button();
        lblTitle = new Label();
        lblDifficulty = new Label();
        lblHintsRemaining = new Label();
        lblMistakesRemaining = new Label();
        lblTimer = new Label();
        panelStatus = new Panel();
        gameTimer = new System.Windows.Forms.Timer(components);
        panelControls.SuspendLayout();
        panelStatus.SuspendLayout();
        SuspendLayout();
        // 
        // panelSudokuGrid
        // 
        panelSudokuGrid.BackColor = Color.FromArgb(52, 73, 94);
        panelSudokuGrid.Location = new Point(30, 140);
        panelSudokuGrid.Name = "panelSudokuGrid";
        panelSudokuGrid.Size = new Size(620, 620);
        panelSudokuGrid.TabIndex = 0;
        // 
        // panelControls
        // 
        panelControls.BackColor = Color.White;
        panelControls.Controls.Add(lblDifficultyLabel);
        panelControls.Controls.Add(cmbDifficulty);
        panelControls.Controls.Add(btnNewGame);
        panelControls.Controls.Add(btnHint);
        panelControls.Controls.Add(btnSolve);
        panelControls.Location = new Point(670, 140);
        panelControls.Name = "panelControls";
        panelControls.Size = new Size(310, 380);
        panelControls.TabIndex = 1;
        // 
        // lblDifficultyLabel
        // 
        lblDifficultyLabel.AutoSize = true;
        lblDifficultyLabel.Font = new Font("Bahnschrift", 12F, FontStyle.Bold);
        lblDifficultyLabel.ForeColor = Color.FromArgb(44, 62, 80);
        lblDifficultyLabel.Location = new Point(25, 25);
        lblDifficultyLabel.Name = "lblDifficultyLabel";
        lblDifficultyLabel.Size = new Size(154, 24);
        lblDifficultyLabel.TabIndex = 4;
        lblDifficultyLabel.Text = "📊 Chọn Độ Khó";
        // 
        // cmbDifficulty
        // 
        cmbDifficulty.BackColor = Color.FromArgb(236, 240, 241);
        cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDifficulty.Font = new Font("Bahnschrift", 11F);
        cmbDifficulty.ForeColor = Color.FromArgb(52, 73, 94);
        cmbDifficulty.FormattingEnabled = true;
        cmbDifficulty.Items.AddRange(new object[] { "Dễ", "Trung Bình", "Khó", "Chuyên Gia" });
        cmbDifficulty.Location = new Point(25, 65);
        cmbDifficulty.Name = "cmbDifficulty";
        cmbDifficulty.Size = new Size(260, 30);
        cmbDifficulty.TabIndex = 3;
        cmbDifficulty.SelectedIndexChanged += cmbDifficulty_SelectedIndexChanged;
        // 
        // btnNewGame
        // 
        btnNewGame.BackColor = Color.FromArgb(231, 76, 60);
        btnNewGame.Cursor = Cursors.Hand;
        btnNewGame.FlatAppearance.BorderSize = 0;
        btnNewGame.FlatAppearance.MouseDownBackColor = Color.FromArgb(192, 57, 43);
        btnNewGame.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 66, 50);
        btnNewGame.FlatStyle = FlatStyle.Flat;
        btnNewGame.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
        btnNewGame.ForeColor = Color.White;
        btnNewGame.Location = new Point(25, 300);
        btnNewGame.Name = "btnNewGame";
        btnNewGame.Size = new Size(260, 60);
        btnNewGame.TabIndex = 2;
        btnNewGame.Text = "🔄 CHƠI LẠI";
        btnNewGame.UseVisualStyleBackColor = false;
        btnNewGame.Click += btnNewGame_Click;
        // 
        // btnHint
        // 
        btnHint.BackColor = Color.FromArgb(241, 196, 15);
        btnHint.Cursor = Cursors.Hand;
        btnHint.FlatAppearance.BorderSize = 0;
        btnHint.FlatAppearance.MouseDownBackColor = Color.FromArgb(212, 172, 13);
        btnHint.FlatAppearance.MouseOverBackColor = Color.FromArgb(226, 184, 14);
        btnHint.FlatStyle = FlatStyle.Flat;
        btnHint.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
        btnHint.ForeColor = Color.White;
        btnHint.Location = new Point(25, 220);
        btnHint.Name = "btnHint";
        btnHint.Size = new Size(260, 60);
        btnHint.TabIndex = 1;
        btnHint.Text = "💡 GỢI Ý";
        btnHint.UseVisualStyleBackColor = false;
        btnHint.Click += btnHint_Click;
        // 
        // btnSolve
        // 
        btnSolve.BackColor = Color.FromArgb(46, 204, 113);
        btnSolve.Cursor = Cursors.Hand;
        btnSolve.FlatAppearance.BorderSize = 0;
        btnSolve.FlatAppearance.MouseDownBackColor = Color.FromArgb(39, 174, 96);
        btnSolve.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 189, 104);
        btnSolve.FlatStyle = FlatStyle.Flat;
        btnSolve.Font = new Font("Bahnschrift", 13F, FontStyle.Bold);
        btnSolve.ForeColor = Color.White;
        btnSolve.Location = new Point(25, 140);
        btnSolve.Name = "btnSolve";
        btnSolve.Size = new Size(260, 60);
        btnSolve.TabIndex = 0;
        btnSolve.Text = "✨ GIẢI NGAY";
        btnSolve.UseVisualStyleBackColor = false;
        btnSolve.Click += btnSolve_Click;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.FromArgb(41, 128, 185);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Bahnschrift", 32F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1010, 110);
        lblTitle.TabIndex = 2;
        lblTitle.Text = "🎯 SUDOKU NOOB";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblDifficulty
        // 
        lblDifficulty.AutoSize = true;
        lblDifficulty.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
        lblDifficulty.ForeColor = Color.FromArgb(52, 73, 94);
        lblDifficulty.Location = new Point(25, 25);
        lblDifficulty.Name = "lblDifficulty";
        lblDifficulty.Size = new Size(198, 23);
        lblDifficulty.TabIndex = 4;
        lblDifficulty.Text = "📈 Độ khó: Trung Bình";
        // 
        // lblHintsRemaining
        // 
        lblHintsRemaining.AutoSize = true;
        lblHintsRemaining.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
        lblHintsRemaining.ForeColor = Color.FromArgb(241, 196, 15);
        lblHintsRemaining.Location = new Point(25, 70);
        lblHintsRemaining.Name = "lblHintsRemaining";
        lblHintsRemaining.Size = new Size(159, 23);
        lblHintsRemaining.TabIndex = 5;
        lblHintsRemaining.Text = "💡 Gợi ý còn lại: 3";
        // 
        // lblMistakesRemaining
        // 
        lblMistakesRemaining.AutoSize = true;
        lblMistakesRemaining.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
        lblMistakesRemaining.ForeColor = Color.FromArgb(231, 76, 60);
        lblMistakesRemaining.Location = new Point(25, 115);
        lblMistakesRemaining.Name = "lblMistakesRemaining";
        lblMistakesRemaining.Size = new Size(143, 23);
        lblMistakesRemaining.TabIndex = 6;
        lblMistakesRemaining.Text = "❌ Lượt sai: 0/3";
        // 
        // lblTimer
        // 
        lblTimer.AutoSize = true;
        lblTimer.Font = new Font("Bahnschrift", 11F, FontStyle.Bold);
        lblTimer.ForeColor = Color.FromArgb(41, 128, 185);
        lblTimer.Location = new Point(25, 160);
        lblTimer.Name = "lblTimer";
        lblTimer.Size = new Size(165, 23);
        lblTimer.TabIndex = 7;
        lblTimer.Text = "⏱️ Thời gian: 00:00";
        // 
        // panelStatus
        // 
        panelStatus.BackColor = Color.White;
        panelStatus.Controls.Add(lblDifficulty);
        panelStatus.Controls.Add(lblHintsRemaining);
        panelStatus.Controls.Add(lblMistakesRemaining);
        panelStatus.Controls.Add(lblTimer);
        panelStatus.Location = new Point(670, 540);
        panelStatus.Name = "panelStatus";
        panelStatus.Size = new Size(310, 220);
        panelStatus.TabIndex = 3;
        panelStatus.Paint += panelStatus_Paint;
        // 
        // gameTimer
        // 
        gameTimer.Interval = 1000;
        gameTimer.Tick += gameTimer_Tick;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(236, 240, 241);
        ClientSize = new Size(1010, 790);
        Controls.Add(panelStatus);
        Controls.Add(lblTitle);
        Controls.Add(panelControls);
        Controls.Add(panelSudokuGrid);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sudoku NOOB - Giải Thuật Tô Màu Đồ Thị";
        panelControls.ResumeLayout(false);
        panelControls.PerformLayout();
        panelStatus.ResumeLayout(false);
        panelStatus.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel panelSudokuGrid;
  private System.Windows.Forms.Panel panelControls;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Button btnSolve;
    private System.Windows.Forms.Button btnHint;
  private System.Windows.Forms.Button btnNewGame;
    private System.Windows.Forms.ComboBox cmbDifficulty;
    private System.Windows.Forms.Label lblDifficulty;
    private System.Windows.Forms.Label lblHintsRemaining;
    private System.Windows.Forms.Label lblMistakesRemaining;
    private System.Windows.Forms.Label lblTimer;
 private System.Windows.Forms.Label lblDifficultyLabel;
    private System.Windows.Forms.Panel panelStatus;
    private System.Windows.Forms.Timer gameTimer;
}
