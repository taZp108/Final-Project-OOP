using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing.Drawing2D;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using LTHDT.Modal;

namespace LTHDT
{
    public partial class FormDangNhap : Form
    {
        private Panel titlePanel;
        private System.Windows.Forms.Button btnThoat;

        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {

            this.FormBorderStyle = FormBorderStyle.None;

            TaoTitleBar();

            VeVien();

            txtTaiKhoan.Text = "Username";
            txtTaiKhoan.ForeColor = Color.Gray;
            txtTaiKhoan.BackColor = Color.FromArgb(255, 238, 255);

            txtMatKhau.Text = "Password";
            txtMatKhau.ForeColor = Color.Gray;
            txtMatKhau.BackColor = Color.FromArgb(255, 238, 255);


            txtTaiKhoan.Enter += (s, a) =>
            {
                if (txtTaiKhoan.Text == "Username")
                {
                    txtTaiKhoan.Text = "";
                    txtTaiKhoan.ForeColor = Color.Black;
                }
            };
            txtTaiKhoan.Leave += (s, a) =>
            {
                if (txtTaiKhoan.Text == "")
                {
                    txtTaiKhoan.Text = "Username";
                    txtTaiKhoan.ForeColor = Color.Gray;
                }
            };

            txtTaiKhoan.KeyDown += (d, a) => {
                if (a.KeyCode == Keys.Enter)
                    DangNhap(); 
            };


            txtMatKhau.Enter += (s, a) =>
            {
                if (txtMatKhau.Text == "Password")
                {
                    txtMatKhau.Text = "";
                    txtMatKhau.ForeColor = Color.Black;
                    txtMatKhau.PasswordChar = '●';
                }
            };
            txtMatKhau.Leave += (s, a) =>
            {
                if (txtMatKhau.Text == "")
                {
                    txtMatKhau.Text = "Password";
                    txtMatKhau.ForeColor = Color.Gray;
                }
            };

            txtMatKhau.KeyDown += (s, a) =>
            {
                if (a.KeyCode == Keys.Enter)
                    DangNhap();
            };


            CaiDatNutY2K(button4, "Login");

            TaoHinh();

            TaoNutThoat();

            SonMau(label1);

            SonMau(label2);

            SonMau(label5);

            pictureBox1.Image = LinhTinh.Instance.ChuyenAnh(Properties.Resources.dk13);

            pictureBox2.Image = LinhTinh.Instance.ChuyenAnh(Properties.Resources.dk8);

            pictureBox3.Image = LinhTinh.Instance.ChuyenAnh(Properties.Resources.dk16);

            pictureBox4.Image = LinhTinh.Instance.ChuyenAnh(Properties.Resources.dk19);

            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;

            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;


            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }


        private void TaoTitleBar()
        {
            titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 53
            };
            titlePanel.Paint += TitlePanel_Paint;
            titlePanel.MouseMove += TitlePanel_MouseMove;
            this.Controls.Add(titlePanel);
        }

        private void TitlePanel_Paint(object sender, PaintEventArgs e)
        {
            var gradientBrush = new LinearGradientBrush(titlePanel.ClientRectangle,
                Color.FromArgb(255, 204, 255), Color.FromArgb(255, 105, 180), 45);
            e.Graphics.FillRectangle(gradientBrush, titlePanel.ClientRectangle);
        }

        private void TitlePanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - this.Width / 2, this.Location.Y + e.Y - 50);
            }
        }

        private void TaoHinh()
        {
            PictureBox kittyIcon = new PictureBox();
            byte[] imageData = Properties.Resources.HelloKitty;
            using (MemoryStream ms = new MemoryStream(imageData))
            {
                kittyIcon.Image = Image.FromStream(ms);
            }
            kittyIcon.SizeMode = PictureBoxSizeMode.Zoom;
            kittyIcon.Location = new Point(0, 0);
            kittyIcon.Size = new Size(60, 60);
            titlePanel.Controls.Add(kittyIcon);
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
                Size = new Size(53, 53),
                Location = new Point(this.Width - 53, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.MouseEnter += (s, e) => btnThoat.BackColor = Color.FromArgb(255, 182, 193);
            btnThoat.MouseLeave += (s, e) => btnThoat.BackColor = Color.FromArgb(255, 105, 180); ;
            btnThoat.Click += (s, e) => Application.Exit();

            titlePanel.Controls.Add(btnThoat);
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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = checkBox1.Checked ? '\0' : '●';
        }

        private void DangNhap()
        {



            string username = txtTaiKhoan.Text;
            string password = txtMatKhau.Text;

            if (String.IsNullOrEmpty(username))
            {
                MessageBox.Show("Tài Khoản Bị Bỏ Trống, Vui Lòng Nhập Lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            if (String.IsNullOrEmpty(password))
            {
                MessageBox.Show("Mật Khẩu Bị Bỏ Trống, Vui Lòng Nhập Lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

            foreach (Employee e in PersonManager.Instance.Employees)
            {
                if (e.Username == username)
                {

                    if (e.HashPassword != LinhTinh.Instance.stringhash(password))
                    {
                        MessageBox.Show("Mật Khẩu Không Đúng, Vui Lòng Nhập Lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMatKhau.Clear();
                        txtMatKhau.Focus();
                        return;
                    }

                    txtTaiKhoan.Clear();
                    txtMatKhau.Clear();
                    txtTaiKhoan.Focus();

                    FormMenu f = new FormMenu();
                    this.Hide();
                    f.FormClosed += (s, eg) =>
                    {
                        this.Show();
                    };

                    f.ShowDialog();
                    return;
                }
            }
            MessageBox.Show("Tài Khoản Không Tồn Tại, Vui Lòng Nhập Lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }
        private void button4_Click_1(object sender, EventArgs e)
        {
           DangNhap();
        }

        
        public void SonMau(Label lbl)
        {
            lbl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    lbl.ClientRectangle,
                    Color.FromArgb(255, 183, 255), 
                    Color.FromArgb(255, 85, 136),  
                    LinearGradientMode.Horizontal)) 
                {
        
                    e.Graphics.DrawString(lbl.Text, lbl.Font, brush, new PointF(0, 0));
                }
            };

            lbl.ForeColor = Color.Transparent; 
            lbl.Invalidate(); 
        }
        private void VeVien()
        {
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
             new Rectangle(0, 0, this.Width, this.Height),
             Color.FromArgb(255, 204, 255), Color.FromArgb(255, 105, 180),
             45f); 

            this.Paint += (sender, e) =>
            {

                int borderThickness = 5; 

                e.Graphics.FillRectangle(gradientBrush, new Rectangle(0, 0, this.Width, borderThickness)); 
                e.Graphics.FillRectangle(gradientBrush, new Rectangle(0, 0, borderThickness, this.Height)); 
                e.Graphics.FillRectangle(gradientBrush, new Rectangle(0, this.Height - borderThickness, this.Width, borderThickness)); 
                e.Graphics.FillRectangle(gradientBrush, new Rectangle(this.Width - borderThickness, 0, borderThickness, this.Height)); 

                Pen pen = new Pen(Color.Pink, 3);
                e.Graphics.DrawRectangle(pen, new Rectangle(0, 0, this.Width - 1, this.Height - 1));
            };
        }

       
        
    }
}
