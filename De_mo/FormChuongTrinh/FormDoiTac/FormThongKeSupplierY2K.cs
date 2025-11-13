using LTHDT.Modal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LTHDT
{
    public partial class FormThongKeSupplierY2K : Form
    {
        private List<Supplier> suppliers;

        public FormThongKeSupplierY2K(List<Supplier> suppliers)
        {
            this.suppliers = suppliers;
            this.Text = "Thống kê Supplier 🫧✨";
            this.Size = new Size(900, 469);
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
            // Chart 1: Số lượng Supplier theo độ tin cậy
            Chart chartReliability = CreateChart("Số lượng Supplier theo độ tin cậy", "Số lượng", SeriesChartType.Column, Color.FromArgb(255, 255, 105, 180));
            chartReliability.Height = 180;

            var reliableGroups = suppliers.GroupBy(s => s.IsReliable() ? "Reliable (≥80)" : "Unreliable (<80)");
            foreach (var g in reliableGroups)
            {
                int idx = chartReliability.Series[0].Points.AddXY(g.Key, g.Count());
                chartReliability.Series[0].Points[idx].ToolTip = $"{g.Key}: {g.Count()} Supplier";
            }
            this.Controls.Add(chartReliability);

            // Chart 2: Pie chart số phiếu giao theo Supplier
            Chart chartTransaction = CreateChart("Số phiếu giao theo Supplier", "Số lượng", SeriesChartType.Pie, Color.Empty);
            chartTransaction.Height = 250;
            chartTransaction.Width = 520;
            chartTransaction.Left = (this.ClientSize.Width - chartTransaction.Width) / 2 + 37;
            chartTransaction.Top = chartReliability.Bottom + 180;

            foreach (var s in suppliers)
            {
                int transactionCount = new Random().Next(1, 20); 
                int idx = chartTransaction.Series[0].Points.AddXY(s.SupplierCode, transactionCount);
                chartTransaction.Series[0].Points[idx].ToolTip = $"{s.SupplierCode}: {transactionCount} phiếu";
            }

            chartTransaction.Series[0]["PieLabelStyle"] = "Outside";
            chartTransaction.Series[0]["PieDrawingStyle"] = "SoftEdge";
            chartTransaction.Series[0]["PieStartAngle"] = "270";
            chartTransaction.Series[0].Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold);

            this.Controls.Add(chartTransaction);

            chartReliability.Dock = DockStyle.Top;
            chartTransaction.Dock = DockStyle.Top;

            chartTransaction.Titles[0].Alignment = ContentAlignment.TopCenter;
            chartTransaction.Titles[0].Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            chartTransaction.Titles[0].ShadowColor = Color.Gray;
            chartTransaction.Titles[0].ShadowOffset = 2;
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
