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
    public partial class FormInfoKhachHang : Form
    {
        private Customer customerInfo;
     

        private Panel titlePanel;

        private System.Windows.Forms.Button btnThoat;


        public FormInfoKhachHang(Customer customer)
        {
            
            InitializeComponent();

            customerInfo = customer;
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

            SonMau(label7);
            SonMau(label8);
            SonMau(label12);
            An();

        }



        private void HienThongTin()
        {

            name_txt.Text = customerInfo.Name;
            gioitinh_txt.Text = customerInfo.Gender.ToString();
            ngaysinh_txt.Text = customerInfo.Birth.ToString("dd/MM/yyyy");
            sdt_txt.Text = customerInfo.Phone;
            diachi_txt.Text = customerInfo.Address;
            hanhvi_txt.Text = customerInfo.Behavior.ToString();
            loyaltyscore_txt.Text = customerInfo.LoyaltyScore.ToString();
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.Image = customerInfo.Avatar != null ? LinhTinh.Instance.ChuyenAnh(customerInfo.Avatar) : null;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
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
            int LoyalScore = 0;
            BehaviorTag hanhvi = BehaviorTag.LoyalCustomer;

            if(String.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui Lòng Nhập Tên Nhân Viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                name_txt.Clear();
                name_txt.Focus();
                return;
            }
            if (String.IsNullOrEmpty(diachi))
            {
                MessageBox.Show("Vui Lòng Nhập Địa Chỉ Nhân Viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                diachi_txt.Clear();
                diachi_txt.Focus();
                return;
            }
            LinhTinh.Instance.XuLyChuoi(ref name);
            LinhTinh.Instance.XuLyChuoi(ref diachi);


            if (!LinhTinh.Instance.KiemTraEnum<Genders>(ref gender, gioitinh_cbb.Text))
            {
                MessageBox.Show("Giới Tính Không Hợp Lệ", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                gioitinh_cbb.Focus();
                return;
            }
            if (!LinhTinh.Instance.KiemTraTuoi(ngaysinh))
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

            if(!LinhTinh.Instance.KiemTraEnum<BehaviorTag>(ref hanhvi, hanhvi_cbb.Text))
            {
                MessageBox.Show("Hành Vi Không Hợp Lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                hanhvi_cbb.Focus();
                return;
            }
            if(!ParseManager.Instance.IntParse(ref LoyalScore, loyaltyscore_txt.Text))
            {
                MessageBox.Show("Điểm Trung Thành Không Hợp Lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                loyaltyscore_txt.Focus();
                loyaltyscore_txt.Focus();
                return;
            }


            customerInfo.Name = name;
            customerInfo.Gender = gender;
            customerInfo.Birth = ngaysinh;
            customerInfo.Phone = sdt;
            customerInfo.Address = diachi;
            customerInfo.Behavior = hanhvi;
            customerInfo.LoyaltyScore = LoyalScore;
            MessageBox.Show("Đã Thay Đổi Thông Tin Thành Công!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            An();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            An();
        }

        private void Hien()
        {
            name_txt.ReadOnly = false;
            gioitinh_txt.Visible = false;
            diachi_txt.ReadOnly = false;
            sdt_txt.ReadOnly = false;
            ngaysinh_txt.Visible = false;
            loyaltyscore_txt.ReadOnly = false;
            hanhvi_txt.ReadOnly = false;

            name_txt.BorderStyle = BorderStyle.Fixed3D;
            diachi_txt.BorderStyle = BorderStyle.Fixed3D;
            sdt_txt.BorderStyle = BorderStyle.Fixed3D;
            loyaltyscore_txt.BorderStyle = BorderStyle.Fixed3D;


            gioitinh_cbb.Visible = true;
            ngaysinh_dtp.Visible = true;
            hanhvi_cbb.Visible = true;

            luu_btn.Visible = true;
            huy_btn.Visible = true;
            thaydoi_btn.Visible = false;

            pictureBox3.Cursor = Cursors.Hand;

            pictureBox3.Click += pictureBox3_Click;


            gioitinh_cbb.Text = customerInfo.Gender.ToString();
            hanhvi_cbb.Text = customerInfo.Behavior.ToString();
            ngaysinh_dtp.Value = customerInfo.Birth;
        }

        private void An()
        {
            name_txt.ReadOnly = true;
            gioitinh_txt.Visible = true;
            diachi_txt.ReadOnly = true;
            sdt_txt.ReadOnly = true;
            ngaysinh_txt.Visible = true;
            loyaltyscore_txt.ReadOnly = true;
            hanhvi_txt.ReadOnly = true;

            name_txt.BorderStyle = BorderStyle.None;
            diachi_txt.BorderStyle = BorderStyle.None;
            sdt_txt.BorderStyle = BorderStyle.None;
            loyaltyscore_txt.BorderStyle = BorderStyle.None;


            gioitinh_cbb.Visible = false;
            ngaysinh_dtp.Visible = false;
            hanhvi_cbb.Visible = false;

            luu_btn.Visible = false;
            huy_btn.Visible = false;
            thaydoi_btn.Visible = true;

            pictureBox3.Cursor = Cursors.Default;
            pictureBox3.Click -= pictureBox3_Click;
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



        private void pictureBox3_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                pictureBox3.Image = Image.FromFile(filePath);
                customerInfo.Avatar = File.ReadAllBytes(filePath);
                pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }
    }
}
