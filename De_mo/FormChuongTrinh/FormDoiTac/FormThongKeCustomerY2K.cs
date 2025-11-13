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
    public partial class FormThongKeCustomerY2K : Form
    {
        private List<Customer> customers;

        public FormThongKeCustomerY2K(List<Customer> customers)
        {
            this.customers = customers;
            this.Text = "Thống kê khách hàng 🫧✨";
            this.Size = new Size(900, 675);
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
                Color.FromArgb(255, 255, 240, 200),
                Color.FromArgb(255, 255, 105, 180),
                45f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void InitializeCharts()
        {
            Chart chartLoyalty = CreateChart("Số lượng khách hàng theo Loyalty", "Số lượng", SeriesChartType.Column, Color.FromArgb(255, 138, 43, 226));
            chartLoyalty.Height = 200;

            var loyaltyGroups = customers.GroupBy(c =>
            {
                if (c.LoyaltyScore >= 100) return "Trung thành";
                else if (c.LoyaltyScore >= 50) return "Trung bình";
                else return "Thường";
            }).OrderBy(g => g.Key);

            foreach (var g in loyaltyGroups)
            {
                int idx = chartLoyalty.Series[0].Points.AddXY(g.Key, g.Count());
                chartLoyalty.Series[0].Points[idx].ToolTip = $"{g.Key}: {g.Count()} khách hàng";
            }

            this.Controls.Add(chartLoyalty);

            Chart chartBehavior = CreateChart("Điểm trung bình khách hàng theo Behavior", "Điểm trung bình", SeriesChartType.Column, Color.FromArgb(255, 255, 105, 180));
            chartBehavior.Height = 200;

            var behaviorGroups = customers.GroupBy(c => c.Behavior).OrderBy(g => g.Key.ToString());
            foreach (var g in behaviorGroups)
            {
                double avgScore = g.Average(c => c.LoyaltyScore);
                int idx = chartBehavior.Series[0].Points.AddXY(g.Key.ToString(), avgScore);
                chartBehavior.Series[0].Points[idx].ToolTip = $"{g.Key}: trung bình {avgScore:F1} điểm";
            }

            this.Controls.Add(chartBehavior);

            Chart chartPie = CreateChart("Phân bố khách hàng theo Behavior", "Số lượng", SeriesChartType.Pie, Color.Empty);
            chartPie.Height = 250;
            chartPie.Width = 520;
            chartPie.Left = (this.ClientSize.Width - chartPie.Width) / 2 + 37;
            chartPie.Top = chartBehavior.Bottom + 190;

            foreach (var g in behaviorGroups)
            {
                int idx = chartPie.Series[0].Points.AddXY(g.Key.ToString(), g.Count());
                chartPie.Series[0].Points[idx].ToolTip = $"{g.Key}: {g.Count()} khách hàng";
            }

            chartPie.Series[0]["PieLabelStyle"] = "Outside";
            chartPie.Series[0]["PieDrawingStyle"] = "SoftEdge";
            chartPie.Series[0]["PieStartAngle"] = "270";
            chartPie.Series[0].Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold);

            this.Controls.Add(chartPie);


            chartLoyalty.Dock = DockStyle.Top;
            chartBehavior.Dock = DockStyle.Top;
            chartPie.Dock = DockStyle.None;

            chartLoyalty.Titles[0].Alignment = ContentAlignment.TopCenter;
            chartLoyalty.Titles[0].Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            chartLoyalty.Titles[0].ShadowColor = Color.Gray;
            chartLoyalty.Titles[0].ShadowOffset = 2;

            chartBehavior.Titles[0].Alignment = ContentAlignment.TopCenter;
            chartBehavior.Titles[0].Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            chartBehavior.Titles[0].ShadowColor = Color.Gray;
            chartBehavior.Titles[0].ShadowOffset = 2;

            chartPie.Titles[0].Alignment = ContentAlignment.TopCenter;
            chartPie.Titles[0].Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            chartPie.Titles[0].ShadowColor = Color.Gray;
            chartPie.Titles[0].ShadowOffset = 2;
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