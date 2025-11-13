using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LTHDT
{
    public partial class SkibidaSigmaRizzOhioLilYoungDaBoi : Form
    {
        int dem = 0;

        List<byte[]> anh = new List<byte[]>();


        Random random = new Random();
        public SkibidaSigmaRizzOhioLilYoungDaBoi()
        {
            InitializeComponent();
        }

        private void SkibidaSigmaRizzOhioLilYoungDaBoi_Load(object sender, EventArgs e)
        {
            CaiDatNutY2K(button2, "Yes");
            button1.BringToFront();
            SonMau(label8);
            themhinh();
        }
        private void CaiDatNutY2K(System.Windows.Forms.Button btn, string text)
        {
            btn.Text = text;
            btn.Font = new Font("Comic Sans MS", 16, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.BackColor = Color.FromArgb(255, 105, 180);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;


            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(255, 182, 193);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(255, 105, 180);
        }
        private Image taohinh(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
            {
                throw new ArgumentException("Mảng byte không hợp lệ hoặc rỗng");
            }

            using (MemoryStream ms = new MemoryStream(imageData))
            {
                return Image.FromStream(ms);
            }
        }

        public void themhinh()
        {
            anh.Add(Properties.Resources.kt11);
            anh.Add(Properties.Resources.kt12);
            anh.Add(Properties.Resources.kt13);
            anh.Add(Properties.Resources.kt15);
            anh.Add(Properties.Resources.kt17);
            anh.Add(Properties.Resources.kt7);
            anh.Add(Properties.Resources.kt19);
            anh.Add(Properties.Resources.kt6);

        }

        private void button2_Click(object sender, EventArgs e)
        {

            pictureBox2.Image = taohinh(Properties.Resources.kt6);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Remove(button1);
            this.Controls.Remove(button2);
            label8.Font = new Font(label8.Font.FontFamily, 22);
            label8.Text = "what a little cute gay boy!";
            label8.Location = new Point(label8.Location.X - 25, label8.Location.Y);
            Button thoat = new Button();
            thoat.Size = new Size(130, 57);
            thoat.Location = new Point(this.Width/2 - 80 , this.Height/2 + 115 );
            thoat.Font = new Font("Verdana", 14, FontStyle.Italic | FontStyle.Bold);
            thoat.Text = "Thoát";
            CaiDatNutY2K(thoat, "Thoát");
            this.Controls.Add(thoat);
            thoat.Click += (s, g) => this.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (dem >= 1)
            {
                button1.Size = new Size(button1.Size.Width - 15, button1.Size.Height - 7);
                
                
                button1.Font = new Font(button1.Font.FontFamily, button1.Font.Size - random.Next(1,2));
                button2.Font = new Font(button1.Font.FontFamily, button2.Font.Size + 10);
                button2.Size = new Size(button2.Size.Width + 30, button2.Size.Height + 16);
                button2.Location = new Point(button2.Location.X - 15, button2.Location.Y -8);
            }
            if ( dem == 6)
            {
                button2.BringToFront();
                button2.Size = new Size(this.Width, this.Height);
                button2.Location = new Point(0,0);
                button2.Font = new Font(button2.Font.FontFamily, 80);
                return;
            }
            button1.Location = new Point(random.Next(20, this.Width - 20), random.Next(this.Height / 2, this.Height - 20));
            pictureBox2.Image = taohinh(anh[dem]);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            dem++;
        }

        private void SkibidaSigmaRizzOhioLilYoungDaBoi_Enter(object sender, EventArgs e)
        {
        }


        public void SonMau(Label lbl)
        {
            Color[] colors = new Color[]
            {
                Color.FromArgb(255, 140, 0),  
                Color.FromArgb(255, 215, 0),   
                Color.FromArgb(0, 255, 127),   
                Color.FromArgb(147, 112, 219), 
                Color.FromArgb(255, 105, 180), 
                Color.FromArgb(123, 104, 238),
                Color.FromArgb(250, 128, 114), 
            };

            lbl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    lbl.ClientRectangle,
                    colors[0],
                    colors[colors.Length - 1], 
                    LinearGradientMode.Horizontal))
                {
                    ColorBlend cb = new ColorBlend
                    {
                        Colors = colors,
                        Positions = Enumerable.Range(0, colors.Length)
                            .Select(i => (float)i / (colors.Length - 1))
                            .ToArray()
                    };

                    brush.InterpolationColors = cb;
                    e.Graphics.DrawString(lbl.Text, lbl.Font, brush, new PointF(0, 0));
                }
            };

            lbl.ForeColor = Color.Transparent;
            lbl.Invalidate();

            lbl.Location = new Point(lbl.Location.X, lbl.Location.Y + 7);
        }
    }
}
