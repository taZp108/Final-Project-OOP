using LTHDT.Modal;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LTHDT
{
    public partial class FormProfile : Form
    {
        private Employee employeeInfo;

        private Panel titlePanel;

        private System.Windows.Forms.Button btnThoat;


        public FormProfile(Employee employee)
        {
            employeeInfo = employee;
            InitializeComponent();
        }

        private void FormProfile_Load(object sender, EventArgs e)
        {
            HienThongTin();
            TaoTitleBar();
            VeVien();
            TaoNutThoat();
            CaiDatNutY2K(thoat_btn, "Thoát");
            CaiDatNutY2K(thaydoi_btn, "Thay Đổi");
            CaiDatNutY2K(luu_btn, "Lưu");
            CaiDatNutY2K(huy_btn, "Hủy");
            SonMau(label1);
            SonMau(label2);
            SonMau(label3);
            SonMau(label4);
            SonMau(label5);
            SonMau(label6);
            SonMau(label7);
            SonMau(label8);
            SonMau(label12);
            An();
        }

        private void HienThongTin()
        {
            name_txt.Text = employeeInfo.Name;
            gioitinh_txt.Text = employeeInfo.Gender.ToString();
            ngaysinh_txt.Text = employeeInfo.Birth.ToString("dd/MM/yyyy");
            matkhau_txt.Text = employeeInfo.Password;
            matkhau_txt.UseSystemPasswordChar = true;
            sdt_txt.Text = employeeInfo.Phone;
            taikhoan_txt.Text = employeeInfo.Username;
            vitri_txt.Text = employeeInfo.Position.ToString();
            luong_txt.Text = employeeInfo.Salary.ToString();
            diachi_txt.Text = employeeInfo.Address;
            luong_txt.TextAlign = HorizontalAlignment.Left;
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.Image = employeeInfo.Avatar != null ? LinhTinh.Instance.ChuyenAnh(employeeInfo.Avatar) : null;
            //pictureBox1.Image = LinhTinh.Instance.ChuyenAnh(employeeInfo.IRank);
            //pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

           
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            matkhau_txt.UseSystemPasswordChar = !matkhau_txt.UseSystemPasswordChar;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                pictureBox2.Image = Image.FromFile(filePath);
                employeeInfo.Avatar = File.ReadAllBytes(filePath);
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hien();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = name_txt.Text;
            Genders gender = Genders.Gay;
            DateTime ngaysinh = ngaysinh_dtp.Value;
            string sdt = sdt_txt.Text;
            string diachi = diachi_txt.Text;
            Double luong = 0;
            EmployeePosition vitri = EmployeePosition.Staff;
            string username = taikhoan_txt.Text;
            string password = matkhau_txt.Text;

            if (String.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui Lòng Không Để Tróng Tên Nhân Viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                name_txt.Clear();
                name_txt.Focus();
                return;
            }
            LinhTinh.Instance.XuLyChuoi(ref name);

            if (String.IsNullOrEmpty(diachi))
            {
                MessageBox.Show("Vui Lòng Không Để Tróng Địa Chỉ Nhân Viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                diachi_txt.Clear();
                diachi_txt.Focus();
                return;
            }
            LinhTinh.Instance.XuLyChuoi(ref diachi);

            if (!LinhTinh.Instance.KiemTraEnum<Genders>(ref gender, gioitinh_cbb.Text))
            {
                MessageBox.Show("Giới Tính Không Hợp Lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                gioitinh_cbb.Focus();
                return;
            }

            if(!LinhTinh.Instance.KiemTraTuoi(ngaysinh))
            {
                MessageBox.Show("Ngày Sinh Không Hợp Lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ngaysinh_dtp.Focus();
                return;

            }

            if (!LinhTinh.Instance.KiemTraSDT(sdt))
            {
                MessageBox.Show("Số Điện THoại Không Hợp Lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                sdt_txt.Clear();
                sdt_txt.Focus();
                return;

            }

            if (!LinhTinh.Instance.KiemTraLuong(ref luong, luong_txt.Text))
            {
                MessageBox.Show("Lương Không Hợp Lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                luong_txt.Clear();
                luong_txt.Focus();
                return;

            }

            if (!LinhTinh.Instance.KiemTraEnum<EmployeePosition>(ref vitri, vitri_cbb.Text))
            {
                MessageBox.Show("Vị Trí Không Hợp Lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                vitri_cbb.Focus();
                return;

            }

            if (String.IsNullOrEmpty(username))
            {
                MessageBox.Show("Vui Lòng Không Để Trống Tài Khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                matkhau_txt.Clear();
                matkhau_txt.Focus();
                return;
            }

            if (String.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui Lòng Không Để Trống Mật Khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                matkhau_txt.Clear();
                matkhau_txt.Focus();
                return;
            }
            employeeInfo.Name = name;
            employeeInfo.Gender = gender;
            employeeInfo.Birth = ngaysinh;
            employeeInfo.Phone = sdt;
            employeeInfo.Address = diachi;
            employeeInfo.Salary = luong;
            employeeInfo.Position = vitri;
            employeeInfo.Username = username;
            employeeInfo.HashPassword = password;
            MessageBox.Show("Đã Thay Đổi Thông Tin Thành Công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            An();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            An();
            HienThongTin();
        }

        private void Hien()
        {
            name_txt.ReadOnly = false;
            sdt_txt.ReadOnly = false;
            gioitinh_txt.Visible = false;
            ngaysinh_txt.Visible = false;
            name_txt.BorderStyle = BorderStyle.Fixed3D;
            sdt_txt.BorderStyle = BorderStyle.Fixed3D;
            luu_btn.Visible = true;
            huy_btn.Visible = true;
            thaydoi_btn.Visible = false;
            ngaysinh_dtp.Visible = true;
            ngaysinh_dtp.Value = employeeInfo.Birth;
            gioitinh_cbb.Visible = true;
            gioitinh_cbb.SelectedItem = employeeInfo.Gender;
            diachi_txt.ReadOnly = false;
            diachi_txt.BorderStyle = BorderStyle.Fixed3D;
            luong_txt.ReadOnly = false;
            luong_txt.BorderStyle = BorderStyle.Fixed3D;

            taikhoan_txt.ReadOnly = false;
            taikhoan_txt.BorderStyle = BorderStyle.Fixed3D;
            matkhau_txt.ReadOnly = false;
            matkhau_txt.BorderStyle = BorderStyle.Fixed3D;


            vitri_cbb.Visible = true;
            vitri_txt.Visible = false;


            gioitinh_cbb.Text = employeeInfo.Gender.ToString();
            vitri_cbb.Text = employeeInfo.Position.ToString();

            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Click += pictureBox2_Click;
        }

        private void An()
        {
            name_txt.ReadOnly = true;
            sdt_txt.ReadOnly = true;
            gioitinh_txt.Visible = true;
            ngaysinh_txt.Visible = true;
            diachi_txt.ReadOnly = true;
            luong_txt.ReadOnly = true;
            name_txt.BorderStyle = BorderStyle.None;
            sdt_txt.BorderStyle = BorderStyle.None;
            diachi_txt.BorderStyle = BorderStyle.None;
            luong_txt.BorderStyle = BorderStyle.None;
            vitri_cbb.Visible = false;
            vitri_txt.Visible = true;
            luu_btn.Visible = false;
            huy_btn.Visible = false;
            thaydoi_btn.Visible = true;
            ngaysinh_dtp.Visible = false;
            gioitinh_cbb.Visible = false;
            pictureBox2.Cursor = Cursors.Default;

            taikhoan_txt.ReadOnly = true;
            taikhoan_txt.BorderStyle = BorderStyle.None;
            matkhau_txt.ReadOnly = true;
            matkhau_txt.BorderStyle = BorderStyle.None;

            pictureBox2.Click -= pictureBox2_Click;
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
            btnThoat.Click += (s, e) => this.Close();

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

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void gioitinh_cbb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
