using LTHDT;
using LTHDT.Modal;
using LTHDT.Modal.inventory;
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
    public partial class FormThemKhachHang : Form
    {

        byte[] avatar;
        public FormThemKhachHang()
        {
            InitializeComponent();
        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            int id = 0;
            string name = name_txt.Text;
            Genders gioitinh = Genders.Gay;
            DateTime ngaysinh = ngaysinh_dtp.Value;
            string sdt = sdt_txt.Text;
            string address = diachi_txt.Text;
            string mota = mota_rtxt.Text;

            LinhTinh.Instance.XuLyChuoi(ref name);

            if(!ParseManager.Instance.IntParse(ref id, id_txt.Text))
            {
                MessageBox.Show("Id Không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                id_txt.Clear();
                id_txt.Focus();
                return;
            }
            if (string.IsNullOrEmpty(name))
            {
                
                MessageBox.Show("Vui lòng nhập tên khách hàng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                name_txt.Clear();
                name_txt.Focus();
                return;
            }

            if (!LinhTinh.Instance.KiemTraEnum<Genders>(ref gioitinh, gioitinh_cbb.Text))
            {
                MessageBox.Show("Giới tính không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                gioitinh_cbb.Focus();
                return;
            }

            if (!LinhTinh.Instance.KiemTraTuoi(ngaysinh))
            {
                MessageBox.Show("Ngày sinh không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ngaysinh_dtp.Focus();
                return;
            }
            if(!LinhTinh.Instance.KiemTraSDT(sdt))
            {
                MessageBox.Show("Số điện thoại không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                sdt_txt.Clear();
                sdt_txt.Focus();
                return;
            }
            if (string.IsNullOrEmpty(address))
            {

                MessageBox.Show("Vui lòng nhập địa chỉ khách hàng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                diachi_txt.Clear();
                diachi_txt.Focus();
                return;
            }


            Customer newCustomer = new Customer(id, name, ngaysinh, gioitinh, address, sdt);
            if (avatar != null)
                newCustomer.Avatar = avatar;
            PersonManager.Instance.AddCustomer(newCustomer);
            MessageBox.Show("Sản phẩm đã được thêm!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();

        }




        private void pictureBox2_Click_1(object sender, EventArgs e)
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
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                avatar = File.ReadAllBytes(filePath);
            }
        }

        private void thoat_btn_Click_1(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;
            this.Close();
        }
    }

}
