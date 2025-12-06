namespace SudokuNOOB
{
    partial class MainForm // <--- ĐÃ ĐỔI TÊN THÀNH MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelSudokuGrid = new System.Windows.Forms.Panel();
            this.panelControls = new System.Windows.Forms.Panel();
            this.btnViewLogs = new System.Windows.Forms.Button();
            this.lblSpeedValue = new System.Windows.Forms.Label();
            this.trackBarSpeed = new System.Windows.Forms.TrackBar();
            this.lblDifficultyLabel = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.btnHint = new System.Windows.Forms.Button();
            this.btnSolve = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.lblHintsRemaining = new System.Windows.Forms.Label();
            this.lblMistakesRemaining = new System.Windows.Forms.Label();
            this.lblTimer = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.panelControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).BeginInit();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSudokuGrid
            // 
            this.panelSudokuGrid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelSudokuGrid.Location = new System.Drawing.Point(30, 140);
            this.panelSudokuGrid.Name = "panelSudokuGrid";
            this.panelSudokuGrid.Size = new System.Drawing.Size(620, 620);
            this.panelSudokuGrid.TabIndex = 0;
            // 
            // panelControls
            // 
            this.panelControls.BackColor = System.Drawing.Color.White;
            this.panelControls.Controls.Add(this.btnViewLogs);
            this.panelControls.Controls.Add(this.lblSpeedValue);
            this.panelControls.Controls.Add(this.trackBarSpeed);
            this.panelControls.Controls.Add(this.lblDifficultyLabel);
            this.panelControls.Controls.Add(this.cmbDifficulty);
            this.panelControls.Controls.Add(this.btnNewGame);
            this.panelControls.Controls.Add(this.btnHint);
            this.panelControls.Controls.Add(this.btnSolve);
            this.panelControls.Location = new System.Drawing.Point(670, 140);
            this.panelControls.Name = "panelControls";
            this.panelControls.Size = new System.Drawing.Size(310, 450);
            this.panelControls.TabIndex = 1;
            // 
            // btnViewLogs
            // 
            this.btnViewLogs.BackColor = System.Drawing.Color.Teal;
            this.btnViewLogs.FlatAppearance.BorderSize = 0;
            this.btnViewLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewLogs.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.btnViewLogs.ForeColor = System.Drawing.Color.White;
            this.btnViewLogs.Location = new System.Drawing.Point(25, 370);
            this.btnViewLogs.Name = "btnViewLogs";
            this.btnViewLogs.Size = new System.Drawing.Size(260, 50);
            this.btnViewLogs.TabIndex = 7;
            this.btnViewLogs.Text = "📜 XEM CÁC BƯỚC";
            this.btnViewLogs.UseVisualStyleBackColor = false;
            this.btnViewLogs.Visible = false;
            this.btnViewLogs.Click += new System.EventHandler(this.btnViewLogs_Click);
            // 
            // lblSpeedValue
            // 
            this.lblSpeedValue.AutoSize = true;
            this.lblSpeedValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSpeedValue.Location = new System.Drawing.Point(25, 295);
            this.lblSpeedValue.Name = "lblSpeedValue";
            this.lblSpeedValue.Size = new System.Drawing.Size(95, 19);
            this.lblSpeedValue.TabIndex = 6;
            this.lblSpeedValue.Text = "Tốc độ: 20 ms";
            // 
            // trackBarSpeed
            // 
            this.trackBarSpeed.Location = new System.Drawing.Point(25, 317);
            this.trackBarSpeed.Maximum = 500;
            this.trackBarSpeed.Name = "trackBarSpeed";
            this.trackBarSpeed.Size = new System.Drawing.Size(260, 45);
            this.trackBarSpeed.TabIndex = 5;
            this.trackBarSpeed.TickFrequency = 50;
            this.trackBarSpeed.Value = 20;
            // 
            // lblDifficultyLabel
            // 
            this.lblDifficultyLabel.AutoSize = true;
            this.lblDifficultyLabel.Font = new System.Drawing.Font("Bahnschrift", 12F, System.Drawing.FontStyle.Bold);
            this.lblDifficultyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.lblDifficultyLabel.Location = new System.Drawing.Point(25, 25);
            this.lblDifficultyLabel.Name = "lblDifficultyLabel";
            this.lblDifficultyLabel.Size = new System.Drawing.Size(124, 19);
            this.lblDifficultyLabel.TabIndex = 4;
            this.lblDifficultyLabel.Text = "📊 Chọn Độ Khó";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Font = new System.Drawing.Font("Bahnschrift", 11F);
            this.cmbDifficulty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.cmbDifficulty.FormattingEnabled = true;
            this.cmbDifficulty.Items.AddRange(new object[] { "Dễ", "Trung Bình", "Khó", "Chuyên Gia" });
            this.cmbDifficulty.Location = new System.Drawing.Point(25, 55);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(260, 26);
            this.cmbDifficulty.TabIndex = 3;
            this.cmbDifficulty.SelectedIndexChanged += new System.EventHandler(this.cmbDifficulty_SelectedIndexChanged);
            // 
            // btnNewGame
            // 
            this.btnNewGame.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnNewGame.FlatAppearance.BorderSize = 0;
            this.btnNewGame.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewGame.Font = new System.Drawing.Font("Bahnschrift", 13F, System.Drawing.FontStyle.Bold);
            this.btnNewGame.ForeColor = System.Drawing.Color.White;
            this.btnNewGame.Location = new System.Drawing.Point(25, 215);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(260, 50);
            this.btnNewGame.TabIndex = 2;
            this.btnNewGame.Text = "🔄 CHƠI LẠI";
            this.btnNewGame.UseVisualStyleBackColor = false;
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);
            // 
            // btnHint
            // 
            this.btnHint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.btnHint.FlatAppearance.BorderSize = 0;
            this.btnHint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHint.Font = new System.Drawing.Font("Bahnschrift", 13F, System.Drawing.FontStyle.Bold);
            this.btnHint.ForeColor = System.Drawing.Color.White;
            this.btnHint.Location = new System.Drawing.Point(25, 155);
            this.btnHint.Name = "btnHint";
            this.btnHint.Size = new System.Drawing.Size(260, 50);
            this.btnHint.TabIndex = 1;
            this.btnHint.Text = "💡 GỢI Ý";
            this.btnHint.UseVisualStyleBackColor = false;
            this.btnHint.Click += new System.EventHandler(this.btnHint_Click);
            // 
            // btnSolve
            // 
            this.btnSolve.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnSolve.FlatAppearance.BorderSize = 0;
            this.btnSolve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSolve.Font = new System.Drawing.Font("Bahnschrift", 13F, System.Drawing.FontStyle.Bold);
            this.btnSolve.ForeColor = System.Drawing.Color.White;
            this.btnSolve.Location = new System.Drawing.Point(25, 95);
            this.btnSolve.Name = "btnSolve";
            this.btnSolve.Size = new System.Drawing.Size(260, 50);
            this.btnSolve.TabIndex = 0;
            this.btnSolve.Text = "✨ GIẢI NGAY";
            this.btnSolve.UseVisualStyleBackColor = false;
            this.btnSolve.Click += new System.EventHandler(this.btnSolve_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Bahnschrift", 32F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1010, 110);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "🎯 SUDOKU NOOB";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelStatus
            // 
            this.panelStatus.BackColor = System.Drawing.Color.White;
            this.panelStatus.Controls.Add(this.lblDifficulty);
            this.panelStatus.Controls.Add(this.lblHintsRemaining);
            this.panelStatus.Controls.Add(this.lblMistakesRemaining);
            this.panelStatus.Controls.Add(this.lblTimer);
            this.panelStatus.Location = new System.Drawing.Point(670, 610);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(310, 220);
            this.panelStatus.TabIndex = 3;
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.Font = new System.Drawing.Font("Bahnschrift", 11F, System.Drawing.FontStyle.Bold);
            this.lblDifficulty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.lblDifficulty.Location = new System.Drawing.Point(25, 25);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(155, 18);
            this.lblDifficulty.TabIndex = 4;
            this.lblDifficulty.Text = "📈 Độ khó: Trung Bình";
            // 
            // lblHintsRemaining
            // 
            this.lblHintsRemaining.AutoSize = true;
            this.lblHintsRemaining.Font = new System.Drawing.Font("Bahnschrift", 11F, System.Drawing.FontStyle.Bold);
            this.lblHintsRemaining.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.lblHintsRemaining.Location = new System.Drawing.Point(25, 70);
            this.lblHintsRemaining.Name = "lblHintsRemaining";
            this.lblHintsRemaining.Size = new System.Drawing.Size(125, 18);
            this.lblHintsRemaining.TabIndex = 5;
            this.lblHintsRemaining.Text = "💡 Gợi ý còn lại: 3";
            // 
            // lblMistakesRemaining
            // 
            this.lblMistakesRemaining.AutoSize = true;
            this.lblMistakesRemaining.Font = new System.Drawing.Font("Bahnschrift", 11F, System.Drawing.FontStyle.Bold);
            this.lblMistakesRemaining.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblMistakesRemaining.Location = new System.Drawing.Point(25, 115);
            this.lblMistakesRemaining.Name = "lblMistakesRemaining";
            this.lblMistakesRemaining.Size = new System.Drawing.Size(113, 18);
            this.lblMistakesRemaining.TabIndex = 6;
            this.lblMistakesRemaining.Text = "❌ Lượt sai: 0/3";
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Bahnschrift", 11F, System.Drawing.FontStyle.Bold);
            this.lblTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblTimer.Location = new System.Drawing.Point(25, 160);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(130, 18);
            this.lblTimer.TabIndex = 7;
            this.lblTimer.Text = "⏱️ Thời gian: 00:00";
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 1000;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(1010, 880);
            this.Controls.Add(this.panelStatus);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.panelSudokuGrid);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sudoku NOOB - Giải Thuật Tô Màu Đồ Thị";
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSpeed)).EndInit();
            this.panelStatus.ResumeLayout(false);
            this.panelStatus.PerformLayout();
            this.ResumeLayout(false);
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
        private System.Windows.Forms.Button btnViewLogs;
        private System.Windows.Forms.TrackBar trackBarSpeed;
        private System.Windows.Forms.Label lblSpeedValue;
    }
}