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
    public partial class FormThongKeEmployeesY2K : Form
    {
        private List<Employee> employees;

        public FormThongKeEmployeesY2K(List<Employee> employees)
        {
            this.employees = employees;

            this.Text = "Thống kê nhân viên 🧑‍💼✨";
            this.Size = new Size(1200, 650);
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
            Chart chartCount = CreateChart("Số lượng nhân viên theo chức vụ", "Số lượng", SeriesChartType.Column, Color.FromArgb(255, 255, 105, 180));
            chartCount.Height = 180;
            var countByPosition = employees.GroupBy(e => e.Position).OrderBy(g => g.Key);
            foreach (var g in countByPosition)
            {
                int idx = chartCount.Series[0].Points.AddXY(g.Key.ToString(), g.Count());
                chartCount.Series[0].Points[idx].ToolTip = $"{g.Key}: {g.Count()} nhân viên";
            }
            this.Controls.Add(chartCount);

            Chart chartSalary = CreateChart("Lương trung bình theo chức vụ", "Lương trung bình", SeriesChartType.Column, Color.FromArgb(255, 138, 43, 226));
            chartSalary.Height = 180;
            foreach (var g in countByPosition)
            {
                double avgSalary = g.Average(e => e.Salary);
                int idx = chartSalary.Series[0].Points.AddXY(g.Key.ToString(), avgSalary);
                chartSalary.Series[0].Points[idx].ToolTip = $"{g.Key}: {avgSalary:C}";
            }
            this.Controls.Add(chartSalary);

            Chart chartGender = CreateChart("Tỷ lệ nhân viên theo giới tính", "Số lượng", SeriesChartType.Pie, Color.Empty);
            chartGender.Height = 250;
            chartGender.Width = 520;
            chartGender.Left = (this.ClientSize.Width - chartGender.Width) / 2 + 37;
            chartGender.Top = chartSalary.Bottom + 180;

            var genderGroups = employees.GroupBy(e => e.Gender).OrderBy(g => g.Key.ToString());
            foreach (var g in genderGroups)
            {
                int idx = chartGender.Series[0].Points.AddXY(g.Key.ToString(), g.Count());
                chartGender.Series[0].Points[idx].ToolTip = $"{g.Key}: {g.Count()} nhân viên";
            }

            chartGender.Series[0]["PieLabelStyle"] = "Outside";
            chartGender.Series[0]["PieDrawingStyle"] = "SoftEdge";
            chartGender.Series[0]["PieStartAngle"] = "270";
            chartGender.Series[0].Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold);

            this.Controls.Add(chartGender);

            chartCount.Dock = DockStyle.Top;
            chartSalary.Dock = DockStyle.Top;
            chartGender.Dock = DockStyle.None;

            chartGender.Titles[0].Alignment = ContentAlignment.TopCenter;
            chartGender.Titles[0].Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            chartGender.Titles[0].ShadowColor = Color.Gray;
            chartGender.Titles[0].ShadowOffset = 2;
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
