using LTHDT.Modal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LTHDT
{
    public partial class FormThongKeProducts : Form
    {
        private List<Product> products;

        public FormThongKeProducts(List<Product> products)
        {
            this.products = products;
            this.Text = "Thống kê sản phẩm 🫧✨";
            this.Size = new Size(900, 640);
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
            Chart chartType = CreateChart("Số lượng sản phẩm theo loại", "Số lượng", SeriesChartType.Column, Color.FromArgb(255, 255, 105, 180));
            chartType.Height = 180;
            var typeGroups = products.GroupBy(p => p.Type).OrderBy(g => g.Key);
            foreach (var g in typeGroups)
            {
                int idx = chartType.Series[0].Points.AddXY(g.Key.ToString(), g.Count());
                chartType.Series[0].Points[idx].ToolTip = $"Loại {g.Key}: {g.Count()} sản phẩm";
            }
            this.Controls.Add(chartType);

            Chart chartPrice = CreateChart("Giá trung bình theo loại", "Giá trung bình", SeriesChartType.Column, Color.FromArgb(255, 138, 43, 226));
            chartPrice.Height = 180;
            foreach (var g in typeGroups)
            {
                double avgPrice = g.Average(p => p.UnitPrice);
                int idx = chartPrice.Series[0].Points.AddXY(g.Key.ToString(), avgPrice);
                chartPrice.Series[0].Points[idx].ToolTip = $"Loại {g.Key}: {avgPrice:C}";
            }
            this.Controls.Add(chartPrice);

            Chart chartCountry = CreateChart("Sản phẩm theo xuất xứ", "Số lượng", SeriesChartType.Pie, Color.Empty);
            chartCountry.Height = 250;
            chartCountry.Width = 520;
            chartCountry.Left = (this.ClientSize.Width - chartCountry.Width) / 2 + 37;
            chartCountry.Top = chartPrice.Bottom + 180;

            var countryGroups = products.GroupBy(p => p.Origin).OrderBy(g => g.Key.ToString());
            foreach (var g in countryGroups)
            {
                int idx = chartCountry.Series[0].Points.AddXY(g.Key.ToString(), g.Count());
                chartCountry.Series[0].Points[idx].ToolTip = $"{g.Key}: {g.Count()} sản phẩm";
            }

            chartCountry.Series[0]["PieLabelStyle"] = "Outside";
            chartCountry.Series[0]["PieDrawingStyle"] = "SoftEdge";
            chartCountry.Series[0]["PieStartAngle"] = "270";
            chartCountry.Series[0].Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold);

            this.Controls.Add(chartCountry);

            chartType.Dock = DockStyle.Top;
            chartPrice.Dock = DockStyle.Top;
            chartCountry.Dock = DockStyle.None;

            chartCountry.Titles[0].Alignment = ContentAlignment.TopCenter;
            chartCountry.Titles[0].Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            chartCountry.Titles[0].ShadowColor = Color.Gray;
            chartCountry.Titles[0].ShadowOffset = 2;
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