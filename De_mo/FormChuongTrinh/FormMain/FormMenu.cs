using LTHDT.FormChuongTrinh;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace LTHDT
{
    public partial class FormMenu : Form
    {
        // Theme colors — dễ chỉnh ở đây
        private static readonly Color PrimaryPink = Color.FromArgb(255, 180, 200);
        private static readonly Color AccentPurple = Color.FromArgb(155, 95, 255);
        private static readonly Color GlowColor = Color.FromArgb(255, 120, 200);
        private static readonly Color CardColor = Color.FromArgb(255, 245, 250);
        private static readonly Font TitleFont = new Font("Segoe UI", 20F, FontStyle.Bold);
        private static readonly Font BtnFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        private bool _dragging = false;
        private Point _dragOffset = Point.Empty;

        private Panel topBar;
        private bool draggingForm = false;
        private Point dragOffset = Point.Empty;
        private Rectangle closeRect;
        private System.Windows.Forms.Button btnThoat;

        // button hover color intensity
        private float _hoverAlpha = 1f;
        private Timer _hoverTimer;
        private Random rnd = new Random();
        private List<Point> sparklePoints = new List<Point>();
        private TableLayoutPanel grid;


        // --- 1. Các list points cho animation ---
        private List<Point> starPoints = new List<Point>();
        private List<Point> bubblePoints = new List<Point>();
        // --- 2. Timer animate ---
        private Timer topBarTimer;
        public FormMenu()
        {
            InitializeComponent();
            InitializeComponent2();
            this.DoubleBuffered = true;
            this.Text = "Menu chính - Đồ án OOP";
            this.MinimumSize = new Size(840, 560);
        }
        private void InitializeComponent2()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White; // will be painted with gradient



            // --- TopBar ---
            topBar = new Panel()
            {
                Height = 40,
                Dock = DockStyle.Top,
                BackColor = Color.Transparent // sẽ vẽ gradient
            };
            topBar.Paint += TopBar_Paint;
            topBar.MouseDown += TopBar_MouseDown;
            topBar.MouseMove += TopBar_MouseMove;
            topBar.MouseUp += TopBar_MouseUp;

            this.Controls.Add(topBar);
            topBar.BringToFront(); // luôn nằm trên


            TaoNutThoat();

            label1.Paint += (s, e) => DrawTitleGlow(e.Graphics, label1.ClientRectangle);
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Font = TitleFont;


            // central card panel
            var card = new Panel()
            {
                BackColor = CardColor,
                Width = 760,
                Height = 380,
                Anchor = AnchorStyles.None
            };
            // round corners
            card.Paint += (s, e) => DrawRoundedPanel(e.Graphics, card.ClientRectangle);


            // center the card
            var container = new Panel() { Dock = DockStyle.Fill }; // holds the card
            container.Controls.Add(card);
            this.Controls.Add(container);


            card.Left = (this.ClientSize.Width - card.Width) / 2; // will be repositioned on resize
            card.Top = 160;
            this.Resize += (s, e) => { card.Left = (this.ClientSize.Width - card.Width) / 2; card.Top = (this.ClientSize.Height - card.Height) / 2 + 20; };


            // grid of buttons
            grid = new TableLayoutPanel()
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(28),
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < 4; i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 25));


            // Create buttons
            AddMenuButton("Hàng hóa\n(Alt+1)", KeyEventHandlerFor(() => OpenForm(new FormProducts())), 0);
            AddMenuButton("Kho\n(Alt+2)", KeyEventHandlerFor(() => OpenForm(new FormDanhSachKho())), 1);
            AddMenuButton("Nhân viên\n(Alt+3)", KeyEventHandlerFor(() => OpenForm(new FormEmployee())), 2);
            AddMenuButton("Nguồn hàng\n(Alt+4)", KeyEventHandlerFor(() => OpenForm(new FormNguonHang())), 3);
            AddMenuButton("Khách hàng\n(Alt+5)", KeyEventHandlerFor(() => OpenForm(new FormKhachHang())), 4);
            AddMenuButton("Phiếu nhập\n(Alt+6)", KeyEventHandlerFor(() => OpenForm(new FormNhap())), 5);
            AddMenuButton("Phiếu xuất\n(Alt+7)", KeyEventHandlerFor(() => OpenForm(new FormXuat())), 6);
            AddMenuButton("Đăng xuất", (s, e) => { ShowSettings(); }, 7);

            card.Controls.Add(grid);
            // Shortcut keys
            this.KeyPreview = true;
            this.KeyDown += MenuForm_KeyDown;


            // small rounded shadow under card
            card.Paint += (s, e) => DrawCardShadow(e.Graphics, card.ClientRectangle);
            topBar.Paint += TopBar_Paint;
            btnThoat.Paint += (s, e) =>
            {
                using (var brush = new LinearGradientBrush(btnThoat.ClientRectangle,
                    Color.FromArgb(180, 200, 255),  // nhạt
                    Color.FromArgb(155, 95, 255),   // tím
                    45f))  // góc 45 độ
                {
                    e.Graphics.FillRectangle(brush, btnThoat.ClientRectangle);
                }
                TextRenderer.DrawText(e.Graphics, btnThoat.Text, btnThoat.Font, btnThoat.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            btnThoat.MouseEnter += (s, e) =>
            {
                btnThoat.Cursor = Cursors.Hand;
            };


            InitFormParticles();

            // Timer animate chung
            //Timer formTimer = new Timer();
            //formTimer.Interval = 555;
            //formTimer.Tick += (s, e) =>
            //{
            //    // update particle + ribbon animation
            //    for (int i = 0; i < formParticles.Count; i++)
            //    {
            //        formParticles[i] = new Point((formParticles[i].X + rnd.Next(-1, 2) + ClientSize.Width) % ClientSize.Width,
            //                                     (formParticles[i].Y + rnd.Next(-1, 2) + ClientSize.Height) % ClientSize.Height);
            //    }
            //    this.Invalidate(); // repaint full form
            //};
            //formTimer.Start();
        }


        private EventHandler KeyEventHandlerFor(Action action)
        {
            return (s, e) => action();
        }

        private void AddMenuButton(string text, EventHandler onClick, int positionIndex)
        {
            var btn = new System.Windows.Forms.Button()
            {
                Text = text,
                Font = BtnFont,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(12),
            };
            btn.FlatAppearance.BorderSize = 0;

            var data = new HoverButtonData();
            btn.Tag = data;

            // gắn Paint một lần duy nhất
            btn.Paint += (s, e) =>
            {
                var r = btn.ClientRectangle;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int alpha = data.Alpha;

                using (var brush = new LinearGradientBrush(r,
                    Color.FromArgb(alpha, PrimaryPink),
                    Color.FromArgb(alpha, AccentPurple), 45f))
                {
                    e.Graphics.FillRectangle(brush, r);
                }

                using (var pen = new Pen(Color.FromArgb(120, GlowColor), 4))
                {
                    var rr = new Rectangle(r.Left + 4, r.Top + 4, r.Width - 8, r.Height - 8);
                    using (var gp = RoundedRect(rr, 18)) e.Graphics.DrawPath(pen, gp);
                }

                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, r, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            btn.Click += onClick;

            int row = positionIndex / 2;
            int col = positionIndex % 2;
            grid.Controls.Add(btn, col, row);

            btn.MouseEnter += (s, e) => { btn.Cursor = Cursors.Hand; StartButtonFade(btn, true); };
            btn.MouseLeave += (s, e) => { btn.Cursor = Cursors.Default; StartButtonFade(btn, false); };
        }

        private void StyleButtonY2K(System.Windows.Forms.Button btn)
        {
            btn.Paint += (s, e) =>
            {
                var r = btn.ClientRectangle;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;


                // gradient background
                using (var brush = new LinearGradientBrush(r, PrimaryPink, AccentPurple, 45f))
                {
                    e.Graphics.FillRectangle(brush, r);
                }


                // soft glow border
                using (var pen = new Pen(Color.FromArgb(120, GlowColor), 4))
                {
                    var rr = new Rectangle(r.Left + 4, r.Top + 4, r.Width - 8, r.Height - 8);
                    using (var gp = RoundedRect(rr, 18))
                    {
                        e.Graphics.DrawPath(pen, gp);
                    }
                }


                // text
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, r, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        private void MenuForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt)
            {
                switch (e.KeyCode)
                {
                    case Keys.D1: OpenForm(new FormProducts()); break;
                    case Keys.D2: OpenForm(new FormDanhSachKho()); break;
                    case Keys.D3: OpenForm(new FormEmployee()); break;
                    case Keys.D4: OpenForm(new FormNguonHang()); break;
                    case Keys.D5: OpenForm(new FormKhachHang()); break;
                    case Keys.D6: OpenForm(new FormNhap()); break;
                    case Keys.D7: OpenForm(new FormXuat()); break;
                }
            }
            // Esc để đóng
            if (e.KeyCode == Keys.Escape) this.Close();
        }

        private void OpenForm(Form form)
        {
            this.Hide();
            form.FormClosed += (s, avg) =>
            {
                this.Show();
            };
            form.ShowDialog();
        }


        private void ShowSettings()
        {
            var res = MessageBox.Show("Bạn muốn thoát chương trình?", "Cài đặt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) this.Close();
        }


        private void DrawTitleGlow(Graphics g, Rectangle rect)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = RoundedRect(rect, 20))
            using (var brush = new PathGradientBrush(path))
            {
                brush.CenterColor = Color.FromArgb(120, GlowColor);
                brush.SurroundColors = new Color[] { Color.Transparent };
                g.FillPath(brush, path);
            }
            TextRenderer.DrawText(g, "QUẢN LÝ KHO - ĐỒ ÁN OOP", TitleFont, rect, Color.FromArgb(80, 10, 40), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        private void DrawRoundedPanel(Graphics g, Rectangle rect)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var gp = RoundedRect(rect, 60))
            using (var brush = new LinearGradientBrush(rect, Color.White, Color.FromArgb(255, 250, 252), 90f))
            {
                g.FillPath(brush, gp);
                using (var pen = new Pen(Color.FromArgb(220, 200, 220), 2)) g.DrawPath(pen, gp);
            }
        }


        private void DrawCardShadow(Graphics g, Rectangle rect)
        {
            // soft outer glow
            var shadowRect = new Rectangle(rect.Left + 6, rect.Top + 6, rect.Width - 12, rect.Height - 12);
            using (var brush = new SolidBrush(Color.FromArgb(30, 0, 0, 0)))
            {
                g.FillEllipse(brush, shadowRect.Left, shadowRect.Bottom - 30, shadowRect.Width, 60);
            }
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
        private void StartButtonFade(System.Windows.Forms.Button btn, bool fadeIn)
        {
            var data = btn.Tag as HoverButtonData;
            if (data.HoverTimer != null)
            {
                data.HoverTimer.Stop();
                data.HoverTimer.Dispose();
            }

            data.HoverTimer = new Timer();
            data.HoverTimer.Interval = 20;
            data.HoverTimer.Tick += (s, e) =>
            {
                int step = 15;
                if (fadeIn)
                {
                    data.Alpha -= step;
                    if (data.Alpha <= 180) { data.Alpha = 180; data.HoverTimer.Stop(); }
                }
                else
                {
                    data.Alpha += step;
                    if (data.Alpha >= 255) { data.Alpha = 255; data.HoverTimer.Stop(); }
                }
                btn.Invalidate(); // vẽ lại
            };
            data.HoverTimer.Start();
        }

        private void TopBar_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = topBar.ClientRectangle;

            // 1. Gradient chính nhiều tầng
            using (var brush = new LinearGradientBrush(r,
                Color.FromArgb(255, 180, 200),
                Color.FromArgb(155, 95, 255), 45f))
            {
                e.Graphics.FillRectangle(brush, r);
            }

            // 2. Glow dots + sparkle
            // Cập nhật vị trí sparkle
            if (sparklePoints.Count < 30)
            {
                for (int i = 0; i < 10; i++)
                    sparklePoints.Add(new Point(rnd.Next(r.Width), rnd.Next(r.Height)));
            }

            foreach (var p in sparklePoints)
            {
                int size = rnd.Next(2, 6);
                using (var dotBrush = new SolidBrush(Color.FromArgb(rnd.Next(50, 150), 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(dotBrush, p.X, p.Y, size, size);
                }
            }

            // 3. Line ngang + zig-zag techy
            using (var linePen = new Pen(Color.FromArgb(100, 255, 255, 255), 1))
            {
                e.Graphics.DrawLine(linePen, 0, r.Height / 2, r.Width, r.Height / 2);

                for (int x = 0; x < r.Width; x += 40)
                {
                    e.Graphics.DrawLine(linePen, x, r.Height / 2 - 5, x + 20, r.Height / 2 + 5);
                }
            }

            // 4. Small geometric icons (triangles, rectangles)
            for (int i = 0; i < 5; i++)
            {
                int x = rnd.Next(r.Width);
                int y = rnd.Next(r.Height - 10);
                using (var shapeBrush = new SolidBrush(Color.FromArgb(100, 255, 255, 255)))
                {
                    Point[] triangle = { new Point(x, y), new Point(x + 5, y + 10), new Point(x - 5, y + 10) };
                    e.Graphics.FillPolygon(shapeBrush, triangle);
                    e.Graphics.FillRectangle(shapeBrush, x, y, 6, 3);
                }
            }

            // 5. Nút Close góc phải
            Rectangle closeRect = new Rectangle(r.Right - 36, 6, 28, 28);
            using (var pen = new Pen(Color.White, 2))
            using (var sf = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.DrawEllipse(pen, closeRect);
                e.Graphics.DrawString("X", this.Font, Brushes.White, closeRect, sf);
            }

            // 6. Tiêu đề với double glow + shadow
            string title = "Menu Chương Trình";
            using (var glowBrush = new SolidBrush(Color.FromArgb(120, 255, 255, 255)))
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        e.Graphics.DrawString(title, this.Font, glowBrush, r.Left + dx + 10, r.Top + dy + 10);
                    }
                }
            }
            // main text
            e.Graphics.DrawString(title, this.Font, Brushes.White, r.Left + 10, r.Top + 10);

            // 7. Optional: Glow halo ellipse
            for (int i = 0; i < 3; i++)
            {
                int size = 60 + i * 20;
                using (var haloPen = new Pen(Color.FromArgb(50, 255, 255, 255), 1))
                {
                    e.Graphics.DrawEllipse(haloPen, r.Width / 2 - size / 2, r.Height / 2 - size / 2, size, size);
                }
            }

            Rectangle ass = topBar.ClientRectangle;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        }

        private void TaoNutThoat()
        {
            btnThoat = new System.Windows.Forms.Button
                    {
                        Text = "X",
                        Font = new Font("Comic Sans MS", 14, FontStyle.Bold),
                        ForeColor = Color.White,
                        BackColor = Color.FromArgb(255, 105, 180),
                        FlatStyle = FlatStyle.Flat,
                        Size = new Size(45, 40),
                        Location = new Point(797, 0),
                        TextAlign = ContentAlignment.MiddleCenter
            };

            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.Click += (s, e) => { this.Close(); };

            topBar.Controls.Add(btnThoat);
        }
        private void TopBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                draggingForm = true;
                dragOffset = e.Location;
            }
        }

        private void TopBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (draggingForm)
            {
                this.Left += e.X - dragOffset.X;
                this.Top += e.Y - dragOffset.Y;
            }
        }

        private void TopBar_MouseUp(object sender, MouseEventArgs e)
        {
            draggingForm = false;
        }


        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;


       
            Rectangle r = this.ClientRectangle;

            // Gradient nền chính
            using (LinearGradientBrush brush = new LinearGradientBrush(r,
                Color.FromArgb(255, 245, 230, 255),  // tím nhạt
                Color.FromArgb(255, 180, 200, 255),  // xanh tím
                90f))
            {
                e.Graphics.FillRectangle(brush, r);
            }

            // Glow tổng thể (halo nhẹ)
            using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(glowBrush, r.Width / 2 - 300, r.Height / 2 - 200, 600, 400);
            }

            // Optional: thêm glow nhỏ dạng dots rải khắp form
            Random rnd = new Random();
            for (int i = 0; i < 50; i++)
            {
                int size = rnd.Next(3, 8);
                int x = rnd.Next(r.Width);
                int y = rnd.Next(r.Height);
                using (SolidBrush dotBrush = new SolidBrush(Color.FromArgb(rnd.Next(20, 100), 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(dotBrush, x, y, size, size);
                }
            }
        }
        private void DrawFormBorder(Graphics g)
        {
            Rectangle r = this.ClientRectangle;
            using (var pen = new Pen(Color.FromArgb(120, 180, 95, 255), 4))
            using (var path = RoundedRect(r, 30))
            {
                g.DrawPath(pen, path);
            }

            // Shadow mờ ngoài
            using (var brush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
            {
                g.FillEllipse(brush, -20, r.Height - 40, r.Width + 40, 60);
            }
        }

      

        private void DrawFormIcons(Graphics g)
        {
            Rectangle r = this.ClientRectangle;

            // Random triangles + rectangles
            for (int i = 0; i < 15; i++)
            {
                int x = rnd.Next(r.Width);
                int y = rnd.Next(r.Height);
                using (var brush = new SolidBrush(Color.FromArgb(rnd.Next(40, 100), 255, 255, 255)))
                {
                    Point[] tri = { new Point(x, y), new Point(x + 10, y + 20), new Point(x - 10, y + 20) };
                    g.FillPolygon(brush, tri);
                    g.FillRectangle(brush, x, y, 12, 6);
                }
            }

            // Digital lines / stripes
            using (var pen = new Pen(Color.FromArgb(60, 255, 255, 255), 1))
            {
                for (int i = 0; i < r.Width; i += 50)
                    g.DrawLine(pen, i, 0, i - 20, r.Height);
                for (int j = 0; j < r.Height; j += 50)
                    g.DrawLine(pen, 0, j, r.Width, j - 20);
            }
        }
        private List<Point> formParticles = new List<Point>();

        private void InitFormParticles()
        {
            for (int i = 0; i < 50; i++)
                formParticles.Add(new Point(rnd.Next(this.ClientSize.Width), rnd.Next(this.ClientSize.Height)));
        }

        private void DrawFormParticles(Graphics g)
        {
            for (int i = 0; i < formParticles.Count; i++)
            {
                int size = rnd.Next(3, 8);
                using (var brush = new SolidBrush(Color.FromArgb(rnd.Next(20, 100), 255, 255, 255)))
                    g.FillEllipse(brush, formParticles[i].X, formParticles[i].Y, size, size);
            }
        }
        private void DrawFormRibbon(Graphics g)
        {
            Rectangle r = this.ClientRectangle;
            using (var pen = new Pen(Color.FromArgb(60, 255, 180, 220), 3))
            {
                int yOffset = 0;
                for (int i = 0; i < 3; i++)
                {
                    Point[] points = new Point[10];
                    for (int j = 0; j < 10; j++)
                        points[j] = new Point(j * (r.Width / 10), (int)(50 * Math.Sin((j + yOffset) * 0.5) + 100 + i * 30));
                    g.DrawLines(pen, points);
                    yOffset += 5;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            DrawFormBorder(e.Graphics);
            DrawFormIcons(e.Graphics);
            DrawFormParticles(e.Graphics);
            DrawFormRibbon(e.Graphics);
        }


    }
}

class HoverButtonData
{
    public int Alpha { get; set; } = 255;
    public Timer HoverTimer { get; set; }
}

