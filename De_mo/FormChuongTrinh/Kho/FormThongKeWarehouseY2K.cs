using LTHDT.Modal.inventory;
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
    partial class FormThongKeWarehouseY2K : Form
    {
        private readonly List<InventoryItem> items;
        private readonly string warehouseName;

        public FormThongKeWarehouseY2K(string warehouseName, List<InventoryItem> items)
        {
            this.items = items ?? new List<InventoryItem>();
            this.warehouseName = string.IsNullOrWhiteSpace(warehouseName) ? "Kho" : warehouseName;

            InitializeForm();
            InitializeControls();
        }

        private void InitializeForm()
        {
            this.Text = $"Báo cáo tồn kho — {warehouseName}";
            this.Size = new Size(980, 630  );
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI Semibold", 10F);
            this.DoubleBuffered = true;
            this.Paint += Form_Paint;
        }

        private void Form_Paint(object sender, PaintEventArgs e)
        {
            Rectangle r = this.ClientRectangle;
            using (var brush = new LinearGradientBrush(r,
                       Color.FromArgb(255, 250, 240, 255),
                       Color.FromArgb(255, 230, 235, 255),
                       45f))
            {
                e.Graphics.FillRectangle(brush, r);
            }
        }

        private void InitializeControls()
        {
            int margin = 8;
            int topMargin = 40;

            var topTitle = new Label
            {
                Text = $"📦 Báo cáo tồn kho — {warehouseName}",
                Location = new Point(0, 0),
                Size = new Size(this.ClientSize.Width, 36),
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(60, 10, 60)
            };
            this.Controls.Add(topTitle);

            var panelPie = new Panel
            {
                Location = new Point(margin, topMargin),
                Size = new Size((int)(this.ClientSize.Width * 0.55) - 2 * margin, 320),
                BackColor = Color.Transparent
            };
            this.Controls.Add(panelPie);

            var chartOrigin = CreateChart("Phân bố theo xuất xứ", "Số lượng", SeriesChartType.Pie, Color.Empty);
            chartOrigin.Dock = DockStyle.Fill;
            PopulateOriginPie(chartOrigin);
            panelPie.Controls.Add(chartOrigin);

            var panelQty = new Panel
            {
                Location = new Point(panelPie.Right + margin, topMargin),
                Size = new Size((int)(this.ClientSize.Width * 0.45) - 2 * margin, 160),
                BackColor = Color.Transparent
            };
            this.Controls.Add(panelQty);

            var chartQty = CreateChart("Số lượng theo ProductType", "Số lượng", SeriesChartType.Column, Color.FromArgb(255, 182, 193));
            chartQty.Dock = DockStyle.Fill;
            chartQty.ChartAreas[0].Area3DStyle.Enable3D = true;
            chartQty.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            PopulateQuantityByType(chartQty);
            panelQty.Controls.Add(chartQty);

            var panelVal = new Panel
            {
                Location = new Point(panelPie.Right + margin, panelQty.Bottom + margin),
                Size = new Size((int)(this.ClientSize.Width * 0.45) - 2 * margin, 160),
                BackColor = Color.Transparent
            };
            this.Controls.Add(panelVal);

            var chartVal = CreateChart("Giá trị tồn kho theo ProductType (VNĐ)", "Giá trị", SeriesChartType.Column, Color.FromArgb(218, 112, 214));
            chartVal.Dock = DockStyle.Fill;
            chartVal.ChartAreas[0].Area3DStyle.Enable3D = true;
            chartVal.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            PopulateValueByType(chartVal);
            panelVal.Controls.Add(chartVal);

            var dgvTitle = new Label
            {
                Text = "Sản phẩm sắp cạn (≤ 20)",
                Location = new Point(margin, panelPie.Bottom + margin),
                Size = new Size(this.ClientSize.Width - 2 * margin, 24),
                Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
                ForeColor = Color.Black
            };
            this.Controls.Add(dgvTitle);

            var dgvPanel = new Panel
            {
                Location = new Point(margin, dgvTitle.Bottom + 2),
                Size = new Size(this.ClientSize.Width - 2 * margin, 180),
                BackColor = Color.Transparent
            };
            this.Controls.Add(dgvPanel);

            var dgvLow = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowTemplate = { Height = 24 }
            };
            PopulateLowStockGrid(dgvLow, 20);
            dgvPanel.Controls.Add(dgvLow);

            var summaryPanel = new Panel
            {
                Width = 220,
                Height = 90,
                Location = new Point(panelQty.Right - 220 - margin, topMargin + 5),
                BackColor = Color.FromArgb(230, Color.White),
                Padding = new Padding(6)
            };
            summaryPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var gp = RoundedRect(new Rectangle(0, 0, summaryPanel.Width - 1, summaryPanel.Height - 1), 10))
                using (var brush = new SolidBrush(Color.FromArgb(240, 255, 255, 255)))
                {
                    e.Graphics.FillPath(brush, gp);
                    using (var pen = new Pen(Color.FromArgb(200, 200, 200), 1)) e.Graphics.DrawPath(pen, gp);
                }
            };
            int totalQty = items.Sum(i => i.Quantity);
            double totalVal = items.Sum(i => i.TotalPrice);
            int uniqueCount = items.Select(i => i.Product?.Id ?? 0).Distinct().Count();

            summaryPanel.Controls.Add(new Label { Text = $"Sản phẩm khác nhau: {uniqueCount}", Dock = DockStyle.Top, Height = 22 });
            summaryPanel.Controls.Add(new Label { Text = $"Tổng giá trị: {totalVal:N0} VNĐ", Dock = DockStyle.Top, Height = 22 });
            summaryPanel.Controls.Add(new Label { Text = $"Tổng số lượng: {totalQty:N0}", Dock = DockStyle.Top, Height = 22 });
            this.Controls.Add(summaryPanel);
        }

        private Chart CreateChart(string title, string seriesName, SeriesChartType type, Color color)
        {
            var chart = new Chart { BackColor = Color.Transparent, Dock = DockStyle.Fill };
            chart.Titles.Add(new Title(title)
            {
                Docking = Docking.Top,
                Font = new Font("Segoe UI Semibold", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 0, 50),
                ShadowOffset = 1
            });
            var area = new ChartArea("area");
            chart.ChartAreas.Add(area);
            area.BackColor = Color.FromArgb(10, Color.White);
            area.Position = new ElementPosition(5, 10, 90, 80);
            area.InnerPlotPosition = new ElementPosition(10, 5, 80, 80);
            var legend = new Legend { Docking = Docking.Bottom, BackColor = Color.Transparent };
            chart.Legends.Add(legend);
            var series = new Series(seriesName) { ChartType = type, Font = new Font("Segoe UI", 9), IsValueShownAsLabel = true };
            if (color != Color.Empty) series.Color = color;
            series.LabelFormat = "N0";
            chart.Series.Add(series);
            return chart;
        }

        private void PopulateQuantityByType(Chart chart)
        {
            var groups = items.GroupBy(i => i.Product?.Type ?? default(ProductType));
            if (!groups.Any()) { chart.Series[0].Points.AddXY("No Data", 0); return; }
            foreach (var g in groups)
                chart.Series[0].Points.AddXY(g.Key.ToString(), g.Sum(i => i.Quantity));
        }

        private void PopulateValueByType(Chart chart)
        {
            var groups = items.GroupBy(i => i.Product?.Type ?? default(ProductType));
            if (!groups.Any()) { chart.Series[0].Points.AddXY("No Data", 0); return; }
            foreach (var g in groups)
                chart.Series[0].Points.AddXY(g.Key.ToString(), g.Sum(i => i.TotalPrice));
        }

        private void PopulateOriginPie(Chart chart)
        {
            var groups = items.GroupBy(i => i.Product?.Origin ?? default(CountryOfOrigin));
            if (!groups.Any()) { chart.Series[0].Points.AddXY("No Data", 1); return; }
            foreach (var g in groups)
                chart.Series[0].Points.AddXY(g.Key.ToString(), g.Sum(i => i.Quantity));
        }

        private void PopulateLowStockGrid(DataGridView dgv, int threshold = 20)
        {
            var low = items
                .Where(i => i.Quantity <= threshold)
                .OrderBy(i => i.Quantity)
                .Select(i => new
                {
                    i.ID,
                    Product = i.ProductName,
                    i.Quantity,
                    UnitPrice = i.ProductUnitPrice,
                    TotalValue = i.TotalPrice,
                    Origin = i.ProductOrigin,
                    Unit = i.ProductUnit
                }).ToList();

            dgv.DataSource = low;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}