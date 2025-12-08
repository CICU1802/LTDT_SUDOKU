namespace SudokuNOOB
{
    partial class LogForm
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
            this.dgvLogs = new System.Windows.Forms.DataGridView();
            this.panelFilters = new System.Windows.Forms.Panel();
            this.chkShowBacktrack = new System.Windows.Forms.CheckBox();
            this.chkShowDelete = new System.Windows.Forms.CheckBox();
            this.chkShowAnalysis = new System.Windows.Forms.CheckBox();
            this.chkShowSuccess = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).BeginInit();
            this.panelFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvLogs
            // 
            this.dgvLogs.AllowUserToAddRows = false;
            this.dgvLogs.AllowUserToDeleteRows = false;
            this.dgvLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLogs.BackgroundColor = System.Drawing.Color.White;
            this.dgvLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLogs.Location = new System.Drawing.Point(12, 80);
            this.dgvLogs.Name = "dgvLogs";
            this.dgvLogs.ReadOnly = true;
            this.dgvLogs.RowHeadersWidth = 51;
            this.dgvLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLogs.Size = new System.Drawing.Size(976, 508);
            this.dgvLogs.TabIndex = 0;
            // 
            // panelFilters
            // 
            this.panelFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.panelFilters.Controls.Add(this.chkShowBacktrack);
            this.panelFilters.Controls.Add(this.chkShowDelete);
            this.panelFilters.Controls.Add(this.chkShowAnalysis);
            this.panelFilters.Controls.Add(this.chkShowSuccess);
            this.panelFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilters.Location = new System.Drawing.Point(0, 0);
            this.panelFilters.Name = "panelFilters";
            this.panelFilters.Size = new System.Drawing.Size(1000, 60);
            this.panelFilters.TabIndex = 1;
            // 
            // chkShowSuccess (Xanh)
            // 
            this.chkShowSuccess.AutoSize = true;
            this.chkShowSuccess.Checked = true;
            this.chkShowSuccess.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowSuccess.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.chkShowSuccess.ForeColor = System.Drawing.Color.Blue;
            this.chkShowSuccess.Location = new System.Drawing.Point(20, 18);
            this.chkShowSuccess.Name = "chkShowSuccess";
            this.chkShowSuccess.Size = new System.Drawing.Size(92, 27);
            this.chkShowSuccess.TabIndex = 0;
            this.chkShowSuccess.Text = "Điền số";
            this.chkShowSuccess.UseVisualStyleBackColor = true;
            // 
            // chkShowDelete (Hồng)
            // 
            this.chkShowDelete.AutoSize = true;
            this.chkShowDelete.Checked = true;
            this.chkShowDelete.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.chkShowDelete.ForeColor = System.Drawing.Color.DarkRed;
            this.chkShowDelete.Location = new System.Drawing.Point(130, 18);
            this.chkShowDelete.Name = "chkShowDelete";
            this.chkShowDelete.Size = new System.Drawing.Size(61, 27);
            this.chkShowDelete.TabIndex = 1;
            this.chkShowDelete.Text = "Xóa";
            this.chkShowDelete.UseVisualStyleBackColor = true;
            // 
            // chkShowBacktrack (Đỏ)
            // 
            this.chkShowBacktrack.AutoSize = true;
            this.chkShowBacktrack.Checked = true;
            this.chkShowBacktrack.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowBacktrack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.chkShowBacktrack.ForeColor = System.Drawing.Color.Red;
            this.chkShowBacktrack.Location = new System.Drawing.Point(220, 18);
            this.chkShowBacktrack.Name = "chkShowBacktrack";
            this.chkShowBacktrack.Size = new System.Drawing.Size(98, 27);
            this.chkShowBacktrack.TabIndex = 2;
            this.chkShowBacktrack.Text = "Quay lui";
            this.chkShowBacktrack.UseVisualStyleBackColor = true;
            // 
            // chkShowAnalysis (Đen)
            // 
            this.chkShowAnalysis.AutoSize = true;
            this.chkShowAnalysis.Checked = true;
            this.chkShowAnalysis.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowAnalysis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.chkShowAnalysis.ForeColor = System.Drawing.Color.Black;
            this.chkShowAnalysis.Location = new System.Drawing.Point(340, 18);
            this.chkShowAnalysis.Name = "chkShowAnalysis";
            this.chkShowAnalysis.Size = new System.Drawing.Size(102, 27);
            this.chkShowAnalysis.TabIndex = 3;
            this.chkShowAnalysis.Text = "Phân tích";
            this.chkShowAnalysis.UseVisualStyleBackColor = true;
            // 
            // LogForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.dgvLogs);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "LogForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhật Ký Giải Thuật";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLogs)).EndInit();
            this.panelFilters.ResumeLayout(false);
            this.panelFilters.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLogs;
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.CheckBox chkShowSuccess;
        private System.Windows.Forms.CheckBox chkShowBacktrack;
        private System.Windows.Forms.CheckBox chkShowDelete;
        private System.Windows.Forms.CheckBox chkShowAnalysis;
    }
}