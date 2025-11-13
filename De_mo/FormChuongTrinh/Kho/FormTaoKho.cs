using LTHDT.FormChuongTrinh;
using LTHDT.Modal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using LTHDT.Modal.inventory;

namespace LTHDT
{
    public partial class FormTaoKho : Form
    {
        byte[] avatar;
        public FormTaoKho()
        {
            InitializeComponent();
        }

        private void them_btn_Click(object sender, EventArgs e)
        {
            int id = 0;
            string name = name_txt.Text;
            string address = diachi_txt.Text;
            string mota = mota_rtxt.Text;
            LinhTinh.Instance.XuLyChuoi(ref name);
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Vui lòng nhập tên Kho Hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LinhTinh.Instance.XuLyChuoi(ref name);
            if (!LinhTinh.Instance.KiemTraTonTaiId<Warehouse>(ref id, id_txt.Text, InventoryManager.Instance.Warehouses))
            {
                MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(address))
            {
                LinhTinh.Instance.XuLyChuoi(ref address);
                MessageBox.Show("Vui Lòng Nhập Địa Chỉ Kho Hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LinhTinh.Instance.XuLyChuoi(ref address);

            Warehouse newWarehouse = new Warehouse(id, name, address);
            if (avatar != null)
                newWarehouse.Avatar = avatar;

            InventoryManager.Instance.AddWarehouse(newWarehouse);
            MessageBox.Show("Kho hàng đã được thêm!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
                avatar = File.ReadAllBytes(filePath);
            }
        }

        private void thoat_btn_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;
            this.Close();
        }
    }
}
