using LTHDT;
using LTHDT.Modal;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace LTHDT
{
    public partial class FormDangKy : Form
    {
        private Panel titlePanel;
        private System.Windows.Forms.Button btnThoat;

        public FormDangKy()
        {
            InitializeComponent();
        }

        private void FormDangKy_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;

            TaoTitleBar();
            TaoNutThoat();
            CaiDatNutY2K(btnDangKy, "Register");
            SonMau(label9);
            TaoHinhThoat();
            VeVien();
            TaoHinhTilleBar();
            ChinhTextBox();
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
            btnThoat.MouseLeave += (s, e) => btnThoat.BackColor = Color.FromArgb(255, 105, 180);
            btnThoat.Click += (s, e) => { this.Close(); };

            titlePanel.Controls.Add(btnThoat);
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

        private void VeVien()
        {
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                new Rectangle(0, 0, this.Width, this.Height),
                Color.FromArgb(255, 105, 180),
                Color.FromArgb(255, 182, 193),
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

        private void SonMau(Label lbl)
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

        private void TaoHinhThoat()
        {
            PictureBox pictureBox = new PictureBox();
            pictureBox.Image = taohinh(Properties.Resources.Thoat);
            pictureBox.Location = new Point(20, 74);
            pictureBox.Size = new Size(30, 30);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pictureBox);
            pictureBox.Cursor = Cursors.Hand;
            pictureBox.Click += (s, avgs) => { this.Close(); };
        }

        private void TaoHinhTilleBar()
        {
            PictureBox a1 = new PictureBox();
            PictureBox b1 = new PictureBox();
            PictureBox c1 = new PictureBox();
            PictureBox d1 = new PictureBox();
            PictureBox e1 = new PictureBox();
            PictureBox l1 = new PictureBox();
            PictureBox o1 = new PictureBox();   
            a1.Image = taohinh(Properties.Resources.av);
            a1.Size = new Size(60, 53);
            a1.Location = new Point(0,0);
            a1.SizeMode = PictureBoxSizeMode.StretchImage;
            b1.Image = taohinh(Properties.Resources.ax);
            b1.Size = new Size(60, 53);
            b1.Location = new Point(0, 0);
            b1.SizeMode = PictureBoxSizeMode.StretchImage;
            c1.Image = taohinh(Properties.Resources.a3);
            c1.Size = new Size(100, 53);
            c1.Location = new Point(200, 0);
            c1.SizeMode = PictureBoxSizeMode.StretchImage;
            d1.Image = taohinh(Properties.Resources.a2);
            d1.Size = new Size(100, 53);
            d1.Location = new Point(300, 0);
            d1.SizeMode = PictureBoxSizeMode.StretchImage;
            e1.Image = taohinh(Properties.Resources.a1);
            e1.Size = new Size(100, 53);
            e1.Location = new Point(400, 0);
            e1.SizeMode = PictureBoxSizeMode.StretchImage;


            this.Controls.Add(b1);

            b1.BringToFront();

        }

        private void ChinhTextBox()
        {
            name_txt.BackColor = Color.FromArgb(255, 238, 255);
            matkhau2_txt.BackColor = Color.FromArgb(255, 238, 255);
            matkhau1_txt.BackColor = Color.FromArgb(255, 238, 255);
            username_txt.BackColor = Color.FromArgb(255, 238, 255);
            sdt_txt.BackColor = Color.FromArgb(255, 238, 255);
            diachi_txt.BackColor = Color.FromArgb(255, 238, 255);
    
        }

        private void label8_Click(object sender, EventArgs e)
        {
            FormHuongDanDangKy f = new FormHuongDanDangKy();
            f.ShowDialog();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!ckbDieuKhoan.Checked)
            {
                MessageBox.Show("TICK VÀO CÁI CHECKBOX ĐIỀU KHOẢN NHANH LÊN! NGHE CHƯA KU KEM?");
                return;
            }

            string name = name_txt.Text;
            string sdt = sdt_txt.Text;
            DateTime ngaysinh = ngaysinh_dtp.Value;
            Genders gioitinh = Genders.Gay;
            string diachi = diachi_txt.Text;
            EmployeePosition vitri = EmployeePosition.Staff;
            int id = 0;
            string username = username_txt.Text;
            string pw1 = matkhau1_txt.Text;
            string pw2 = matkhau2_txt.Text;

            if(String.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui Lòng Nhập Tên Nhân Viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                name_txt.Clear();
                name_txt.Focus();
                return;
            }
            LinhTinh.Instance.XuLyChuoi(ref name);

            if (!LinhTinh.Instance.KiemTraSDT(sdt))
            {
                MessageBox.Show("Số điện thoại không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                sdt_txt.Clear();
                sdt_txt.Focus();
                return;
            }

            if (!LinhTinh.Instance.KiemTraTuoi(ngaysinh))
            {
                MessageBox.Show("Ngày sinh không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ngaysinh_dtp.Focus();
                return;
            }

            if (!LinhTinh.Instance.KiemTraEnum<Genders>(ref gioitinh, gioitinh_cbb.Text))
            {
                MessageBox.Show("Giới tính không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                gioitinh_cbb.Focus();
                return;
            }

            if(String.IsNullOrEmpty(diachi))
            {
                MessageBox.Show("Vui Lòng Nhập Địa Chỉ Nhân Viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                diachi_txt.Clear();
                diachi_txt.Focus();
                return;
            }

            if (!LinhTinh.Instance.KiemTraEnum<EmployeePosition>(ref vitri, vitri_cbb.Text))
            {
                MessageBox.Show("Vị trí không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                vitri_cbb.Focus();
                return;
            }

            if (!LinhTinh.Instance.KiemTraTonTaiId<Employee>(ref id, Id_txt.Text, PersonManager.Instance.Employees))
            {
                MessageBox.Show("Đã tồn tại Id, vui lòng nhập lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Id_txt.Clear();
                Id_txt.Focus();
                return;
            }


            if (!LinhTinh.Instance.KiemTraTenDangNhap(username))
            {
                MessageBox.Show("Tên đăng nhập không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                username_txt.Clear();
                username_txt.Focus();
                return;
            }

            if (!LinhTinh.Instance.KiemTraDongNhat(pw1, pw2))
            {
                MessageBox.Show("Mật khẩu không trùng khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                matkhau2_txt.Clear();
                matkhau2_txt.Focus();
                return;
            }

            Employee newEmployee = new Employee(id, name, ngaysinh, gioitinh, diachi, sdt, vitri, username, pw1);

            PersonManager.Instance.AddEmployee(newEmployee);

            MessageBox.Show("Đã Thành Công Đăng Ký Tài Khoản Nhân Viên!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            FormProfile f = new FormProfile(newEmployee);
            this.Hide();
            f.FormClosed += (s, a) =>
            {
                this.Close();
            };
            f.ShowDialog(); 
        }


    }
}
