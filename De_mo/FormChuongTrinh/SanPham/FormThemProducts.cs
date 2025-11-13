using LTHDT;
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

namespace LTHDT.FormChuongTrinh
{
    public partial class FormThemProducts : Form
    {
        byte[] avatar;
        public FormThemProducts()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int id = 0;
            string name = name_txt.Text;
            ProductType type = ProductType.Others;
            double price = 0;
            CountryOfOrigin xuatxu = CountryOfOrigin.Other;
            Unit donvi = Unit.Gram;
            string mota = decription_rtxt.Text;

            if(string.IsNullOrEmpty(name))
            {
                LinhTinh.Instance.XuLyChuoi(ref name);
                MessageBox.Show("Vui lòng nhập thêm tên sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(!LinhTinh.Instance.KiemTraTonTaiId<Product>(ref id, id_txt.Text, InventoryManager.Instance.Products))
            {
                MessageBox.Show("ID không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraEnum<ProductType>(ref type, type_cbb.Text))
            {
                MessageBox.Show("Loại sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraGia(ref price, price_txt.Text))
            {
                MessageBox.Show("Giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraEnum<CountryOfOrigin>(ref xuatxu, origin_cbb.Text))
            {
                MessageBox.Show("Xuất xứ sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!LinhTinh.Instance.KiemTraEnum<Unit>(ref donvi, Unit_cbb.Text))
            {
                MessageBox.Show("Đơn vị sản phẩm không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Product newProduct = new Product(id, name, price, type, xuatxu, donvi, mota);
            if(avatar != null)
                newProduct.Avatar = avatar;

            InventoryManager.Instance.AddProduct(newProduct);
            MessageBox.Show("Sản phẩm đã được thêm!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.No) return;
            this.Close();
        }



        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                pictureBox1.Image = Image.FromFile(filePath);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                avatar = File.ReadAllBytes(filePath);
            }
        }
    }
}
