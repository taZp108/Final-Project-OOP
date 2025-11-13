using LTHDT.Modal.TRANSACTION;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LTHDT
{
    public partial class FormThongKeTransactionsY2K : Form
    {
        private List<ImportTransaction> importTransactions;
        private List<ExportTransaction> exportTransactions;

        public FormThongKeTransactionsY2K(List<ImportTransaction> imports, List<ExportTransaction> exports)
        {
            this.importTransactions = imports;
            this.exportTransactions = exports;

            this.Text = "Thống kê giao dịch 🛒✨";
            this.Size = new Size(900, 780);
            this.Font = new Font("Segoe UI Semibold", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.Paint += Form_Paint;

            InitializeCharts();
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(255, 255, 182, 193),
                Color.FromArgb(255, 138, 43, 226),
                45f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void InitializeCharts()
        {
            Chart chartRevenue = CreateChart("Doanh thu xuất hàng theo tháng", "Doanh thu", SeriesChartType.Column, Color.FromArgb(255, 255, 105, 180));
            chartRevenue.Height = 180;
            var revenueByMonth = exportTransactions
                .GroupBy(t => t.TimeStamp.Month)
                .OrderBy(g => g.Key);
            foreach (var g in revenueByMonth)
            {
                double total = g.Sum(t => t.TotalBill);
                int idx = chartRevenue.Series[0].Points.AddXY($"Tháng {g.Key}", total);
                chartRevenue.Series[0].Points[idx].ToolTip = $"Tháng {g.Key}: {total:C}";
            }
            this.Controls.Add(chartRevenue);

            Chart chartImport = CreateChart("Số lượng phiếu nhập theo tháng", "Số lượng", SeriesChartType.Column, Color.FromArgb(255, 138, 43, 226));
            chartImport.Height = 180;
            var importByMonth = importTransactions
                .GroupBy(t => t.TimeStamp.Month)
                .OrderBy(g => g.Key);
            foreach (var g in importByMonth)
            {
                int idx = chartImport.Series[0].Points.AddXY($"Tháng {g.Key}", g.Count());
                chartImport.Series[0].Points[idx].ToolTip = $"Tháng {g.Key}: {g.Count()} phiếu nhập";
            }
            this.Controls.Add(chartImport);

            Chart chartExport = CreateChart("Số lượng phiếu xuất theo tháng", "Số lượng", SeriesChartType.Column, Color.FromArgb(255, 255, 140, 0));
            chartExport.Height = 180;
            var exportByMonth = exportTransactions
                .GroupBy(t => t.TimeStamp.Month)
                .OrderBy(g => g.Key);
            foreach (var g in exportByMonth)
            {
                int idx = chartExport.Series[0].Points.AddXY($"Tháng {g.Key}", g.Count());
                chartExport.Series[0].Points[idx].ToolTip = $"Tháng {g.Key}: {g.Count()} phiếu xuất";
            }
            this.Controls.Add(chartExport);

            Chart chartRatio = CreateChart("Tỷ lệ phiếu nhập/xuất", "Số lượng", SeriesChartType.Pie, Color.Empty);
            chartRatio.Height = 200;
            chartRatio.Width = 520;
            chartRatio.Left = (this.ClientSize.Width - chartRatio.Width) / 2 + 37;
            chartRatio.Top = chartExport.Bottom + 180;

            int idxImport = chartRatio.Series[0].Points.AddXY("Phiếu nhập", importTransactions.Count);
            int idxExport = chartRatio.Series[0].Points.AddXY("Phiếu xuất", exportTransactions.Count);

            chartRatio.Series[0].Points[idxImport].ToolTip = $"Phiếu nhập: {importTransactions.Count}";
            chartRatio.Series[0].Points[idxExport].ToolTip = $"Phiếu xuất: {exportTransactions.Count}";

            chartRatio.Series[0]["PieLabelStyle"] = "Outside";
            chartRatio.Series[0]["PieDrawingStyle"] = "SoftEdge";
            chartRatio.Series[0]["PieStartAngle"] = "270";
            chartRatio.Series[0].Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold);

            this.Controls.Add(chartRatio);

            chartRevenue.Dock = DockStyle.Top;
            chartImport.Dock = DockStyle.Top;
            chartExport.Dock = DockStyle.Top;
            chartRatio.Dock = DockStyle.None;
            chartRatio.Top = chartRevenue.Bottom;


            chartRatio.Titles[0].Alignment = ContentAlignment.TopCenter;
            chartRatio.Titles[0].Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            chartRatio.Titles[0].ShadowColor = Color.Gray;
            chartRatio.Titles[0].ShadowOffset = 2;
        }

        private Chart CreateChart(string title, string seriesName, SeriesChartType type, Color color)
        {
            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());
            Series series = new Series
            {
                ChartType = type,
                Font = new Font("Segoe UI Semibold", 9),
                IsValueShownAsLabel = true,
                Name = seriesName
            };
            if (color != Color.Empty)
                series.Color = color;

            chart.Series.Add(series);
            chart.Titles.Add(title);
            chart.BackColor = Color.Transparent;
            chart.ChartAreas[0].BackColor = Color.FromArgb(0, Color.White);
            chart.ChartAreas[0].Area3DStyle.Enable3D = true;
            chart.Legends.Add(new Legend() { Font = new Font("Segoe UI", 8, FontStyle.Bold) });
            chart.BorderSkin.SkinStyle = BorderSkinStyle.Emboss;
            chart.BorderlineColor = Color.Gray;
            chart.BorderlineWidth = 1;

            return chart;
        }
    }
}