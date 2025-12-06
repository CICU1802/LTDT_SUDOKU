#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SudokuNOOB
{
    public partial class LogForm : Form
    {
        private List<SudokuStep> originalSteps;

        public LogForm(List<SudokuStep> steps)
        {
            InitializeComponent();

            this.originalSteps = steps;
            SetupDataGridView();

            // Chỉ còn 2 checkbox: Success và Backtrack
            chkShowSuccess.CheckedChanged += Filter_Changed;
            chkShowBacktrack.CheckedChanged += Filter_Changed;

            ApplyFilter();
        }

        private void SetupDataGridView()
        {
            dgvLogs.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvLogs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvLogs.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dgvLogs.EnableHeadersVisualStyles = false;

            // Tô màu các dòng theo loại hành động
            dgvLogs.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow row in dgvLogs.Rows)
                {
                    var item = row.DataBoundItem as SudokuStep;
                    if (item == null) continue;

                    switch (item.HanhDong)
                    {
                        case "QUAY LUI":
                            row.DefaultCellStyle.BackColor = Color.MistyRose;
                            row.DefaultCellStyle.ForeColor = Color.Red;
                            break;

                        case "Điền số":
                            row.DefaultCellStyle.BackColor = Color.Honeydew;
                            row.DefaultCellStyle.ForeColor = Color.Blue;
                            break;

                        case "Phân tích":
                            row.DefaultCellStyle.BackColor = Color.AliceBlue;
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            row.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Italic);
                            break;
                    }
                }
            };
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (originalSteps == null) return;

            var filteredList = originalSteps.Where(step =>
            {
                // Luôn hiển thị bước phân tích
                if (step.HanhDong == "Phân tích") return true;

                // Lọc theo checkbox
                if (step.HanhDong == "Điền số" && chkShowSuccess.Checked) return true;
                if (step.HanhDong == "QUAY LUI" && chkShowBacktrack.Checked) return true;

                return false;
            }).ToList();

            dgvLogs.DataSource = null;
            dgvLogs.DataSource = filteredList;

            this.Text = $"Nhật Ký Giải Thuật - Đang hiện {filteredList.Count} / {originalSteps.Count} bước";
        }
    }
}