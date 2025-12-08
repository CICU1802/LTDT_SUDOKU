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

            chkShowSuccess.CheckedChanged += Filter_Changed;
            chkShowBacktrack.CheckedChanged += Filter_Changed;
            chkShowDelete.CheckedChanged += Filter_Changed;
            chkShowAnalysis.CheckedChanged += Filter_Changed;

            ApplyFilter();
        }

        private void SetupDataGridView()
        {
            dgvLogs.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvLogs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvLogs.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dgvLogs.EnableHeadersVisualStyles = false;

            dgvLogs.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow row in dgvLogs.Rows)
                {
                    var item = row.DataBoundItem as SudokuStep;
                    if (item == null) continue;

                    row.DefaultCellStyle.Font = new Font("Segoe UI", 10);

                    switch (item.HanhDong)
                    {
                        case "Điền số":
                            row.DefaultCellStyle.BackColor = Color.Honeydew; 
                            row.DefaultCellStyle.ForeColor = Color.Blue;
                            break;

                        case "Xóa":
                            row.DefaultCellStyle.BackColor = Color.LavenderBlush; 
                            row.DefaultCellStyle.ForeColor = Color.DarkRed;
                            break;

                        case "Quay lui":
                            row.DefaultCellStyle.BackColor = Color.MistyRose; 
                            row.DefaultCellStyle.ForeColor = Color.Red;
                            break;

                        case "Phân tích":
                            row.DefaultCellStyle.BackColor = Color.WhiteSmoke; 
                            row.DefaultCellStyle.ForeColor = Color.Black;
                            break;
                    }
                }
            };
        }

        private void Filter_Changed(object sender, EventArgs e) { ApplyFilter(); }

        private void ApplyFilter()
        {
            if (originalSteps == null) return;

            var filteredList = originalSteps.Where(step =>
            {
                if (step.HanhDong == "Phân tích" && chkShowAnalysis.Checked) return true;
                if (step.HanhDong == "Điền số" && chkShowSuccess.Checked) return true;
                if (step.HanhDong == "Xóa" && chkShowDelete.Checked) return true;
                if (step.HanhDong == "Quay lui" && chkShowBacktrack.Checked) return true;
                return false;
            }).ToList();

            dgvLogs.DataSource = null;
            dgvLogs.DataSource = filteredList;
            this.Text = $"Nhật Ký Giải Thuật - Đang hiện {filteredList.Count} / {originalSteps.Count} bước";
        }
    }
}